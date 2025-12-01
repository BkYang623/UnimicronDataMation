Imports System.IO
Imports System.Math
Imports System.ServiceModel
Imports System.Text
Imports System.Text.RegularExpressions
Imports log4net

Public Class Form1

    '群策C2A Webservice ServiceReference1設定
    'http://10.112.65.111/WS_RMS_C2A/Ws_Baking.asmx

    '群策C2B Webservice ServiceReference1設定
    'http://10.112.65.111/WS_RMS/Ws_Baking.asmx

    Private myAutoRecipe As AutoRecipe
    Private ReadOnly myUtmcWebService As New UtmcWebService
    Private myPLC_Mitsubishi_M1 As PLC_MITSUBISHI
    Private myPLC_Mitsubishi_M2 As PLC_MITSUBISHI
    Private myPLC_Mitsubishi_M3 As PLC_MITSUBISHI
    Private myPLC_Mitsubishi_M4 As PLC_MITSUBISHI

    '內建配方
    Private ReadOnly xmlDefaultRecipe As String = "DefaultRecipe.xml"
    Private ReadOnly dsDefaultRecipe As New DataSet("DefaultTable")
    Private dtDefaultRecipe As DataTable
    '內建帳密, CheckIn, 機台設定
    Private ReadOnly xmlDefaultConfig As String = "DefaultConfig.xml"
    Private ReadOnly dsDefaultConfig As New DataSet("DefaultConfig")
    Private dtAccountPassword As DataTable
    Private dtAutoCheckIn As DataTable
    Private dtMachineSetting As DataTable
    Private dtCH As DataTable
    Private dtChEnable As DataTable
    Private dtPLCStationNo As DataTable
    Private dtFormName As DataTable
    Private dtDbPath As DataTable
    Private dtInputPiece As DataTable
    Private dtLocal As DataTable
    '內建查表Table
    Private dtNumTable As DataTable
    'Dim dtUnimicronInsertEPLAlertSpecLog As DataTable

    Private defaultPW, defaultPW2 As String '內建dummy密碼
    Private defaultCheckIn As String '內建是否使用CheckIn功能 '0:不啟用 1:啟用
    Private ReadOnly inputPW As String '使用者輸入的dummy密碼    
    Private ProducingDbPath As String
    Private DetailsDbPath As String
    Private ReadOnly ProducingDb As New ProducingDbLoggerAdapter
    Private ReadOnly DetailsDb As New DetailsDbLoggerAdapter
    Private ReadOnly dtProducingDB As New DataTable
    Private ReadOnly dtDetailsDB As New DataTable
    Private FirstLotRecipeTableCompare As New DataTable
    Private RecipeService_WS_Baking 'As New ServiceReference1.WS_BakingSoapClient
    Private ReadOnly RecipeService_WS_QuerySql As New ServiceReference4.Service1SoapClient(New BasicHttpBinding(), New EndpointAddress("http://10.112.65.111/ws_querysql/"))
    Private pEPL_State_CH1 As Short
    Private pEPL_State_CH2 As Short
    Private pEPL_State_CH3 As Short
    Private pEPL_State_CH4 As Short
    Private myDefaultInputPiece, myMaxInput As String
    Private ReadOnly myTextLogger As ILog = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod.DeclaringType)
    Private myMultiOpen As Boolean = False


    ''' <summary>
    ''' 2020/07/21
    ''' 讀機台內配方
    ''' </summary>
    Private ReadOnly dsMachineRp As New DataSet("MachineRp")
    Private ReadOnly tmpEqpRpList As New List(Of String)
    Private tmpEqpRpListResult As Short()
    Private ReadOnly D700RpList As New List(Of String)
    Private D700RpListResult As Short()
    Private D700Item1, D700Item2, D700Item3, D700Item4, D700Item5, D700Item6, D700Item7, D700Item8, D700Item9 As String
    Private M1LotID1, M1LotID2, M1LotID3, M1LotID4, M1LotID5, M2LotID1, M2LotID2, M2LotID3, M2LotID4, M2LotID5, M1UID, M2UID, M1CarrierID, M2CarrierID, M1CanWriteRecpie, M2CanWriteRecpie, M1PcSetAutoRun, M2PcSetAutoRun As String
    Private RpCount, RpSpacing, RpNameMaxLength, RpSection, RpName, SectionSpacing, TargetTemperature _
            , ThermostaticTemperature, ThermostaticTime, ColdingTime, UseSection, RpTableSort, N2Mode As Integer
    Private TemperatureMagnify, TimeMagnify As Double
    Private RpNumber, RpSelected, PlcSelected As String
    Private TmpRpIndex As Short
    '==========================================================
#Region "M1 Define"

    Private ReadOnly M1dsDataCsv As New DataSet("Datamation")
    Private ReadOnly M1dsEventCsv As New DataSet("Datamation")
    Private ReadOnly M1dsStatusCsv As New DataSet("Status")
    Private ReadOnly M1dsAlarmCsv As New DataSet("Alarm")

    Private ReadOnly M1xmlPathStatus2 As String = "M1\StatusSample2.xml"
    Private ReadOnly M1dsStatus2 As New DataSet("Status2")
    Private M1szDeviceNameStatus2() As String = Nothing '宣告一個陣列來存放隨機的DeviceName
    Private M1resultValueStatus2() As Short = Nothing    'PLC回傳值
    Private M1dtStatus2 As New DataTable

    Private ReadOnly M1dsTmpProduceData As New DataSet("DocumentElement")
    Private M1dtTmpProduceData As New DataTable

    '判斷後要輸入PLC的Recipe
    'Dim M1selectRecipeID As String
    Private ReadOnly M1selectRecipeTemperature As String
    Private ReadOnly M1selectRecipeSetTime As String
    Private M1dropTempTime As String '降溫時間
    Private M1selectRecipeTempLimitUp, M1selectRecipeTempLimitDown As String '預熱Check

    '機台名稱, 配方名稱, 目標溫度, 升溫時間, 升溫警報時間, 恆溫時間, 恆溫警報時間
    Private M1machimeNo, M1recipeName As String 'machimeNo,recipeName
    Private ReadOnly M1targetTemperature(5) As String
    Private ReadOnly M1heatingTime(5) As String
    Private ReadOnly M1heatingAlarmTime(5) As String
    Private ReadOnly M1thermostaticTime(5) As String
    Private ReadOnly M1thermostaticAlarmTime(5) As String
    'Dim M1dsRecipe As DataSet '從webservice收到的配方dataset
    Private M1dtRecipe As New DataTable
    Private isVisualLotM1 As Boolean = False
    Private isByPassM1 As Boolean = False
    Private M1checkOK As Boolean = False '確認機台可以啟動 D4556 set 1
    Private M1_M719, M1_M718, M1_M208 As Integer


    '目前溫度,段數,設備狀態;Status也有溫度和段數的資料,但是是隨著data更新所以不用,考慮可以從Status刪掉
    Private M1nowTmp, M1useSection, M1nowStatus As Short 'M1nowStatus=D4500
    'M1_D531:Recipe組數
    Private M1SelectRecipeNumber As Short

    Private ReadOnly myFileOutput_M1 As New DataMationFileOutput
    Private M1tmpProducingTable As New DataTable
    Private ReadOnly M1tmpProducingTableBindingSource As New BindingSource
    Private M1tmpRow() As DataRow
    Private ReadOnly M1dummyCounter As Integer = 0
    Private M1CheckInSW As Boolean = False
    Private M1CheckOutSW As Boolean = False
    Private M1CheckProcessEnd As Boolean = False
    Private M1IsEXE As Boolean = False
    Private M1IsReStart As Boolean = False
    Private M1CanRemoveData As Boolean = False
    Private M1ReportCH As String
    Private M1Door2DCode As String
    Private M1ProcName As String
    Private M1RecipeEQstate() As String
    Private M1input As String = Nothing '剩餘片數
    Private M1machimeName As String
    Private M1EXEcurrProc As String

    Private _M1M6227old As Short
    ''' <summary>上爐_AGV模式_入料完成啟動訊號</summary>
    Public Property M1M6227old As Short
        Get
            Return _M1M6227old
        End Get
        Set(value As Short)
            _M1M6227old = value
        End Set
    End Property
    Private _M1M6227 As Short
    ''' <summary>上爐_AGV模式_入料完成啟動訊號</summary>
    Public Property M1M6227 As Short
        Get
            Return _M1M6227
        End Get
        Set(value As Short)
            _M1M6227 = value
        End Set
    End Property

#End Region

#Region "M2 Define"

    Private ReadOnly M2dsDataCsv As New DataSet("Datamation")
    Private ReadOnly M2dsEventCsv As New DataSet("Datamation")
    Private ReadOnly M2dsAlarmCsv As New DataSet("Alarm")
    Private ReadOnly M2dsStatusCsv As New DataSet("Status")

    Private ReadOnly M2xmlPathStatus2 As String = "M2\StatusSample2.xml"
    Private ReadOnly M2dsStatus2 As New DataSet("Status2")
    Private M2szDeviceNameStatus2() As String = Nothing '宣告一個陣列來存放隨機的DeviceName
    Private M2resultValueStatus2() As Short = Nothing    'PLC回傳值
    Private M2dtStatus2 As New DataTable

    Private ReadOnly M2dsTmpProduceData As New DataSet("DocumentElement")
    Private M2dtTmpProduceData As New DataTable

    '判斷後要輸入PLC的Recipe
    'Dim M2selectRecipeID As String
    Private ReadOnly M2selectRecipeTemperature As String
    Private ReadOnly M2selectRecipeSetTime As String
    Private M2dropTempTime As String '降溫時間
    Private M2selectRecipeTempLimitUp, M2selectRecipeTempLimitDown As String '預熱Check

    '機台名稱, 配方名稱, 目標溫度, 升溫時間, 升溫警報時間, 恆溫時間, 恆溫警報時間
    Private M2machimeNo, M2recipeName As String 'machimeNo,recipeName
    Private ReadOnly M2targetTemperature(5) As String
    Private ReadOnly M2heatingTime(5) As String
    Private ReadOnly M2heatingAlarmTime(5) As String
    Private ReadOnly M2thermostaticTime(5) As String
    Private ReadOnly M2thermostaticAlarmTime(5) As String
    'Dim M2dsRecipe As DataSet '從webservice收到的配方dataset
    Private M2dtRecipe As New DataTable
    Private isVisualLotM2 As Boolean = False
    Private isByPassM2 As Boolean = False
    Private M2checkOK As Boolean = False '確認機台可以啟動 D4556 set 1

    '目前溫度,段數;Status也有溫度和段數的資料,但是是隨著data更新所以不用,考慮可以從Status刪掉
    Private M2nowTmp, M2nowSection, M2useSection, M2nowStatus As Short 'M2nowStatus=D4500
    Private M2_D4556, M2_D4557, M2_D4558, M2_D4559, M2_D531 As Short 'D4556:PC防呆機制,確認條件OK 可以啟動;1:可以啟動 2:不可啟動
    Private M2_M719, M2_M718, M2_M208 As Integer
    'D4557:PLC程式結束0→1       D4558:卡控判斷,0:正常 1:啟動逾時 2:生產中異常中斷    M2_D531:Recipe組數

    Private ReadOnly myFileOutput_M2 As New DataMationFileOutput
    Private M2tmpProducingTable As New DataTable
    Private ReadOnly M2tmpProducingTableBindingSource As New BindingSource
    Private M2tmpRow() As DataRow
    Private ReadOnly M2dummyCounter As Integer = 0
    Private M2CheckInSW As Boolean = False
    Private M2CheckOutSW As Boolean = False
    Private M2CheckProcessEnd As Boolean = False
    Private M2IsEXE As Boolean = False
    Private M2IsReStart As Boolean = False
    Private M2CanRemoveData As Boolean = False
    Private M2ReportCH As String
    Private M2Door2DCode As String
    Private M2ProcName As String
    Private M2RecipeEQstate() As String
    Private M2input As String
    Private M2machimeName As String
    Private M2EXEcurrProc As String

#End Region

#Region "M3 Define"

    Private ReadOnly M3dsDataCsv As New DataSet("Datamation")
    Private ReadOnly M3dsEventCsv As New DataSet("Datamation")
    Private ReadOnly M3dsAlarmCsv As New DataSet("Alarm")
    Private ReadOnly M3dsStatusCsv As New DataSet("Status")

    Private ReadOnly M3xmlPathStatus2 As String = "M3\StatusSample2.xml"
    Private ReadOnly M3dsStatus2 As New DataSet("Status2")
    Private M3szDeviceNameStatus2() As String = Nothing '宣告一個陣列來存放隨機的DeviceName
    Private M3resultValueStatus2() As Short = Nothing    'PLC回傳值
    Private M3dtStatus2 As New DataTable

    Private ReadOnly M3dsTmpProduceData As New DataSet("DocumentElement")
    Private M3dtTmpProduceData As New DataTable

    '判斷後要輸入PLC的Recipe
    'Dim M3selectRecipeID As String
    Private ReadOnly M3selectRecipeTemperature As String
    Private ReadOnly M3selectRecipeSetTime As String
    Private M3dropTempTime As String '降溫時間
    Private M3selectRecipeTempLimitUp, M3selectRecipeTempLimitDown As String '預熱Check

    '機台名稱, 配方名稱, 目標溫度, 升溫時間, 升溫警報時間, 恆溫時間, 恆溫警報時間
    Private M3machimeNo, M3recipeName As String 'machimeNo,recipeName
    Private ReadOnly M3targetTemperature(5) As String
    Private ReadOnly M3heatingTime(5) As String
    Private ReadOnly M3heatingAlarmTime(5) As String
    Private ReadOnly M3thermostaticTime(5) As String
    Private ReadOnly M3thermostaticAlarmTime(5) As String
    'Dim M3dsRecipe As DataSet '從webservice收到的配方dataset
    Private M3dtRecipe As New DataTable
    Private isVisualLotM3 As Boolean = False
    Private isByPassM3 As Boolean = False
    Private M3checkOK As Boolean = False '確認機台可以啟動 D4556 set 1

    '目前溫度,段數;Status也有溫度和段數的資料,但是是隨著data更新所以不用,考慮可以從Status刪掉
    Private M3nowTmp, M3nowSection, M3useSection, M3nowStatus As Short 'M3nowStatus=D4500
    Private M3_D4556, M3_D4557, M3_D4558, M3_D4559, M3_D531 As Short 'D4556:PC防呆機制,確認條件OK 可以啟動;1:可以啟動 2:不可啟動
    Private M3_M719, M3_M718, M3_M208 As Integer
    'D4557:PLC程式結束0→1       D4558:卡控判斷,0:正常 1:啟動逾時 2:生產中異常中斷    M3_D531:Recipe組數

    Private ReadOnly myFileOutput_M3 As New DataMationFileOutput
    Private M3tmpProducingTable As New DataTable
    Private ReadOnly M3tmpProducingTableBindingSource As New BindingSource
    Private M3tmpRow() As DataRow
    Private ReadOnly M3dummyCounter As Integer = 0
    Private M3CheckInSW As Boolean = False
    Private M3CheckOutSW As Boolean = False
    Private M3CheckProcessEnd As Boolean = False
    Private M3IsEXE As Boolean = False
    Private M3IsReStart As Boolean = False
    Private M3CanRemoveData As Boolean = False
    Private M3ReportCH As String
    Private M3Door2DCode As String
    Private M3ProcName As String
    Private M3RecipeEQstate() As String
    Private M3input As String
    Private M3machimeName As String
    Private M3EXEcurrProc As String

#End Region

#Region "M4 Define"

    Private ReadOnly M4dsDataCsv As New DataSet("Datamation")
    Private ReadOnly M4dsEventCsv As New DataSet("Datamation")
    Private ReadOnly M4dsAlarmCsv As New DataSet("Alarm")
    Private ReadOnly M4dsStatusCsv As New DataSet("Status")

    Private ReadOnly M4xmlPathStatus2 As String = "M4\StatusSample2.xml"
    Private ReadOnly M4dsStatus2 As New DataSet("Status2")
    Private M4szDeviceNameStatus2() As String = Nothing '宣告一個陣列來存放隨機的DeviceName
    Private M4resultValueStatus2() As Short = Nothing    'PLC回傳值
    Private M4dtStatus2 As New DataTable

    Private ReadOnly M4dsTmpProduceData As New DataSet("DocumentElement")
    Private M4dtTmpProduceData As New DataTable

    '判斷後要輸入PLC的Recipe
    'Dim M4selectRecipeID As String
    Private ReadOnly M4selectRecipeTemperature As String
    Private ReadOnly M4selectRecipeSetTime As String
    Private M4dropTempTime As String '降溫時間
    Private M4selectRecipeTempLimitUp, M4selectRecipeTempLimitDown As String '預熱Check

    '機台名稱, 配方名稱, 目標溫度, 升溫時間, 升溫警報時間, 恆溫時間, 恆溫警報時間
    Private M4machimeNo, M4recipeName As String 'machimeNo,recipeName
    Private ReadOnly M4targetTemperature(5) As String
    Private ReadOnly M4heatingTime(5) As String
    Private ReadOnly M4heatingAlarmTime(5) As String
    Private ReadOnly M4thermostaticTime(5) As String
    Private ReadOnly M4thermostaticAlarmTime(5) As String
    'Dim M4dsRecipe As DataSet '從webservice收到的配方dataset
    Private M4dtRecipe As New DataTable
    Private isVisualLotM4 As Boolean = False
    Private isByPassM4 As Boolean = False
    Private M4checkOK As Boolean = False '確認機台可以啟動 D4556 set 1

    '目前溫度,段數;Status也有溫度和段數的資料,但是是隨著data更新所以不用,考慮可以從Status刪掉
    Private M4nowTmp, M4nowSection, M4useSection, M4nowStatus As Short 'M4nowStatus=D4500
    Private M4_D4556, M4_D4557, M4_D4558, M4_D4559, M4_D531 As Short 'D4556:PC防呆機制,確認條件OK 可以啟動;1:可以啟動 2:不可啟動
    Private M4_M719, M4_M718, M4_M208 As Integer
    'D4557:PLC程式結束0→1       D4558:卡控判斷,0:正常 1:啟動逾時 2:生產中異常中斷    M4_D531:Recipe組數

    Private ReadOnly myFileOutput_M4 As New DataMationFileOutput
    Private M4tmpProducingTable As New DataTable
    Private ReadOnly M4tmpProducingTableBindingSource As New BindingSource
    Private M4tmpRow() As DataRow
    Private ReadOnly M4dummyCounter As Integer = 0
    Private M4CheckInSW As Boolean = False
    Private M4CheckOutSW As Boolean = False
    Private M4CheckProcessEnd As Boolean = False
    Private M4IsEXE As Boolean = False
    Private M4IsReStart As Boolean = False
    Private M4CanRemoveData As Boolean = False
    Private M4ReportCH As String
    Private M4Door2DCode As String
    Private M4ProcName As String
    Private M4RecipeEQstate() As String
    Private M4input As String
    Private M4machimeName As String
    Private M4EXEcurrProc As String

#End Region

#Region "Form1"
    Private Sub FolderBrowserDialog(ByVal txtSelectPath As TextBox)

        Dim FolderBrowserDialog1 As New FolderBrowserDialog
        If FolderBrowserDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtSelectPath.Text = FolderBrowserDialog1.SelectedPath
        End If

    End Sub
#End Region

    '==========================================================
#Region "Form1_Load"
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        '讓程式同路徑只能開一個
        If isMultiOpen() Then
            MyBase.Close()
            Exit Sub
        End If

        myAutoRecipe = New AutoRecipe

        'DbLink
        'Dim unused20 = System.Diagnostics.Process.Start(My.Application.Info.DirectoryPath & "\DbLink.bat")

        pEPL_State_CH1 = 0
        pEPL_State_CH2 = 0
        pEPL_State_CH3 = 0
        pEPL_State_CH4 = 0
        ''Load setting value
        'txt_M1_machineNo.Text = My.Settings.M1_MachineNo
        'txt_M1_procCode.Text = My.Settings.M1_procCode
        'txt_M1_lineID.Text = My.Settings.M1_lineID
        txt_M1_scanSec.Text = My.Settings.M1_ScanSec
        txt_M1_dataPath.Text = My.Settings.M1_DatamationPtah

        'txt_M2_machineNo.Text = My.Settings.M2_MachineNo
        'txt_M2_procCode.Text = My.Settings.M2_procCode
        'txt_M2_lineID.Text = My.Settings.M2_lineID
        txt_M2_scanSec.Text = My.Settings.M2_ScanSec
        txt_M2_dataPath.Text = My.Settings.M2_DatamationPtah

        'txt_M3_machineNo.Text = My.Settings.M3_MachineNo
        'txt_M3_procCode.Text = My.Settings.M3_procCode
        'txt_M3_lineID.Text = My.Settings.M3_lineID
        txt_M3_scanSec.Text = My.Settings.M3_ScanSec
        txt_M3_dataPath.Text = My.Settings.M3_DatamationPtah

        'txt_M4_machineNo.Text = My.Settings.M4_MachineNo
        'txt_M4_procCode.Text = My.Settings.M4_procCode
        'txt_M4_lineID.Text = My.Settings.M4_lineID
        txt_M4_scanSec.Text = My.Settings.M4_ScanSec
        txt_M4_dataPath.Text = My.Settings.M4_DatamationPtah

        myFileOutput_M1.OutputPath = (txt_M1_dataPath.Text + "\") & "Data"
        myFileOutput_M2.OutputPath = (txt_M2_dataPath.Text + "\") & "Data"
        myFileOutput_M3.OutputPath = (txt_M3_dataPath.Text + "\") & "Data"
        myFileOutput_M4.OutputPath = (txt_M4_dataPath.Text + "\") & "Data"

        dtNumTable = New DataTable
        Dim unused19 = dtNumTable.Columns.Add("Num")
        Dim unused18 = dtNumTable.Rows.Add("一")
        Dim unused17 = dtNumTable.Rows.Add("二")
        Dim unused16 = dtNumTable.Rows.Add("三")
        Dim unused15 = dtNumTable.Rows.Add("四")
        Dim unused14 = dtNumTable.Rows.Add("五")
        Dim unused13 = dtNumTable.Rows.Add("六")

        'dtUnimicronInsertEPLAlertSpecLog = New DataTable
        'dtUnimicronInsertEPLAlertSpecLog.Columns.Add("RecipeName")
        'dtUnimicronInsertEPLAlertSpecLog.Columns.Add("ParameterName")
        'dtUnimicronInsertEPLAlertSpecLog.Columns.Add("CurrentValue")
        'dtUnimicronInsertEPLAlertSpecLog.Columns.Add("DMTime")
        'dtUnimicronInsertEPLAlertSpecLog.Columns.Add("UCL")
        'dtUnimicronInsertEPLAlertSpecLog.Columns.Add("CL")
        'dtUnimicronInsertEPLAlertSpecLog.Columns.Add("LCL")

        '內建配方
        Dim unused12 = dsDefaultRecipe.ReadXml(xmlDefaultRecipe)
        dtDefaultRecipe = New DataTable
        dtDefaultRecipe = dsDefaultRecipe.Tables("DefaultRecipe")
        '內建帳密, CheckIn
        Dim unused11 = dsDefaultConfig.ReadXml(xmlDefaultConfig)
        dtAccountPassword = New DataTable
        dtAccountPassword = dsDefaultConfig.Tables("AccountPassword")
        defaultPW = dtAccountPassword.Rows(0).Item("Password")
        defaultPW2 = dtAccountPassword.Rows(0).Item("Password2")
        dtAutoCheckIn = New DataTable
        dtAutoCheckIn = dsDefaultConfig.Tables("AutoCheckIn")
        defaultCheckIn = dtAutoCheckIn.Rows(0).Item("CheckIn") '0:不啟用 1:啟用
        dtMachineSetting = New DataTable
        dtMachineSetting = dsDefaultConfig.Tables("MachineSetting")
        dtCH = New DataTable
        dtCH = dsDefaultConfig.Tables("CH")
        btn_Machine1.Text = dtCH.Rows(0).Item("CH1")
        btn_Machine2.Text = dtCH.Rows(0).Item("CH2")
        btn_Machine3.Text = dtCH.Rows(0).Item("CH3")
        btn_Machine4.Text = dtCH.Rows(0).Item("CH4")
        dtChEnable = New DataTable
        dtChEnable = dsDefaultConfig.Tables("ChEnable")
        Dim dtReportCH As New DataTable
        dtReportCH = dsDefaultConfig.Tables("ReportCH")
        M1ReportCH = dtReportCH.Rows(0).Item("CH1")
        M2ReportCH = dtReportCH.Rows(0).Item("CH2")
        M3ReportCH = dtReportCH.Rows(0).Item("CH3")
        M4ReportCH = dtReportCH.Rows(0).Item("CH4")
        Dim dtDoor2DCode As New DataTable
        dtDoor2DCode = dsDefaultConfig.Tables("Door2DCode")
        M1Door2DCode = dtDoor2DCode.Rows(0).Item("CH1")
        M2Door2DCode = dtDoor2DCode.Rows(0).Item("CH2")
        M3Door2DCode = dtDoor2DCode.Rows(0).Item("CH3")
        M4Door2DCode = dtDoor2DCode.Rows(0).Item("CH4")
        Dim dtD700 As New DataTable
        dtD700 = dsDefaultConfig.Tables("D700List")
        D700Item1 = dtD700.Rows(0).Item("Item1")
        D700Item2 = dtD700.Rows(0).Item("Item2")
        D700Item3 = dtD700.Rows(0).Item("Item3")
        D700Item4 = dtD700.Rows(0).Item("Item4")
        D700Item5 = dtD700.Rows(0).Item("Item5")
        D700Item6 = dtD700.Rows(0).Item("Item6")
        D700Item7 = dtD700.Rows(0).Item("Item7")
        D700Item8 = dtD700.Rows(0).Item("Item8")
        D700Item9 = dtD700.Rows(0).Item("Item9")
        Dim dtAGVData As New DataTable
        dtAGVData = dsDefaultConfig.Tables("AGVData")
        M1LotID1 = dtAGVData.Rows(0).Item(0)
        M1UID = dtAGVData.Rows(0).Item(1)
        M1CarrierID = dtAGVData.Rows(0).Item(2)
        M1CanWriteRecpie = dtAGVData.Rows(0).Item(3)
        M1PcSetAutoRun = dtAGVData.Rows(0).Item(4)
        M2LotID1 = dtAGVData.Rows(0).Item(5)
        M2UID = dtAGVData.Rows(0).Item(6)
        M2CarrierID = dtAGVData.Rows(0).Item(7)
        M2CanWriteRecpie = dtAGVData.Rows(0).Item(8)
        M2PcSetAutoRun = dtAGVData.Rows(0).Item(9)
        M1LotID2 = dtAGVData.Rows(0).Item(10)
        M1LotID3 = dtAGVData.Rows(0).Item(11)
        M1LotID4 = dtAGVData.Rows(0).Item(12)
        M1LotID5 = dtAGVData.Rows(0).Item(13)
        M2LotID2 = dtAGVData.Rows(0).Item(14)
        M2LotID3 = dtAGVData.Rows(0).Item(15)
        M2LotID4 = dtAGVData.Rows(0).Item(16)
        M2LotID5 = dtAGVData.Rows(0).Item(17)

        If dtChEnable.Rows(0).Item("CH4") <> "1" Then
            btn_Machine4.Visible = False
        Else
            Tabcontrol1.SelectedIndex = 3
            btn_Machine1.ForeColor = Color.Black
            btn_Machine2.ForeColor = Color.Black
            btn_Machine3.ForeColor = Color.Black
            btn_Machine4.ForeColor = Color.Red
        End If
        If dtChEnable.Rows(0).Item("CH3") <> "1" Then
            btn_Machine3.Visible = False
        Else
            Tabcontrol1.SelectedIndex = 2
            btn_Machine1.ForeColor = Color.Black
            btn_Machine2.ForeColor = Color.Black
            btn_Machine3.ForeColor = Color.Red
            btn_Machine4.ForeColor = Color.Black
        End If
        If dtChEnable.Rows(0).Item("CH2") <> "1" Then
            btn_Machine2.Visible = False
        Else
            Tabcontrol1.SelectedIndex = 1
            btn_Machine1.ForeColor = Color.Black
            btn_Machine2.ForeColor = Color.Red
            btn_Machine3.ForeColor = Color.Black
            btn_Machine4.ForeColor = Color.Black
        End If
        If dtChEnable.Rows(0).Item("CH1") <> "1" Then
            btn_Machine1.Visible = False
        Else
            Tabcontrol1.SelectedIndex = 0
            btn_Machine1.ForeColor = Color.Red
            btn_Machine2.ForeColor = Color.Black
            btn_Machine3.ForeColor = Color.Black
            btn_Machine4.ForeColor = Color.Black
        End If

        dtPLCStationNo = New DataTable
        dtPLCStationNo = dsDefaultConfig.Tables("PLCStationNo")
        Combo_M1_StationNo.Text = dtPLCStationNo.Rows(0).Item("CH1")
        Combo_M2_StationNo.Text = dtPLCStationNo.Rows(0).Item("CH2")
        Combo_M3_StationNo.Text = dtPLCStationNo.Rows(0).Item("CH3")
        Combo_M4_StationNo.Text = dtPLCStationNo.Rows(0).Item("CH4")
        dtFormName = New DataTable
        dtFormName = dsDefaultConfig.Tables("FormName")
        Text = dtFormName.Rows(0).Item("SetName")
        dtDbPath = New DataTable
        dtDbPath = dsDefaultConfig.Tables("DbPath")
        ProducingDbPath = dtDbPath.Rows(0).Item("Path1").ToString
        DetailsDbPath = dtDbPath.Rows(0).Item("Path2").ToString
        dtInputPiece = New DataTable
        dtInputPiece = dsDefaultConfig.Tables("DefaultInputPiece")
        myDefaultInputPiece = dtInputPiece.Rows(0).Item("Input")
        myMaxInput = dtInputPiece.Rows(0).Item("MaxInput")

        dtLocal = New DataTable
        dtLocal = dsDefaultConfig.Tables("Local")

        RecipeService_WS_Baking = If(dtLocal.Rows(0).Item("C2B") = "1", New ServiceReference1_C2B.WS_BakingSoapClient, New ServiceReference1.WS_BakingSoapClient)

        'Load MachineSetting
        txt_M1_machineNo.Text = dtMachineSetting.Rows(0).Item("MachineNo")
        txt_M1_procCode.Text = dtMachineSetting.Rows(0).Item("ProcCode")
        txt_M1_lineID.Text = dtMachineSetting.Rows(0).Item("LineID")
        M1machimeName = dtMachineSetting.Rows(0).Item("MachineName")

        txt_M2_machineNo.Text = dtMachineSetting.Rows(1).Item("MachineNo")
        txt_M2_procCode.Text = dtMachineSetting.Rows(1).Item("ProcCode")
        txt_M2_lineID.Text = dtMachineSetting.Rows(1).Item("LineID")
        M2machimeName = dtMachineSetting.Rows(1).Item("MachineName")

        txt_M3_machineNo.Text = dtMachineSetting.Rows(2).Item("MachineNo")
        txt_M3_procCode.Text = dtMachineSetting.Rows(2).Item("ProcCode")
        txt_M3_lineID.Text = dtMachineSetting.Rows(2).Item("LineID")
        M3machimeName = dtMachineSetting.Rows(2).Item("MachineName")

        txt_M4_machineNo.Text = dtMachineSetting.Rows(3).Item("MachineNo")
        txt_M4_procCode.Text = dtMachineSetting.Rows(3).Item("ProcCode")
        txt_M4_lineID.Text = dtMachineSetting.Rows(3).Item("LineID")
        M4machimeName = dtMachineSetting.Rows(3).Item("MachineName")

        '2014/12/02新增
        M1ProcName = dtMachineSetting.Rows(0).Item("ProcName")
        M2ProcName = dtMachineSetting.Rows(1).Item("ProcName")
        M3ProcName = dtMachineSetting.Rows(2).Item("ProcName")
        M4ProcName = dtMachineSetting.Rows(3).Item("ProcName")

        ''M1Status2
        Dim unused10 = M1dsStatus2.ReadXml(M1xmlPathStatus2)
        M1dtStatus2 = M1dsStatus2.Tables("StatusTable2")
        ReDim M1szDeviceNameStatus2(M1dtStatus2.Rows.Count - 1)

        For i = 0 To M1dtStatus2.Rows.Count - 1
            '先取得DeviceName--> Column(0)的值, 放到szDeviceName2陣列裡, 取每個Row的Colume(0)的值, 因為無法直接取得一整欄Column值
            M1szDeviceNameStatus2(i) = M1dtStatus2.Rows(i).Item("DeviceName")
        Next

        ''M2Status2
        Dim unused9 = M2dsStatus2.ReadXml(M2xmlPathStatus2)
        M2dtStatus2 = M2dsStatus2.Tables("StatusTable2")
        ReDim M2szDeviceNameStatus2(M2dtStatus2.Rows.Count - 1)

        For i = 0 To M2dtStatus2.Rows.Count - 1
            '先取得DeviceName--> Column(0)的值, 放到szDeviceName2陣列裡, 取每個Row的Colume(0)的值, 因為無法直接取得一整欄Column值
            M2szDeviceNameStatus2(i) = M2dtStatus2.Rows(i).Item("DeviceName")
        Next

        ''M3Status2
        Dim unused8 = M3dsStatus2.ReadXml(M3xmlPathStatus2)
        M3dtStatus2 = M3dsStatus2.Tables("StatusTable2")
        ReDim M3szDeviceNameStatus2(M3dtStatus2.Rows.Count - 1)

        For i = 0 To M3dtStatus2.Rows.Count - 1
            '先取得DeviceName--> Column(0)的值, 放到szDeviceName2陣列裡, 取每個Row的Colume(0)的值, 因為無法直接取得一整欄Column值
            M3szDeviceNameStatus2(i) = M3dtStatus2.Rows(i).Item("DeviceName")
        Next

        ''M4Status2
        Dim unused7 = M4dsStatus2.ReadXml(M4xmlPathStatus2)
        M4dtStatus2 = M4dsStatus2.Tables("StatusTable2")
        ReDim M4szDeviceNameStatus2(M4dtStatus2.Rows.Count - 1)

        For i = 0 To M4dtStatus2.Rows.Count - 1
            '先取得DeviceName--> Column(0)的值, 放到szDeviceName2陣列裡, 取每個Row的Colume(0)的值, 因為無法直接取得一整欄Column值
            M4szDeviceNameStatus2(i) = M4dtStatus2.Rows(i).Item("DeviceName")
        Next

        Dim unused6 = M1dsTmpProduceData.ReadXml(My.Application.Info.DirectoryPath & "\M1\tmpProduceData.xml")
        Dim unused5 = M2dsTmpProduceData.ReadXml(My.Application.Info.DirectoryPath & "\M2\tmpProduceData.xml")
        Dim unused4 = M3dsTmpProduceData.ReadXml(My.Application.Info.DirectoryPath & "\M3\tmpProduceData.xml")
        Dim unused3 = M4dsTmpProduceData.ReadXml(My.Application.Info.DirectoryPath & "\M4\tmpProduceData.xml")
        M1dtTmpProduceData = M1dsTmpProduceData.Tables("tmpData")
        M2dtTmpProduceData = M2dsTmpProduceData.Tables("tmpData")
        M3dtTmpProduceData = M3dsTmpProduceData.Tables("tmpData")
        M4dtTmpProduceData = M4dsTmpProduceData.Tables("tmpData")
        M1IsReStart = True
        M1CanRemoveData = True
        M2IsReStart = True
        M2CanRemoveData = True
        M3IsReStart = True
        M3CanRemoveData = True
        M4IsReStart = True
        M4CanRemoveData = True

        ''2015/01/15 Modify, If enable equal 1 then connect plc.
        CheckConnectionFromPLC()

        Setup_dv_ProductionList(dv_M1_ProductionList)
        Setup_dv_ProductionList(dv_M2_ProductionList)
        Setup_dv_ProductionList(dv_M3_ProductionList)
        Setup_dv_ProductionList(dv_M4_ProductionList)

        M1tmpProducingTable = CreateTempProducingTable(M1tmpProducingTable)
        M2tmpProducingTable = CreateTempProducingTable(M2tmpProducingTable)
        M3tmpProducingTable = CreateTempProducingTable(M3tmpProducingTable)
        M4tmpProducingTable = CreateTempProducingTable(M4tmpProducingTable)

        M1tmpProducingTableBindingSource.DataSource = M1tmpProducingTable.AsDataView
        M2tmpProducingTableBindingSource.DataSource = M2tmpProducingTable.AsDataView
        M3tmpProducingTableBindingSource.DataSource = M3tmpProducingTable.AsDataView
        M4tmpProducingTableBindingSource.DataSource = M4tmpProducingTable.AsDataView

        dv_M1_ProductionList.DataSource = M1tmpProducingTableBindingSource
        dv_M2_ProductionList.DataSource = M2tmpProducingTableBindingSource
        dv_M3_ProductionList.DataSource = M3tmpProducingTableBindingSource
        dv_M4_ProductionList.DataSource = M4tmpProducingTableBindingSource

        InitEqpRecipeTable()

        If dtLocal.Rows(0).Item("S3") = "1" Then

            'ConnectAndInitialAccessProducingDb()
            'ConnectAndInitialAccessDetailsDb()

            Try
                Dim unused2 = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), dtFormName.Rows(0).Item("SetName"), "S1", "EPL Start")
            Catch ex As Exception

            End Try

        ElseIf dtLocal.Rows(0).Item("PCB") = "1" Then
        ElseIf dtLocal.Rows(0).Item("C2B") = "1" Then
            'ConnectAndInitialAccessProducingDb()
            'ConnectAndInitialAccessDetailsDb()

            Try
                Dim unused1 = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), dtFormName.Rows(0).Item("SetName"), "S1", "EPL Start")
            Catch ex As Exception

            End Try
        End If

        Dim unused = log4net.Config.XmlConfigurator.ConfigureAndWatch(New IO.FileInfo("log4net.config"))
        myTextLogger.Info(Text & " Process Open.")

    End Sub
    Private Sub CheckConnectionFromPLC()

        If dtChEnable.Rows(0).Item("CH1") = "1" Then
            myPLC_Mitsubishi_M1 = New PLC_MITSUBISHI(Combo_M1_StationNo.Text)
            M1_connectPLC()
        End If
        If dtChEnable.Rows(0).Item("CH2") = "1" Then
            myPLC_Mitsubishi_M2 = New PLC_MITSUBISHI(Combo_M2_StationNo.Text)
            M2_connectPLC()
        End If
        If dtChEnable.Rows(0).Item("CH3") = "1" Then
            myPLC_Mitsubishi_M3 = New PLC_MITSUBISHI(Combo_M3_StationNo.Text)
            M3_connectPLC()
        End If
        If dtChEnable.Rows(0).Item("CH4") = "1" Then
            myPLC_Mitsubishi_M4 = New PLC_MITSUBISHI(Combo_M4_StationNo.Text)
            M4_connectPLC()
        End If
    End Sub

    Private Function isMultiOpen() As Boolean
        Dim myProcess() As Process = Process.GetProcessesByName("UMTC_GOL-814DPXS")
        Dim result As Boolean = False

        If myProcess.Count > 1 Then
            Dim myPath As String
            'myPath = myProcess(0).MainModule.FileName '取得.exe檔的執行路徑
            myPath = Application.StartupPath & "\UMTC_GOL-814DPXS.exe" '取得.exe檔的執行路徑
            Dim sw As Integer = 0

            For i = 0 To myProcess.Count - 1
                Dim tmpPath As String = myProcess(i).MainModule.FileName

                If tmpPath = myPath Then
                    sw += 1

                    If sw = 2 Then
                        result = True
                        myMultiOpen = True
                        Exit For
                    End If
                Else
                    result = False
                End If
            Next
        Else
            result = False
        End If

        Return result
    End Function

    Private Sub ConnectAndInitialAccessProducingDb()
        ProducingDb.DataSource = ProducingDbPath
        If Not ProducingDb.Initial() Then
            'MsgBox("ProducingDb資料庫連線錯誤" & vbCrLf & "ProducingDB Connect Error.", 16, "警告")
            myTextLogger.Info("網路連線異常,ProducingDb資料庫連線錯誤.")
        End If
    End Sub

    Private Sub ConnectAndInitialAccessDetailsDb()
        DetailsDb.DataSource = DetailsDbPath
        If Not DetailsDb.Initial() Then
            'MsgBox("DetailsDb資料庫連線錯誤" & vbCrLf & "DetailsDB Connect Error.", 16, "警告")
            myTextLogger.Info("網路連線異常,ProducingDb資料庫連線錯誤.")
        End If
    End Sub

    Private Function CreateTempProducingTable(ByVal dt As DataTable) As DataTable
        Dim colCheckinMachineNo As New DataColumn("CheckinMachineNo", GetType(String))
        Dim colcurrProc As New DataColumn("currProc", GetType(String))
        Dim colKeyinCounter As New DataColumn("KeyinCounter", GetType(String))
        Dim colPartNo As New DataColumn("PartNo", GetType(String))
        Dim colLotNo As New DataColumn("LotNo", GetType(String))
        Dim colTotalPiece As New DataColumn("TotalPiece", GetType(String))
        Dim colFinishPiece As New DataColumn("FinishPiece", GetType(String))
        Dim colProducingPiece As New DataColumn("ProducingPiece", GetType(String))
        Dim colInputPiece As New DataColumn("InputPiece", GetType(String))
        Dim colOperator As New DataColumn("Operator", GetType(String))
        Dim colCheckin As New DataColumn("Checkin", GetType(Date))
        Dim colCheckout As New DataColumn("Checkout", GetType(Date))
        Dim colCarrierID As New DataColumn("CarrierID", GetType(String))

        dt.Columns.Add(colCheckinMachineNo)
        dt.Columns.Add(colcurrProc)
        dt.Columns.Add(colKeyinCounter)
        dt.Columns.Add(colPartNo)
        dt.Columns.Add(colLotNo)
        dt.Columns.Add(colTotalPiece)
        dt.Columns.Add(colFinishPiece)
        dt.Columns.Add(colProducingPiece)
        dt.Columns.Add(colInputPiece)
        dt.Columns.Add(colOperator)
        dt.Columns.Add(colCheckin)
        dt.Columns.Add(colCheckout)
        dt.Columns.Add(colCarrierID)

        Return dt
    End Function

    Private Function CreateTempDetailsTable(ByVal dt As DataTable) As DataTable

        Dim colLotNo As New DataColumn("LotNo", GetType(String))
        Dim colcurrProc As New DataColumn("currProc", GetType(String))
        Dim colMachineNo As New DataColumn("MachineNo", GetType(String))
        Dim colChannel As New DataColumn("Channel", GetType(String))
        Dim colInputPiece As New DataColumn("InputPiece", GetType(Integer))
        Dim colRecipeName As New DataColumn("RecipeName", GetType(String))
        Dim colProducingTime As New DataColumn("ProducingTime", GetType(Date))
        Dim colStartTime As New DataColumn("StartTime", GetType(Date))
        Dim colEndTime As New DataColumn("EndTime", GetType(Date))

        dt.Columns.Add(colLotNo)
        dt.Columns.Add(colcurrProc)
        dt.Columns.Add(colMachineNo)
        dt.Columns.Add(colChannel)
        dt.Columns.Add(colInputPiece)
        dt.Columns.Add(colRecipeName)
        dt.Columns.Add(colProducingTime)
        dt.Columns.Add(colStartTime)
        dt.Columns.Add(colEndTime)

        Return dt
    End Function

    Private Sub Setup_dv_ProductionList(ByVal dv As DataGridView)
        Dim btnColumn As New DataGridViewButtonColumn With {
            .Name = "colDelete",
            .HeaderText = "",
            .Text = "Delete",
            .UseColumnTextForButtonValue = True,
            .Width = 130
        }
        Dim unused = dv.Columns.Add(btnColumn)
    End Sub
#End Region

    '==========================================================
#Region "M1 Button & KeyPress & listBox & timer"
    Private Sub btn_M1_selectPath_Click(sender As Object, e As EventArgs) Handles btn_M1_selectPath.Click
        '選存檔路徑
        FolderBrowserDialog(txt_M1_dataPath)

        '在選擇路徑下建立新資料夾
        If Dir(txt_M1_dataPath.Text + "\" + "Data", vbDirectory) = "" Then
            MkDir(txt_M1_dataPath.Text + "\" + "Data")
        End If

        If Dir(txt_M1_dataPath.Text + "\" + "Event", vbDirectory) = "" Then
            MkDir(txt_M1_dataPath.Text + "\" + "Event")
        End If

    End Sub

    Private Sub btn_M1_Connect_Click_1(sender As Object, e As EventArgs) Handles btn_M1_Connect.Click

        M1_connectPLC()

    End Sub

    Private Sub btn_M1_Disconnect_Click(sender As Object, e As EventArgs) Handles btn_M1_Disconnect.Click
        Try
            Dim unused = myPLC_Mitsubishi_M1.Disconnect()
        Catch ex As Exception

        End Try

        txt_M1_dataPath.Enabled = True
        txt_M1_scanSec.Enabled = True
        btn_M1_Connect.Enabled = True
        btn_M1_Disconnect.Enabled = False
        btn_M1_selectPath.Enabled = True
        Combo_M1_StationNo.Enabled = True
        timer_M1_Datamation.Enabled = False
        timer_M1_Event.Enabled = False
        'lab_M1_PLCStatus.ForeColor = Color.Red

    End Sub

    Private Sub txt_M1_scanSec_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M1_scanSec.KeyPress

        '限制txt_scanSec只能輸入數字和小數點,小數點只能出現一次
        If Char.IsDigit(e.KeyChar) Or e.KeyChar = Chr(8) Then  ' Or e.KeyChar = "."
            'If e.KeyChar = "." And InStr(txt_scanSec.Text, ".") > 0 Then
            '    e.Handled = True
            'End If
            e.Handled = False
        Else
            e.Handled = True
        End If

    End Sub
    Private Sub timer_M1_Datamation_Tick(sender As Object, e As EventArgs) Handles timer_M1_Datamation.Tick
        'Custom sec.
        Try
            M1MornitorData()
        Catch ex As Exception
            myTextLogger.Info("TimerM1-1")
            myTextLogger.Info(ex.ToString)
        End Try

        Try
            If myPLC_Mitsubishi_M1.CommLineOpen Then ' isConnectWithPLC(myPLC_Mitsubishi_M1)
                M1writeDataCsv()
            Else
                myTextLogger.Info($"M1連線異常,不產出Data資料.")
            End If
        Catch ex As Exception
            myTextLogger.Info("TimerM1-2")
            myTextLogger.Info(ex.ToString)
        End Try

        Try
            'Dim unused = RecipeService_WS_Baking.APMonitor(Process.GetCurrentProcess().MainModule.ModuleName, Environment.MachineName,
            '                                  My.Application.Info.DirectoryPath, Now, "", Text)
        Catch ex As Exception
            myTextLogger.Info(ex.ToString)
        End Try
    End Sub

    Public Sub timer_M1_Event_Tick(sender As Object, e As EventArgs) Handles timer_M1_Event.Tick
        '1/sec.
        Try
            M1nowTmpNowSection()
        Catch ex As Exception
            'myTextLogger.Info(ex.ToString)
        End Try

        Try
            M1writeEventCsv()
        Catch ex As Exception
            'myTextLogger.Info(ex.ToString)
        End Try
    End Sub

    Private Sub btn_M1_checkOK_Click(sender As Object, e As EventArgs) Handles btn_M1_checkOK.Click

        btn_M1_cmd_Auth.Enabled = True
        Panel_M1_Auth.Visible = True
        M1CheckInSW = True
        M1CheckOutSW = False
        txt_M1_PWD.Text = ""

        txt_M1_UID.Text = txt_M1_工號.Text
    End Sub

    Private Sub btn_M1_cmd_Cancel_Click(sender As Object, e As EventArgs) Handles btn_M1_cmd_Cancel.Click
        Panel_M1_Auth.Visible = False
    End Sub

    Private Sub btn_M1_cmd_Auth_Click(sender As Object, e As EventArgs) Handles btn_M1_cmd_Auth.Click
        btn_M1_cmd_Auth.Enabled = False
        ReDim M1tmpRow(M1tmpProducingTable.Rows.Count - 1)
        ReDim M1RecipeEQstate(M1tmpRow.Count - 1)
        For i = 0 To M1tmpProducingTable.Rows.Count - 1
            M1tmpRow(i) = M1tmpProducingTable.Rows(i)
        Next

        If M1CheckInSW Then

            Try
                Dim rtn_checkInOK As String = Nothing
                Dim WIPCurrPoc As String = Nothing
                Dim RecipeSpec As String = Nothing

                If M1tmpRow.Count > 0 Then
                    Dim tmpRecipeAry() As String = Nothing

                    'Dim Check72 As Integer
                    'Check72 = CheckMax72(M1tmpRow)
                    'If Check72 <> 0 Then
                    '    Dim unused19 = MessageBox.Show("超過最大生產數量72.", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    '    Panel_M1_Auth.Visible = False
                    '    Exit Sub
                    'End If

                    ''檢查Carrier
                    Dim input As String = txt_M1_CarrierID.Text
                    Dim pattern As String = "(RX\d+|DX\d+)" ' 定義正則表達式模式 
                    Dim matches As MatchCollection = Regex.Matches(input, pattern) ' 使用 Regex.Matches 找出符合的字串 
                    For Each tmp In matches
                        Dim r0 = myUtmcWebService.webserviceCheckCarrier(tmp.Value, M1tmpProducingTable)
                        If r0 <> "OK" Then
                            Panel_M1_Auth.Visible = False
                            lab_M1_CheckInResult.Text = $"ARMS_CheckCarrier NG:{r0} {tmp.Value}"
                            Exit Sub
                        End If
                    Next

                    'Dim rtnCarrier = myUtmcWebService.webserviceCheckCarrier(txt_M1_CarrierID.Text, M1tmpProducingTable)
                    'If rtnCarrier <> "OK" Then
                    '    Panel_M1_Auth.Visible = False
                    '    lab_M1_CheckInResult.Text = "ARMS_CheckCarrier NG:" & rtnCarrier
                    '    Exit Sub
                    'End If

                    ''檢查混批
                    If isCrossLot(M1tmpProducingTable) Then
                        Dim unused18 = MsgBox("正常批不可與虛擬批一起生產.," & vbCrLf & "VisualLot Can't Producing with NormalLot.", 16, "警告")
                        Panel_M1_Auth.Visible = False
                        Exit Sub
                    End If

                    ''檢查是否為虛擬批
                    If isVisualLot(txt_M1_批號.Text) Then '虛擬批字串裡沒有"-"
                        isVisualLotM1 = True
                        Dim tmpFirstCurrPoc() As String
                        tmpFirstCurrPoc = txt_M1_procCode.Text.Split("'")

                        For i = 0 To M1tmpRow.Count - 1
                            '取得Recipe
                            Dim rtn_TypeName As String = Nothing


                            RecipeSpec = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(M1tmpRow(i).Item("LotNo").Substring(0, 14),
                                                            0, tmpFirstCurrPoc(1),
                                                            dtMachineSetting.Rows(0).Item("MachineNo"), M1machimeName + "_" + M1ReportCH, False,
                                                            txt_M1_UID.Text, txt_M1_PWD.Text) '群策層別強制0 M1tmpRow(i).Item("LotNo").Remove(0, 14)

                            myTextLogger.Info(RecipeSpec)
                            tmpRecipeAry = Nothing
                            tmpRecipeAry = RecipeSpec.Split(",")
                            rtn_TypeName = tmpRecipeAry(3)
                            M1RecipeEQstate(i) = tmpRecipeAry(7)

                            isByPassM1 = tmpRecipeAry(1) <> "False"

                            Dim errorMessage = tmpRecipeAry(6)
                            If errorMessage <> "" Then
                                Dim unused17 = MsgBox("網頁服務器訊息:" & tmpRecipeAry(6) & vbCrLf & "網頁服務器訊息:" & tmpRecipeAry(6), 16, "警告_Webservice")
                                lab_M1_CheckInResult.Text = "網頁服務器訊息:" & errorMessage
                                Panel_M1_Auth.Visible = False
                                myTextLogger.Info("Webservice:" & errorMessage)
                                Exit Sub
                            End If

                            If Not M1CheckRecipe(M1tmpRow(i), i, tmpRecipeAry, isVisualLotM1) Then
                                Panel_M1_Auth.Visible = False
                                Exit Sub
                            End If
                        Next
                        lab_M1_CheckInResult.Text = tmpRecipeAry(3)
                        M1checkOK = True
                    Else
                        isVisualLotM1 = False
                        For i = 0 To M1tmpRow.Count - 1
                            '取得CurrProc
                            Dim rtn_WIPinfo As DataSet
                            rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(M1tmpRow(i).Item("LotNo").Substring(0, 14).ToString, 0) '群策層別強制0 CInt(M1tmpRow(i).Item("LotNo").Remove(0, 14))
                            WIPCurrPoc = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc")
                            WIPinfoToLogfile(rtn_WIPinfo.Tables(0))





                            '取得Recipe
                            Dim rtn_TypeName As String = Nothing
                            RecipeSpec = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(M1tmpRow(i).Item("LotNo").Substring(0, 14),
                                                            0, WIPCurrPoc,
                                                            dtMachineSetting.Rows(0).Item("MachineNo"), M1machimeName + "_" + M1ReportCH, False,
                                                            txt_M1_UID.Text, txt_M1_PWD.Text) '群策層別強制0 M1tmpRow(i).Item("LotNo").Remove(0, 14)

                            myTextLogger.Info(RecipeSpec)
                            tmpRecipeAry = Nothing
                            tmpRecipeAry = RecipeSpec.Split(",")
                            rtn_TypeName = tmpRecipeAry(3)

                            isByPassM1 = tmpRecipeAry(1) <> "False"

                            '1:正常生產 2:虛擬批 3:NG
                            If tmpRecipeAry(0) <> "1" Then
                                Dim unused16 = MsgBox("網頁服務器訊息:批號異常" & tmpRecipeAry(0) & tmpRecipeAry(6) & ", 請檢察批號." & vbCrLf & "Webservice:Lot NG, Plz Check Lot.", 16, "警告_Webservice")
                                Panel_M1_Auth.Visible = False
                                Exit Sub
                            End If

                            '比對站點
                            If Not isOkProcName(txt_M1_procCode.Text, WIPCurrPoc) Then
                                Dim unused15 = MsgBox("網頁服務器訊息:站點異常" & WIPCurrPoc & ", 請檢察站點." & vbCrLf & "Webservice:ProcName NG, Plz Check ProcName.", 16, "警告_Webservice")
                                Panel_M1_Auth.Visible = False
                                Exit Sub
                            End If

                            Dim errorMessage = tmpRecipeAry(6)
                            If errorMessage <> "" Then
                                Dim unused14 = MsgBox("網頁服務器訊息:" & tmpRecipeAry(6) & vbCrLf & "Webservice:" & tmpRecipeAry(6), 16, "警告_Webservice")
                                lab_M1_CheckInResult.Text = "網頁服務器訊息:" & errorMessage
                                Panel_M1_Auth.Visible = False
                                myTextLogger.Info("Webservice:" & errorMessage)
                                Exit Sub
                            End If

                            If Not M1CheckRecipe(M1tmpRow(i), i, tmpRecipeAry, isVisualLotM1) Then
                                Panel_M1_Auth.Visible = False
                                Exit Sub
                            End If
                        Next

                        ''2022/09/05
                        Dim iGet As Integer
                        TmpRpIndex = CompareRpBeforeCheckin(M1recipeName, M1dtRecipe, myPLC_Mitsubishi_M1)
                        If TmpRpIndex = -1 Then
                            Dim unused13 = MessageBox.Show("配方比對異常", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Exit Sub
                        Else
                            'iGet = Get_QueryQntyNGOK(M1tmpRow, M1machimeName)
                            'If iGet = -1 Then '1 checkin, 2 not checkin
                            '    Exit Sub
                            'End If
                        End If

                        If defaultCheckIn = 1 Then
                            myTextLogger.Info("AutoCheckin")
                            ''AutoCheckin
                            For i = 0 To M1tmpRow.Count - 1
                                iGet = Get_QueryQntyNGOK(M1tmpRow(i), M1machimeName)
                                If iGet < 0 Then
                                    Exit Sub
                                End If
                                If iGet <> 1 Then '1 checkin, 2 not checkin
                                    myTextLogger.Info("AutoCheckin Continue For. " + M1tmpRow(i).Item("LotNo"))
                                    Continue For
                                End If

                                rtn_checkInOK = Nothing
                                Try
                                    rtn_checkInOK = myUtmcWebService.webserviceCheckIn(M1tmpRow(i).Item("Operator"), M1tmpRow(i).Item("PartNo"), M1tmpRow(i).Item("LotNo"),
                                                                        M1tmpRow(i).Item("CheckinMachineNo"), dtFormName.Rows(0).Item("SetName"), M1ReportCH, M1ProcName, txt_M1_procCode.Text) ' dtUnimicronInsertEPLAlertSpecLog
                                    If rtn_checkInOK = "OK" Then
                                        If M1tmpRow(i).Item("Checkin").ToString = "" Then
                                            M1tmpRow(i).Item("Checkin") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkin Time.
                                        End If

                                        myTextLogger.Info(M1tmpRow(i).Item("LotNo") & " AutoCheckIn OK")
                                        lab_M1_CheckInResult.Text = "自動CheckIn成功/AutoCheckIn OK"
                                    Else
                                        lab_M1_CheckInResult.Text = M1tmpRow(i).Item("LotNo") & " " & rtn_checkInOK & " CheckinError."
                                        myTextLogger.Info("愉進Webservice:" & rtn_checkInOK)
                                        Dim unused12 = MsgBox("網頁服務器訊息:" & rtn_checkInOK & "請到愉進系統確認.", MsgBoxStyle.Information, "警告_Webservice")
                                        Panel_M1_Auth.Visible = False
                                        Exit Sub
                                    End If
                                Catch ex As Exception
                                    lab_M1_CheckInResult.Text = M1tmpRow(i).Item("LotNo") & " " & rtn_checkInOK & (" CheckinException:" + ex.ToString)
                                    myTextLogger.Info("CheckinException " & rtn_checkInOK)
                                    myTextLogger.Info(ex.ToString)
                                    Exit Sub
                                End Try
                            Next
                            lab_M1_CheckInResult.Text = rtn_checkInOK
                            M1checkOK = True
                        Else
                            M1checkOK = True '不做Checkin
                        End If
                    End If

                    If isByPassM1 = False Then
                        '設定配方
                        If M1checkOK Then
                            M1RecipeTextBoxInitial()

                            'Connect to PLC
                            'myPLC_Mitsubishi_M1 = New PLC_MITSUBISHI(Combo_M1_StationNo.Text)
                            Dim unused11 = myPLC_Mitsubishi_M1.Disconnect()
                            Dim unused10 = myPLC_Mitsubishi_M1.Connect()

                            If myPLC_Mitsubishi_M1.CommLineOpen = True Then
                                If M1nowStatus = 2 Then
                                    Dim unused9 = MsgBox("機台生產中不可設定配方.", 16, "警告")
                                ElseIf M1nowStatus <> 0 Then
                                    Dim unused8 = MsgBox("請把機台設定為手動狀態." & vbCrLf & "Machine state set manual.", 16, "警告")
                                Else
                                    '2020/07/18群策孫婷婷要求移除
                                    'For i = 0 To M1tmpRow.Count - 1
                                    '    If isVisualLot(M1tmpRow(i).Item("LotNo")) Then
                                    '        Exit For
                                    '    End If
                                    '    'Inssert Data To DB
                                    '    ConnectToDB() 'update dtProducingDB
                                    '    If Not InsertDataToAccess(M1tmpRow(i)) Then
                                    '        myTextLogger.Info("M1網路連線異常,生產前更新資料庫失敗,機台不可啟動. " & M1tmpRow(i).Item("LotNo"))
                                    '        MsgBox("網路連線異常,生產前更新資料庫失敗,機台不可啟動." & vbCrLf & "ProducingDb Connect Error.", MsgBoxStyle.Information, "警告")
                                    '        Panel_M1_Auth.Visible = False
                                    '        Exit Sub
                                    '    End If

                                    '    ConnectToDetailDB()
                                    '    If Not UpdateRecipeNameProducingTimeToDetailsAccess(M1tmpRow(i).Item("LotNo"), M1tmpRow(i).Item("currProc"), txt_M1_machineNo.Text, M1ReportCH, M1recipeName, GetProducingTime(M1dtRecipe)) Then
                                    '        myTextLogger.Info("M1網路連線異常,生產前更新Details資料庫失敗. " & M1tmpRow(i).Item("LotNo"))
                                    '    End If
                                    'Next

                                    'If Not M1SetRecipe(isVisualLotM1) Then
                                    '    Panel_M1_Auth.Visible = False
                                    '    Exit Sub
                                    'End If

                                    RecordRecipeToLogfile(M1dtRecipe)

                                    If SetRecipe_SZ(M1recipeName, M1dtRecipe, M1nowTmp, myPLC_Mitsubishi_M1) Then
                                        M1SetLabelValue(isVisualLotM1)
                                        Dim unused7 = MessageBox.Show("配方比對完成,可以啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    Else
                                        Dim unused6 = MessageBox.Show("配方比對有誤,無法啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                        Panel_M1_Auth.Visible = False
                                        Exit Sub
                                    End If

                                    M1IsReStart = False
                                    M1IsEXE = True
                                End If
                            Else
                                Dim unused5 = MsgBox("無可連接PLC" & vbCrLf & "PLC connect Error.", 16, "警告")
                            End If
                        Else
                            Dim unused4 = MsgBox("AutoCheckin未過" & vbCrLf & "AutoCheckin unsuccessful.", 64, "訊息")
                        End If
                    Else
                        Dim unused3 = myPLC_Mitsubishi_M1.SetDevice("D4556", 1) 'PLC防呆0→1
                        Dim unused2 = MsgBox("網頁服務器訊息:ByPass 選用機台內建配方生產. " & txt_M1_批號.Text, 64, "訊息")
                    End If
                Else
                    Dim unused1 = MsgBox("未輸入生產資料" & vbCrLf & "Please scan runcard barcode.", 64, "訊息")
                    Exit Sub
                End If

            Catch ex As Exception
                myTextLogger.Info(ex.ToString)
                Dim unused = MsgBox(ex.ToString, 16, "訊息")
            End Try

            Panel_M1_Auth.Visible = False

        ElseIf M1CheckOutSW Then

            ''檢查op權限
            If RecipeService_WS_Baking.CheckPassword(txt_M1_UID.Text, txt_M1_PWD.Text) Then 'txt_M1_UID.Text, txt_M1_PWD.Text
                Dim ARMS_MachinePrivilege As DataSet = RecipeService_WS_QuerySql.ARMS_MachinePrivilege(txt_M1_UID.Text, txt_M1_machineNo.Text)
                If ARMS_MachinePrivilege.Tables(0).Rows(0).Item(0).ToString = "OK" Then
                    ''AutoCheckout
                    For i = 0 To M1tmpRow.Count - 1
                        Dim rtn_checkOutOK As String = Nothing
                        Try
                            rtn_checkOutOK = myUtmcWebService.webserviceCheckOut(M1tmpRow(i).Item("Operator"), M1tmpRow(i).Item("PartNo"), M1tmpRow(i).Item("LotNo"),
                                                                      M1tmpRow(i).Item("CheckinMachineNo"), dtFormName.Rows(0).Item("SetName"), M1ReportCH, M1ProcName, txt_M1_procCode.Text) ' dtUnimicronInsertEPLAlertSpecLog
                            If rtn_checkOutOK = "OK" Then
                                If M1tmpRow(i).Item("Checkout").ToString = "" Then
                                    M1tmpRow(i).Item("Checkout") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkout Time.
                                    M1tmpRow(i).Delete()
                                End If
                            Else
                                lab_M1_CheckInResult.Text = M1tmpRow(i).Item("LotNo") & " " & rtn_checkOutOK
                                Exit Sub
                            End If
                        Catch ex As Exception
                            lab_M1_CheckInResult.Text = M1tmpRow(i).Item("LotNo") & " " & rtn_checkOutOK
                            Exit Sub
                        End Try
                    Next
                End If
            End If

            Panel_M1_Auth.Visible = False

        End If
        isVisualLotM1 = False
        btn_M1_cmd_Auth.Enabled = True
    End Sub

    Private Sub btn_M1_Clean_Click(sender As Object, e As EventArgs) Handles btn_M1_Clean.Click
        txt_M1_料號.Text = ""
        txt_M1_批號.Text = ""
        txt_M1_工號.Text = ""
        txt_M1_barcodeJobNo.Text = ""
        txt_M1_InputPiece.Text = ""
        txt_M1_Door2DCode.Text = ""
    End Sub

#End Region

#Region "M2 Button & KeyPress & listBox & timer"
    Private Sub btn_M2_selectPath_Click(sender As Object, e As EventArgs) Handles btn_M2_selectPath.Click
        '選存檔路徑
        FolderBrowserDialog(txt_M2_dataPath)

        '在選擇路徑下建立新資料夾
        If Dir(txt_M2_dataPath.Text + "\" + "Data", vbDirectory) = "" Then
            MkDir(txt_M2_dataPath.Text + "\" + "Data")
        End If

        If Dir(txt_M2_dataPath.Text + "\" + "Event", vbDirectory) = "" Then
            MkDir(txt_M2_dataPath.Text + "\" + "Event")
        End If

    End Sub

    Private Sub btn_M2_Connect_Click(sender As Object, e As EventArgs) Handles btn_M2_Connect.Click
        M2_connectPLC()
    End Sub

    Private Sub btn_M2_Disconnect_Click(sender As Object, e As EventArgs) Handles btn_M2_Disconnect.Click
        Try
            Dim unused = myPLC_Mitsubishi_M2.Disconnect()
        Catch ex As Exception

        End Try

        txt_M2_dataPath.Enabled = True
        txt_M2_scanSec.Enabled = True
        btn_M2_Connect.Enabled = True
        btn_M2_Disconnect.Enabled = False
        btn_M2_selectPath.Enabled = True
        Combo_M2_StationNo.Enabled = True
        timer_M2_Datamation.Enabled = False
        timer_M2_Event.Enabled = False
    End Sub

    Private Sub btn_M2_checkOK_Click(sender As Object, e As EventArgs) Handles btn_M2_checkOK.Click

        btn_M2_cmd_Auth.Enabled = True
        Panel_M2_Auth.Visible = True
        M2CheckInSW = True
        M2CheckOutSW = False
        txt_M2_PWD.Text = ""

        txt_M2_UID.Text = txt_M2_工號.Text
    End Sub

    Private Sub txt_M2_scanSec_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M2_scanSec.KeyPress
        '限制txt_scanSec只能輸入數字和小數點,小數點只能出現一次
        If Char.IsDigit(e.KeyChar) Or e.KeyChar = Chr(8) Then  ' Or e.KeyChar = "."
            'If e.KeyChar = "." And InStr(txt_scanSec.Text, ".") > 0 Then
            '    e.Handled = True
            'End If
            e.Handled = False
        Else
            e.Handled = True
        End If

    End Sub

    Private Sub timer_M2_Datamation_Tick(sender As Object, e As EventArgs) Handles timer_M2_Datamation.Tick
        'Custom sec.
        Try
            M2MornitorData()
        Catch ex As Exception
            myTextLogger.Info("TimerM2-1")
            myTextLogger.Info(ex.ToString)
        End Try

        Try
            If isConnectWithPLC(myPLC_Mitsubishi_M2) Then
                M2writeDataCsv()
            Else
                myTextLogger.Info("M2連線異常,不產出Data資料.")
            End If
        Catch ex As Exception
            myTextLogger.Info("TimerM2-2")
            myTextLogger.Info(ex.ToString)
        End Try
    End Sub

    Public Sub timer_M2_Event_Tick(sender As Object, e As EventArgs) Handles timer_M2_Event.Tick
        '1/sec.
        Try
            M2nowTmpNowSection()
        Catch ex As Exception
            'myTextLogger.Info(ex.ToString)
        End Try

        Try
            M2writeEventCsv()
        Catch ex As Exception
            'myTextLogger.Info(ex.ToString)
        End Try
    End Sub

    Private Sub btn_M2_cmd_Cancel_Click(sender As Object, e As EventArgs) Handles btn_M2_cmd_Cancel.Click
        Panel_M2_Auth.Visible = False
    End Sub

    Private Sub btn_M2_cmd_Auth_Click(sender As Object, e As EventArgs) Handles btn_M2_cmd_Auth.Click
        btn_M2_cmd_Auth.Enabled = False
        ReDim M2tmpRow(M2tmpProducingTable.Rows.Count - 1)
        ReDim M2RecipeEQstate(M2tmpRow.Count - 1)
        For i = 0 To M2tmpProducingTable.Rows.Count - 1
            M2tmpRow(i) = M2tmpProducingTable.Rows(i)
        Next

        If M2CheckInSW Then
            Dim rtn_checkInOK As String = Nothing

            If M2tmpRow.Count > 0 Then
                Dim tmpRecipeAry() As String = Nothing

                'Dim Check72 As Integer
                'Check72 = CheckMax72(M2tmpRow)
                'If Check72 <> 0 Then
                '    Dim unused20 = MessageBox.Show("超過最大生產數量72.", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                '    Panel_M2_Auth.Visible = False
                '    Exit Sub
                'End If

                ''檢查Carrier
                Dim input As String = txt_M2_CarrierID.Text
                Dim pattern As String = "(RX\d+|DX\d+)" ' 定義正則表達式模式 
                Dim matches As MatchCollection = Regex.Matches(input, pattern) ' 使用 Regex.Matches 找出符合的字串 
                For Each tmp In matches
                    Dim r0 = myUtmcWebService.webserviceCheckCarrier(tmp.Value, M2tmpProducingTable)
                    If r0 <> "OK" Then
                        Panel_M2_Auth.Visible = False
                        lab_M2_CheckInResult.Text = $"ARMS_CheckCarrier NG:{r0} {tmp.Value}"
                        Exit Sub
                    End If
                Next

                'Dim rtnCarrier = myUtmcWebService.webserviceCheckCarrier(txt_M2_CarrierID.Text, M2tmpProducingTable)
                'If rtnCarrier <> "OK" Then
                '    Panel_M2_Auth.Visible = False
                '    lab_M2_CheckInResult.Text = "ARMS_CheckCarrier NG:" & rtnCarrier
                '    Exit Sub
                'End If

                ''檢查混批
                If isCrossLot(M2tmpProducingTable) Then
                    Dim unused19 = MsgBox("正常批不可與虛擬批一起生產.," & vbCrLf & "VisualLot Can't Producing with NormalLot.", 16, "警告")
                    Panel_M2_Auth.Visible = False
                    Exit Sub
                End If

                Dim RecipeSpec As String
                ''檢查是否為虛擬批
                If isVisualLot(txt_M2_批號.Text) Then '虛擬批字串裡沒有"-"
                    isVisualLotM2 = True
                    Dim tmpFirstCurrPoc() As String
                    tmpFirstCurrPoc = txt_M2_procCode.Text.Split("'")

                    For i = 0 To M2tmpRow.Count - 1
                        RecipeSpec = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(M2tmpRow(i).Item("LotNo").Substring(0, 14),
                                                    0, tmpFirstCurrPoc(1),
                                                    dtMachineSetting.Rows(1).Item("MachineNo"), M2machimeName + "_" + M2ReportCH, False,
                                                    txt_M2_UID.Text, txt_M2_PWD.Text) '群策層別強制0 M2tmpRow(i).Item("LotNo").Remove(0, 14)

                        myTextLogger.Info(RecipeSpec)
                        tmpRecipeAry = RecipeSpec.Split(",")
                        '取得Recipe
                        Dim rtn_TypeName As String = tmpRecipeAry(3)
                        M2RecipeEQstate(i) = tmpRecipeAry(7)

                        isByPassM2 = tmpRecipeAry(1) <> "False"

                        Dim errorMessage = tmpRecipeAry(6)
                        If errorMessage <> "" Then
                            Dim unused18 = MsgBox("網頁服務器訊息:" & tmpRecipeAry(6) & vbCrLf & "Webservice:" & tmpRecipeAry(6), 16, "警告_Webservice")
                            lab_M2_CheckInResult.Text = "網頁服務器訊息:" & errorMessage
                            Panel_M2_Auth.Visible = False
                            myTextLogger.Info("Webservice:" & errorMessage)
                            Exit Sub
                        End If

                        If Not M2CheckRecipe(M2tmpRow(i), i, tmpRecipeAry, isVisualLotM2) Then
                            Panel_M2_Auth.Visible = False
                            Exit Sub
                        End If
                    Next
                    lab_M2_CheckInResult.Text = tmpRecipeAry(3)
                    M2checkOK = True
                Else
                    isVisualLotM2 = False
                    For i = 0 To M2tmpRow.Count - 1
                        '取得CurrProc
                        Dim rtn_WIPinfo As DataSet
                        rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(M2tmpRow(i).Item("LotNo").Substring(0, 14).ToString, 0) '群策層別強制0 CInt(M2tmpRow(i).Item("LotNo").Remove(0, 14))
                        Dim WIPCurrPoc As String = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc")
                        WIPinfoToLogfile(rtn_WIPinfo.Tables(0))
                        RecipeSpec = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(M2tmpRow(i).Item("LotNo").Substring(0, 14),
                                                    0, WIPCurrPoc,
                                                    dtMachineSetting.Rows(1).Item("MachineNo"), M2machimeName + "_" + M2ReportCH, False,
                                                    txt_M2_UID.Text, txt_M2_PWD.Text) '群策層別強制0 M2tmpRow(i).Item("LotNo").Remove(0, 14)

                        myTextLogger.Info(RecipeSpec)
                        tmpRecipeAry = RecipeSpec.Split(",")
                        '取得Recipe
                        Dim rtn_TypeName As String = tmpRecipeAry(3)

                        isByPassM2 = tmpRecipeAry(1) <> "False"

                        '1:正常生產 2:虛擬批 3:NG
                        If tmpRecipeAry(0) <> "1" Then
                            Dim unused17 = MsgBox("網頁服務器訊息:批號異常" & tmpRecipeAry(0) & tmpRecipeAry(6) & ", 請檢察批號." & vbCrLf & "Webservice:Lot NG, Plz Check Lot.", 16, "警告_Webservice")
                            Panel_M2_Auth.Visible = False
                            Exit Sub
                        End If

                        '比對站點
                        If Not isOkProcName(txt_M2_procCode.Text, WIPCurrPoc) Then
                            Dim unused16 = MsgBox("網頁服務器訊息:站點異常" & WIPCurrPoc & ", 請檢察站點." & vbCrLf & "Webservice:ProcName NG, Plz Check ProcName.", 16, "警告_Webservice")
                            Panel_M2_Auth.Visible = False
                            Exit Sub
                        End If

                        Dim errorMessage = tmpRecipeAry(6)
                        If errorMessage <> "" Then
                            Dim unused15 = MsgBox("網頁服務器訊息:" & tmpRecipeAry(6) & vbCrLf & "Webservice:" & tmpRecipeAry(6), 16, "警告_Webservice")
                            lab_M2_CheckInResult.Text = "網頁服務器訊息:" & errorMessage
                            Panel_M2_Auth.Visible = False
                            myTextLogger.Info("Webservice:" & errorMessage)
                            Exit Sub
                        End If

                        If Not M2CheckRecipe(M2tmpRow(i), i, tmpRecipeAry, isVisualLotM2) Then
                            Panel_M2_Auth.Visible = False
                            Exit Sub
                        End If
                    Next

                    ''2022/09/05
                    Dim iGet As Integer
                    TmpRpIndex = CompareRpBeforeCheckin(M2recipeName, M2dtRecipe, myPLC_Mitsubishi_M2)
                    If TmpRpIndex = -1 Then
                        Dim unused14 = MessageBox.Show("配方比對異常", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        'iGet = Get_QueryQntyNGOK(M2tmpRow, M2machimeName)
                        'If iGet = -1 Then '1 checkin, 2 not checkin
                        '    Exit Sub
                        'End If
                    End If

                    If defaultCheckIn = 1 Then
                        myTextLogger.Info("AutoCheckin")
                        ''AutoCheckin
                        For i = 0 To M2tmpRow.Count - 1
                            iGet = Get_QueryQntyNGOK(M2tmpRow(i), M2machimeName)
                            If iGet < 0 Then
                                Exit Sub
                            End If
                            If iGet <> 1 Then '1 checkin, 2 not checkin
                                myTextLogger.Info("AutoCheckin Continue For." + M2tmpRow(i).Item("LotNo"))
                                Continue For
                            End If

                            rtn_checkInOK = Nothing
                            Try
                                rtn_checkInOK = myUtmcWebService.webserviceCheckIn(M2tmpRow(i).Item("Operator"), M2tmpRow(i).Item("PartNo"), M2tmpRow(i).Item("LotNo"),
                                                                M2tmpRow(i).Item("CheckinMachineNo"), dtFormName.Rows(0).Item("SetName"), M2ReportCH, M2ProcName, txt_M2_procCode.Text) 'dtUnimicronInsertEPLAlertSpecLog
                                If rtn_checkInOK = "OK" Then
                                    If M2tmpRow(i).Item("Checkin").ToString = "" Then
                                        M2tmpRow(i).Item("Checkin") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkin Time.
                                    End If

                                    myTextLogger.Info(M2tmpRow(i).Item("LotNo") & " AutoCheckIn OK")
                                    lab_M2_CheckInResult.Text = "自動CheckIn成功/AutoCheckIn OK"
                                Else
                                    lab_M2_CheckInResult.Text = M2tmpRow(i).Item("LotNo") & " " & rtn_checkInOK & " CheckinError."
                                    myTextLogger.Info("愉進Webservice:" & rtn_checkInOK)
                                    Dim unused13 = MsgBox("網頁服務器訊息:" & rtn_checkInOK & "請到愉進系統確認.", MsgBoxStyle.Information, "警告_Webservice")
                                    Panel_M2_Auth.Visible = False
                                    Exit Sub
                                End If
                            Catch ex As Exception
                                lab_M2_CheckInResult.Text = M2tmpRow(i).Item("LotNo") & " " & rtn_checkInOK & (" CheckinException:" + ex.ToString)
                                myTextLogger.Info("CheckinException " & rtn_checkInOK)
                                myTextLogger.Info(ex.ToString)
                                Exit Sub
                            End Try
                        Next
                        lab_M2_CheckInResult.Text = rtn_checkInOK
                        M2checkOK = True
                    Else
                        M2checkOK = True '不做Checkin
                    End If
                End If

                If isByPassM2 = False Then
                    '設定配方
                    If M2checkOK Then
                        Try
                            M2RecipeTextBoxInitial()

                            'Connect to PLC
                            'myPLC_Mitsubishi_M2 = New PLC_MITSUBISHI(Combo_M2_StationNo.Text)
                            Dim unused12 = myPLC_Mitsubishi_M2.Disconnect()
                            Dim unused11 = myPLC_Mitsubishi_M2.Connect()

                            If myPLC_Mitsubishi_M2.CommLineOpen = True Then
                                If M2nowStatus = 5 Then
                                    Dim unused10 = MsgBox("機台生產中不可設定配方.", 16, "警告")
                                ElseIf M2nowStatus <> 8 Then
                                    Dim unused9 = MsgBox("請把機台設定為手動狀態." & vbCrLf & "Machine state set manual.", 16, "警告")
                                Else
                                    '2020/07/18群策孫婷婷要求移除
                                    'For i = 0 To M2tmpRow.Count - 1
                                    '    If isVisualLot(M2tmpRow(i).Item("LotNo")) Then
                                    '        Exit For
                                    '    End If
                                    '    'Inssert Data To DB
                                    '    ConnectToDB() 'update dtProducingDB
                                    '    If Not InsertDataToAccess(M2tmpRow(i)) Then
                                    '        myTextLogger.Info("M2網路連線異常,生產前更新資料庫失敗,機台不可啟動. " & M2tmpRow(i).Item("LotNo"))
                                    '        MsgBox("網路連線異常,生產前更新資料庫失敗,機台不可啟動." & vbCrLf & "ProducingDb Connect Error.", MsgBoxStyle.Information, "警告")
                                    '        Panel_M2_Auth.Visible = False
                                    '        Exit Sub
                                    '    End If

                                    '    ConnectToDetailDB()
                                    '    If Not UpdateRecipeNameProducingTimeToDetailsAccess(M2tmpRow(i).Item("LotNo"), M2tmpRow(i).Item("currProc"), txt_M2_machineNo.Text, M2ReportCH, M2recipeName, GetProducingTime(M2dtRecipe)) Then
                                    '        myTextLogger.Info("M2網路連線異常,生產前更新Details資料庫失敗. " & M2tmpRow(i).Item("LotNo"))
                                    '    End If
                                    'Next

                                    'If Not M2SetRecipe(isVisualLotM2) Then
                                    '    Panel_M2_Auth.Visible = False
                                    '    Exit Sub
                                    'End If

                                    RecordRecipeToLogfile(M2dtRecipe)

                                    If SetRecipe_SZ(M2recipeName, M2dtRecipe, M2nowTmp, myPLC_Mitsubishi_M2) Then
                                        Dim unused8 = M2SetLabelValue(isVisualLotM2)
                                        Dim unused7 = MessageBox.Show("配方比對完成,可以啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    Else
                                        Dim unused6 = MessageBox.Show("配方比對有誤,無法啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                        Panel_M2_Auth.Visible = False
                                        Exit Sub
                                    End If

                                    M2IsReStart = False
                                    M2IsEXE = True
                                End If
                            Else
                                Dim unused5 = MsgBox("無可連接PLC" & vbCrLf & "PLC connect Error.", 16, "警告")
                            End If

                        Catch ex As Exception
                            Dim unused4 = MsgBox(ex.ToString, 16, "訊息")
                        End Try
                    Else
                        Dim unused3 = MsgBox("AutoCheckin未過" & vbCrLf & "AutoCheckin unsuccessful.", 64, "訊息")
                    End If
                Else
                    Dim unused2 = myPLC_Mitsubishi_M2.SetDevice("D4556", 1) 'PLC防呆0→1
                    Dim unused1 = MsgBox("網頁服務器訊息:ByPass 選用機台內建配方生產. " & txt_M2_批號.Text, 64, "訊息")
                End If
            Else
                Dim unused = MsgBox("未輸入生產資料" & vbCrLf & "Please scan runcard barcode.", 64, "訊息")
                Exit Sub
            End If

            Panel_M2_Auth.Visible = False

        ElseIf M2CheckOutSW Then

            ''檢查op權限
            If RecipeService_WS_Baking.CheckPassword(txt_M2_UID.Text, txt_M2_PWD.Text) Then 'txt_M2_UID.Text, txt_M2_PWD.Text
                Dim ARMS_MachinePrivilege As DataSet = RecipeService_WS_QuerySql.ARMS_MachinePrivilege(txt_M2_UID.Text, txt_M2_machineNo.Text)
                If ARMS_MachinePrivilege.Tables(0).Rows(0).Item(0).ToString = "OK" Then
                    ''AutoCheckout
                    For i = 0 To M2tmpRow.Count - 1
                        Dim rtn_checkOutOK As String = Nothing
                        Try
                            rtn_checkOutOK = myUtmcWebService.webserviceCheckOut(M2tmpRow(i).Item("Operator"), M2tmpRow(i).Item("PartNo"), M2tmpRow(i).Item("LotNo"),
                                                                      M2tmpRow(i).Item("CheckinMachineNo"), dtFormName.Rows(0).Item("SetName"), M2ReportCH, M2ProcName, txt_M2_procCode.Text) ' dtUnimicronInsertEPLAlertSpecLog
                            If rtn_checkOutOK = "OK" Then
                                If M2tmpRow(i).Item("Checkout").ToString = "" Then
                                    M2tmpRow(i).Item("Checkout") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkout Time.
                                    M2tmpRow(i).Delete()
                                End If
                            Else
                                lab_M2_CheckInResult.Text = M2tmpRow(i).Item("LotNo") & " " & rtn_checkOutOK
                                Exit Sub
                            End If
                        Catch ex As Exception
                            lab_M2_CheckInResult.Text = M2tmpRow(i).Item("LotNo") & " " & rtn_checkOutOK
                            Exit Sub
                        End Try
                    Next
                End If
            End If

            Panel_M2_Auth.Visible = False

        End If
        isVisualLotM2 = False
        btn_M2_cmd_Auth.Enabled = True
    End Sub

    Private Sub btn_M2_Clean_Click(sender As Object, e As EventArgs) Handles btn_M2_Clean.Click
        txt_M2_料號.Text = ""
        txt_M2_批號.Text = ""
        txt_M2_工號.Text = ""
        txt_M2_barcodeJobNo.Text = ""
        txt_M2_InputPiece.Text = ""
        txt_M2_Door2DCode.Text = ""
    End Sub

#End Region

#Region "M3 Button & KeyPress & listBox & timer"
    Private Sub btn_M3_selectPath_Click(sender As Object, e As EventArgs) Handles btn_M3_selectPath.Click
        '選存檔路徑
        FolderBrowserDialog(txt_M3_dataPath)

        '在選擇路徑下建立新資料夾
        If Dir(txt_M3_dataPath.Text + "\" + "Data", vbDirectory) = "" Then
            MkDir(txt_M3_dataPath.Text + "\" + "Data")
        End If

        If Dir(txt_M3_dataPath.Text + "\" + "Event", vbDirectory) = "" Then
            MkDir(txt_M3_dataPath.Text + "\" + "Event")
        End If

    End Sub

    Private Sub btn_M3_Connect_Click(sender As Object, e As EventArgs) Handles btn_M3_Connect.Click
        M3_connectPLC()
    End Sub

    Private Sub btn_M3_Disconnect_Click(sender As Object, e As EventArgs) Handles btn_M3_Disconnect.Click
        Try
            Dim unused = myPLC_Mitsubishi_M3.Disconnect()
        Catch ex As Exception

        End Try

        txt_M3_dataPath.Enabled = True
        txt_M3_scanSec.Enabled = True
        btn_M3_Connect.Enabled = True
        btn_M3_Disconnect.Enabled = False
        btn_M3_selectPath.Enabled = True
        Combo_M3_StationNo.Enabled = True
        timer_M3_Datamation.Enabled = False
        timer_M3_Event.Enabled = False
    End Sub

    Private Sub txt_M3_scanSec_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M3_scanSec.KeyPress

        '限制txt_scanSec只能輸入數字和小數點,小數點只能出現一次
        If Char.IsDigit(e.KeyChar) Or e.KeyChar = Chr(8) Then  ' Or e.KeyChar = "."
            'If e.KeyChar = "." And InStr(txt_scanSec.Text, ".") > 0 Then
            '    e.Handled = True
            'End If
            e.Handled = False
        Else
            e.Handled = True
        End If

    End Sub

    Private Sub timer_M3_Datamation_Tick(sender As Object, e As EventArgs) Handles timer_M3_Datamation.Tick
        'Custom sec.
        Try
            M3MornitorData()
        Catch ex As Exception
            myTextLogger.Info("TimerM3-1")
            myTextLogger.Info(ex.ToString)
        End Try

        Try
            If isConnectWithPLC(myPLC_Mitsubishi_M3) Then
                M3writeDataCsv()
            Else
                myTextLogger.Info("M1連線異常,不產出Data資料.")
            End If
        Catch ex As Exception
            myTextLogger.Info("TimerM3-2")
            myTextLogger.Info(ex.ToString)
        End Try
    End Sub

    Public Sub timer_M3_Event_Tick(sender As Object, e As EventArgs) Handles timer_M3_Event.Tick
        '1/sec.
        Try
            M3nowTmpNowSection()
        Catch ex As Exception
            'myTextLogger.Info(ex.ToString)
        End Try

        Try
            M3writeEventCsv()
        Catch ex As Exception
            'myTextLogger.Info(ex.ToString)
        End Try
    End Sub

    Private Sub btn_M3_checkOK_Click(sender As Object, e As EventArgs) Handles btn_M3_checkOK.Click

        btn_M3_cmd_Auth.Enabled = True
        Panel_M3_Auth.Visible = True
        M3CheckInSW = True
        M3CheckOutSW = False
        txt_M3_PWD.Text = ""

        txt_M3_UID.Text = txt_M3_工號.Text
    End Sub

    Private Sub btn_M3_cmd_Cancel_Click(sender As Object, e As EventArgs) Handles btn_M3_cmd_Cancel.Click
        Panel_M3_Auth.Visible = False
    End Sub

    Private Sub btn_M3_cmd_Auth_Click(sender As Object, e As EventArgs) Handles btn_M3_cmd_Auth.Click
        btn_M3_cmd_Auth.Enabled = False
        ReDim M3tmpRow(M3tmpProducingTable.Rows.Count - 1)
        ReDim M3RecipeEQstate(M3tmpRow.Count - 1)
        For i = 0 To M3tmpProducingTable.Rows.Count - 1
            M3tmpRow(i) = M3tmpProducingTable.Rows(i)
        Next

        If M3CheckInSW Then
            Dim rtn_checkInOK As String = Nothing

            If M3tmpRow.Count > 0 Then
                Dim tmpRecipeAry() As String = Nothing

                'Dim Check72 As Integer
                'Check72 = CheckMax72(M3tmpRow)
                'If Check72 <> 0 Then
                '    Dim unused20 = MessageBox.Show("超過最大生產數量72.", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                '    Panel_M3_Auth.Visible = False
                '    Exit Sub
                'End If

                ''檢查Carrier
                Dim input As String = txt_M3_CarrierID.Text
                Dim pattern As String = "(RX\d+|DX\d+)" ' 定義正則表達式模式 
                Dim matches As MatchCollection = Regex.Matches(input, pattern) ' 使用 Regex.Matches 找出符合的字串 
                For Each tmp In matches
                    Dim r0 = myUtmcWebService.webserviceCheckCarrier(tmp.Value, M3tmpProducingTable)
                    If r0 <> "OK" Then
                        Panel_M3_Auth.Visible = False
                        lab_M3_CheckInResult.Text = $"ARMS_CheckCarrier NG:{r0} {tmp.Value}"
                        Exit Sub
                    End If
                Next

                'Dim rtnCarrier = myUtmcWebService.webserviceCheckCarrier(txt_M3_CarrierID.Text, M3tmpProducingTable)
                'If rtnCarrier <> "OK" Then
                '    Panel_M3_Auth.Visible = False
                '    lab_M3_CheckInResult.Text = "ARMS_CheckCarrier NG:" & rtnCarrier
                '    Exit Sub
                'End If

                ''檢查混批
                If isCrossLot(M3tmpProducingTable) Then
                    Dim unused19 = MsgBox("正常批不可與虛擬批一起生產.," & vbCrLf & "VisualLot Can't Producing with NormalLot.", 16, "警告")
                    Panel_M3_Auth.Visible = False
                    Exit Sub
                End If

                Dim RecipeSpec As String
                ''檢查是否為虛擬批
                If isVisualLot(txt_M3_批號.Text) Then '虛擬批字串裡沒有"-"
                    isVisualLotM3 = True
                    Dim tmpFirstCurrPoc() As String
                    tmpFirstCurrPoc = txt_M3_procCode.Text.Split("'")

                    For i = 0 To M3tmpRow.Count - 1
                        RecipeSpec = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(M3tmpRow(i).Item("LotNo").Substring(0, 14),
                                                    0, tmpFirstCurrPoc(1),
                                                    dtMachineSetting.Rows(2).Item("MachineNo"), M3machimeName + "_" + M3ReportCH, False,
                                                    txt_M3_UID.Text, txt_M3_PWD.Text) '群策層別強制0 M3tmpRow(i).Item("LotNo").Remove(0, 14)

                        myTextLogger.Info(RecipeSpec)
                        tmpRecipeAry = RecipeSpec.Split(",")
                        '取得Recipe
                        Dim rtn_TypeName As String = tmpRecipeAry(3)
                        M3RecipeEQstate(i) = tmpRecipeAry(7)

                        isByPassM3 = tmpRecipeAry(1) <> "False"

                        Dim errorMessage = tmpRecipeAry(6)
                        If errorMessage <> "" Then
                            Dim unused18 = MsgBox("網頁服務器訊息:" & tmpRecipeAry(6) & vbCrLf & "Webservice:" & tmpRecipeAry(6), 16, "警告_Webservice")
                            lab_M3_CheckInResult.Text = "網頁服務器訊息:" & errorMessage
                            Panel_M3_Auth.Visible = False
                            myTextLogger.Info("Webservice:" & errorMessage)
                            Exit Sub
                        End If

                        If Not M3CheckRecipe(M3tmpRow(i), i, tmpRecipeAry, isVisualLotM3) Then
                            Panel_M3_Auth.Visible = False
                            Exit Sub
                        End If
                    Next
                    lab_M3_CheckInResult.Text = tmpRecipeAry(3)
                    M3checkOK = True
                Else
                    isVisualLotM3 = False
                    For i = 0 To M3tmpRow.Count - 1
                        '取得CurrProc
                        Dim rtn_WIPinfo As DataSet
                        rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(M3tmpRow(i).Item("LotNo").Substring(0, 14).ToString, 0) '群策層別強制0 CInt(M3tmpRow(i).Item("LotNo").Remove(0, 14))
                        Dim WIPCurrPoc As String = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc")
                        WIPinfoToLogfile(rtn_WIPinfo.Tables(0))
                        RecipeSpec = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(M3tmpRow(i).Item("LotNo").Substring(0, 14),
                                                    0, WIPCurrPoc,
                                                    dtMachineSetting.Rows(2).Item("MachineNo"), M3machimeName + "_" + M3ReportCH, False,
                                                    txt_M3_UID.Text, txt_M3_PWD.Text) '群策層別強制0 M3tmpRow(i).Item("LotNo").Remove(0, 14)

                        myTextLogger.Info(RecipeSpec)
                        tmpRecipeAry = RecipeSpec.Split(",")
                        '取得Recipe
                        Dim rtn_TypeName As String = tmpRecipeAry(3)

                        isByPassM3 = tmpRecipeAry(1) <> "False"

                        '1:正常生產 2:虛擬批 3:NG
                        If tmpRecipeAry(0) <> "1" Then
                            Dim unused17 = MsgBox("網頁服務器訊息:批號異常" & tmpRecipeAry(0) & tmpRecipeAry(6) & ", 請檢察批號." & vbCrLf & "Webservice:Lot NG, Plz Check Lot.", 16, "警告_Webservice")
                            Panel_M3_Auth.Visible = False
                            Exit Sub
                        End If

                        '比對站點
                        If Not isOkProcName(txt_M3_procCode.Text, WIPCurrPoc) Then
                            Dim unused16 = MsgBox("網頁服務器訊息:站點異常" & WIPCurrPoc & ", 請檢察站點." & vbCrLf & "Webservice:ProcName NG, Plz Check ProcName.", 16, "警告_Webservice")
                            Panel_M3_Auth.Visible = False
                            Exit Sub
                        End If

                        Dim errorMessage = tmpRecipeAry(6)
                        If errorMessage <> "" Then
                            Dim unused15 = MsgBox("網頁服務器訊息:" & tmpRecipeAry(6) & vbCrLf & "Webservice:" & tmpRecipeAry(6), 16, "警告_Webservice")
                            lab_M3_CheckInResult.Text = "網頁服務器訊息:" & errorMessage
                            Panel_M3_Auth.Visible = False
                            myTextLogger.Info("Webservice:" & errorMessage)
                            Exit Sub
                        End If

                        If Not M3CheckRecipe(M3tmpRow(i), i, tmpRecipeAry, isVisualLotM3) Then
                            Panel_M3_Auth.Visible = False
                            Exit Sub
                        End If
                    Next

                    ''2022/09/05
                    Dim iGet As Integer
                    TmpRpIndex = CompareRpBeforeCheckin(M3recipeName, M3dtRecipe, myPLC_Mitsubishi_M3)
                    If TmpRpIndex = -1 Then
                        Dim unused14 = MessageBox.Show("配方比對異常", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        'iGet = Get_QueryQntyNGOK(M3tmpRow, M3machimeName)
                        'If iGet = -1 Then '1 checkin, 2 not checkin
                        '    Exit Sub
                        'End If
                    End If

                    If defaultCheckIn = 1 Then
                        myTextLogger.Info("AutoCheckin")
                        ''AutoCheckin
                        For i = 0 To M3tmpRow.Count - 1
                            iGet = Get_QueryQntyNGOK(M3tmpRow(i), M3machimeName)
                            If iGet < 0 Then
                                Exit Sub
                            End If
                            If iGet <> 1 Then '1 checkin, 2 not checkin
                                myTextLogger.Info("AutoCheckin Continue For." + M3tmpRow(i).Item("LotNo"))
                                Continue For
                            End If

                            rtn_checkInOK = Nothing
                            Try
                                rtn_checkInOK = myUtmcWebService.webserviceCheckIn(M3tmpRow(i).Item("Operator"), M3tmpRow(i).Item("PartNo"), M3tmpRow(i).Item("LotNo"),
                                                                M3tmpRow(i).Item("CheckinMachineNo"), dtFormName.Rows(0).Item("SetName"), M3ReportCH, M3ProcName, txt_M3_procCode.Text) 'dtUnimicronInsertEPLAlertSpecLog
                                If rtn_checkInOK = "OK" Then
                                    If M3tmpRow(i).Item("Checkin").ToString = "" Then
                                        M3tmpRow(i).Item("Checkin") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkin Time.
                                    End If

                                    myTextLogger.Info(M3tmpRow(i).Item("LotNo") & " AutoCheckIn OK")
                                    lab_M3_CheckInResult.Text = "自動CheckIn成功/AutoCheckIn OK"
                                Else
                                    lab_M3_CheckInResult.Text = M3tmpRow(i).Item("LotNo") & " " & rtn_checkInOK & " CheckinError."
                                    myTextLogger.Info("愉進Webservice:" & rtn_checkInOK)
                                    Dim unused13 = MsgBox("網頁服務器訊息:" & rtn_checkInOK & "請到愉進系統確認.", MsgBoxStyle.Information, "警告_Webservice")
                                    Panel_M3_Auth.Visible = False
                                    Exit Sub
                                End If
                            Catch ex As Exception
                                lab_M3_CheckInResult.Text = M3tmpRow(i).Item("LotNo") & " " & rtn_checkInOK & (" CheckinException:" + ex.ToString)
                                myTextLogger.Info("CheckinException " & rtn_checkInOK)
                                myTextLogger.Info(ex.ToString)
                                Exit Sub
                            End Try
                        Next
                        lab_M3_CheckInResult.Text = rtn_checkInOK
                        M3checkOK = True
                    Else
                        M3checkOK = True '不做Checkin
                    End If
                End If

                If isByPassM3 = False Then
                    '設定配方
                    If M3checkOK Then
                        Try
                            M3RecipeTextBoxInitial()

                            'Connect to PLC
                            'myPLC_Mitsubishi_M3 = New PLC_MITSUBISHI(Combo_M3_StationNo.Text)
                            Dim unused12 = myPLC_Mitsubishi_M3.Disconnect()
                            Dim unused11 = myPLC_Mitsubishi_M3.Connect()

                            If myPLC_Mitsubishi_M3.CommLineOpen = True Then
                                If M3nowStatus = 5 Then
                                    Dim unused10 = MsgBox("機台生產中不可設定配方.", 16, "警告")
                                ElseIf M3nowStatus <> 8 Then
                                    Dim unused9 = MsgBox("請把機台設定為手動狀態." & vbCrLf & "Machine state set manual.", 16, "警告")
                                Else
                                    '2020/07/18群策孫婷婷要求移除
                                    'For i = 0 To M3tmpRow.Count - 1
                                    '    If isVisualLot(M3tmpRow(i).Item("LotNo")) Then
                                    '        Exit For
                                    '    End If
                                    '    'Inssert Data To DB
                                    '    ConnectToDB() 'update dtProducingDB
                                    '    If Not InsertDataToAccess(M3tmpRow(i)) Then
                                    '        myTextLogger.Info("M3網路連線異常,生產前更新資料庫失敗,機台不可啟動. " & M3tmpRow(i).Item("LotNo"))
                                    '        MsgBox("網路連線異常,生產前更新資料庫失敗,機台不可啟動." & vbCrLf & "ProducingDb Connect Error.", MsgBoxStyle.Information, "警告")
                                    '        Panel_M3_Auth.Visible = False
                                    '        Exit Sub
                                    '    End If

                                    '    ConnectToDetailDB()
                                    '    If Not UpdateRecipeNameProducingTimeToDetailsAccess(M3tmpRow(i).Item("LotNo"), M3tmpRow(i).Item("currProc"), txt_M3_machineNo.Text, M3ReportCH, M3recipeName, GetProducingTime(M3dtRecipe)) Then
                                    '        myTextLogger.Info("M3網路連線異常,生產前更新Details資料庫失敗. " & M3tmpRow(i).Item("LotNo"))
                                    '    End If
                                    'Next

                                    'If Not M3SetRecipe(isVisualLotM3) Then
                                    '    Panel_M3_Auth.Visible = False
                                    '    Exit Sub
                                    'End If

                                    RecordRecipeToLogfile(M3dtRecipe)

                                    If SetRecipe_SZ(M3recipeName, M3dtRecipe, M3nowTmp, myPLC_Mitsubishi_M3) Then
                                        Dim unused8 = M3SetLabelValue(isVisualLotM3)
                                        Dim unused7 = MessageBox.Show("配方比對完成,可以啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    Else
                                        Dim unused6 = MessageBox.Show("配方比對有誤,無法啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                        Panel_M3_Auth.Visible = False
                                        Exit Sub
                                    End If

                                    M3IsReStart = False
                                    M3IsEXE = True
                                End If
                            Else
                                Dim unused5 = MsgBox("無可連接PLC" & vbCrLf & "PLC connect Error.", 16, "警告")
                            End If

                        Catch ex As Exception
                            Dim unused4 = MsgBox(ex.ToString, 16, "訊息")
                        End Try
                    Else
                        Dim unused3 = MsgBox("AutoCheckin未過" & vbCrLf & "AutoCheckin unsuccessful.", 64, "訊息")
                    End If
                Else
                    Dim unused2 = myPLC_Mitsubishi_M3.SetDevice("D4556", 1) 'PLC防呆0→1
                    Dim unused1 = MsgBox("網頁服務器訊息:ByPass 選用機台內建配方生產. " & txt_M3_批號.Text, 64, "訊息")
                End If
            Else
                Dim unused = MsgBox("未輸入生產資料" & vbCrLf & "Please scan runcard barcode.", 64, "訊息")
                Exit Sub
            End If

            Panel_M3_Auth.Visible = False

        ElseIf M3CheckOutSW Then

            ''檢查op權限
            If RecipeService_WS_Baking.CheckPassword(txt_M3_UID.Text, txt_M3_PWD.Text) Then 'txt_M3_UID.Text, txt_M3_PWD.Text
                Dim ARMS_MachinePrivilege As DataSet = RecipeService_WS_QuerySql.ARMS_MachinePrivilege(txt_M3_UID.Text, txt_M3_machineNo.Text)
                If ARMS_MachinePrivilege.Tables(0).Rows(0).Item(0).ToString = "OK" Then
                    ''AutoCheckout
                    For i = 0 To M3tmpRow.Count - 1
                        Dim rtn_checkOutOK As String = Nothing
                        Try
                            rtn_checkOutOK = myUtmcWebService.webserviceCheckOut(M3tmpRow(i).Item("Operator"), M3tmpRow(i).Item("PartNo"), M3tmpRow(i).Item("LotNo"),
                                                                      M3tmpRow(i).Item("CheckinMachineNo"), dtFormName.Rows(0).Item("SetName"), M3ReportCH, M3ProcName, txt_M3_procCode.Text) ', dtUnimicronInsertEPLAlertSpecLog
                            If rtn_checkOutOK = "OK" Then
                                If M3tmpRow(i).Item("Checkout").ToString = "" Then
                                    M3tmpRow(i).Item("Checkout") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkout Time.
                                    M3tmpRow(i).Delete()
                                End If
                            Else
                                lab_M3_CheckInResult.Text = M3tmpRow(i).Item("LotNo") & " " & rtn_checkOutOK
                                Exit Sub
                            End If
                        Catch ex As Exception
                            lab_M3_CheckInResult.Text = M3tmpRow(i).Item("LotNo") & " " & rtn_checkOutOK
                            Exit Sub
                        End Try
                    Next
                End If
            End If

            Panel_M3_Auth.Visible = False

        End If
        isVisualLotM3 = False
        btn_M3_cmd_Auth.Enabled = True
    End Sub

    Private Sub btn_M3_Clean_Click(sender As Object, e As EventArgs) Handles btn_M3_Clean.Click
        txt_M3_料號.Text = ""
        txt_M3_批號.Text = ""
        txt_M3_工號.Text = ""
        txt_M3_barcodeJobNo.Text = ""
        txt_M3_InputPiece.Text = ""
        txt_M3_Door2DCode.Text = ""
    End Sub

#End Region

#Region "M4 Button & KeyPress & listBox & timer"
    Private Sub btn_M4_selectPath_Click(sender As Object, e As EventArgs) Handles btn_M4_selectPath.Click
        '選存檔路徑
        FolderBrowserDialog(txt_M4_dataPath)

        '在選擇路徑下建立新資料夾
        If Dir(txt_M4_dataPath.Text + "\" + "Data", vbDirectory) = "" Then
            MkDir(txt_M4_dataPath.Text + "\" + "Data")
        End If

        If Dir(txt_M4_dataPath.Text + "\" + "Event", vbDirectory) = "" Then
            MkDir(txt_M4_dataPath.Text + "\" + "Event")
        End If

    End Sub

    Private Sub btn_M4_Connect_Click(sender As Object, e As EventArgs) Handles btn_M4_Connect.Click
        M4_connectPLC()
    End Sub

    Private Sub btn_M4_Disconnect_Click(sender As Object, e As EventArgs) Handles btn_M4_Disconnect.Click
        Try
            Dim unused = myPLC_Mitsubishi_M4.Disconnect()
        Catch ex As Exception

        End Try

        txt_M4_dataPath.Enabled = True
        txt_M4_scanSec.Enabled = True
        btn_M4_Connect.Enabled = True
        btn_M4_Disconnect.Enabled = False
        btn_M4_selectPath.Enabled = True
        Combo_M4_StationNo.Enabled = True
        timer_M4_Datamation.Enabled = False
        timer_M4_Event.Enabled = False
    End Sub

    Private Sub txt_M4_scanSec_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M4_scanSec.KeyPress

        '限制txt_scanSec只能輸入數字和小數點,小數點只能出現一次
        If Char.IsDigit(e.KeyChar) Or e.KeyChar = Chr(8) Then  ' Or e.KeyChar = "."
            'If e.KeyChar = "." And InStr(txt_scanSec.Text, ".") > 0 Then
            '    e.Handled = True
            'End If
            e.Handled = False
        Else
            e.Handled = True
        End If

    End Sub

    Private Sub timer_M4_Datamation_Tick(sender As Object, e As EventArgs) Handles timer_M4_Datamation.Tick
        'Custom sec.
        Try
            M4MornitorData()
        Catch ex As Exception
            myTextLogger.Info("TimerM4-1")
            myTextLogger.Info(ex.ToString)
        End Try

        Try
            If isConnectWithPLC(myPLC_Mitsubishi_M4) Then
                M4writeDataCsv()
            Else
                myTextLogger.Info("M1連線異常,不產出Data資料.")
            End If
        Catch ex As Exception
            myTextLogger.Info("TimerM4-2")
            myTextLogger.Info(ex.ToString)
        End Try
    End Sub

    Public Sub timer_M4_Event_Tick(sender As Object, e As EventArgs) Handles timer_M4_Event.Tick
        '1/sec.
        Try
            M4nowTmpNowSection()
        Catch ex As Exception
            'myTextLogger.Info(ex.ToString)
        End Try

        Try
            M4writeEventCsv()
        Catch ex As Exception
            'myTextLogger.Info(ex.ToString)
        End Try
    End Sub

    Private Sub btn_M4_checkOK_Click(sender As Object, e As EventArgs) Handles btn_M4_checkOK.Click

        btn_M4_cmd_Auth.Enabled = True
        Panel_M4_Auth.Visible = True
        M4CheckInSW = True
        M4CheckOutSW = False
        txt_M4_PWD.Text = ""

        txt_M4_UID.Text = txt_M4_工號.Text
    End Sub

    Private Sub btn_M4_cmd_Cancel_Click(sender As Object, e As EventArgs) Handles btn_M4_cmd_Cancel.Click
        Panel_M4_Auth.Visible = False
    End Sub

    Private Sub btn_M4_cmd_Auth_Click(sender As Object, e As EventArgs) Handles btn_M4_cmd_Auth.Click
        btn_M4_cmd_Auth.Enabled = False
        ReDim M4tmpRow(M4tmpProducingTable.Rows.Count - 1)
        ReDim M4RecipeEQstate(M4tmpRow.Count - 1)
        For i = 0 To M4tmpProducingTable.Rows.Count - 1
            M4tmpRow(i) = M4tmpProducingTable.Rows(i)
        Next

        If M4CheckInSW Then
            Dim rtn_checkInOK As String = Nothing

            If M4tmpRow.Count > 0 Then
                Dim tmpRecipeAry() As String = Nothing

                'Dim Check72 As Integer
                'Check72 = CheckMax72(M4tmpRow)
                'If Check72 <> 0 Then
                '    Dim unused20 = MessageBox.Show("超過最大生產數量72.", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                '    Panel_M4_Auth.Visible = False
                '    Exit Sub
                'End If

                ''檢查Carrier
                Dim input As String = txt_M4_CarrierID.Text
                Dim pattern As String = "(RX\d+|DX\d+)" ' 定義正則表達式模式 
                Dim matches As MatchCollection = Regex.Matches(input, pattern) ' 使用 Regex.Matches 找出符合的字串 
                For Each tmp In matches
                    Dim r0 = myUtmcWebService.webserviceCheckCarrier(tmp.Value, M4tmpProducingTable)
                    If r0 <> "OK" Then
                        Panel_M4_Auth.Visible = False
                        lab_M4_CheckInResult.Text = $"ARMS_CheckCarrier NG:{r0} {tmp.Value}"
                        Exit Sub
                    End If
                Next

                'Dim rtnCarrier = myUtmcWebService.webserviceCheckCarrier(txt_M4_CarrierID.Text, M4tmpProducingTable)
                'If rtnCarrier <> "OK" Then
                '    Panel_M4_Auth.Visible = False
                '    lab_M4_CheckInResult.Text = "ARMS_CheckCarrier NG:" & rtnCarrier
                '    Exit Sub
                'End If

                ''檢查混批
                If isCrossLot(M4tmpProducingTable) Then
                    Dim unused19 = MsgBox("正常批不可與虛擬批一起生產.," & vbCrLf & "VisualLot Can't Producing with NormalLot.", 16, "警告")
                    Panel_M4_Auth.Visible = False
                    Exit Sub
                End If

                Dim RecipeSpec As String
                ''檢查是否為虛擬批
                If isVisualLot(txt_M4_批號.Text) Then '虛擬批字串裡沒有"-"
                    isVisualLotM4 = True
                    Dim tmpFirstCurrPoc() As String
                    tmpFirstCurrPoc = txt_M4_procCode.Text.Split("'")

                    For i = 0 To M4tmpRow.Count - 1
                        RecipeSpec = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(M4tmpRow(i).Item("LotNo").Substring(0, 14),
                                                    0, tmpFirstCurrPoc(1),
                                                    dtMachineSetting.Rows(3).Item("MachineNo"), M4machimeName + "_" + M4ReportCH, False,
                                                    txt_M4_UID.Text, txt_M4_PWD.Text) '群策層別強制0 M4tmpRow(i).Item("LotNo").Remove(0, 14)

                        myTextLogger.Info(RecipeSpec)
                        tmpRecipeAry = RecipeSpec.Split(",")
                        '取得Recipe
                        Dim rtn_TypeName As String = tmpRecipeAry(3)
                        M4RecipeEQstate(i) = tmpRecipeAry(7)

                        isByPassM4 = tmpRecipeAry(1) <> "False"

                        Dim errorMessage = tmpRecipeAry(6)
                        If errorMessage <> "" Then
                            Dim unused18 = MsgBox("網頁服務器訊息:" & tmpRecipeAry(6) & vbCrLf & "Webservice:" & tmpRecipeAry(6), 16, "警告_Webservice")
                            lab_M4_CheckInResult.Text = "網頁服務器訊息:" & errorMessage
                            Panel_M4_Auth.Visible = False
                            myTextLogger.Info("Webservice:" & errorMessage)
                            Exit Sub
                        End If

                        If Not M4CheckRecipe(M4tmpRow(i), i, tmpRecipeAry, isVisualLotM4) Then
                            Panel_M4_Auth.Visible = False
                            Exit Sub
                        End If
                    Next
                    lab_M4_CheckInResult.Text = tmpRecipeAry(3)
                    M4checkOK = True
                Else
                    isVisualLotM4 = False
                    For i = 0 To M4tmpRow.Count - 1
                        '取得CurrProc
                        Dim rtn_WIPinfo As DataSet
                        rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(M4tmpRow(i).Item("LotNo").Substring(0, 14).ToString, 0) '群策層別強制0 CInt(M4tmpRow(i).Item("LotNo").Remove(0, 14))
                        Dim WIPCurrPoc As String = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc")
                        WIPinfoToLogfile(rtn_WIPinfo.Tables(0))
                        RecipeSpec = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(M4tmpRow(i).Item("LotNo").Substring(0, 14),
                                                    0, WIPCurrPoc,
                                                    dtMachineSetting.Rows(3).Item("MachineNo"), M4machimeName + "_" + M4ReportCH, False,
                                                    txt_M4_UID.Text, txt_M4_PWD.Text) '群策層別強制0 M4tmpRow(i).Item("LotNo").Remove(0, 14)

                        myTextLogger.Info(RecipeSpec)
                        tmpRecipeAry = RecipeSpec.Split(",")
                        '取得Recipe
                        Dim rtn_TypeName As String = tmpRecipeAry(3)

                        isByPassM4 = tmpRecipeAry(1) <> "False"

                        '1:正常生產 2:虛擬批 3:NG
                        If tmpRecipeAry(0) <> "1" Then
                            Dim unused17 = MsgBox("網頁服務器訊息:批號異常" & tmpRecipeAry(0) & tmpRecipeAry(6) & ", 請檢察批號." & vbCrLf & "Webservice:Lot NG, Plz Check Lot.", 16, "警告_Webservice")
                            Panel_M4_Auth.Visible = False
                            Exit Sub
                        End If

                        '比對站點
                        If Not isOkProcName(txt_M4_procCode.Text, WIPCurrPoc) Then
                            Dim unused16 = MsgBox("網頁服務器訊息:站點異常" & WIPCurrPoc & ", 請檢察站點." & vbCrLf & "Webservice:ProcName NG, Plz Check ProcName.", 16, "警告_Webservice")
                            Panel_M4_Auth.Visible = False
                            Exit Sub
                        End If

                        Dim errorMessage = tmpRecipeAry(6)
                        If errorMessage <> "" Then
                            Dim unused15 = MsgBox("網頁服務器訊息:" & tmpRecipeAry(6) & vbCrLf & "Webservice:" & tmpRecipeAry(6), 16, "警告_Webservice")
                            lab_M4_CheckInResult.Text = "網頁服務器訊息:" & errorMessage
                            Panel_M4_Auth.Visible = False
                            myTextLogger.Info("Webservice:" & errorMessage)
                            Exit Sub
                        End If

                        If Not M4CheckRecipe(M4tmpRow(i), i, tmpRecipeAry, isVisualLotM4) Then
                            Panel_M4_Auth.Visible = False
                            Exit Sub
                        End If
                    Next

                    ''2022/09/05
                    Dim iGet As Integer
                    TmpRpIndex = CompareRpBeforeCheckin(M4recipeName, M4dtRecipe, myPLC_Mitsubishi_M4)
                    If TmpRpIndex = -1 Then
                        Dim unused14 = MessageBox.Show("配方比對異常", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        'iGet = Get_QueryQntyNGOK(M4tmpRow, M4machimeName)
                        'If iGet = -1 Then '1 checkin, 2 not checkin
                        '    Exit Sub
                        'End If
                    End If

                    If defaultCheckIn = 1 Then
                        myTextLogger.Info("AutoCheckin")
                        ''AutoCheckin
                        For i = 0 To M4tmpRow.Count - 1
                            iGet = Get_QueryQntyNGOK(M4tmpRow(i), M4machimeName)
                            If iGet < 0 Then
                                Exit Sub
                            End If
                            If iGet <> 1 Then '1 checkin, 2 not checkin
                                myTextLogger.Info("AutoCheckin Continue For." + M4tmpRow(i).Item("LotNo"))
                                Continue For
                            End If

                            rtn_checkInOK = Nothing
                            Try
                                rtn_checkInOK = myUtmcWebService.webserviceCheckIn(M4tmpRow(i).Item("Operator"), M4tmpRow(i).Item("PartNo"), M4tmpRow(i).Item("LotNo"),
                                                                M4tmpRow(i).Item("CheckinMachineNo"), dtFormName.Rows(0).Item("SetName"), M4ReportCH, M4ProcName, txt_M4_procCode.Text) ' dtUnimicronInsertEPLAlertSpecLog
                                If rtn_checkInOK = "OK" Then
                                    If M4tmpRow(i).Item("Checkin").ToString = "" Then
                                        M4tmpRow(i).Item("Checkin") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkin Time.
                                    End If

                                    myTextLogger.Info(M4tmpRow(i).Item("LotNo") & " AutoCheckIn OK")
                                    lab_M4_CheckInResult.Text = "自動CheckIn成功/AutoCheckIn OK"
                                Else
                                    lab_M4_CheckInResult.Text = M4tmpRow(i).Item("LotNo") & " " & rtn_checkInOK & " CheckinError."
                                    myTextLogger.Info("愉進Webservice:" & rtn_checkInOK)
                                    Dim unused13 = MsgBox("網頁服務器訊息:" & rtn_checkInOK & "請到愉進系統確認.", MsgBoxStyle.Information, "警告_Webservice")
                                    Panel_M4_Auth.Visible = False
                                    Exit Sub
                                End If
                            Catch ex As Exception
                                lab_M4_CheckInResult.Text = M4tmpRow(i).Item("LotNo") & " " & rtn_checkInOK & (" CheckinException:" + ex.ToString)
                                myTextLogger.Info("CheckinException " & rtn_checkInOK)
                                myTextLogger.Info(ex.ToString)
                                Exit Sub
                            End Try
                        Next
                        lab_M4_CheckInResult.Text = rtn_checkInOK
                        M4checkOK = True
                    Else
                        M4checkOK = True '不做Checkin
                    End If
                End If

                If isByPassM4 = False Then
                    '設定配方
                    If M4checkOK Then
                        Try
                            M4RecipeTextBoxInitial()

                            'Connect to PLC
                            'myPLC_Mitsubishi_M4 = New PLC_MITSUBISHI(Combo_M4_StationNo.Text)
                            Dim unused12 = myPLC_Mitsubishi_M4.Disconnect()
                            Dim unused11 = myPLC_Mitsubishi_M4.Connect()

                            If myPLC_Mitsubishi_M4.CommLineOpen = True Then
                                If M4nowStatus = 5 Then
                                    Dim unused10 = MsgBox("機台生產中不可設定配方.", 16, "警告")
                                ElseIf M4nowStatus <> 8 Then
                                    Dim unused9 = MsgBox("請把機台設定為手動狀態." & vbCrLf & "Machine state set manual.", 16, "警告")
                                Else
                                    '2020/07/18群策孫婷婷要求移除
                                    'For i = 0 To M4tmpRow.Count - 1
                                    '    If isVisualLot(M4tmpRow(i).Item("LotNo")) Then
                                    '        Exit For
                                    '    End If
                                    '    'Inssert Data To DB
                                    '    ConnectToDB() 'update dtProducingDB
                                    '    If Not InsertDataToAccess(M4tmpRow(i)) Then
                                    '        myTextLogger.Info("M4網路連線異常,生產前更新資料庫失敗,機台不可啟動. " & M4tmpRow(i).Item("LotNo"))
                                    '        MsgBox("網路連線異常,生產前更新資料庫失敗,機台不可啟動." & vbCrLf & "ProducingDb Connect Error.", MsgBoxStyle.Information, "警告")
                                    '        Panel_M4_Auth.Visible = False
                                    '        Exit Sub
                                    '    End If

                                    '    ConnectToDetailDB()
                                    '    If Not UpdateRecipeNameProducingTimeToDetailsAccess(M4tmpRow(i).Item("LotNo"), M4tmpRow(i).Item("currProc"), txt_M4_machineNo.Text, M4ReportCH, M4recipeName, GetProducingTime(M4dtRecipe)) Then
                                    '        myTextLogger.Info("M4網路連線異常,生產前更新Details資料庫失敗. " & M4tmpRow(i).Item("LotNo"))
                                    '    End If
                                    'Next

                                    'If Not M4SetRecipe(isVisualLotM4) Then
                                    '    Panel_M4_Auth.Visible = False
                                    '    Exit Sub
                                    'End If

                                    RecordRecipeToLogfile(M4dtRecipe)

                                    If SetRecipe_SZ(M4recipeName, M4dtRecipe, M4nowTmp, myPLC_Mitsubishi_M4) Then
                                        Dim unused8 = M4SetLabelValue(isVisualLotM4)
                                        Dim unused7 = MessageBox.Show("配方比對完成,可以啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    Else
                                        Dim unused6 = MessageBox.Show("配方比對有誤,無法啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                        Panel_M4_Auth.Visible = False
                                        Exit Sub
                                    End If

                                    M4IsReStart = False
                                    M4IsEXE = True
                                End If
                            Else
                                Dim unused5 = MsgBox("無可連接PLC" & vbCrLf & "PLC connect Error.", 16, "警告")
                            End If

                        Catch ex As Exception
                            Dim unused4 = MsgBox(ex.ToString, 16, "訊息")
                        End Try
                    Else
                        Dim unused3 = MsgBox("AutoCheckin未過" & vbCrLf & "AutoCheckin unsuccessful.", 64, "訊息")
                    End If
                Else
                    Dim unused2 = myPLC_Mitsubishi_M4.SetDevice("D4556", 1) 'PLC防呆0→1
                    Dim unused1 = MsgBox("網頁服務器訊息:ByPass 選用機台內建配方生產. " & txt_M4_批號.Text, 64, "訊息")
                End If
            Else
                Dim unused = MsgBox("未輸入生產資料" & vbCrLf & "Please scan runcard barcode.", 64, "訊息")
                Exit Sub
            End If

            Panel_M4_Auth.Visible = False

        ElseIf M4CheckOutSW Then

            ''檢查op權限
            If RecipeService_WS_Baking.CheckPassword(txt_M4_UID.Text, txt_M4_PWD.Text) Then 'txt_M4_UID.Text, txt_M4_PWD.Text
                Dim ARMS_MachinePrivilege As DataSet = RecipeService_WS_QuerySql.ARMS_MachinePrivilege(txt_M4_UID.Text, txt_M4_machineNo.Text)
                If ARMS_MachinePrivilege.Tables(0).Rows(0).Item(0).ToString = "OK" Then
                    ''AutoCheckout
                    For i = 0 To M4tmpRow.Count - 1
                        Dim rtn_checkOutOK As String = Nothing
                        Try
                            rtn_checkOutOK = myUtmcWebService.webserviceCheckOut(M4tmpRow(i).Item("Operator"), M4tmpRow(i).Item("PartNo"), M4tmpRow(i).Item("LotNo"),
                                                                      M4tmpRow(i).Item("CheckinMachineNo"), dtFormName.Rows(0).Item("SetName"), M4ReportCH, M4ProcName, txt_M4_procCode.Text) 'dtUnimicronInsertEPLAlertSpecLog
                            If rtn_checkOutOK = "OK" Then
                                If M4tmpRow(i).Item("Checkout").ToString = "" Then
                                    M4tmpRow(i).Item("Checkout") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkout Time.
                                    M4tmpRow(i).Delete()
                                End If
                            Else
                                lab_M4_CheckInResult.Text = M4tmpRow(i).Item("LotNo") & " " & rtn_checkOutOK
                                Exit Sub
                            End If
                        Catch ex As Exception
                            lab_M4_CheckInResult.Text = M4tmpRow(i).Item("LotNo") & " " & rtn_checkOutOK
                            Exit Sub
                        End Try
                    Next
                End If
            End If

            Panel_M4_Auth.Visible = False

        End If
        isVisualLotM4 = False
        btn_M4_cmd_Auth.Enabled = True
    End Sub

    Private Sub btn_M4_Clean_Click(sender As Object, e As EventArgs) Handles btn_M4_Clean.Click
        txt_M4_料號.Text = ""
        txt_M4_批號.Text = ""
        txt_M4_工號.Text = ""
        txt_M4_barcodeJobNo.Text = ""
        txt_M4_InputPiece.Text = ""
        txt_M4_Door2DCode.Text = ""
    End Sub

#End Region

    '==========================================================

#Region "M1 Data"
    Private Sub M1ReadDeviceRandom()

        ReadM1DataTableToShowDataView()

        ReadM1EventTableToShowEventView()

        ReadM1AlarmTableValueFormPLC()

        ReadM1StatusTableValueFormPLC()

    End Sub
    Private Sub ReadM1DataTableToShowDataView()

        Dim M1xmlPathDataCsv As String = "M1\DataCsv.xml"
        '清除dataset, 避免被上一次讀取影響
        M1dsDataCsv.Clear()
        Dim unused = M1dsDataCsv.ReadXml(M1xmlPathDataCsv)
        Dim dtDataCsv As DataTable = M1dsDataCsv.Tables("tb1")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M1)

        ReadCsvTableByPLC.UpdateTable(dtDataCsv)

        gv_M1_showData.DataSource = M1dsDataCsv.Tables("tb1")

    End Sub

    Private Sub ReadM1EventTableToShowEventView()

        Dim M1xmlPathEventCsv As String = "M1\EventCsv.xml"

        '清除dataset, 避免被上一次讀取影響
        M1dsEventCsv.Clear()
        Dim unused = M1dsEventCsv.ReadXml(M1xmlPathEventCsv)
        Dim dtEventCsv As DataTable = M1dsEventCsv.Tables("tb1")

        gv_M1_showEvent.DataSource = M1dsEventCsv.Tables("tb1")

    End Sub

    Private Sub ReadM1AlarmTableValueFormPLC()

        Dim M1xmlPathAlarmCsv As String = "M1\AlarmTableSample.xml"
        '清除dataset, 避免被上一次讀取影響
        M1dsAlarmCsv.Clear()
        Dim unused = M1dsAlarmCsv.ReadXml(M1xmlPathAlarmCsv)
        Dim dtAlarmCsv As DataTable = M1dsAlarmCsv.Tables("AlarmTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M1)
        ReDim M1AlarmOldStatus(M1dsAlarmCsv.Tables(0).Rows.Count - 1)

        ReadCsvTableByPLC.UpdateTable(dtAlarmCsv)


    End Sub

    Private Sub ReadM1StatusTableValueFormPLC()

        Dim M1xmlPathStatusCsv As String = "M1\StatusSample.xml"
        '清除dataset, 避免被上一次讀取影響
        M1dsStatusCsv.Clear()
        Dim unused = M1dsStatusCsv.ReadXml(M1xmlPathStatusCsv)
        Dim dtStatusCsv As DataTable = M1dsStatusCsv.Tables("StatusTable")

        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M1)

        ReadCsvTableByPLC.UpdateTable(dtStatusCsv)


    End Sub

    Private Sub SetTableValueFromPLCValue(ByVal csvTable As DataTable, ByVal PLCValue() As Short)

        For i = 0 To csvTable.Rows.Count - 1
            csvTable.Rows(i).Item("Value") = PLCValue(i)
        Next

    End Sub



    Public Sub M1MornitorData()
        ''Data
        UpdateM1MornitorbyDataCsv()

        ''Status
        UpdateM1MornitorbyStatusCsv()

    End Sub

    Private Function GetDeviceNameFromCsvTable(ByVal csvTable As DataTable) As String()

        Dim DeviceName(csvTable.Rows.Count - 1) As String
        For i = 0 To csvTable.Rows.Count - 1
            DeviceName(i) = csvTable.Rows(i).Item("DeviceName")
        Next
        Return DeviceName

    End Function
    Private Sub UpdateM1MornitorbyDataCsv()
        Dim dtDataCsv As DataTable = M1dsDataCsv.Tables("tb1")

        Dim M1szDeviceNameData As String()

        Dim unused1 As String()
        ReDim unused1(dtDataCsv.Rows.Count - 1)

        M1szDeviceNameData = GetDeviceNameFromCsvTable(dtDataCsv)


        Dim M1resultValueData As Short()
        'PLC_MITSUBISHI_ReadDeviceRandom
        ReDim M1resultValueData(M1szDeviceNameData.Count - 1)
        Dim unused = myPLC_Mitsubishi_M1.ReadDeviceRandom(M1szDeviceNameData, M1resultValueData)

    End Sub
    Private Sub UpdateM1MornitorbyStatusCsv()

        Dim dtStatusCsv As DataTable = M1dsStatusCsv.Tables("StatusTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M1)

        ReadCsvTableByPLC.UpdateTable(dtStatusCsv)

    End Sub

#Region "M1writeDataCsv"

    Private Sub M1writeDataCsv()

        Dim dtDataCsv As DataTable = M1dsDataCsv.Tables("tb1")
        Dim dtStatusCsv As DataTable = M1dsStatusCsv.Tables("StatusTable")
        Dim ProducingSW As Boolean

        If M1nowStatus = 2 Or M1nowStatus = 3 Then
            FillLotInformationToDataCsvTable_M1()
            ProducingSW = True
        Else
            ClearLotInformationToDataCsvTable(dtDataCsv)
            ProducingSW = False
        End If

        FillProcessInformationToDataCsv_M1(dtDataCsv, dtStatusCsv)
        ReplaceDateAndTimeToDataCsvTable(dtDataCsv)
        CheckDataCsvExistsToIncreaseIndex(dtDataCsv, myFileOutput_M1)
        'myFileOutput_M1.AppendToCsvFileTranspose(dtDataCsv)
        SingleOrMultiOutputCsv(myFileOutput_M1, dtDataCsv, M1tmpRow, ProducingSW)

    End Sub

    Private Sub SingleOrMultiOutputCsv(ByVal FileOutput As DataMationFileOutput, ByVal dtData As DataTable, ByVal tmpRow() As DataRow, ByVal ProducingSW As Boolean)
        If tmpRow IsNot Nothing Then
            If tmpRow.Count > 0 Then
                If ProducingSW Then

                    For i = 0 To tmpRow.Count - 1
                        Try
                            If i = 0 Then
                                dtData.Rows(3).Item("Value") = tmpRow(i).Item("PartNo") '料號(Part No.)
                                dtData.Rows(4).Item("Value") = tmpRow(i).Item("LotNo") '批號(Lot ID)
                                dtData.Rows(6).Item("Value") = tmpRow(i).Item("Operator") '工號(OP ID)
                                FileOutput.AppendToCsvFileTranspose(dtData)
                            Else
                                dtData.Rows(0).Item("Value") = CInt(dtData.Rows(0).Item("Value")) + 1 'Index
                                dtData.Rows(2).Item("Value") = Format(CDate(dtData.Rows(2).Item("Value")).AddSeconds(1), "HH:mm:ss") '時間(Time)
                                dtData.Rows(3).Item("Value") = tmpRow(i).Item("PartNo") '料號(Part No.)
                                dtData.Rows(4).Item("Value") = tmpRow(i).Item("LotNo") '批號(Lot ID)
                                dtData.Rows(6).Item("Value") = tmpRow(i).Item("Operator") '工號(OP ID)
                                FileOutput.AppendToCsvFileTranspose(dtData)
                            End If
                        Catch ex As Exception
                            dtData.Rows(3).Item("Value") = "" '料號(Part No.)
                            dtData.Rows(4).Item("Value") = "" '批號(Lot ID)
                            dtData.Rows(6).Item("Value") = "" '工號(OP ID)
                            FileOutput.AppendToCsvFileTranspose(dtData)
                        End Try
                    Next
                Else
                    FileOutput.AppendToCsvFileTranspose(dtData)
                End If
            Else
                FileOutput.AppendToCsvFileTranspose(dtData) '20160606 6F防焊記錄異常 測試註解, 無效則刪除此行
            End If
        Else
            FileOutput.AppendToCsvFileTranspose(dtData)
        End If
    End Sub

    Private Sub ReplaceDateAndTimeToDataCsvTable(ByVal csvTable As DataTable)

        '日期
        csvTable.Rows(1).Item("Value") = Now.ToString("yyyy/MM/dd")
        'csvTable.Rows(1).Item("Value") = DateTime.Now.ToString("yyyy/MM/dd")
        '時間
        csvTable.Rows(2).Item("Value") = Now.ToString("HH:mm:ss")
        'csvTable.Rows(2).Item("Value") = DateTime.Now.ToString("HH:mm:ss")

    End Sub

    Private Sub CheckDataCsvExistsToIncreaseIndex(ByVal dtDataCsv As DataTable, ByVal myFileOutput As DataMationFileOutput)

        Dim DateRow As String = dtDataCsv.Rows(1).Item("Value")
        Dim FileName As String = DateRow.Replace("/", "") & ".csv"
        Dim FileFullPath As String = myFileOutput.OutputPath & "\" & FileName
        Dim CsvHeaderLine As String = Nothing

        ''2015/07/24 bokai
        For i = 0 To dtDataCsv.Rows.Count - 1
            CsvHeaderLine += dtDataCsv.Rows(i).Item("Content").ToString + ","
        Next
        CsvHeaderLine = CsvHeaderLine.Remove(CsvHeaderLine.Length - 1, 1)
        ''

        If IO.File.Exists(FileFullPath) = True Then
            dtDataCsv.Rows(0).Item("Value") = myFileOutput.LastIndex
        Else
            myFileOutput.CreateDataNewRecordFile(FileName, CsvHeaderLine)
            dtDataCsv.Rows(0).Item("Value") = myFileOutput.LastIndex
        End If

    End Sub
    Private Sub FillLotInformationToDataCsvTable_M1()
        M1dsDataCsv.Tables("tb1").Rows(3).Item("Value") = txt_M1_料號.Text
        M1dsDataCsv.Tables("tb1").Rows(4).Item("Value") = txt_M1_批號.Text
        M1dsDataCsv.Tables("tb1").Rows(5).Item("Value") = txt_M1_barcodeJobNo.Text
        M1dsDataCsv.Tables("tb1").Rows(6).Item("Value") = txt_M1_工號.Text
    End Sub

    Private Sub ClearLotInformationToDataCsvTable(ByVal csvTable As DataTable)
        csvTable.Rows(3).Item("Value") = ""
        csvTable.Rows(4).Item("Value") = ""
        csvTable.Rows(5).Item("Value") = ""
        csvTable.Rows(6).Item("Value") = ""

    End Sub

    Private Sub FillProcessInformationToDataCsv_M1(ByVal dataTable As DataTable, ByVal statusTable As DataTable)

        'Recipe No.
        dataTable.Rows(7).Item("Value") = M1recipeName

        For i = 0 To dataTable.Rows.Count - 1
            For n = 0 To statusTable.Rows.Count - 1
                If dataTable.Rows(i).Item("Content") = statusTable.Rows(n).Item("Content") Then
                    dataTable.Rows(i).Item("Value") = statusTable.Rows(n).Item("Value")

                    '2015/07/24
                    If dataTable.Rows(i).Item("Content") = "設備狀態(Status)" Then
                        '設備狀態(1=正常,2=待機,4=異常,8=維修 欣興定義)
                        If M1nowStatus = 2 Then
                            dataTable.Rows(i).Item("Value") = 1  '正常生產
                        ElseIf M1nowStatus = 3 Then
                            dataTable.Rows(i).Item("Value") = 4  '異常
                        Else
                            dataTable.Rows(i).Item("Value") = 2  '待機
                        End If
                    End If
                End If
            Next
        Next

    End Sub

    Private Function ReadCsvDataFromCsvTable(ByVal csvTable As DataTable) As String
        'Data寫入資料
        '寫入資料, 把從PLC讀取到的resultValue()字串陣列加上逗點轉成一條字串
        Dim dataToCsv As String = Nothing
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataToCsv += csvTable.Rows(dataCount).Item("Value") + ","
        Next

        'Dim allDataToCssv As String = dataTime + "," + clockTime + "," + txt_料號.Text + "," + txt_批號.Text + "," + txt_barcodeJobNo.Text + "," + txt_工號.Text + "," + selectRecipeID + "," + dataToCsv
        Dim allDataToCsv As String = dataToCsv.Remove(dataToCsv.Length - 1, 1)

        Return allDataToCsv

    End Function

    Private Function ReadCsvHeaderFromCsvTable(ByVal csvTable As DataTable) As String
        'CSV標頭
        Dim dataContent(csvTable.Rows.Count - 1) As String

        'dataContent(0) = Index
        'dataContent(1) = 日期(Date)
        'dataContent(2) = 時間(Time)
        ' .....
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataContent(dataCount) = csvTable.Rows(dataCount).Item("Content")
        Next

        Dim dataCsvHead As String = Nothing                                 'CSV標頭, 把從PLC讀取到的szDeviceName2()字串陣列加上逗點轉成一條字串
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataCsvHead += dataContent(dataCount) + ","
        Next

        ' dataCsvHead = Index,日期(Date),時間(Time),......,

        'Dim dataCsvHeadNewline As String = "日期(Date)," + "時間(Time)," + "料號(Part No.)," + "批號(Lot ID)," + "Job No. (or Quarter information)," + "工號(OP ID)," + "生產程式(Recipe No.)," + dataCsvHead + Environment.NewLine    'CSV標頭 + 寫入新一行, 避免寫入資料時, 第一筆資料和標頭合在第一行

        'CSV標頭 + 寫入新一行, 避免寫入資料時, 第一筆資料和標頭合在第一行
        Dim dataCsvHeadNewline As String = dataCsvHead.Remove(dataCsvHead.Length - 1, 1)

        'dataCsvHeadNewLine = Index,日期(Date),時間(Time),...... & NewLine
        Return dataCsvHeadNewline

    End Function

#End Region

    Private Sub M1nowTmpNowSection()

        Dim unused5 = myPLC_Mitsubishi_M1.ReadDeviceRandom(M1szDeviceNameStatus2, M1resultValueStatus2)

        'D4556: PC防呆機制,確認條件OK (1:可以啟動 2:不可啟動)
        Dim StartBakeAllowed As Short = M1resultValueStatus2(1)
        'D4558: 卡控判斷 (0:正常 1:啟動逾時 2:生產中異常中斷)
        Dim M1RunningStatus As Short = M1resultValueStatus2(3)
        'D4559: PC連線  (0：連線　1：未連線)
        Dim PCConnection As Short = M1resultValueStatus2(4)

        UpdateM1tmpAndSection()

        If M1nowStatus = 2 Then
            dv_M1_ProductionList.Enabled = False
            btn_M1_checkOK.Enabled = False
            btn_M1_EnforcingCheckout.Enabled = False
            btn_M1_AddDataToProductionList.Enabled = txt_M1_料號.Text = "gp"
        Else
            dv_M1_ProductionList.Enabled = True
            btn_M1_checkOK.Enabled = True
            btn_M1_EnforcingCheckout.Enabled = True
            btn_M1_AddDataToProductionList.Enabled = True
        End If


        If PCConnection = 1 Then

            SetM1StartBakeAllowed(StartBakeAllowed)

            CheckBakeRunningStatus(M1RunningStatus)

            ReSetM1RunningStatus(StartBakeAllowed, M1RunningStatus)

            'CheckM1SelectRecipeNumber(StartBakeAllowed)

        End If

        If M1nowStatus = 2 Then
            If M1IsEXE Then
                M1IsEXE = False
                ''ProcessStart 要多批
                For i = 0 To M1tmpRow.Count - 1
                    Dim unused4 = RecipeService_WS_Baking.StartProcess(M1tmpRow(i).Item("LotNo"), txt_M1_UID.Text, M1tmpRow(i).Item("CheckinMachineNo"),
                            M1machimeName + "_" + M1ReportCH, M1recipeName, M1RecipeEQstate(i), Now)
                Next

                AddTmpProduceToXML(M1dsTmpProduceData, M1dtTmpProduceData,
                                   My.Application.Info.DirectoryPath & "\M1\tmpProduceData.xml",
                                   M1tmpProducingTable)
                '2020/07/18群策孫婷婷要求移除
                'myTextLogger.Info("開始生產,更新資料庫")
                'InsertDataToDetailsAccess(txt_M1_批號.Text, M1EXEcurrProc, txt_M1_machineNo.Text, M1ReportCH, txt_M1_InputPiece.Text, "")
                'myTextLogger.Info(M1ReportCH & " InsertDataToDetailsAccess")
            End If

            If M1IsReStart = True And M1IsEXE = False Then
                M1IsReStart = False
                ResetTmpProduceFromXML(M1tmpProducingTable, M1dtTmpProduceData)

                If M1tmpProducingTable.Rows.Count > 0 Then
                    ReDim M1tmpRow(M1tmpProducingTable.Rows.Count - 1)
                    For i = 0 To M1tmpProducingTable.Rows.Count - 1
                        M1tmpRow(i) = M1tmpProducingTable.Rows(i)
                    Next
                End If
            End If
        Else
            If M1CanRemoveData Then
                M1CanRemoveData = False
                RemoveTmpProduceFromXML(M1dsTmpProduceData, M1dtTmpProduceData,
                                  My.Application.Info.DirectoryPath & "\M1\tmpProduceData.xml")
            End If
        End If

        Try
            If PCConnection = 1 And pEPL_State_CH1 = 0 Then
                pEPL_State_CH1 = 1
                Dim unused3 = myPLC_Mitsubishi_M1.SetDevice("M4559", 1)
                Dim unused2 = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), M1ReportCH, "S3", "EPL LoaderONLine")
            ElseIf PCConnection = 0 And pEPL_State_CH1 = 1 Then
                pEPL_State_CH1 = 0
                Dim unused1 = myPLC_Mitsubishi_M1.SetDevice("M4559", 0)
                Dim unused = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), M1ReportCH, "S4", "EPL LoaderOFFLine")
            End If

            Dim s As Short
            M1M6227 = myPLC_Mitsubishi_M1.GetDevice(M1CanWriteRecpie, s)
            If M1M6227 <> M1M6227old Or M1_TrigerWriteRecpie.Checked Then
                M1_TrigerWriteRecpie.Enabled = False
                M1_TrigerWriteRecpie.Checked = False
                myTextLogger.Info($"{M1CanWriteRecpie} = {M1M6227} {M1CanWriteRecpie}old = {M1M6227old}")
                M1M6227old = M1M6227
                If M1M6227 = 1 Then
                    myTextLogger.Info($"{M1CanWriteRecpie} = 1")
                    Dim LotIDshortArray(6) As Short
                    Dim UIDshortArray(4) As Short
                    'Dim w1 = myPLC_Mitsubishi_M1.ReadDeviceRandom(strArray, shortArray)
                    Dim w1 = myPLC_Mitsubishi_M1.ReadDeviceBlock(M1LotID1, LotIDshortArray.Length, LotIDshortArray)
                    Dim w2 = ASCIIfromShorts(LotIDshortArray).Trim()
                    Dim w3 = myPLC_Mitsubishi_M1.ReadDeviceBlock(M1UID, UIDshortArray.Length - 1, UIDshortArray)
                    Dim w4 = ASCIIfromShorts(UIDshortArray).Trim()

                    Dim unused321 = myPLC_Mitsubishi_M1.ReadDeviceBlock(M1LotID2, LotIDshortArray.Length, LotIDshortArray)
                    Dim w5 = ASCIIfromShorts(LotIDshortArray).Trim()
                    Dim unused322 = myPLC_Mitsubishi_M1.ReadDeviceBlock(M1LotID3, LotIDshortArray.Length, LotIDshortArray)
                    Dim w6 = ASCIIfromShorts(LotIDshortArray).Trim()
                    Dim unused323 = myPLC_Mitsubishi_M1.ReadDeviceBlock(M1LotID4, LotIDshortArray.Length, LotIDshortArray)
                    Dim w7 = ASCIIfromShorts(LotIDshortArray).Trim()
                    Dim unused324 = myPLC_Mitsubishi_M1.ReadDeviceBlock(M1LotID5, LotIDshortArray.Length, LotIDshortArray)
                    Dim w8 = ASCIIfromShorts(LotIDshortArray).Trim()

                    txt_M1_批號.Text = w2
                    txt_M1_工號.Text = w4

                    Dim recipeList As New List(Of String)
                    If w2.Length > 0 Then
                        recipeList.Add(w2)
                    End If

                    If w5.Length > 0 Then
                        recipeList.Add(w5)
                    End If

                    If w6.Length > 0 Then
                        recipeList.Add(w6)
                    End If

                    If w7.Length > 0 Then
                        recipeList.Add(w7)
                    End If

                    If w8.Length > 0 Then
                        recipeList.Add(w8)
                    End If

                    myTextLogger.Info($"定時Timer6 M1LotID {M1LotID1}={w2} M1UID {M1UID}={w4}")
                    myTextLogger.Info($"定時Timer6 M2LotID {M1LotID2}={w5}")
                    myTextLogger.Info($"定時Timer6 M3LotID {M1LotID3}={w6}")
                    myTextLogger.Info($"定時Timer6 M4LotID {M1LotID4}={w7}")
                    myTextLogger.Info($"定時Timer6 M5LotID {M1LotID5}={w8}")
                    '取得Recipe
                    Dim tmpFirstCurrPoc() As String = txt_M1_procCode.Text.Split("'")
                    Dim rtn_TypeName As String = Nothing
                    Dim RecipeSpec As String = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(w2,
                                                    0, tmpFirstCurrPoc(1),
                                                    dtMachineSetting.Rows(0).Item("MachineNo"), M1machimeName + "_" + M1ReportCH, False,
                                                    w4, "PWD") '群策層別強制0 M1tmpRow(i).Item("LotNo").Remove(0, 14)

                    myTextLogger.Info(RecipeSpec)
                    'tmpRecipeAry = Nothing
                    Dim tmpRecipeAry As String() = RecipeSpec.Split(",")
                    rtn_TypeName = tmpRecipeAry(3)
                    'M1RecipeEQstate(i) = tmpRecipeAry(7)
                    M1recipeName = tmpRecipeAry(9)
                    myTextLogger.Info($"定時Timer7 recipeName={M1recipeName}")
                    isByPassM1 = tmpRecipeAry(1) <> "False"

                    For i = 0 To recipeList.Count - 1
                        Dim RecipeSpec2345 As String = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(recipeList(i),
                                                    0, tmpFirstCurrPoc(1),
                                                    dtMachineSetting.Rows(0).Item("MachineNo"), M1machimeName + "_" + M1ReportCH, False,
                                                    w4, "PWD")
                        Dim Spec2345 As String() = RecipeSpec2345.Split(",")

                        If Spec2345(9) <> M1recipeName Then
                            myTextLogger.Info($"定時Timer71 recipeName={M1recipeName} <> {Spec2345(9)} Lot:{recipeList(i)}")
                            lab_M1_CheckInResult.Text = $"配方比對異常:{M1recipeName} <> {Spec2345(9)} Lot:{recipeList(i)}"
                            Exit Sub
                        End If

                        Threading.SpinWait.SpinUntil(Function() False, 500)
                    Next

                    Dim errorMessage = tmpRecipeAry(6)
                    If errorMessage <> "" Then
                        Dim unused17 = MsgBox("網頁服務器訊息:" & tmpRecipeAry(6) & vbCrLf & "網頁服務器訊息:" & tmpRecipeAry(6), 16, "警告_Webservice")
                        lab_M1_CheckInResult.Text = "網頁服務器訊息:" & errorMessage
                        Panel_M1_Auth.Visible = False
                        myTextLogger.Info("Webservice:" & errorMessage)
                        Exit Sub
                    End If

                    myTextLogger.Info("定時Timer8")
                    M1dtRecipe = GetRecipeTable(tmpRecipeAry)
                    'If Not M1CheckRecipe(M1tmpRow(i), i, tmpRecipeAry, isVisualLotM1) Then
                    '    Panel_M1_Auth.Visible = False
                    '    Exit Sub
                    'End If
                    myTextLogger.Info("定時Timer9")
                    'M1SetRecipe2(isVisualLot(w2), myPLC_Mitsubishi_M1)
                    TmpRpIndex = CompareRpBeforeCheckin(M1recipeName, M1dtRecipe, myPLC_Mitsubishi_M1)
                    If TmpRpIndex <> -1 Then
                        RecordRecipeToLogfile(M1dtRecipe)
                        If SetRecipe_SZ(M1recipeName, M1dtRecipe, M1nowTmp, myPLC_Mitsubishi_M1) Then
                            M1SetLabelValue(isVisualLotM1)
                            'Dim unused7 = MessageBox.Show("配方比對完成,可以啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            'Dim unused6 = MessageBox.Show("配方比對有誤,無法啟動烤箱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            'Panel_M1_Auth.Visible = False
                            'Exit Sub
                        End If
                        M1IsReStart = False
                        M1IsEXE = True
                        myTextLogger.Info("定時Timer10")
                        For i = 0 To recipeList.Count - 1
                            DoCheckin(w4, "", recipeList(i), txt_M1_machineNo.Text, dtFormName.Rows(0).Item("SetName"), M1ReportCH, M1ProcName, txt_M1_procCode.Text)
                            Threading.SpinWait.SpinUntil(Function() False, 500)
                        Next
                    Else
                        myTextLogger.Info("配方比對有錯誤")
                    End If

                    myTextLogger.Info("定時Timer11")
                Else
                    Dim unused = myPLC_Mitsubishi_M1.SetDevice(M1PcSetAutoRun, 0) '烤箱程式啟動訊號
                End If
                M1_TrigerWriteRecpie.Enabled = True
            End If
        Catch ex As Exception
            myTextLogger.Info("定時Timer13")
            myTextLogger.Info(ex.Message)
            myTextLogger.Info(ex.StackTrace)
        End Try
    End Sub

    Private Sub UpdateM1tmpAndSection()

        Dim M1nowSection As Short
        M1nowTmp = M1resultValueStatus2(6) * TemperatureMagnify
        M1nowSection = M1resultValueStatus2(7)
        M1nowStatus = M1resultValueStatus2(0) '上炉是D28  下炉是D1028 0是手动，1是自动，2是自动启动，3是异常，4是保养
        lab_M1_nowTmpNowSection.Text = "目前溫度: " + M1nowTmp.ToString + "  目前段數: " + M1nowSection.ToString + " 使用段數: " + M1useSection.ToString

    End Sub
    Private Sub SetM1StartBakeAllowed(ByVal StartBakeAllowed As Short)

        'D4557: PLC程式結束0→1
        Dim PLCEndingbyPorgram As Short = M1resultValueStatus2(2)

        Try
            M1_M718 = Get_DM_Value(myPLC_Mitsubishi_M1, "M718")
            M1_M719 = Get_DM_Value(myPLC_Mitsubishi_M1, "M719")
            M1_M208 = Get_DM_Value(myPLC_Mitsubishi_M1, "M208")

            If M1_M719 = 1 Then
                myTextLogger.Info("M1 M719 ON." & "D4556=" & StartBakeAllowed)
            End If

            If M1_M718 = 1 Then
                myTextLogger.Info("M1 M718 ON." & "D4556=" & StartBakeAllowed)
            End If

            Dim M1_D4565 As Integer = Get_DM_Value(myPLC_Mitsubishi_M1, PlcSelected)
            If StartBakeAllowed = 1 Then
                If M1_D4565 = 1 Then
                    InitD700List()
                    Dim i = CompareD700(M1dtRecipe, myPLC_Mitsubishi_M1, D700RpList)
                    If i = 0 Then
                        Dim unused4 = WaitAutoRun(myPLC_Mitsubishi_M1) '自動啟動烤箱
                    Else
                        Dim unused3 = MessageBox.Show("機台配方與設定不符, 請檢查." & vbCrLf & "Recipe verify exception.", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End If

        Catch ex As Exception
            myTextLogger.Info(ex.ToString)
        End Try

        If (M1_M718 = 1 And StartBakeAllowed = 1) OrElse (PLCEndingbyPorgram = 1 And StartBakeAllowed = 1) OrElse M1_M719 = 1 Then
            Dim unused2 = myPLC_Mitsubishi_M1.SetDevice("D4556", 2) 'PLC防呆1→2
            Dim unused1 = myPLC_Mitsubishi_M1.SetDevice("M7500", 1) '烤箱程式結束訊號Flag
            myTextLogger.Info("M1 FINISH M7500 ON.")
            'RecipeService_WS_Baking.EndProcess(txt_M1_machineNo.Text, M1ReportCH)
            Dim EndProcessLot As String

            Try
                If M1tmpRow.Count > 0 Then
                    For i = 0 To M1tmpRow.Count - 1
                        EndProcessLot = Nothing
                        EndProcessLot = RecipeService_WS_Baking.EndProcessLot(M1tmpRow(i).Item("CheckinMachineNo"), M1machimeName + "_" + M1ReportCH, M1tmpRow(i).Item("LotNo"), Now)
                        myTextLogger.Info(EndProcessLot & " EndProcessLot 生產結束")

                        If isVisualLot(M1tmpRow(i).Item("LotNo")) Then
                            lab_M1_CheckInResult.Text = "虛擬批完成/Visual Lot Finish."
                            M1tmpProducingTable.Rows(i).Delete()
                            M1tmpProducingTable.AcceptChanges()
                            Exit For
                        Else
                            '2020/07/18群策孫婷婷要求移除
                            'ConnectToDB()
                            'ConnectToDetailDB()
                            'lab_M1_CheckInResult.Text = AutoCheckoutWhenProcessEnd(dtProducingDB, M1tmpProducingTable, txt_M1_procCode.Text, M1ReportCH, M1ProcName, txt_M1_machineNo.Text)
                            lab_M1_CheckInResult.Text =
                                AutoCheckoutWhenProcessEnd(M1tmpProducingTable,
                                txt_M1_procCode.Text, M1ReportCH, M1ProcName, txt_M1_machineNo.Text)

                            Dim unused = myPLC_Mitsubishi_M1.SetDevice("M7500", 0)
                            myTextLogger.Info("M1 FINISH M7500 OFF.")
                        End If
                    Next
                Else
                    myTextLogger.Info("M1 No Data When Process End.")
                End If
            Catch ex As Exception
                myTextLogger.Info(ex.ToString)
            End Try

            M1CheckProcessEnd = True
            myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & lab_M1_CheckInResult.Text)
        End If

        If M1CheckProcessEnd Then
            'Refresh()
            'myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & "M1CheckProcessEnd")
            M1CheckProcessEnd = False
        End If

    End Sub
    Private Sub ReSetM1RunningStatus(ByVal StartBakeAllowed As Short, ByVal MachineStatus As Short)

        If StartBakeAllowed <> 1 Then 'Default 2
            'If M1_D4557 <> 0 Then
            '    myPLC_Mitsubishi_M1.SetDevice("D4557", 0) 'D4557歸零,PLC做 2014/12/01
            'End If

            If MachineStatus <> 0 Then
                Dim unused = myPLC_Mitsubishi_M1.SetDevice("D4558", 0) 'D4558歸零

            End If

        End If

    End Sub
    Private Sub CheckBakeRunningStatus(ByVal MachineStatus As Short)
        If MachineStatus = 1 Then '機台逾時啟動
            'RecipeService_WS_Baking.EndProcess(txt_M1_machineNo.Text, M1ReportCH)
            If M1tmpRow.Count > 0 Then
                For i = 0 To M1tmpRow.Count - 1
                    Dim unused3 = RecipeService_WS_Baking.EndProcessLot(M1tmpRow(i).Item("CheckinMachineNo"), M1machimeName + "_" + M1ReportCH, M1tmpRow(i).Item("LotNo"), Now)
                Next
            End If
            myTextLogger.Info(txt_M1_machineNo.Text & M1ReportCH & " EndProcess 機台逾時啟動")
            Dim unused2 = myPLC_Mitsubishi_M1.SetDevice("D4556", 2) 'PLC防呆1→2        
        ElseIf MachineStatus = 2 AndAlso M1_M208 = 0 Then '生產結束前異常中斷
            'RecipeService_WS_Baking.EndProcess(txt_M1_machineNo.Text, M1ReportCH)
            If M1tmpRow.Count > 0 Then
                For i = 0 To M1tmpRow.Count - 1
                    Dim unused1 = RecipeService_WS_Baking.EndProcessLot(M1tmpRow(i).Item("CheckinMachineNo"), M1machimeName + "_" + M1ReportCH, M1tmpRow(i).Item("LotNo"), Now)
                Next
            End If
            myTextLogger.Info(txt_M1_machineNo.Text & M1ReportCH & " EndProcess 生產結束前異常中斷" & txt_M1_批號.Text)
            Dim unused = myPLC_Mitsubishi_M1.SetDevice("D4556", 2) 'PLC防呆1→2           
        End If
    End Sub
    Private Sub CheckM1SelectRecipeNumber(ByVal StartBakeAllowed As Short)

        M1SelectRecipeNumber = M1resultValueStatus2(5)

        '改由btn_M1_checkOK_Click取代
        If StartBakeAllowed = 1 And isByPassM1 = False And M1SelectRecipeNumber <> 1 Then
            Dim unused1 = myPLC_Mitsubishi_M1.SetDevice("D4556", 2) 'PLC防呆1→2
            Dim unused = MsgBox("機台使用程式被修改,請改回程式1." & vbCrLf & "Please set to recipe 1.", 16, "警告")
        End If

    End Sub

#End Region

#Region "M2 Data"
    Private Sub M2ReadDeviceRandom()
        'Data
        ReadM2DataTableToShowDataView()

        'Event
        ReadM2EventTableToShowEvnetView()

        'Alarm
        UpdateM2AlarmTableValueFormPLC()

        'Status
        UpdateM2StatusTableValueFormPLC()

    End Sub

    Private Sub ReadM2DataTableToShowDataView()

        Dim M2xmlPathDataCsv As String = "M2\DataCsv.xml"
        '清除dataset, 避免被上一次讀取影響
        M2dsDataCsv.Clear()
        Dim unused = M2dsDataCsv.ReadXml(M2xmlPathDataCsv)
        Dim dtDataCsv As DataTable = M2dsDataCsv.Tables("tb1")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M2)

        ReadCsvTableByPLC.UpdateTable(dtDataCsv)

        gv_M2_showData.DataSource = M2dsDataCsv.Tables("tb1")

    End Sub

    Private Sub ReadM2EventTableToShowEvnetView()

        Dim M2xmlPathEventCsv As String = "M2\EventCsv.xml"
        '清除dataset, 避免被上一次讀取影響
        M2dsEventCsv.Clear()
        Dim unused = M2dsEventCsv.ReadXml(M2xmlPathEventCsv)

        Dim dtEventCsv As DataTable = M2dsEventCsv.Tables("tb1")

        gv_M2_showEvent.DataSource = M2dsEventCsv.Tables("tb1")

    End Sub

    Private Sub UpdateM2AlarmTableValueFormPLC()
        Dim M2xmlPathAlarmCsv As String = "M2\AlarmTableSample.xml"
        '清除dataset, 避免被上一次讀取影響
        M2dsAlarmCsv.Clear()
        Dim unused = M2dsAlarmCsv.ReadXml(M2xmlPathAlarmCsv)

        Dim dtAlarmCsv As DataTable = M2dsAlarmCsv.Tables("AlarmTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M2)
        ReDim M2AlarmOldStatus(M2dsAlarmCsv.Tables(0).Rows.Count - 1)

        ReadCsvTableByPLC.UpdateTable(dtAlarmCsv)

    End Sub
    Private Sub UpdateM2StatusTableValueFormPLC()
        Dim M2xmlPathStatusCsv As String = "M2\StatusSample.xml"
        '清除dataset, 避免被上一次讀取影響
        M2dsStatusCsv.Clear()
        Dim unused = M2dsStatusCsv.ReadXml(M2xmlPathStatusCsv)
        Dim dtStatusCsv As DataTable = M2dsStatusCsv.Tables("StatusTable")


        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M2)

        ReadCsvTableByPLC.UpdateTable(dtStatusCsv)


    End Sub

    Public Sub M2MornitorData()
        'Data
        UpdateM2MornitorbyDataCsv()
        'Status
        UpdateM2MornitorbyStatusCsv()

    End Sub

    Private Sub UpdateM2MornitorbyDataCsv()
        Dim dtDataCsv As DataTable = M2dsDataCsv.Tables("tb1")
        ''Data
        Dim M2szDeviceNameData As String()

        Dim unused1 As String()
        ReDim unused1(dtDataCsv.Rows.Count - 1)

        M2szDeviceNameData = GetDeviceNameFromCsvTable(dtDataCsv)

        Dim M2resultValueData As Short()
        'PLC_MITSUBISHI_ReadDeviceRandom
        ReDim M2resultValueData(M2szDeviceNameData.Count - 1)
        Dim unused = myPLC_Mitsubishi_M2.ReadDeviceRandom(M2szDeviceNameData, M2resultValueData)
    End Sub
    Private Sub UpdateM2MornitorbyStatusCsv()
        ''Status
        Dim dtStatusCsv As DataTable = M2dsStatusCsv.Tables("StatusTable")
        'ReDim M2szDeviceNameStatus(dtStatusCsv.Rows.Count - 1)

        'M2szDeviceNameStatus = GetDeviceNameFromCsvTable(dtStatusCsv)

        ''PLC_MITSUBISHI_ReadDeviceRandom
        'ReDim M2resultValueStatus(M2szDeviceNameStatus.Count - 1)
        'myPLC_Mitsubishi_M2.ReadDeviceRandom(M2szDeviceNameStatus, M2resultValueStatus)

        'For i = 0 To dtStatusCsv.Rows.Count - 1
        '    dtStatusCsv.Rows(i).Item("Value") = M2resultValueStatus(i)
        'Next

        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M2)

        ReadCsvTableByPLC.UpdateTable(dtStatusCsv)

    End Sub

#Region "M2writeDataCsv"

    Private Sub M2writeDataCsv()

        Dim dtDataCsv As DataTable = M2dsDataCsv.Tables("tb1")
        Dim dtStatusCsv As DataTable = M2dsStatusCsv.Tables(0)
        Dim ProducingSW As Boolean

        If M2nowStatus = 5 Or M2nowStatus = 7 Then
            FillLotInformationToDataCsvTable_M2()
            ProducingSW = True
        Else
            ClearLotInformationToDataCsvTable(dtDataCsv)
            ProducingSW = False
        End If

        FillProcessInformationToDataCsv_M2(dtDataCsv, dtStatusCsv)
        ReplaceDateAndTimeToDataCsvTable(dtDataCsv)
        CheckDataCsvExistsToIncreaseIndex(dtDataCsv, myFileOutput_M2)
        'myFileOutput_M2.AppendToCsvFileTranspose(dtDataCsv)
        SingleOrMultiOutputCsv(myFileOutput_M2, dtDataCsv, M2tmpRow, ProducingSW)

    End Sub

    Private Sub FillLotInformationToDataCsvTable_M2()
        M2dsDataCsv.Tables("tb1").Rows(3).Item("Value") = txt_M2_料號.Text
        M2dsDataCsv.Tables("tb1").Rows(4).Item("Value") = txt_M2_批號.Text
        M2dsDataCsv.Tables("tb1").Rows(5).Item("Value") = txt_M2_barcodeJobNo.Text
        M2dsDataCsv.Tables("tb1").Rows(6).Item("Value") = txt_M2_工號.Text
    End Sub

    Private Sub ClearLotInformationToDataCsvTable_M2()

        M2dsDataCsv.Tables("tb1").Rows(3).Item("Value") = ""
        M2dsDataCsv.Tables("tb1").Rows(4).Item("Value") = ""
        M2dsDataCsv.Tables("tb1").Rows(5).Item("Value") = ""
        M2dsDataCsv.Tables("tb1").Rows(6).Item("Value") = ""

    End Sub

    Private Sub FillProcessInformationToDataCsv_M2(ByVal dataTable As DataTable, ByVal statusTable As DataTable)

        'Recipe No.
        dataTable.Rows(7).Item("Value") = M2recipeName

        For i = 0 To dataTable.Rows.Count - 1
            For n = 0 To statusTable.Rows.Count - 1
                If dataTable.Rows(i).Item("Content") = statusTable.Rows(n).Item("Content") Then
                    dataTable.Rows(i).Item("Value") = statusTable.Rows(n).Item("Value")

                    '2015/07/24
                    If dataTable.Rows(i).Item("Content") = "設備狀態(Status)" Then
                        '設備狀態(1=正常,2=待機,4=異常,8=維修 欣興定義)
                        If M2nowStatus = 5 Then
                            dataTable.Rows(i).Item("Value") = 1  '正常生產
                        ElseIf M2nowStatus = 7 Then
                            dataTable.Rows(i).Item("Value") = 4  '異常
                        Else
                            dataTable.Rows(i).Item("Value") = 2  '待機
                        End If
                    End If
                End If
            Next
        Next

    End Sub

#End Region

    Private Sub M2nowTmpNowSection()

        Dim unused15 = myPLC_Mitsubishi_M2.ReadDeviceRandom(M2szDeviceNameStatus2, M2resultValueStatus2)
        M2nowTmp = M2resultValueStatus2(6) * TemperatureMagnify
        M2nowSection = M2resultValueStatus2(7)
        M2nowStatus = M2resultValueStatus2(0)
        lab_M2_nowTmpNowSection.Text = "目前溫度: " + M2nowTmp.ToString + "  目前段數: " + M2nowSection.ToString + " 使用段數: " + M2useSection.ToString

        M2_D4556 = M2resultValueStatus2(1)
        M2_D4557 = M2resultValueStatus2(2)
        M2_D4558 = M2resultValueStatus2(3)
        M2_D4559 = M2resultValueStatus2(4)
        M2_D531 = M2resultValueStatus2(5)

        Try
            M2_M718 = Get_DM_Value(myPLC_Mitsubishi_M2, "M718")
            M2_M719 = Get_DM_Value(myPLC_Mitsubishi_M2, "M719")
            M2_M208 = Get_DM_Value(myPLC_Mitsubishi_M2, "M208")

            If M2_M719 = 1 Then
                myTextLogger.Info("M2 M719 ON." & "D4556=" & M2_D4556)
            End If

            If M2_M718 = 1 Then
                myTextLogger.Info("M2 M718 ON." & "D4556=" & M2_D4556)
            End If

            Dim M2_D4565 As Integer = Get_DM_Value(myPLC_Mitsubishi_M2, PlcSelected)
            If M2_D4556 = 1 Then
                If M2_D4565 = 1 Then
                    InitD700List()
                    Dim i = CompareD700(M2dtRecipe, myPLC_Mitsubishi_M2, D700RpList)
                    If i = 0 Then
                        Dim unused14 = WaitAutoRun(myPLC_Mitsubishi_M2) '自動啟動烤箱
                    Else
                        Dim unused13 = MessageBox.Show("機台配方與設定不符, 請檢查." & vbCrLf & "Recipe verify exception.", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End If

        Catch ex As Exception
            myTextLogger.Info(ex.ToString)
        End Try

        If M2nowStatus = 5 Then
            dv_M2_ProductionList.Enabled = False
            btn_M2_checkOK.Enabled = False
            btn_M2_EnforcingCheckout.Enabled = False
            btn_M2_AddDataToProductionList.Enabled = txt_M2_料號.Text = "gp"
        Else
            dv_M2_ProductionList.Enabled = True
            btn_M2_checkOK.Enabled = True
            btn_M2_EnforcingCheckout.Enabled = True
            btn_M2_AddDataToProductionList.Enabled = True
        End If

        If M2_D4559 = 1 Then
            'PLC卡控
            If (M2_M718 = 1 And M2_D4556 = 1) OrElse (M2_D4557 = 1 And M2_D4556 = 1) OrElse M2_M719 = 1 Then
                Dim unused12 = myPLC_Mitsubishi_M2.SetDevice("D4556", 2) 'PLC防呆1→2
                M2_D4556 = 2
                Dim unused11 = myPLC_Mitsubishi_M2.SetDevice("M7500", 1) '烤箱程式結束訊號Flag
                myTextLogger.Info("M2 FINISH M7500 ON.")
                'RecipeService_WS_Baking.EndProcess(txt_M2_machineNo.Text, M2ReportCH)
                Dim EndProcessLot As String

                Try
                    If M2tmpRow.Count > 0 Then
                        For i = 0 To M2tmpRow.Count - 1
                            EndProcessLot = Nothing
                            EndProcessLot = RecipeService_WS_Baking.EndProcessLot(M2tmpRow(i).Item("CheckinMachineNo"), M2machimeName + "_" + M2ReportCH, M2tmpRow(i).Item("LotNo"), Now)
                            myTextLogger.Info(EndProcessLot & " EndProcessLot 生產結束")

                            If isVisualLot(M2tmpRow(i).Item("LotNo")) Then
                                lab_M2_CheckInResult.Text = "虛擬批完成/Visual Lot Finish."
                                M2tmpProducingTable.Rows(i).Delete()
                                M2tmpProducingTable.AcceptChanges()
                                Exit For
                            Else
                                '2020/07/18群策孫婷婷要求移除
                                'ConnectToDB()
                                'ConnectToDetailDB()
                                'lab_M2_CheckInResult.Text = AutoCheckoutWhenProcessEnd(dtProducingDB, M2tmpProducingTable, txt_M2_procCode.Text, M2ReportCH, M2ProcName, txt_M2_machineNo.Text)
                                lab_M2_CheckInResult.Text =
                                AutoCheckoutWhenProcessEnd(M2tmpProducingTable,
                                txt_M2_procCode.Text, M2ReportCH, M2ProcName, txt_M2_machineNo.Text)

                                Dim unused10 = myPLC_Mitsubishi_M2.SetDevice("M7500", 0)
                                myTextLogger.Info("M2 FINISH M7500 OFF.")
                            End If
                        Next
                    Else
                        myTextLogger.Info("M2 No Data When Process End.")
                    End If
                Catch ex As Exception
                    myTextLogger.Info(ex.ToString)
                End Try

                M2CheckProcessEnd = True
                myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & lab_M2_CheckInResult.Text)
            End If

            If M2CheckProcessEnd Then
                'Refresh()
                'myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & "M2CheckProcessEnd")
                M2CheckProcessEnd = False
            End If

            If M2_D4558 = 1 Then '機台逾時啟動
                'RecipeService_WS_Baking.EndProcess(txt_M2_machineNo.Text, M2ReportCH)
                If M2tmpRow.Count > 0 Then
                    For i = 0 To M2tmpRow.Count - 1
                        Dim unused9 = RecipeService_WS_Baking.EndProcessLot(M2tmpRow(i).Item("CheckinMachineNo"), M2machimeName + "_" + M2ReportCH, M2tmpRow(i).Item("LotNo"), Now)
                    Next
                End If
                myTextLogger.Info(txt_M2_machineNo.Text & M2ReportCH & " EndProcess 機台逾時啟動")
                Dim unused8 = myPLC_Mitsubishi_M2.SetDevice("D4556", 2) 'PLC防呆1→2
            ElseIf M2_D4558 = 2 AndAlso M2_M208 = 0 Then '生產結束前異常中斷
                'RecipeService_WS_Baking.EndProcess(txt_M2_machineNo.Text, M2ReportCH)
                If M2tmpRow.Count > 0 Then
                    For i = 0 To M2tmpRow.Count - 1
                        Dim unused7 = RecipeService_WS_Baking.EndProcessLot(M2tmpRow(i).Item("CheckinMachineNo"), M2machimeName + "_" + M2ReportCH, M2tmpRow(i).Item("LotNo"), Now)
                    Next
                End If
                myTextLogger.Info(txt_M2_machineNo.Text & M2ReportCH & " EndProcess 生產結束前異常中斷" & txt_M2_批號.Text)
                Dim unused6 = myPLC_Mitsubishi_M2.SetDevice("D4556", 2) 'PLC防呆1→2             
            End If

            If M2_D4556 <> 1 Then 'Default 2
                'If M2_D4557 <> 0 Then
                '    myPLC_Mitsubishi_M2.SetDevice("D4557", 0) 'D4557歸零,PLC做 2014/12/01
                'End If

                If M2_D4558 <> 0 Then
                    Dim unused5 = myPLC_Mitsubishi_M2.SetDevice("D4558", 0) 'D4558歸零
                End If
            End If

            '改由btn_M2_checkOK_Click取代
            'If M2_D4556 = 1 And txt_M2_料號.Text <> "dummy" And M2_D531 <> 1 Then
            '    myPLC_Mitsubishi_M2.SetDevice("D4556", 2) 'PLC防呆1→2
            '    MsgBox("機台使用程式被修改,請改回程式1." & vbCrLf & "Please set to recipe 1.", 16, "警告")
            'End If
        End If

        If M2nowStatus = 5 Then
            If M2IsEXE Then
                M2IsEXE = False

                For i = 0 To M2tmpRow.Count - 1
                    Dim unused4 = RecipeService_WS_Baking.StartProcess(M2tmpRow(i).Item("LotNo"), txt_M2_UID.Text, M2tmpRow(i).Item("CheckinMachineNo"),
                            M2machimeName + "_" + M2ReportCH, M2recipeName, M2RecipeEQstate(i), Now)
                Next

                AddTmpProduceToXML(M2dsTmpProduceData, M2dtTmpProduceData,
                                   My.Application.Info.DirectoryPath & "\M2\tmpProduceData.xml",
                                   M2tmpProducingTable)
                '2020/07/18群策孫婷婷要求移除
                'myTextLogger.Info("開始生產,更新資料庫")
                'InsertDataToDetailsAccess(txt_M2_批號.Text, M2EXEcurrProc, txt_M2_machineNo.Text, M2ReportCH, txt_M2_InputPiece.Text, "")
                'myTextLogger.Info(M2ReportCH & " InsertDataToDetailsAccess")
            End If

            If M2IsReStart = True And M2IsEXE = False Then
                M2IsReStart = False
                ResetTmpProduceFromXML(M2tmpProducingTable, M2dtTmpProduceData)

                If M2tmpProducingTable.Rows.Count > 0 Then
                    ReDim M2tmpRow(M2tmpProducingTable.Rows.Count - 1)
                    For i = 0 To M2tmpProducingTable.Rows.Count - 1
                        M2tmpRow(i) = M2tmpProducingTable.Rows(i)
                    Next
                End If
            End If
        Else
            If M2CanRemoveData Then
                M2CanRemoveData = False
                RemoveTmpProduceFromXML(M2dsTmpProduceData, M2dtTmpProduceData,
                                  My.Application.Info.DirectoryPath & "\M2\tmpProduceData.xml")
            End If
        End If

        Try
            If M2_D4559 = 1 And pEPL_State_CH2 = 0 Then
                pEPL_State_CH2 = 1
                Dim unused3 = myPLC_Mitsubishi_M2.SetDevice("M4559", 1)
                Dim unused2 = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), M2ReportCH, "S3", "EPL LoaderONLine")
            ElseIf M2_D4559 = 0 And pEPL_State_CH2 = 1 Then
                pEPL_State_CH2 = 0
                Dim unused1 = myPLC_Mitsubishi_M2.SetDevice("M4559", 0)
                Dim unused = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), M2ReportCH, "S4", "EPL LoaderOFFLine")
            End If
        Catch ex As Exception

        End Try

    End Sub

#End Region

#Region "M3 Data"
    Private Sub M3ReadDeviceRandom()
        'Data
        ReadM3DataTableToShowDataView()

        'Event
        ReadM3EvnetTableToShowEventView()

        'Alarm
        UpdateM3AlarmTableValueFormPLC()

        'Status
        UpdateM3StatusTableValueFormPLC()


    End Sub

    Private Sub ReadM3DataTableToShowDataView()

        Dim M3xmlPathDataCsv As String = "M3\DataCsv.xml"
        '清除dataset, 避免被上一次讀取影響
        M3dsDataCsv.Clear()
        Dim unused = M3dsDataCsv.ReadXml(M3xmlPathDataCsv)
        Dim dtDataCsv As DataTable = M3dsDataCsv.Tables("tb1")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M3)

        ReadCsvTableByPLC.UpdateTable(dtDataCsv)

        gv_M3_showData.DataSource = M3dsDataCsv.Tables("tb1")

    End Sub

    Private Sub ReadM3EvnetTableToShowEventView()

        Dim M3xmlPathEventCsv As String = "M3\EventCsv.xml"
        '清除dataset, 避免被上一次讀取影響
        M3dsEventCsv.Clear()
        Dim unused = M3dsEventCsv.ReadXml(M3xmlPathEventCsv)

        Dim dtEventCsv As DataTable = M3dsEventCsv.Tables("tb1")

        gv_M3_showEvent.DataSource = M3dsEventCsv.Tables("tb1")

    End Sub

    Private Sub UpdateM3AlarmTableValueFormPLC()
        Dim M3xmlPathAlarmCsv As String = "M3\AlarmTableSample.xml"
        '清除dataset, 避免被上一次讀取影響
        M3dsAlarmCsv.Clear()
        Dim unused = M3dsAlarmCsv.ReadXml(M3xmlPathAlarmCsv)

        Dim dtAlarmCsv As DataTable = M3dsAlarmCsv.Tables("AlarmTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M3)
        ReDim M3AlarmOldStatus(M3dsAlarmCsv.Tables(0).Rows.Count - 1)

        ReadCsvTableByPLC.UpdateTable(dtAlarmCsv)


    End Sub

    Private Sub UpdateM3StatusTableValueFormPLC()

        Dim M3xmlPathStatusCsv As String = "M3\StatusSample.xml"
        '清除dataset, 避免被上一次讀取影響
        M3dsStatusCsv.Clear()
        Dim unused = M3dsStatusCsv.ReadXml(M3xmlPathStatusCsv)

        Dim dtStatusCsv As DataTable = M3dsStatusCsv.Tables("StatusTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M3)

        ReadCsvTableByPLC.UpdateTable(dtStatusCsv)

    End Sub

    Public Sub M3MornitorData()

        'Data
        UpdateM3MornitorbyDataCsv()
        'Status
        UpdateM3MornitorbyStatusCsv()

    End Sub
    Private Sub UpdateM3MornitorbyDataCsv()
        Dim dtDataCsv As DataTable = M3dsDataCsv.Tables("tb1")
        Dim M3szDeviceNameData As String()

        Dim unused1 As String()
        ReDim unused1(dtDataCsv.Rows.Count - 1)

        '先取得DeviceName--> Column(0)的值, 放到szDeviceName2陣列裡, 取每個Row的Colume(0)的值, 因為無法直接取得一整欄Column值
        M3szDeviceNameData = GetDeviceNameFromCsvTable(dtDataCsv)

        Dim M3resultValueData As Short()
        'PLC_MITSUBISHI_ReadDeviceRandom
        ReDim M3resultValueData(M3szDeviceNameData.Count - 1)
        Dim unused = myPLC_Mitsubishi_M3.ReadDeviceRandom(M3szDeviceNameData, M3resultValueData)

    End Sub
    Private Sub UpdateM3MornitorbyStatusCsv()
        'Status
        Dim dtStatusCsv As DataTable = M3dsStatusCsv.Tables("StatusTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M3)

        ReadCsvTableByPLC.UpdateTable(dtStatusCsv)

    End Sub

    Private Sub M3writeDataCsv()

        Dim dtDataCsv As DataTable = M3dsDataCsv.Tables("tb1")
        Dim dtStatusCsv As DataTable = M3dsStatusCsv.Tables(0)
        Dim ProducingSW As Boolean

        If M3nowStatus = 5 Or M3nowStatus = 7 Then
            FillLotInformationToDataCsvTable_M3()
            ProducingSW = True
        Else
            ClearLotInformationToDataCsvTable(dtDataCsv)
            ProducingSW = False
        End If

        FillProcessInformationToDataCsv_M3(dtDataCsv, dtStatusCsv)
        ReplaceDateAndTimeToDataCsvTable(dtDataCsv)
        CheckDataCsvExistsToIncreaseIndex(dtDataCsv, myFileOutput_M3)
        'myFileOutput_M3.AppendToCsvFileTranspose(dtDataCsv)
        SingleOrMultiOutputCsv(myFileOutput_M3, dtDataCsv, M3tmpRow, ProducingSW)

    End Sub

    Private Sub FillLotInformationToDataCsvTable_M3()
        M3dsDataCsv.Tables("tb1").Rows(3).Item("Value") = txt_M3_料號.Text
        M3dsDataCsv.Tables("tb1").Rows(4).Item("Value") = txt_M3_批號.Text
        M3dsDataCsv.Tables("tb1").Rows(5).Item("Value") = txt_M3_barcodeJobNo.Text
        M3dsDataCsv.Tables("tb1").Rows(6).Item("Value") = txt_M3_工號.Text
    End Sub

    Private Sub ClearLotInformationToDataCsvTable_3()
        M3dsDataCsv.Tables("tb1").Rows(3).Item("Value") = ""
        M3dsDataCsv.Tables("tb1").Rows(4).Item("Value") = ""
        M3dsDataCsv.Tables("tb1").Rows(5).Item("Value") = ""
        M3dsDataCsv.Tables("tb1").Rows(6).Item("Value") = ""
    End Sub

    Private Sub FillProcessInformationToDataCsv_M3(ByVal dataTable As DataTable, ByVal statusTable As DataTable)
        'Recipe No.
        dataTable.Rows(7).Item("Value") = M3recipeName

        For i = 0 To dataTable.Rows.Count - 1
            For n = 0 To statusTable.Rows.Count - 1
                If dataTable.Rows(i).Item("Content") = statusTable.Rows(n).Item("Content") Then
                    dataTable.Rows(i).Item("Value") = statusTable.Rows(n).Item("Value")

                    '2015/07/24
                    If dataTable.Rows(i).Item("Content") = "設備狀態(Status)" Then
                        '設備狀態(1=正常,2=待機,4=異常,8=維修 欣興定義)
                        If M3nowStatus = 5 Then
                            dataTable.Rows(i).Item("Value") = 1  '正常生產
                        ElseIf M3nowStatus = 7 Then
                            dataTable.Rows(i).Item("Value") = 4  '異常
                        Else
                            dataTable.Rows(i).Item("Value") = 2  '待機
                        End If
                    End If
                End If
            Next
        Next

    End Sub

    Private Sub M3nowTmpNowSection()

        Dim unused15 = myPLC_Mitsubishi_M3.ReadDeviceRandom(M3szDeviceNameStatus2, M3resultValueStatus2)
        M3nowTmp = M3resultValueStatus2(6) * TemperatureMagnify
        M3nowSection = M3resultValueStatus2(7)
        M3nowStatus = M3resultValueStatus2(0)
        lab_M3_nowTmpNowSection.Text = "目前溫度: " + M3nowTmp.ToString + "  目前段數: " + M3nowSection.ToString + " 使用段數: " + M3useSection.ToString


        M3_D4556 = M3resultValueStatus2(1)
        M3_D4557 = M3resultValueStatus2(2)
        M3_D4558 = M3resultValueStatus2(3)
        M3_D4559 = M3resultValueStatus2(4)
        M3_D531 = M3resultValueStatus2(5)

        Try
            M3_M718 = Get_DM_Value(myPLC_Mitsubishi_M3, "M718")
            M3_M719 = Get_DM_Value(myPLC_Mitsubishi_M3, "M719")
            M3_M208 = Get_DM_Value(myPLC_Mitsubishi_M3, "M208")

            If M3_M719 = 1 Then
                myTextLogger.Info("M3 M719 ON." & "D4556=" & M3_D4556)
            End If

            If M3_M718 = 1 Then
                myTextLogger.Info("M3 M718 ON." & "D4556=" & M3_D4556)
            End If

            Dim M3_D4565 As Integer = Get_DM_Value(myPLC_Mitsubishi_M3, PlcSelected)
            If M3_D4556 = 1 Then
                If M3_D4565 = 1 Then
                    InitD700List()
                    Dim i = CompareD700(M3dtRecipe, myPLC_Mitsubishi_M3, D700RpList)
                    If i = 0 Then
                        Dim unused14 = WaitAutoRun(myPLC_Mitsubishi_M3) '自動啟動烤箱
                    Else
                        Dim unused13 = MessageBox.Show("機台配方與設定不符, 請檢查." & vbCrLf & "Recipe verify exception.", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End If

        Catch ex As Exception
            myTextLogger.Info(ex.ToString)
        End Try

        If M3nowStatus = 5 Then
            dv_M3_ProductionList.Enabled = False
            btn_M3_checkOK.Enabled = False
            btn_M3_EnforcingCheckout.Enabled = False
            btn_M3_AddDataToProductionList.Enabled = txt_M3_料號.Text = "gp"
        Else
            dv_M3_ProductionList.Enabled = True
            btn_M3_checkOK.Enabled = True
            btn_M3_EnforcingCheckout.Enabled = True
            btn_M3_AddDataToProductionList.Enabled = True
        End If

        If M3_D4559 = 1 Then
            'PLC卡控
            If (M3_M718 = 1 And M3_D4556 = 1) OrElse (M3_D4557 = 1 And M3_D4556 = 1) OrElse M3_M719 = 1 Then
                Dim unused12 = myPLC_Mitsubishi_M3.SetDevice("D4556", 2) 'PLC防呆1→2
                M3_D4556 = 2
                Dim unused11 = myPLC_Mitsubishi_M3.SetDevice("M7500", 1) '烤箱程式結束訊號Flag
                myTextLogger.Info("M3 FINISH M7500 ON.")
                'RecipeService_WS_Baking.EndProcess(txt_M3_machineNo.Text, M3ReportCH)
                Dim EndProcessLot As String

                Try
                    If M3tmpRow.Count > 0 Then
                        For i = 0 To M3tmpRow.Count - 1
                            EndProcessLot = Nothing
                            EndProcessLot = RecipeService_WS_Baking.EndProcessLot(M3tmpRow(i).Item("CheckinMachineNo"), M3machimeName + "_" + M3ReportCH, M3tmpRow(i).Item("LotNo"), Now)
                            myTextLogger.Info(EndProcessLot & " EndProcessLot 生產結束")

                            If isVisualLot(M3tmpRow(i).Item("LotNo")) Then
                                lab_M3_CheckInResult.Text = "虛擬批完成/Visual Lot Finish."
                                M3tmpProducingTable.Rows(i).Delete()
                                M3tmpProducingTable.AcceptChanges()
                                Exit For
                            Else
                                '2020/07/18群策孫婷婷要求移除
                                'ConnectToDB()
                                'ConnectToDetailDB()
                                'lab_M3_CheckInResult.Text = AutoCheckoutWhenProcessEnd(dtProducingDB, M3tmpProducingTable, txt_M3_procCode.Text, M3ReportCH, M3ProcName, txt_M3_machineNo.Text)
                                lab_M3_CheckInResult.Text =
                                AutoCheckoutWhenProcessEnd(M3tmpProducingTable,
                                txt_M3_procCode.Text, M3ReportCH, M3ProcName, txt_M3_machineNo.Text)

                                Dim unused10 = myPLC_Mitsubishi_M3.SetDevice("M7500", 0)
                                myTextLogger.Info("M3 FINISH M7500 OFF.")
                            End If
                        Next
                    Else
                        myTextLogger.Info("M3 No Data When Process End.")
                    End If
                Catch ex As Exception
                    myTextLogger.Info(ex.ToString)
                End Try

                myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & lab_M3_CheckInResult.Text)
                M3CheckProcessEnd = True
            End If

            If M3CheckProcessEnd Then
                'Refresh()
                'myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & "M3CheckProcessEnd")
                M3CheckProcessEnd = False
            End If

            If M3_D4558 = 1 Then '機台逾時啟動
                'RecipeService_WS_Baking.EndProcess(txt_M3_machineNo.Text, M3ReportCH)
                If M3tmpRow.Count > 0 Then
                    For i = 0 To M3tmpRow.Count - 1
                        Dim unused9 = RecipeService_WS_Baking.EndProcessLot(M3tmpRow(i).Item("CheckinMachineNo"), M3machimeName + "_" + M3ReportCH, M3tmpRow(i).Item("LotNo"), Now)
                    Next
                End If
                myTextLogger.Info(txt_M3_machineNo.Text & M3ReportCH & " EndProcess 機台逾時啟動")
                Dim unused8 = myPLC_Mitsubishi_M3.SetDevice("D4556", 2) 'PLC防呆1→2
            ElseIf M3_D4558 = 2 AndAlso M3_M208 = 0 Then '生產結束前異常中斷
                'RecipeService_WS_Baking.EndProcess(txt_M3_machineNo.Text, M3ReportCH)
                If M3tmpRow.Count > 0 Then
                    For i = 0 To M3tmpRow.Count - 1
                        Dim unused7 = RecipeService_WS_Baking.EndProcessLot(M3tmpRow(i).Item("CheckinMachineNo"), M3machimeName + "_" + M3ReportCH, M3tmpRow(i).Item("LotNo"), Now)
                    Next
                End If
                myTextLogger.Info(txt_M3_machineNo.Text & M3ReportCH & " EndProcess 生產結束前異常中斷" & txt_M3_批號.Text)
                Dim unused6 = myPLC_Mitsubishi_M3.SetDevice("D4556", 2) 'PLC防呆1→2
            End If

            If M3_D4556 <> 1 Then 'Default 2
                'If M3_D4557 <> 0 Then
                '    myPLC_Mitsubishi_M3.SetDevice("D4557", 0) 'D4557歸零,,PLC做 2014/12/01
                'End If

                If M3_D4558 <> 0 Then
                    Dim unused5 = myPLC_Mitsubishi_M3.SetDevice("D4558", 0) 'D4558歸零
                End If
            End If

            '改由btn_M3_checkOK_Click取代
            'If M3_D4556 = 1 And txt_M3_料號.Text <> "dummy" And M3_D531 <> 1 Then
            '    myPLC_Mitsubishi_M3.SetDevice("D4556", 2) 'PLC防呆1→2
            '    MsgBox("機台使用程式被修改,請改回程式1." & vbCrLf & "Please set to recipe 1.", 16, "警告")
            'End If
        End If

        If M3nowStatus = 5 Then
            If M3IsEXE Then
                M3IsEXE = False

                For i = 0 To M3tmpRow.Count - 1
                    Dim unused4 = RecipeService_WS_Baking.StartProcess(M3tmpRow(i).Item("LotNo"), txt_M3_UID.Text, M3tmpRow(i).Item("CheckinMachineNo"),
                            M3machimeName + "_" + M3ReportCH, M3recipeName, M3RecipeEQstate(i), Now)
                Next

                AddTmpProduceToXML(M3dsTmpProduceData, M3dtTmpProduceData,
                                   My.Application.Info.DirectoryPath & "\M3\tmpProduceData.xml",
                                   M3tmpProducingTable)
                '2020/07/18群策孫婷婷要求移除
                'myTextLogger.Info("開始生產,更新資料庫")
                'InsertDataToDetailsAccess(txt_M3_批號.Text, M3EXEcurrProc, txt_M3_machineNo.Text, M3ReportCH, txt_M3_InputPiece.Text, "")
                'myTextLogger.Info(M3ReportCH & " InsertDataToDetailsAccess")
            End If

            If M3IsReStart = True And M3IsEXE = False Then
                M3IsReStart = False
                ResetTmpProduceFromXML(M3tmpProducingTable, M3dtTmpProduceData)

                If M3tmpProducingTable.Rows.Count > 0 Then
                    ReDim M3tmpRow(M3tmpProducingTable.Rows.Count - 1)
                    For i = 0 To M3tmpProducingTable.Rows.Count - 1
                        M3tmpRow(i) = M3tmpProducingTable.Rows(i)
                    Next
                End If
            End If
        Else
            If M3CanRemoveData Then
                M3CanRemoveData = False
                RemoveTmpProduceFromXML(M3dsTmpProduceData, M3dtTmpProduceData,
                                  My.Application.Info.DirectoryPath & "\M3\tmpProduceData.xml")
            End If
        End If

        Try
            If M3_D4559 = 1 And pEPL_State_CH3 = 0 Then
                pEPL_State_CH3 = 1
                Dim unused3 = myPLC_Mitsubishi_M3.SetDevice("M4559", 1)
                Dim unused2 = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), M3ReportCH, "S3", "EPL LoaderONLine")
            ElseIf M3_D4559 = 0 And pEPL_State_CH3 = 1 Then
                pEPL_State_CH3 = 0
                Dim unused1 = myPLC_Mitsubishi_M3.SetDevice("M4559", 0)
                Dim unused = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), M3ReportCH, "S4", "EPL LoaderOFFLine")
            End If
        Catch ex As Exception

        End Try
    End Sub

#End Region

#Region "M4 Data"
    Private Sub M4ReadDeviceRandom()

        'Data
        ReadM4DataTableToShowDataView()

        'Event
        ReadM4EventTableToShowEventView()

        'Alarm
        UpdateM4AlarmTableValueFormPLC()

        'Status
        UpdateM4StatusTableValueFormPLC()

    End Sub
    Private Sub ReadM4DataTableToShowDataView()

        Dim M4xmlPathDataCsv As String = "M4\DataCsv.xml"
        '清除dataset, 避免被上一次讀取影響
        M4dsDataCsv.Clear()
        Dim unused = M4dsDataCsv.ReadXml(M4xmlPathDataCsv)

        Dim dtDataCsv As DataTable = M4dsDataCsv.Tables("tb1")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M4)

        ReadCsvTableByPLC.UpdateTable(dtDataCsv)

        gv_M4_showData.DataSource = M4dsDataCsv.Tables("tb1")

    End Sub
    Private Sub ReadM4EventTableToShowEventView()

        Dim M4xmlPathEventCsv As String = "M4\EventCsv.xml"
        '清除dataset, 避免被上一次讀取影響
        M4dsEventCsv.Clear()
        Dim unused = M4dsEventCsv.ReadXml(M4xmlPathEventCsv)
        Dim dtEventCsv As DataTable = M4dsEventCsv.Tables("tb1")

        gv_M4_showEvent.DataSource = M4dsEventCsv.Tables("tb1")

    End Sub
    Private Sub UpdateM4AlarmTableValueFormPLC()

        Dim M4xmlPathAlarmCsv As String = "M4\AlarmTableSample.xml"
        '清除dataset, 避免被上一次讀取影響
        M4dsAlarmCsv.Clear()
        Dim unused = M4dsAlarmCsv.ReadXml(M4xmlPathAlarmCsv)

        Dim dtAlarmCsv As DataTable = M4dsAlarmCsv.Tables("AlarmTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M4)
        ReDim M4AlarmOldStatus(M4dsAlarmCsv.Tables(0).Rows.Count - 1)

        ReadCsvTableByPLC.UpdateTable(dtAlarmCsv)

    End Sub
    Private Sub UpdateM4StatusTableValueFormPLC()

        Dim M4xmlPathStatusCsv As String = "M4\StatusSample.xml"
        '清除dataset, 避免被上一次讀取影響
        M4dsStatusCsv.Clear()
        Dim unused = M4dsStatusCsv.ReadXml(M4xmlPathStatusCsv)

        Dim dtStatusCsv As DataTable = M4dsStatusCsv.Tables("StatusTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M4)

        ReadCsvTableByPLC.UpdateTable(dtStatusCsv)

    End Sub

    Public Sub M4MornitorData()
        'Data
        UpdateM4MornitorbyDataCsv()

        'Status
        UpdateM4MornitorbyStatusCsv()

    End Sub
    Private Sub UpdateM4MornitorbyDataCsv()
        Dim dtDataCsv As DataTable = M4dsDataCsv.Tables("tb1")
        Dim M4szDeviceNameData As String()

        Dim unused1 As String()
        ReDim unused1(dtDataCsv.Rows.Count - 1)

        '先取得DeviceName--> Column(0)的值, 放到szDeviceName2陣列裡, 取每個Row的Colume(0)的值, 因為無法直接取得一整欄Column值
        M4szDeviceNameData = GetDeviceNameFromCsvTable(dtDataCsv)

        Dim M4resultValueData As Short()
        'PLC_MITSUBISHI_ReadDeviceRandom
        ReDim M4resultValueData(M4szDeviceNameData.Count - 1)
        Dim unused = myPLC_Mitsubishi_M4.ReadDeviceRandom(M4szDeviceNameData, M4resultValueData)

    End Sub
    Private Sub UpdateM4MornitorbyStatusCsv()

        Dim dtStatusCsv As DataTable = M4dsStatusCsv.Tables("StatusTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M4)

        ReadCsvTableByPLC.UpdateTable(dtStatusCsv)

    End Sub

    Private Sub M4writeDataCsv()

        Dim dtDataCsv As DataTable = M4dsDataCsv.Tables("tb1")
        Dim dtStatusCsv As DataTable = M4dsStatusCsv.Tables(0)
        Dim ProducingSW As Boolean

        If M4nowStatus = 5 Or M4nowStatus = 7 Then
            FillLotInformationToDataCsvTable_M4()
            ProducingSW = True
        Else
            ClearLotInformationToDataCsvTable(dtDataCsv)
            ProducingSW = False
        End If

        FillProcessInformationToDataCsv_M4(dtDataCsv, dtStatusCsv)
        ReplaceDateAndTimeToDataCsvTable(dtDataCsv)
        CheckDataCsvExistsToIncreaseIndex(dtDataCsv, myFileOutput_M4)
        'myFileOutput_M4.AppendToCsvFileTranspose(dtDataCsv)
        SingleOrMultiOutputCsv(myFileOutput_M4, dtDataCsv, M4tmpRow, ProducingSW)

    End Sub

    Private Sub FillLotInformationToDataCsvTable_M4()
        M4dsDataCsv.Tables("tb1").Rows(3).Item("Value") = txt_M4_料號.Text
        M4dsDataCsv.Tables("tb1").Rows(4).Item("Value") = txt_M4_批號.Text
        M4dsDataCsv.Tables("tb1").Rows(5).Item("Value") = txt_M4_barcodeJobNo.Text
        M4dsDataCsv.Tables("tb1").Rows(6).Item("Value") = txt_M4_工號.Text
    End Sub

    Private Sub ClearLotInformationToDataCsvTable_4()

        M4dsDataCsv.Tables("tb1").Rows(3).Item("Value") = ""
        M4dsDataCsv.Tables("tb1").Rows(4).Item("Value") = ""
        M4dsDataCsv.Tables("tb1").Rows(5).Item("Value") = ""
        M4dsDataCsv.Tables("tb1").Rows(6).Item("Value") = ""

    End Sub

    Private Sub FillProcessInformationToDataCsv_M4(ByVal dataTable As DataTable, ByVal statusTable As DataTable)
        'Recipe No.
        dataTable.Rows(7).Item("Value") = M4recipeName

        For i = 0 To dataTable.Rows.Count - 1
            For n = 0 To statusTable.Rows.Count - 1
                If dataTable.Rows(i).Item("Content") = statusTable.Rows(n).Item("Content") Then
                    dataTable.Rows(i).Item("Value") = statusTable.Rows(n).Item("Value")

                    '2015/07/24
                    If dataTable.Rows(i).Item("Content") = "設備狀態(Status)" Then
                        '設備狀態(1=正常,2=待機,4=異常,8=維修 欣興定義)
                        If M4nowStatus = 5 Then
                            dataTable.Rows(i).Item("Value") = 1  '正常生產
                        ElseIf M4nowStatus = 7 Then
                            dataTable.Rows(i).Item("Value") = 4  '異常
                        Else
                            dataTable.Rows(i).Item("Value") = 2  '待機
                        End If
                    End If
                End If
            Next
        Next

    End Sub

    Private Sub M4nowTmpNowSection()

        Dim unused15 = myPLC_Mitsubishi_M4.ReadDeviceRandom(M4szDeviceNameStatus2, M4resultValueStatus2)
        M4nowTmp = M4resultValueStatus2(6) * TemperatureMagnify
        M4nowSection = M4resultValueStatus2(7)
        M4nowStatus = M4resultValueStatus2(0)
        lab_M4_nowTmpNowSection.Text = "目前溫度: " + M4nowTmp.ToString + "  目前段數: " + M4nowSection.ToString + " 使用段數: " + M4useSection.ToString


        M4_D4556 = M4resultValueStatus2(1)
        M4_D4557 = M4resultValueStatus2(2)
        M4_D4558 = M4resultValueStatus2(3)
        M4_D4559 = M4resultValueStatus2(4)
        M4_D531 = M4resultValueStatus2(5)

        Try
            M4_M718 = Get_DM_Value(myPLC_Mitsubishi_M4, "M718")
            M4_M719 = Get_DM_Value(myPLC_Mitsubishi_M4, "M719")
            M4_M208 = Get_DM_Value(myPLC_Mitsubishi_M4, "M208")

            If M4_M719 = 1 Then
                myTextLogger.Info("M1 M719 ON." & "D4556=" & M4_D4556)
            End If

            If M4_M718 = 1 Then
                myTextLogger.Info("M4 M718 ON." & "D4556=" & M4_D4556)
            End If

            Dim M4_D4565 As Integer = Get_DM_Value(myPLC_Mitsubishi_M4, PlcSelected)
            If M4_D4556 = 1 Then
                If M4_D4565 = 1 Then
                    InitD700List()
                    Dim i = CompareD700(M4dtRecipe, myPLC_Mitsubishi_M4, D700RpList)
                    If i = 0 Then
                        Dim unused14 = WaitAutoRun(myPLC_Mitsubishi_M4) '自動啟動烤箱
                    Else
                        Dim unused13 = MessageBox.Show("機台配方與設定不符, 請檢查." & vbCrLf & "Recipe verify exception.", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End If

        Catch ex As Exception
            myTextLogger.Info(ex.ToString)
        End Try

        If M4nowStatus = 5 Then
            dv_M4_ProductionList.Enabled = False
            btn_M4_checkOK.Enabled = False
            btn_M4_EnforcingCheckout.Enabled = False
            btn_M4_AddDataToProductionList.Enabled = txt_M4_料號.Text = "gp"
        Else
            dv_M4_ProductionList.Enabled = True
            btn_M4_checkOK.Enabled = True
            btn_M4_EnforcingCheckout.Enabled = True
            btn_M4_AddDataToProductionList.Enabled = True
        End If

        If M4_D4559 = 1 Then
            'PLC卡控
            If (M4_M718 = 1 And M4_D4556 = 1) OrElse (M4_D4557 = 1 And M4_D4556 = 1) OrElse M4_M719 = 1 Then
                Dim unused12 = myPLC_Mitsubishi_M4.SetDevice("D4556", 2) 'PLC防呆1→2
                M4_D4556 = 2
                Dim unused11 = myPLC_Mitsubishi_M4.SetDevice("M7500", 1) '烤箱程式結束訊號Flag
                myTextLogger.Info("M4 FINISH M7500 ON.")
                'RecipeService_WS_Baking.EndProcess(txt_M4_machineNo.Text, M4ReportCH)
                Dim EndProcessLot As String

                Try
                    If M4tmpRow.Count > 0 Then
                        For i = 0 To M4tmpRow.Count - 1
                            EndProcessLot = Nothing
                            EndProcessLot = RecipeService_WS_Baking.EndProcessLot(M4tmpRow(i).Item("CheckinMachineNo"), M4machimeName + "_" + M4ReportCH, M4tmpRow(i).Item("LotNo"), Now)
                            myTextLogger.Info(EndProcessLot & " EndProcessLot 生產結束")

                            If isVisualLot(M4tmpRow(i).Item("LotNo")) Then
                                lab_M4_CheckInResult.Text = "虛擬批完成/Visual Lot Finish."
                                M4tmpProducingTable.Rows(i).Delete()
                                M4tmpProducingTable.AcceptChanges()
                                Exit For
                            Else
                                '2020/07/18群策孫婷婷要求移除
                                'ConnectToDB()
                                'ConnectToDetailDB()
                                'lab_M4_CheckInResult.Text = AutoCheckoutWhenProcessEnd(dtProducingDB, M4tmpProducingTable, txt_M4_procCode.Text, M4ReportCH, M4ProcName, txt_M4_machineNo.Text)
                                lab_M4_CheckInResult.Text =
                                AutoCheckoutWhenProcessEnd(M4tmpProducingTable,
                                txt_M4_procCode.Text, M4ReportCH, M4ProcName, txt_M4_machineNo.Text)

                                Dim unused10 = myPLC_Mitsubishi_M4.SetDevice("M7500", 0)
                                myTextLogger.Info("M4 FINISH M7500 OFF.")
                            End If
                        Next
                    Else
                        myTextLogger.Info("M4 No Data When Process End.")
                    End If
                Catch ex As Exception
                    myTextLogger.Info(ex.ToString)
                End Try

                myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & lab_M4_CheckInResult.Text)
                M4CheckProcessEnd = True
            End If

            If M4CheckProcessEnd Then
                'Refresh()
                'myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & "M4CheckProcessEnd")
                M4CheckProcessEnd = False
            End If

            If M4_D4558 = 1 Then '機台逾時啟動
                'RecipeService_WS_Baking.EndProcess(txt_M4_machineNo.Text, M4ReportCH)
                If M4tmpRow.Count > 0 Then
                    For i = 0 To M4tmpRow.Count - 1
                        Dim unused9 = RecipeService_WS_Baking.EndProcessLot(M4tmpRow(i).Item("CheckinMachineNo"), M4machimeName + "_" + M4ReportCH, M4tmpRow(i).Item("LotNo"), Now)
                    Next
                End If
                myTextLogger.Info(txt_M4_machineNo.Text & M4ReportCH & " EndProcess 機台逾時啟動")
                Dim unused8 = myPLC_Mitsubishi_M4.SetDevice("D4556", 2) 'PLC防呆1→2
            ElseIf M4_D4558 = 2 AndAlso M4_M208 = 0 Then '生產結束前異常中斷
                'RecipeService_WS_Baking.EndProcess(txt_M4_machineNo.Text, M4ReportCH)
                If M4tmpRow.Count > 0 Then
                    For i = 0 To M4tmpRow.Count - 1
                        Dim unused7 = RecipeService_WS_Baking.EndProcessLot(M4tmpRow(i).Item("CheckinMachineNo"), M4machimeName + "_" + M4ReportCH, M4tmpRow(i).Item("LotNo"), Now)
                    Next
                End If
                myTextLogger.Info(txt_M4_machineNo.Text & M4ReportCH & " EndProcess 生產結束前異常中斷" & txt_M4_批號.Text)
                Dim unused6 = myPLC_Mitsubishi_M4.SetDevice("D4556", 2) 'PLC防呆1→2
            End If

            If M4_D4556 <> 1 Then 'Default 2
                'If M4_D4557 <> 0 Then
                '    myPLC_Mitsubishi_M4.SetDevice("D4557", 0) 'D4557歸零,PLC做 2014/12/01
                'End If

                If M4_D4558 <> 0 Then
                    Dim unused5 = myPLC_Mitsubishi_M4.SetDevice("D4558", 0) 'D4558歸零
                End If
            End If

            '改由btn_M4_checkOK_Click取代
            'If M4_D4556 = 1 And txt_M4_料號.Text <> "dummy" And M4_D531 <> 1 Then
            '    myPLC_Mitsubishi_M4.SetDevice("D4556", 2) 'PLC防呆1→2
            '    MsgBox("機台使用程式被修改,請改回程式1." & vbCrLf & "Please set to recipe 1.", 16, "警告")
            'End If
        End If

        If M4nowStatus = 5 Then
            If M4IsEXE Then
                M4IsEXE = False

                For i = 0 To M4tmpRow.Count - 1
                    Dim unused4 = RecipeService_WS_Baking.StartProcess(M4tmpRow(i).Item("LotNo"), txt_M4_UID.Text, M4tmpRow(i).Item("CheckinMachineNo"),
                            M4machimeName + "_" + M4ReportCH, M4recipeName, M4RecipeEQstate(i), Now)
                Next

                AddTmpProduceToXML(M4dsTmpProduceData, M4dtTmpProduceData,
                                   My.Application.Info.DirectoryPath & "\M4\tmpProduceData.xml",
                                   M4tmpProducingTable)
                '2020/07/18群策孫婷婷要求移除
                'myTextLogger.Info("開始生產,更新資料庫")
                'InsertDataToDetailsAccess(txt_M4_批號.Text, M4EXEcurrProc, txt_M4_machineNo.Text, M4ReportCH, txt_M4_InputPiece.Text, "")
                'myTextLogger.Info(M4ReportCH & " InsertDataToDetailsAccess")
            End If

            If M4IsReStart = True And M4IsEXE = False Then
                M4IsReStart = False
                ResetTmpProduceFromXML(M4tmpProducingTable, M4dtTmpProduceData)

                If M4tmpProducingTable.Rows.Count > 0 Then
                    ReDim M4tmpRow(M4tmpProducingTable.Rows.Count - 1)
                    For i = 0 To M4tmpProducingTable.Rows.Count - 1
                        M4tmpRow(i) = M4tmpProducingTable.Rows(i)
                    Next
                End If
            End If
        Else
            If M4CanRemoveData Then
                M4CanRemoveData = False
                RemoveTmpProduceFromXML(M4dsTmpProduceData, M4dtTmpProduceData,
                                  My.Application.Info.DirectoryPath & "\M4\tmpProduceData.xml")
            End If
        End If

        Try
            If M4_D4559 = 1 And pEPL_State_CH4 = 0 Then
                pEPL_State_CH4 = 1
                Dim unused3 = myPLC_Mitsubishi_M4.SetDevice("M4559", 1)
                Dim unused2 = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), M4ReportCH, "S3", "EPL LoaderONLine")
            ElseIf M4_D4559 = 0 And pEPL_State_CH4 = 1 Then
                pEPL_State_CH4 = 0
                Dim unused1 = myPLC_Mitsubishi_M4.SetDevice("M4559", 0)
                Dim unused = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), M4ReportCH, "S4", "EPL LoaderOFFLine")
            End If
        Catch ex As Exception

        End Try
    End Sub

#End Region

    '==========================================================
#Region "M1_writeEvent"
    Private Sub M1writeEventCsv()

        Dim myFileOutput As New DataMationFileOutput With {.OutputPath = (txt_M1_dataPath.Text + "\") & "Event"}
        Dim dtEventCsv As DataTable = M1dsEventCsv.Tables("tb1")
        Dim FileName As String = Date.Now.ToString("yyyyMMdd") & ".csv"
        Dim FileFullPath As String = myFileOutput.OutputPath & "\" & FileName

        '判斷有無檔案, 沒檔案的時候建立新檔案並寫入標頭後重置Lastindex = -1
        If IO.File.Exists(FileFullPath) = True Then
            dtEventCsv.Rows(0).Item("Value") = If(myFileOutput.LastIndex = 1, myFileOutput.LastIndex, myFileOutput.LastIndex - 1)
        Else
            myFileOutput.CreateEventNewRecordFile(FileName)
            dtEventCsv.Rows(0).Item("Value") = myFileOutput.LastIndex
        End If

        '寫入資料
        Using fs As New IO.FileStream(FileFullPath, FileMode.Append)

            Using sw As New StreamWriter(fs, Encoding.UTF8)

                WriteToEventCsvOnStatusChanged(dtEventCsv, M1nowStatus, sw, "CH1")
                WriteToEventCsvOnAlarmChanged_M1(sw)
                sw.Dispose()
            End Using
            fs.Dispose()
        End Using

    End Sub

    Private Sub CreateNewCsvUTF8File(ByVal fileName As String, ByVal HeaderWithNewLine As String)
        IO.File.AppendAllText(fileName, HeaderWithNewLine, Encoding.UTF8)
    End Sub

    Private Sub WriteToEventCsvOnStatusChanged(ByVal eventCsv As DataTable, machineStatus As Short, ByRef sw As StreamWriter, ByVal CH As String)

        Dim statusOldCode As String = eventCsv.Rows(1).Item("Value")
        Dim statusNew As New MachineStatus(machineStatus)

        If Not statusNew.StatusCode.Equals(statusOldCode) Then

            UpdateEventShowTable(statusNew, eventCsv)

            Dim AllEventValueToString As String = GetAllEventTableValueToString(eventCsv, CH)

            sw.WriteLine(AllEventValueToString)
            sw.Flush()
            sw.Close()
            sw.Dispose()

        End If

    End Sub
    Private Sub UpdateEventShowTable(ByVal newStatus As MachineStatus, ByVal EventShowTable As DataTable)
        EventShowTable.Rows(1).Item("Value") = newStatus.StatusCode
        '將Alarm資料帶入EventCsv
        EventShowTable.Rows(2).Item("Value") = ""
        '將Alarm資料帶入EventCsv
        EventShowTable.Rows(3).Item("Value") = newStatus.StatusName

    End Sub

    Private Sub WriteToEventCsvOnAlarmChanged_M1(ByRef sw As StreamWriter)

        Dim ReadCsvTablebyPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M1)
        ReadCsvTablebyPLC.UpdateTable(M1dsAlarmCsv.Tables(0))

        Dim AlarmNewStatus() As Short = ReadCsvTablebyPLC.GetPLCResultValue

        For i = 0 To AlarmNewStatus.Count - 1
            If M1AlarmOldStatus(i) <> AlarmNewStatus(i) Then
                If AlarmNewStatus(i) = 1 Then

                    WriteToEventCsvOnAlarmSet(M1dsEventCsv.Tables("tb1"), sw, i, "CH1")

                ElseIf AlarmNewStatus(i) = 0 Then

                    WriteToEventCsvOnAlarmClear(M1dsEventCsv.Tables("tb1"), sw, i, "CH1")

                End If
            End If
        Next

        M1AlarmOldStatus = AlarmNewStatus

    End Sub

    Private Function IsBitTure(ByVal number As Short, ByVal offset As Integer) As Boolean
        Return (number And Pow(2, offset)) = Pow(2, offset)
    End Function

    Private Function GetChangeBit(ByVal Tmpnow As Short, ByVal previous As Short) As List(Of Integer)
        Dim result As New List(Of Integer)

        For i As Integer = 0 To 15
            If IsBitChanged(Tmpnow, previous, i) Then
                result.Add(i)
            End If
        Next

        Return result

    End Function

    Private Function IsBitChanged(ByVal now As Short, ByVal previous As Short, ByVal offset As Integer) As Boolean
        Return (now And Pow(2, offset)) <> (previous And Pow(2, offset))
    End Function

    Private Sub WriteToEventCsvOnAlarmSet(ByVal dtEventCsv As DataTable, ByRef sw As StreamWriter, ByVal i As Integer, ByVal CH As String)

        dtEventCsv.Rows(2).Item("Value") = M1dsAlarmCsv.Tables(0).Rows(i).Item("AlarmCode")
        dtEventCsv.Rows(3).Item("Value") = "SET：" & M1dsAlarmCsv.Tables(0).Rows(i).Item("AlarmName")

        Dim AllEventValueToString As String = GetAllEventTableValueToString(dtEventCsv, CH)

        sw.WriteLine(AllEventValueToString)
        sw.Flush()

    End Sub

    Private Sub WriteToEventCsvOnAlarmClear(ByVal dtEventCsv As DataTable, ByRef sw As StreamWriter, ByVal i As Integer, ByVal CH As String)

        dtEventCsv.Rows(2).Item("Value") = M1dsAlarmCsv.Tables(0).Rows(i).Item("AlarmCode")
        dtEventCsv.Rows(3).Item("Value") = "CLEAR：" & M1dsAlarmCsv.Tables(0).Rows(i).Item("AlarmName")

        Dim AllEventValueToString As String = GetAllEventTableValueToString(dtEventCsv, CH)

        sw.WriteLine(AllEventValueToString)
        sw.Flush()

    End Sub

#End Region

#Region "M2_writeEvent"
    Private Sub M2writeEventCsv()

        Dim myFileOutput As New DataMationFileOutput With {.OutputPath = (txt_M2_dataPath.Text + "\") & "Event"}
        Dim dtEventCsv As DataTable = M2dsEventCsv.Tables("tb1")
        Dim FileName As String = Date.Now.ToString("yyyyMMdd") & ".csv"
        Dim FileFullPath As String = myFileOutput.OutputPath & "\" & FileName

        '判斷有無檔案, 沒檔案的時候建立新檔案並寫入標頭後重置Lastindex = -1
        If IO.File.Exists(FileFullPath) = True Then
            dtEventCsv.Rows(0).Item("Value") = If(myFileOutput.LastIndex = 1, myFileOutput.LastIndex, myFileOutput.LastIndex - 1)
        Else
            myFileOutput.CreateEventNewRecordFile(FileName)
            dtEventCsv.Rows(0).Item("Value") = myFileOutput.LastIndex
        End If

        '寫入資料
        Using fs As New IO.FileStream(FileFullPath, FileMode.Append)

            Using sw As New StreamWriter(fs, Encoding.UTF8)

                WriteToEventCsvOnStatusChanged(dtEventCsv, M2nowStatus, sw, "CH2")
                WriteToEventCsvOnAlarmChanged_M2(sw)
                sw.Dispose()
            End Using
            fs.Dispose()
        End Using

    End Sub

    Private Sub WriteToEventCsvOnAlarmChanged_M2(ByRef sw As StreamWriter)

        Dim ReadCsvTablebyPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M2)
        ReadCsvTablebyPLC.UpdateTable(M2dsAlarmCsv.Tables(0))

        Dim AlarmNewStatus() As Short = ReadCsvTablebyPLC.GetPLCResultValue

        For i = 0 To AlarmNewStatus.Count - 1
            If M2AlarmOldStatus(i) <> AlarmNewStatus(i) Then
                If AlarmNewStatus(i) = 1 Then

                    WriteToEventCsvOnAlarmSet(M2dsEventCsv.Tables("tb1"), sw, i, "CH2")

                ElseIf AlarmNewStatus(i) = 0 Then

                    WriteToEventCsvOnAlarmClear(M2dsEventCsv.Tables("tb1"), sw, i, "CH2")

                End If
            End If
        Next

        M2AlarmOldStatus = AlarmNewStatus

    End Sub
    Private Function IsBitTure_2(ByVal number As Short, ByVal offset As Integer) As Boolean
        Return (number And Pow(2, offset)) = Pow(2, offset)
    End Function

    Private Function GetChangeBit_2(ByVal now As Short, ByVal previous As Short) As List(Of Integer)
        Dim result As New List(Of Integer)

        For i As Integer = 0 To 15
            If IsBitChanged_2(now, previous, i) Then
                result.Add(i)
            End If
        Next

        Return result

    End Function

    Private Function IsBitChanged_2(ByVal now As Short, ByVal previous As Short, ByVal offset As Integer) As Boolean
        Return (now And Pow(2, offset)) <> (previous And Pow(2, offset))
    End Function

#End Region

#Region "M3_writeEvent"

    Private Sub M3writeEventCsv()

        Dim myFileOutput As New DataMationFileOutput With {.OutputPath = (txt_M3_dataPath.Text + "\") & "Event"}
        Dim dtEventCsv As DataTable = M3dsEventCsv.Tables("tb1")
        Dim FileName As String = Date.Now.ToString("yyyyMMdd") & ".csv"
        Dim FileFullPath As String = myFileOutput.OutputPath & "\" & FileName

        '判斷有無檔案, 沒檔案的時候建立新檔案並寫入標頭後重置Lastindex = -1
        If IO.File.Exists(FileFullPath) = True Then
            dtEventCsv.Rows(0).Item("Value") = If(myFileOutput.LastIndex = 1, myFileOutput.LastIndex, myFileOutput.LastIndex - 1)
        Else
            myFileOutput.CreateEventNewRecordFile(FileName)
            dtEventCsv.Rows(0).Item("Value") = myFileOutput.LastIndex
        End If

        '寫入資料
        Using fs As New IO.FileStream(FileFullPath, FileMode.Append)

            Using sw As New StreamWriter(fs, Encoding.UTF8)

                WriteToEventCsvOnStatusChanged(dtEventCsv, M3nowStatus, sw, "CH3")
                WriteToEventCsvOnAlarmChanged_M3(sw)
                sw.Dispose()
            End Using
            fs.Dispose()
        End Using

    End Sub

    Private Sub WriteToEventCsvOnAlarmChanged_M3(ByRef sw As StreamWriter)

        Dim ReadCsvTablebyPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M3)
        ReadCsvTablebyPLC.UpdateTable(M3dsAlarmCsv.Tables(0))

        Dim AlarmNewStatus() As Short = ReadCsvTablebyPLC.GetPLCResultValue

        For i = 0 To AlarmNewStatus.Count - 1
            If M3AlarmOldStatus(i) <> AlarmNewStatus(i) Then
                If AlarmNewStatus(i) = 1 Then

                    WriteToEventCsvOnAlarmSet(M3dsEventCsv.Tables("tb1"), sw, i, "CH3")

                ElseIf AlarmNewStatus(i) = 0 Then

                    WriteToEventCsvOnAlarmClear(M3dsEventCsv.Tables("tb1"), sw, i, "CH3")

                End If
            End If
        Next

        M3AlarmOldStatus = AlarmNewStatus

    End Sub
    Private Function IsBitTure_3(ByVal number As Short, ByVal offset As Integer) As Boolean
        Return (number And Pow(2, offset)) = Pow(2, offset)
    End Function
    Private Function GetChangeBit_3(ByVal now As Short, ByVal previous As Short) As List(Of Integer)
        Dim result As New List(Of Integer)

        For i As Integer = 0 To 15
            If IsBitChanged_3(now, previous, i) Then
                result.Add(i)
            End If
        Next

        Return result

    End Function

    Private Function IsBitChanged_3(ByVal now As Short, ByVal previous As Short, ByVal offset As Integer) As Boolean
        Return (now And Pow(2, offset)) <> (previous And Pow(2, offset))
    End Function

#End Region

#Region "M4_writeEvent"
    Private Sub M4writeEventCsv()

        Dim myFileOutput As New DataMationFileOutput With {.OutputPath = (txt_M4_dataPath.Text + "\") & "Event"}
        Dim dtEventCsv As DataTable = M4dsEventCsv.Tables("tb1")
        Dim FileName As String = Date.Now.ToString("yyyyMMdd") & ".csv"
        Dim FileFullPath As String = myFileOutput.OutputPath & "\" & FileName

        '判斷有無檔案, 沒檔案的時候建立新檔案並寫入標頭後重置Lastindex = -1
        If IO.File.Exists(FileFullPath) = True Then
            dtEventCsv.Rows(0).Item("Value") = If(myFileOutput.LastIndex = 1, myFileOutput.LastIndex, myFileOutput.LastIndex - 1)
        Else
            myFileOutput.CreateEventNewRecordFile(FileName)
            dtEventCsv.Rows(0).Item("Value") = myFileOutput.LastIndex
        End If

        '寫入資料
        Using fs As New IO.FileStream(FileFullPath, FileMode.Append)

            Using sw As New StreamWriter(fs, Encoding.UTF8)

                WriteToEventCsvOnStatusChanged(dtEventCsv, M4nowStatus, sw, "CH4")
                WriteToEventCsvOnAlarmChanged_M4(sw)
                sw.Dispose()
            End Using
            fs.Dispose()
        End Using

    End Sub

    Private Sub WriteToEventCsvOnAlarmChanged_M4(ByRef sw As StreamWriter)
        Dim ReadCsvTablebyPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M4)
        ReadCsvTablebyPLC.UpdateTable(M3dsAlarmCsv.Tables(0))

        Dim AlarmNewStatus() As Short = ReadCsvTablebyPLC.GetPLCResultValue

        For i = 0 To AlarmNewStatus.Count - 1
            If M4AlarmOldStatus(i) <> AlarmNewStatus(i) Then
                If AlarmNewStatus(i) = 1 Then

                    WriteToEventCsvOnAlarmSet(M4dsEventCsv.Tables("tb1"), sw, i, "CH4")

                ElseIf AlarmNewStatus(i) = 0 Then

                    WriteToEventCsvOnAlarmClear(M4dsEventCsv.Tables("tb1"), sw, i, "CH4")

                End If
            End If
        Next

        M4AlarmOldStatus = AlarmNewStatus

    End Sub

    Private Function IsBitTure_4(ByVal number As Short, ByVal offset As Integer) As Boolean
        Return (number And Pow(2, offset)) = Pow(2, offset)
    End Function
    Private Function GetChangeBit_4(ByVal now As Short, ByVal previous As Short) As List(Of Integer)
        Dim result As New List(Of Integer)

        For i As Integer = 0 To 15
            If IsBitChanged_4(now, previous, i) Then
                result.Add(i)
            End If
        Next

        Return result

    End Function

    Private Function IsBitChanged_4(ByVal now As Short, ByVal previous As Short, ByVal offset As Integer) As Boolean
        Return (now And Pow(2, offset)) <> (previous And Pow(2, offset))
    End Function

#End Region

    '==========================================================
#Region "M1_EventAlarm"
    Public Function GetM1AlarmBlockValue() As Short()
        Dim dtAlarmCsv As DataTable = M1dsAlarmCsv.Tables("AlarmTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M1)
        ReadCsvTableByPLC.UpdateTable(dtAlarmCsv)
        Dim M1resultValueAlarm As Short() = ReadCsvTableByPLC.GetPLCResultValue

        ' 取16的倍數
        M1Msize = Math.Ceiling(M1dsAlarmCsv.Tables("AlarmTable").Rows.Count / 16) * 16
        Dim alarmResultValue As String = Converter.ConvertShortArrayToString(M1Msize, M1resultValueAlarm)
        Dim alarmResultValue1() As String = Converter.SplitTo16CharString(alarmResultValue)
        Dim result((M1Msize / 16) - 1) As Short

        For i = 0 To (M1Msize / 16) - 1
            Dim binaryString As String = StrReverse(alarmResultValue1(i))
            result(i) = Converter.ConvertBinaryToDecimal(binaryString)
        Next

        Return result

    End Function

    Private Function GetAllEventTableValueToString(ByVal dtEventCsv As DataTable, ByVal CH As String) As String
        Dim DataTime = Date.Now.ToString("yyyy/%M/%d")
        Dim ClockTime = Date.Now.ToString("%H:%m:%s")
        '寫入資料, 把從PLC讀取到的resultValue()字串陣列加上逗點轉成一條字串         
        Dim EventCsvValueToString As String = Nothing
        '發生機台狀態變更 Or Alarm發生時，寫入Index+1。
        If CInt(dtEventCsv.Rows(0).Item("Value")) <= 0 Then
            dtEventCsv.Rows(0).Item("Value") = 1 '20150730 Bokai
        Else
            dtEventCsv.Rows(0).Item("Value") = dtEventCsv.Rows(0).Item("Value") + 1
        End If

        For i = 1 To dtEventCsv.Rows.Count - 1
            EventCsvValueToString += dtEventCsv.Rows(i).Item("Value") + ","
        Next i

        Dim PartLotJobOp As String

        Select Case CH
            Case "CH1"
                PartLotJobOp = txt_M1_料號.Text + "," + txt_M1_批號.Text + "," + txt_M1_barcodeJobNo.Text + "," + txt_M1_工號.Text + "," + M1recipeName + ","
            Case "CH2"
                PartLotJobOp = txt_M2_料號.Text + "," + txt_M2_批號.Text + "," + txt_M2_barcodeJobNo.Text + "," + txt_M2_工號.Text + "," + M2recipeName + ","
            Case "CH3"
                PartLotJobOp = txt_M3_料號.Text + "," + txt_M3_批號.Text + "," + txt_M3_barcodeJobNo.Text + "," + txt_M3_工號.Text + "," + M3recipeName + ","
            Case "CH4"
                PartLotJobOp = txt_M4_料號.Text + "," + txt_M4_批號.Text + "," + txt_M4_barcodeJobNo.Text + "," + txt_M4_工號.Text + "," + M4recipeName + ","
            Case Else
                PartLotJobOp = ",,,,,"
        End Select

        Dim reslut As String = dtEventCsv.Rows(0).Item("Value") + "," + DataTime + "," + ClockTime + "," _
        + PartLotJobOp _
        + EventCsvValueToString.Remove(EventCsvValueToString.Length - 1, 1)
        ''為了調整index的位置dataCount從1開始.......
        Return reslut

    End Function

#End Region

#Region "M2_EventAlarm"

    Private Function GetM2AlarmBlockValue() As Short()
        Dim dtAlarmCsv As DataTable = M2dsAlarmCsv.Tables("AlarmTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M2)
        ReadCsvTableByPLC.UpdateTable(dtAlarmCsv)
        Dim M2resultValueAlarm As Short() = ReadCsvTableByPLC.GetPLCResultValue

        ' 取16的倍數
        M2Msize = Math.Ceiling(M2dsAlarmCsv.Tables("AlarmTable").Rows.Count / 16) * 16
        Dim alarmResultValue As String = Converter.ConvertShortArrayToString(M2Msize, M2resultValueAlarm)
        Dim alarmResultValue1() As String = Converter.SplitTo16CharString(alarmResultValue)
        Dim result((M2Msize / 16) - 1) As Short

        For i = 0 To (M2Msize / 16) - 1
            Dim binaryString As String = StrReverse(alarmResultValue1(i))
            result(i) = Converter.ConvertBinaryToDecimal(binaryString)
        Next

        Return result


    End Function

#End Region

#Region "M3_EventAlarm"
    Private Function GetM3AlarmBlockValue() As Short()
        Dim dtAlarmCsv As DataTable = M3dsAlarmCsv.Tables("AlarmTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M3)
        ReadCsvTableByPLC.UpdateTable(dtAlarmCsv)
        Dim M3resultValueAlarm As Short() = ReadCsvTableByPLC.GetPLCResultValue


        ' 取16的倍數
        M3Msize = Math.Ceiling(M3dsAlarmCsv.Tables("AlarmTable").Rows.Count / 16) * 16
        Dim alarmResultValue As String = Converter.ConvertShortArrayToString(M3Msize, M3resultValueAlarm)
        Dim alarmResultValue1() As String = Converter.SplitTo16CharString(alarmResultValue)
        Dim result((M3Msize / 16) - 1) As Short

        For i = 0 To (M3Msize / 16) - 1
            Dim binaryString As String = StrReverse(alarmResultValue1(i))
            result(i) = Converter.ConvertBinaryToDecimal(binaryString)
        Next

        Return result

    End Function

#End Region

#Region "M4_EventAlarm"
    Private Function GetM4AlarmBlockValue() As Short()
        Dim dtAlarmCsv As DataTable = M4dsAlarmCsv.Tables("AlarmTable")
        Dim ReadCsvTableByPLC As New ReadDatabyPLC(myPLC_Mitsubishi_M4)
        ReadCsvTableByPLC.UpdateTable(dtAlarmCsv)
        Dim M4resultValueAlarm As Short() = ReadCsvTableByPLC.GetPLCResultValue

        ' 取16的倍數
        M4Msize = Math.Ceiling(M4dsAlarmCsv.Tables("AlarmTable").Rows.Count / 16) * 16
        Dim alarmResultValue As String = Converter.ConvertShortArrayToString(M4Msize, M4resultValueAlarm)
        Dim alarmResultValue1() As String = Converter.SplitTo16CharString(alarmResultValue)
        Dim result((M4Msize / 16) - 1) As Short

        For i = 0 To (M4Msize / 16) - 1
            Dim binaryString As String = StrReverse(alarmResultValue1(i))
            result(i) = Converter.ConvertBinaryToDecimal(binaryString)
        Next

        Return result
    End Function

#End Region

    '==========================================================
#Region "Btn_Machine"
    Private Sub btn_Machine1_Click(sender As Object, e As EventArgs) Handles btn_Machine1.Click
        Tabcontrol1.SelectedTab = TabPage1

        '
        btn_Machine1.ForeColor = Color.Red
        btn_Machine2.ForeColor = Color.Black
        btn_Machine3.ForeColor = Color.Black
        btn_Machine4.ForeColor = Color.Black
    End Sub

    Private Sub btn_Machine2_Click(sender As Object, e As EventArgs) Handles btn_Machine2.Click
        Tabcontrol1.SelectedTab = TabPage2

        '
        btn_Machine1.ForeColor = Color.Black
        btn_Machine2.ForeColor = Color.Red
        btn_Machine3.ForeColor = Color.Black
        btn_Machine4.ForeColor = Color.Black
    End Sub

    Private Sub btn_Machine3_Click(sender As Object, e As EventArgs) Handles btn_Machine3.Click
        Tabcontrol1.SelectedTab = TabPage3

        '
        btn_Machine1.ForeColor = Color.Black
        btn_Machine2.ForeColor = Color.Black
        btn_Machine3.ForeColor = Color.Red
        btn_Machine4.ForeColor = Color.Black
    End Sub

    Private Sub btn_Machine4_Click(sender As Object, e As EventArgs) Handles btn_Machine4.Click
        Tabcontrol1.SelectedTab = TabPage4

        '
        btn_Machine1.ForeColor = Color.Black
        btn_Machine2.ForeColor = Color.Black
        btn_Machine3.ForeColor = Color.Black
        btn_Machine4.ForeColor = Color.Red
    End Sub

#End Region

#Region "TxtDefaultSetting"
    ''當txtbox值改變時, 更改setting value
    Private Sub txt_M1_scanSec_TextChanged(sender As Object, e As EventArgs) Handles txt_M1_scanSec.TextChanged
        My.Settings.M1_ScanSec = txt_M1_scanSec.Text
    End Sub

    Private Sub txt_M1_dataPath_TextChanged(sender As Object, e As EventArgs) Handles txt_M1_dataPath.TextChanged
        My.Settings.M1_DatamationPtah = txt_M1_dataPath.Text
    End Sub

    Private Sub txt_M2_scanSec_TextChanged(sender As Object, e As EventArgs) Handles txt_M2_scanSec.TextChanged
        My.Settings.M2_ScanSec = txt_M2_scanSec.Text
    End Sub

    Private Sub txt_M2_dataPath_TextChanged(sender As Object, e As EventArgs) Handles txt_M2_dataPath.TextChanged
        My.Settings.M2_DatamationPtah = txt_M2_dataPath.Text
    End Sub

    Private Sub txt_M3_scanSec_TextChanged(sender As Object, e As EventArgs) Handles txt_M3_scanSec.TextChanged
        My.Settings.M3_ScanSec = txt_M3_scanSec.Text
    End Sub

    Private Sub txt_M3_dataPath_TextChanged(sender As Object, e As EventArgs) Handles txt_M3_dataPath.TextChanged
        My.Settings.M3_DatamationPtah = txt_M3_dataPath.Text
    End Sub

    Private Sub txt_M4_scanSec_TextChanged(sender As Object, e As EventArgs) Handles txt_M4_scanSec.TextChanged
        My.Settings.M4_ScanSec = txt_M4_scanSec.Text
    End Sub

    Private Sub txt_M4_dataPath_TextChanged(sender As Object, e As EventArgs) Handles txt_M4_dataPath.TextChanged
        My.Settings.M4_DatamationPtah = txt_M4_dataPath.Text
    End Sub
#End Region

#Region "ConnectPLC"
    Private Sub M1_connectPLC()
        Try

            '條件都成立才能Connect
            If txt_M1_dataPath.Text = "" Or txt_M1_dataPath.Text = "存檔路徑" Then
                Dim unused6 = MessageBox.Show("未選存檔路徑/No file path")
            ElseIf Convert.ToInt32(txt_M1_scanSec.Text) <= 0 Then
                Dim unused5 = MessageBox.Show("記錄間隔時間不可設0/Time <= 0")
                'ElseIf Convert.ToInt32(txt_M1_scanSec.Text) > 64 Then   'Timer Max 64767
                '    MessageBox.Show("Time 不能超過64秒")
            Else
                myFileOutput_M1.OutputPath = (txt_M1_dataPath.Text + "\") & "Data"

                'Connect to PLC
                myPLC_Mitsubishi_M1 = New PLC_MITSUBISHI(Combo_M1_StationNo.Text)
                Dim unused4 = myPLC_Mitsubishi_M1.Disconnect()
                Dim unused3 = myPLC_Mitsubishi_M1.Connect()

                '連線成功時會得到true回傳值, 關閉combobox代表連線成功
                If myPLC_Mitsubishi_M1.CommLineOpen = False Then
                    Dim unused2 = MessageBox.Show("無可連接PLC" & vbCrLf & "PLC connect Error.")
                Else
                    'PLC連線後把一些物件關閉
                    Combo_M1_StationNo.Enabled = False
                    txt_M1_dataPath.Enabled = False
                    txt_M1_scanSec.Enabled = False
                    btn_M1_Connect.Enabled = False
                    btn_M1_Disconnect.Enabled = True
                    btn_M1_selectPath.Enabled = False
                    btn_M1_Connect.Visible = False
                    btn_M1_Disconnect.Visible = False

                    M1ReadDeviceRandom()
                    '連線成功時開啟timer
                    timer_M1_Datamation.Interval = Convert.ToInt32(txt_M1_scanSec.Text) * 1000 '時間單位:秒
                    timer_M1_Datamation.Enabled = True
                    timer_M1_Event.Enabled = True

                    'GetM1AlarmBlockValue()

                    ''2014/12/01
                    Dim unused1 = myPLC_Mitsubishi_M1.SetDevice("D4558", 0) 'D4558歸零,預防中斷連線後的恢復連線造成誤動作

                End If

                '在選擇路徑下建立新資料夾
                If Dir(txt_M1_dataPath.Text + "\" + "Data", vbDirectory) = "" Then
                    MkDir(txt_M1_dataPath.Text + "\" + "Data")
                End If

                If Dir(txt_M1_dataPath.Text + "\" + "Event", vbDirectory) = "" Then
                    MkDir(txt_M1_dataPath.Text + "\" + "Event")
                End If

            End If

        Catch ex As Exception
            Dim unused = MessageBox.Show(ex.ToString)
        End Try
    End Sub

    Private Sub M2_connectPLC()
        Try

            '條件都成立才能Connect
            If txt_M2_dataPath.Text = "" Or txt_M2_dataPath.Text = "存檔路徑" Then
                Dim unused6 = MessageBox.Show("未選存檔路徑/No file path")
            ElseIf Convert.ToInt32(txt_M2_scanSec.Text) <= 0 Then
                Dim unused5 = MessageBox.Show("記錄間隔時間不可設0/Time <= 0")
                'ElseIf Convert.ToInt32(txt_M2_scanSec.Text) > 64 Then   'Timer Max 64767
                '    MessageBox.Show("Time 不能超過64秒")
            Else
                myFileOutput_M2.OutputPath = (txt_M2_dataPath.Text + "\") & "Data"

                'Connect to PLC
                myPLC_Mitsubishi_M2 = New PLC_MITSUBISHI(Combo_M2_StationNo.Text)
                Dim unused4 = myPLC_Mitsubishi_M2.Disconnect()
                Dim unused3 = myPLC_Mitsubishi_M2.Connect()

                '連線成功時會得到true回傳值, 關閉combobox代表連線成功
                If myPLC_Mitsubishi_M2.CommLineOpen = False Then
                    Dim unused2 = MessageBox.Show("無可連接PLC" & vbCrLf & "PLC connect Error.")
                Else
                    'PLC連線後把一些物件關閉
                    Combo_M2_StationNo.Enabled = False
                    txt_M2_dataPath.Enabled = False
                    txt_M2_scanSec.Enabled = False
                    btn_M2_Connect.Enabled = False
                    btn_M2_Disconnect.Enabled = True
                    btn_M2_selectPath.Enabled = False
                    btn_M2_Connect.Visible = False
                    btn_M2_Disconnect.Visible = False

                    M2ReadDeviceRandom()
                    '連線成功時開啟timer
                    timer_M2_Datamation.Interval = Convert.ToInt32(txt_M2_scanSec.Text) * 1000 '時間單位:秒
                    timer_M2_Datamation.Enabled = True
                    timer_M2_Event.Enabled = True

                    'GetM2AlarmBlockValue()

                    ''2014/12/01
                    Dim unused1 = myPLC_Mitsubishi_M2.SetDevice("D4558", 0) 'D4558歸零,預防中斷連線後的恢復連線造成誤動作

                End If

                '在選擇路徑下建立新資料夾
                If Dir(txt_M2_dataPath.Text + "\" + "Data", vbDirectory) = "" Then
                    MkDir(txt_M2_dataPath.Text + "\" + "Data")
                End If

                If Dir(txt_M2_dataPath.Text + "\" + "Event", vbDirectory) = "" Then
                    MkDir(txt_M2_dataPath.Text + "\" + "Event")
                End If

            End If

        Catch ex As Exception
            Dim unused = MessageBox.Show(ex.ToString)
        End Try
    End Sub

    Private Sub M3_connectPLC()
        Try

            '條件都成立才能Connect
            If txt_M3_dataPath.Text = "" Or txt_M3_dataPath.Text = "存檔路徑" Then
                Dim unused6 = MessageBox.Show("未選存檔路徑/No file path")
            ElseIf Convert.ToInt32(txt_M3_scanSec.Text) <= 0 Then
                Dim unused5 = MessageBox.Show("記錄間隔時間不可設0/Time <= 0")
                'ElseIf Convert.ToInt32(txt_M3_scanSec.Text) > 64 Then   'Timer Max 64767
                '    MessageBox.Show("Time 不能超過64秒")
            Else
                myFileOutput_M3.OutputPath = (txt_M3_dataPath.Text + "\") & "Data"

                'Connect to PLC
                myPLC_Mitsubishi_M3 = New PLC_MITSUBISHI(Combo_M3_StationNo.Text)
                Dim unused4 = myPLC_Mitsubishi_M3.Disconnect()
                Dim unused3 = myPLC_Mitsubishi_M3.Connect()

                '連線成功時會得到true回傳值, 關閉combobox代表連線成功
                If myPLC_Mitsubishi_M3.CommLineOpen = False Then
                    Dim unused2 = MessageBox.Show("無可連接PLC" & vbCrLf & "PLC connect Error.")
                Else
                    'PLC連線後把一些物件關閉
                    Combo_M3_StationNo.Enabled = False
                    txt_M3_dataPath.Enabled = False
                    txt_M3_scanSec.Enabled = False
                    btn_M3_Connect.Enabled = False
                    btn_M3_Disconnect.Enabled = True
                    btn_M3_selectPath.Enabled = False
                    btn_M3_Connect.Visible = False
                    btn_M3_Disconnect.Visible = False

                    M3ReadDeviceRandom()
                    '連線成功時開啟timer
                    timer_M3_Datamation.Interval = Convert.ToInt32(txt_M3_scanSec.Text) * 1000 '時間單位:秒
                    timer_M3_Datamation.Enabled = True
                    timer_M3_Event.Enabled = True

                    'GetM3AlarmBlockValue()

                    ''2014/12/01
                    Dim unused1 = myPLC_Mitsubishi_M3.SetDevice("D4558", 0) 'D4558歸零,預防中斷連線後的恢復連線造成誤動作

                End If
                '在選擇路徑下建立新資料夾
                If Dir(txt_M3_dataPath.Text + "\" + "Data", vbDirectory) = "" Then
                    MkDir(txt_M3_dataPath.Text + "\" + "Data")
                End If

                If Dir(txt_M3_dataPath.Text + "\" + "Event", vbDirectory) = "" Then
                    MkDir(txt_M3_dataPath.Text + "\" + "Event")
                End If
            End If

        Catch ex As Exception
            Dim unused = MessageBox.Show(ex.ToString)
        End Try
    End Sub

    Private Sub M4_connectPLC()
        Try

            '條件都成立才能Connect
            If txt_M4_dataPath.Text = "" Or txt_M4_dataPath.Text = "存檔路徑" Then
                Dim unused6 = MessageBox.Show("未選存檔路徑/No file path")
            ElseIf Convert.ToInt32(txt_M4_scanSec.Text) <= 0 Then
                Dim unused5 = MessageBox.Show("記錄間隔時間不可設0/Time <= 0")
                'ElseIf Convert.ToInt32(txt_M4_scanSec.Text) > 64 Then   'Timer Max 64767
                '    MessageBox.Show("Time 不能超過64秒")
            Else
                myFileOutput_M4.OutputPath = (txt_M4_dataPath.Text + "\") & "Data"

                'Connect to PLC
                myPLC_Mitsubishi_M4 = New PLC_MITSUBISHI(Combo_M4_StationNo.Text)
                Dim unused4 = myPLC_Mitsubishi_M4.Disconnect()
                Dim unused3 = myPLC_Mitsubishi_M4.Connect()

                '連線成功時會得到true回傳值, 關閉combobox代表連線成功
                If myPLC_Mitsubishi_M4.CommLineOpen = False Then
                    Dim unused2 = MessageBox.Show("無可連接PLC" & vbCrLf & "PLC connect Error.")
                Else
                    'PLC連線後把一些物件關閉
                    Combo_M4_StationNo.Enabled = False
                    txt_M4_dataPath.Enabled = False
                    txt_M4_scanSec.Enabled = False
                    btn_M4_Connect.Enabled = False
                    btn_M4_Disconnect.Enabled = True
                    btn_M4_selectPath.Enabled = False
                    btn_M4_Connect.Visible = False
                    btn_M4_Disconnect.Visible = False

                    M4ReadDeviceRandom()
                    '連線成功時開啟timer
                    timer_M4_Datamation.Interval = Convert.ToInt32(txt_M4_scanSec.Text) * 1000 '時間單位:秒
                    timer_M4_Datamation.Enabled = True
                    timer_M4_Event.Enabled = True

                    'GetM4AlarmBlockValue()

                    ''2014/12/01
                    Dim unused1 = myPLC_Mitsubishi_M4.SetDevice("D4558", 0) 'D4558歸零,預防中斷連線後的恢復連線造成誤動作

                End If
                '在選擇路徑下建立新資料夾
                If Dir(txt_M4_dataPath.Text + "\" + "Data", vbDirectory) = "" Then
                    MkDir(txt_M4_dataPath.Text + "\" + "Data")
                End If

                If Dir(txt_M4_dataPath.Text + "\" + "Event", vbDirectory) = "" Then
                    MkDir(txt_M4_dataPath.Text + "\" + "Event")
                End If
            End If

        Catch ex As Exception
            Dim unused = MessageBox.Show(ex.ToString)
        End Try
    End Sub
#End Region

#Region "SetRecipe"
    Private Function M1CheckRecipe(ByVal tmpRow As DataRow, ByVal tmpRowIndex As Integer,
                                   ByVal StringAry() As String,
                                   ByVal isVisualLot As Boolean) As Boolean

        M1dtRecipe = GetRecipeTable(StringAry)
        Dim errorMessage = StringAry(6)


        If errorMessage = "" And M1dtRecipe IsNot Nothing Then
            M1machimeNo = StringAry(4)
            M1recipeName = StringAry(9)

            If isVisualLot Then
                M1selectRecipeTempLimitUp = M1dtRecipe.Rows(0).Item("預熱上限") '預熱上限
                M1selectRecipeTempLimitDown = M1dtRecipe.Rows(0).Item("預熱下限") '預熱下限
                M1useSection = CShort(M1dtRecipe.Rows(0).Item("段數")) '段數
            Else
                M1selectRecipeTempLimitUp = M1dtRecipe.Rows(0).Item("預熱上限")
                M1selectRecipeTempLimitDown = M1dtRecipe.Rows(0).Item("預熱下限")
                M1useSection = CShort(M1dtRecipe.Rows(0).Item("段數"))
            End If

            '比對多批配方
            If tmpRowIndex = 0 Then
                FirstLotRecipeTableCompare = Nothing
                FirstLotRecipeTableCompare = M1dtRecipe.Copy
            Else
                For i = 0 To M1useSection - 1
                    If M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString <>
                        FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString Then
                        Dim unused3 = MsgBox(tmpRow.Item("LotNo").ToString & "目標溫度配方不同", 16, "警告")

                        Try
                            Dim unused2 = RecipeService_WS_Baking.InsertEPLAlertSpecLog(dtMachineSetting.Rows(0).Item("MachineNo"),
                                                                          dtFormName.Rows(0).Item("SetName"),
                                                                          M1ReportCH, "E1",
                                                                          txt_M1_批號.Text, txt_M1_料號.Text, txt_M1_UID.Text,
                                                                          InsertEPLAlertSpecLogToString(M1recipeName,
                                                                                                     "第" & (i + 1) & "段_目標溫度",
                                                                                                     M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString, "",
                                                                                                     FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString, ""), "E1(Spec NG)")
                        Catch ex As Exception

                        End Try
                        Return False
                    End If

                    If M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString <>
                       FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString Then
                        Dim unused1 = MsgBox(tmpRow.Item("LotNo").ToString & "恆溫時間配方不同", 16, "警告")

                        Try
                            Dim unused = RecipeService_WS_Baking.InsertEPLAlertSpecLog(dtMachineSetting.Rows(0).Item("MachineNo"),
                                                                          dtFormName.Rows(0).Item("SetName"),
                                                                          M1ReportCH, "E1",
                                                                          txt_M1_批號.Text, txt_M1_料號.Text, txt_M1_UID.Text,
                                                                          InsertEPLAlertSpecLogToString(M1recipeName,
                                                                                                     "第" & (i + 1) & "段_恆溫時間",
                                                                                                     M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString, "",
                                                                                                     FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString, ""), "E1(Spec NG)")
                        Catch ex As Exception

                        End Try
                        Return False
                    End If
                Next
            End If
        Else
            Return False
        End If
        Return True
    End Function

    Private Function M1SetRecipe(ByVal isVisualLot As Boolean) As Boolean
        Dim SetRecipeNameToPLC() As Integer = Nothing

        If M1dtRecipe IsNot Nothing Then
            '20150729 Set RecipeName To PLC
            If M1recipeName.Length > 0 Then
                SetRecipeNameToPLC = BarcodeStringToAsciiHex(M1recipeName, 8) 'D1080~D1087
            End If

            If isVisualLot Then
                '收到VisualLot
                'M1useSection = M1dtRecipe.Columns.Count / 2
                myTextLogger.Info("M1SetRecipe " & isVisualLot & "虛擬批配方")

                'IT給
                For i = 0 To M1useSection - 1
                    M1targetTemperature(i) = M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                'IT給
                For i = 0 To M1useSection - 1
                    'M1heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                    M1heatingTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M1useSection - 1
                    M1heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                'IT給
                For i = 0 To M1useSection - 1
                    M1thermostaticTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M1useSection - 1
                    'M1thermostaticAlarmTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                    M1thermostaticAlarmTime(i) = CInt(M1thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                '內建給
                'M1dropTempTime = CInt((dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString
                'M1dropTempTime = CInt(5 * 10).ToString
                myTextLogger.Info("使用IT虛擬批降溫時間 " & M1dtRecipe.Rows(0).Item("降溫時間"))
                M1dropTempTime = CInt(M1dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
            Else
                '收到完整配方
                myTextLogger.Info("M1SetRecipe " & isVisualLot & "正常批配方")

                For i = 0 To M1useSection - 1
                    M1targetTemperature(i) = M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                For i = 0 To M1useSection - 1
                    'M1heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                    M1heatingTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                For i = 0 To M1useSection - 1
                    'M1heatingAlarmTime(i) = CInt((M1dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段_升溫警報時間")) * 10).ToString
                    M1heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                For i = 0 To M1useSection - 1
                    M1thermostaticTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                For i = 0 To M1useSection - 1
                    'M1thermostaticAlarmTime(i) = CInt((M1dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                    M1thermostaticAlarmTime(i) = CInt(M1thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                If M1dtRecipe.Rows(0).Item("降溫時間") = "-1" Then
                    myTextLogger.Info("使用內建降溫時間 " & dtDefaultRecipe.Rows(0).Item("降溫時間"))
                    M1dropTempTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString
                Else
                    myTextLogger.Info("使用IT降溫時間 " & M1dtRecipe.Rows(0).Item("降溫時間"))
                    M1dropTempTime = CInt(M1dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
                End If

            End If

            lab_M1targetTmp1_2.Text = M1targetTemperature(0)
            lab_M1targetTmp2_2.Text = M1targetTemperature(1)
            lab_M1targetTmp3_2.Text = M1targetTemperature(2)
            lab_M1targetTmp4_2.Text = M1targetTemperature(3)
            lab_M1targetTmp5_2.Text = M1targetTemperature(4)
            lab_M1targetTmp6_2.Text = M1targetTemperature(5)

            lab_M1heatingTime1_2.Text = (CInt(M1heatingTime(0)) / 10).ToString
            lab_M1heatingTime2_2.Text = (CInt(M1heatingTime(1)) / 10).ToString
            lab_M1heatingTime3_2.Text = (CInt(M1heatingTime(2)) / 10).ToString
            lab_M1heatingTime4_2.Text = (CInt(M1heatingTime(3)) / 10).ToString
            lab_M1heatingTime5_2.Text = (CInt(M1heatingTime(4)) / 10).ToString
            lab_M1heatingTime6_2.Text = (CInt(M1heatingTime(5)) / 10).ToString

            lab_M1heatingAlarmTime1_2.Text = (CInt(M1heatingAlarmTime(0)) / 10).ToString
            lab_M1heatingAlarmTime2_2.Text = (CInt(M1heatingAlarmTime(1)) / 10).ToString
            lab_M1heatingAlarmTime3_2.Text = (CInt(M1heatingAlarmTime(2)) / 10).ToString
            lab_M1heatingAlarmTime4_2.Text = (CInt(M1heatingAlarmTime(3)) / 10).ToString
            lab_M1heatingAlarmTime5_2.Text = (CInt(M1heatingAlarmTime(4)) / 10).ToString
            lab_M1heatingAlarmTime6_2.Text = (CInt(M1heatingAlarmTime(5)) / 10).ToString

            lab_M1thermostaticTime1_2.Text = (CInt(M1thermostaticTime(0)) / 10).ToString
            lab_M1thermostaticTime2_2.Text = (CInt(M1thermostaticTime(1)) / 10).ToString
            lab_M1thermostaticTime3_2.Text = (CInt(M1thermostaticTime(2)) / 10).ToString
            lab_M1thermostaticTime4_2.Text = (CInt(M1thermostaticTime(3)) / 10).ToString
            lab_M1thermostaticTime5_2.Text = (CInt(M1thermostaticTime(4)) / 10).ToString
            lab_M1thermostaticTime6_2.Text = (CInt(M1thermostaticTime(5)) / 10).ToString

            lab_M1thermostaticAlarmTime1_2.Text = (CInt(M1thermostaticAlarmTime(0)) / 10).ToString
            lab_M1thermostaticAlarmTime2_2.Text = (CInt(M1thermostaticAlarmTime(1)) / 10).ToString
            lab_M1thermostaticAlarmTime3_2.Text = (CInt(M1thermostaticAlarmTime(2)) / 10).ToString
            lab_M1thermostaticAlarmTime4_2.Text = (CInt(M1thermostaticAlarmTime(3)) / 10).ToString
            lab_M1thermostaticAlarmTime5_2.Text = (CInt(M1thermostaticAlarmTime(4)) / 10).ToString
            lab_M1thermostaticAlarmTime6_2.Text = (CInt(M1thermostaticAlarmTime(5)) / 10).ToString

            txt_M1_selectRecipeResult.Text = M1selectRecipeTempLimitUp + "℃預熱上限 " + M1selectRecipeTempLimitDown + "℃預熱下限 " + (CInt(M1dropTempTime) / 10).ToString + "分降溫 " + "使用段數:" + M1useSection.ToString

            lab_M1_resultRecipeName.Text = "RecipeName:" & M1recipeName

            ''''''''''''''''''''''輸入配方================================================================================'''''''''''''''''''''''''''''               
            If M1selectRecipeTempLimitUp = "" And M1selectRecipeTempLimitDown = "" Then
                M1selectRecipeTempLimitUp = "999"
                M1selectRecipeTempLimitDown = "0"
            End If
            If M1selectRecipeTempLimitUp = "0" And M1selectRecipeTempLimitDown = "0" Then    '檢查預熱溫度
                M1selectRecipeTempLimitUp = "999"
                M1selectRecipeTempLimitDown = "0"
            End If
            If M1selectRecipeTempLimitUp = "0" Or M1selectRecipeTempLimitUp = "" Then
                M1selectRecipeTempLimitUp = "999"
            End If
            If M1selectRecipeTempLimitDown = "0" Or M1selectRecipeTempLimitDown = "" Then
                M1selectRecipeTempLimitDown = "0"
            End If

            '設定Recipe參數: 目標溫度, 昇溫時間, 昇溫時間警報, 恆溫時間, 恆溫時間警報
            Dim unused45 = myPLC_Mitsubishi_M1.SetDevice("D1000", Val(M1targetTemperature(0)))
            Dim unused44 = myPLC_Mitsubishi_M1.SetDevice("D1001", Val(M1targetTemperature(1)))
            Dim unused43 = myPLC_Mitsubishi_M1.SetDevice("D1002", Val(M1targetTemperature(2)))
            Dim unused42 = myPLC_Mitsubishi_M1.SetDevice("D1003", Val(M1targetTemperature(3)))
            Dim unused41 = myPLC_Mitsubishi_M1.SetDevice("D1004", Val(M1targetTemperature(4)))
            Dim unused40 = myPLC_Mitsubishi_M1.SetDevice("D1005", Val(M1targetTemperature(5)))

            Dim unused39 = myPLC_Mitsubishi_M1.SetDevice("D1060", Val(M1heatingTime(0)))
            Dim unused38 = myPLC_Mitsubishi_M1.SetDevice("D1061", Val(M1heatingTime(1)))
            Dim unused37 = myPLC_Mitsubishi_M1.SetDevice("D1062", Val(M1heatingTime(2)))
            Dim unused36 = myPLC_Mitsubishi_M1.SetDevice("D1063", Val(M1heatingTime(3)))
            Dim unused35 = myPLC_Mitsubishi_M1.SetDevice("D1064", Val(M1heatingTime(4)))
            Dim unused34 = myPLC_Mitsubishi_M1.SetDevice("D1065", Val(M1heatingTime(5)))

            Dim unused33 = myPLC_Mitsubishi_M1.SetDevice("D1030", Val(M1heatingAlarmTime(0)))
            Dim unused32 = myPLC_Mitsubishi_M1.SetDevice("D1031", Val(M1heatingAlarmTime(1)))
            Dim unused31 = myPLC_Mitsubishi_M1.SetDevice("D1032", Val(M1heatingAlarmTime(2)))
            Dim unused30 = myPLC_Mitsubishi_M1.SetDevice("D1033", Val(M1heatingAlarmTime(3)))
            Dim unused29 = myPLC_Mitsubishi_M1.SetDevice("D1034", Val(M1heatingAlarmTime(4)))
            Dim unused28 = myPLC_Mitsubishi_M1.SetDevice("D1035", Val(M1heatingAlarmTime(5)))

            Dim unused27 = myPLC_Mitsubishi_M1.SetDevice("D1015", Val(M1thermostaticTime(0)))
            Dim unused26 = myPLC_Mitsubishi_M1.SetDevice("D1016", Val(M1thermostaticTime(1)))
            Dim unused25 = myPLC_Mitsubishi_M1.SetDevice("D1017", Val(M1thermostaticTime(2)))
            Dim unused24 = myPLC_Mitsubishi_M1.SetDevice("D1018", Val(M1thermostaticTime(3)))
            Dim unused23 = myPLC_Mitsubishi_M1.SetDevice("D1019", Val(M1thermostaticTime(4)))
            Dim unused22 = myPLC_Mitsubishi_M1.SetDevice("D1020", Val(M1thermostaticTime(5)))

            Dim unused21 = myPLC_Mitsubishi_M1.SetDevice("D1045", Val(M1thermostaticAlarmTime(0)))
            Dim unused20 = myPLC_Mitsubishi_M1.SetDevice("D1046", Val(M1thermostaticAlarmTime(1)))
            Dim unused19 = myPLC_Mitsubishi_M1.SetDevice("D1047", Val(M1thermostaticAlarmTime(2)))
            Dim unused18 = myPLC_Mitsubishi_M1.SetDevice("D1048", Val(M1thermostaticAlarmTime(3)))
            Dim unused17 = myPLC_Mitsubishi_M1.SetDevice("D1049", Val(M1thermostaticAlarmTime(4)))
            Dim unused16 = myPLC_Mitsubishi_M1.SetDevice("D1050", Val(M1thermostaticAlarmTime(5)))

            Dim unused15 = myPLC_Mitsubishi_M1.SetDevice("D1076", Val(M1dropTempTime)) '降溫時間
            Dim unused14 = myPLC_Mitsubishi_M1.SetDevice("D1075", Val(M1useSection)) '使用段數
            'myPLC_Mitsubishi_M1.SetDevice("D4556", 1) 'PLC防呆0→1
            Dim unused13 = myPLC_Mitsubishi_M1.SetDevice("D1089", M1dtRecipe.Rows(0).Item("模式")) 'myPLC_Mitsubishi.SetDevice("D1089", 0) '氮氣mode→0
            If Not DropTimeReCheck(myPLC_Mitsubishi_M1, CShort(M1dropTempTime), M1dtRecipe, "D1076") Then
                Dim unused12 = MsgBox("降溫時間比對異常." & vbCrLf & " DropTemperature Error.", 16, "警告")
                myTextLogger.Info("降溫時間比對異常.")
                Return False
            End If

            '即時更新人機畫面, 使用段數,第一段升溫時間,第一段目標溫度
            Dim unused11 = myPLC_Mitsubishi_M1.SetDevice("D775", Val(M1useSection))
            Dim unused10 = myPLC_Mitsubishi_M1.SetDevice("D75", Val(M1heatingTime(0)))
            Dim unused9 = myPLC_Mitsubishi_M1.SetDevice("D31", Val(M1targetTemperature(0)))

            '20150729 Set RecipeName To PLC
            If M1recipeName.Length > 0 Then
                For i = 0 To 7  'D1080~D1087
                    Dim unused8 = myPLC_Mitsubishi_M1.SetDevice("D" & (i + 1080), SetRecipeNameToPLC(i))
                Next
            End If

            ''''''''''''''''''''''================================================================================'''''''''''''''''''''''''''''
            If M1nowTmp > CShort(M1selectRecipeTempLimitUp) Then    '檢查預熱溫度
                Dim unused7 = MsgBox("溫度超過預熱上限, 請檢查." & vbCrLf & "Temperature is over limit.", 16, "警告")
                M1checkOK = False
                Return False
            ElseIf M1nowTmp < CShort(M1selectRecipeTempLimitDown) Then    '檢查預熱溫度
                Dim unused6 = MsgBox("溫度未達到預熱下限, 請檢查." & vbCrLf & "Temperature is down of limit.", 16, "警告")
                M1checkOK = False
                Return False
                'ElseIf M1SelectRecipeNumber <> 1 Then
                '    M1checkOK = False
                '    MsgBox("機台請設定在程式1." & vbCrLf & "Please set to Recipe 1.", CType(64, MsgBoxStyle), "配方選擇錯誤")
                '    Return False
            Else
                Dim unused5 = myPLC_Mitsubishi_M1.SetDevice("D4556", 1) 'PLC防呆0→1
                Dim unused4 = myPLC_Mitsubishi_M1.SetDevice("M50", 1) '手動切自動20150415
                Dim unused3 = myPLC_Mitsubishi_M1.SetDevice("M7500", 0) '烤箱程式結束訊號Flag
                myTextLogger.Info("M1 START M7500 OFF.")
                myTextLogger.Info("M7500:" & Get_DM_Value(myPLC_Mitsubishi_M1, "M7500") & " M718:" & Get_DM_Value(myPLC_Mitsubishi_M1, "M718"))
                M1checkOK = False
                'MsgBox("OK,機台可以啟動", CType(64, MsgBoxStyle), "訊息")
                If isVisualLot Then
                    Dim unused2 = MsgBox("使用虛擬批配方,Recipe參數設定完成." & vbCrLf & "Setting VisualLot Recipe Finish.", 64, "設定完成")
                Else
                    Dim unused1 = MsgBox("使用正常批配方,Recipe參數設定完成." & vbCrLf & "Setting NormalLot Recipe Finish.", 64, "設定完成")
                End If
            End If
        Else
            M1checkOK = False
            Dim unused = MsgBox("配方表為空值/M1dtRecipe Is Nothing", 16, "警告")
            Return False
        End If

        Return True
    End Function
    Private Function M1SetRecipe2(ByVal isVisualLot As Boolean, ByVal plc As PLC_MITSUBISHI) As Boolean

        If M1dtRecipe IsNot Nothing Then
            '20150729 Set RecipeName To PLC
            If M1recipeName.Length > 0 Then
                'Dim SetRecipeNameToPLC() As Integer = BarcodeStringToAsciiHex(M1recipeName, 8) 'D1080~D1087
            End If
            M1useSection = CShort(M1dtRecipe.Rows(0).Item("段數"))

            If isVisualLot Then
                '收到VisualLot
                'M1useSection = M1dtRecipe.Columns.Count / 2
                myTextLogger.Info("M1SetRecipe " & isVisualLot & "虛擬批配方")

                'IT給
                For i = 0 To M1useSection - 1
                    M1targetTemperature(i) = M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                'IT給
                For i = 0 To M1useSection - 1
                    M1heatingTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M1useSection - 1
                    M1heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                'IT給
                For i = 0 To M1useSection - 1
                    M1thermostaticTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M1useSection - 1
                    M1thermostaticAlarmTime(i) = CInt(M1thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                '內建給
                'M1dropTempTime = CInt((dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString
                'M1dropTempTime = CInt(5 * 10).ToString
                myTextLogger.Info("使用IT虛擬批降溫時間 " & M1dtRecipe.Rows(0).Item("降溫時間"))
                M1dropTempTime = CInt(M1dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
            Else
                '收到完整配方
                myTextLogger.Info("M1SetRecipe " & isVisualLot & "正常批配方")

                For i = 0 To M1useSection - 1
                    M1targetTemperature(i) = M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                For i = 0 To M1useSection - 1
                    'M1heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                    M1heatingTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                For i = 0 To M1useSection - 1
                    'M1heatingAlarmTime(i) = CInt((M1dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段_升溫警報時間")) * 10).ToString
                    M1heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                For i = 0 To M1useSection - 1
                    M1thermostaticTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                For i = 0 To M1useSection - 1
                    'M1thermostaticAlarmTime(i) = CInt((M1dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                    M1thermostaticAlarmTime(i) = CInt(M1thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                If M1dtRecipe.Rows(0).Item("降溫時間") = "-1" Then
                    myTextLogger.Info("使用內建降溫時間 " & dtDefaultRecipe.Rows(0).Item("降溫時間"))
                    M1dropTempTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString
                Else
                    myTextLogger.Info("使用IT降溫時間 " & M1dtRecipe.Rows(0).Item("降溫時間"))
                    M1dropTempTime = CInt(M1dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
                End If

            End If

            lab_M1targetTmp1_2.Text = M1targetTemperature(0)
            lab_M1targetTmp2_2.Text = M1targetTemperature(1)
            lab_M1targetTmp3_2.Text = M1targetTemperature(2)
            lab_M1targetTmp4_2.Text = M1targetTemperature(3)
            lab_M1targetTmp5_2.Text = M1targetTemperature(4)
            lab_M1targetTmp6_2.Text = M1targetTemperature(5)

            lab_M1heatingTime1_2.Text = (CInt(M1heatingTime(0)) / 10).ToString
            lab_M1heatingTime2_2.Text = (CInt(M1heatingTime(1)) / 10).ToString
            lab_M1heatingTime3_2.Text = (CInt(M1heatingTime(2)) / 10).ToString
            lab_M1heatingTime4_2.Text = (CInt(M1heatingTime(3)) / 10).ToString
            lab_M1heatingTime5_2.Text = (CInt(M1heatingTime(4)) / 10).ToString
            lab_M1heatingTime6_2.Text = (CInt(M1heatingTime(5)) / 10).ToString

            lab_M1heatingAlarmTime1_2.Text = (CInt(M1heatingAlarmTime(0)) / 10).ToString
            lab_M1heatingAlarmTime2_2.Text = (CInt(M1heatingAlarmTime(1)) / 10).ToString
            lab_M1heatingAlarmTime3_2.Text = (CInt(M1heatingAlarmTime(2)) / 10).ToString
            lab_M1heatingAlarmTime4_2.Text = (CInt(M1heatingAlarmTime(3)) / 10).ToString
            lab_M1heatingAlarmTime5_2.Text = (CInt(M1heatingAlarmTime(4)) / 10).ToString
            lab_M1heatingAlarmTime6_2.Text = (CInt(M1heatingAlarmTime(5)) / 10).ToString

            lab_M1thermostaticTime1_2.Text = (CInt(M1thermostaticTime(0)) / 10).ToString
            lab_M1thermostaticTime2_2.Text = (CInt(M1thermostaticTime(1)) / 10).ToString
            lab_M1thermostaticTime3_2.Text = (CInt(M1thermostaticTime(2)) / 10).ToString
            lab_M1thermostaticTime4_2.Text = (CInt(M1thermostaticTime(3)) / 10).ToString
            lab_M1thermostaticTime5_2.Text = (CInt(M1thermostaticTime(4)) / 10).ToString
            lab_M1thermostaticTime6_2.Text = (CInt(M1thermostaticTime(5)) / 10).ToString

            lab_M1thermostaticAlarmTime1_2.Text = (CInt(M1thermostaticAlarmTime(0)) / 10).ToString
            lab_M1thermostaticAlarmTime2_2.Text = (CInt(M1thermostaticAlarmTime(1)) / 10).ToString
            lab_M1thermostaticAlarmTime3_2.Text = (CInt(M1thermostaticAlarmTime(2)) / 10).ToString
            lab_M1thermostaticAlarmTime4_2.Text = (CInt(M1thermostaticAlarmTime(3)) / 10).ToString
            lab_M1thermostaticAlarmTime5_2.Text = (CInt(M1thermostaticAlarmTime(4)) / 10).ToString
            lab_M1thermostaticAlarmTime6_2.Text = (CInt(M1thermostaticAlarmTime(5)) / 10).ToString

            txt_M1_selectRecipeResult.Text = M1selectRecipeTempLimitUp + "℃預熱上限 " + M1selectRecipeTempLimitDown + "℃預熱下限 " + (CInt(M1dropTempTime) / 10).ToString + "分降溫 " + "使用段數:" + M1useSection.ToString

            lab_M1_resultRecipeName.Text = "RecipeName:" & M1recipeName

            ''''''''''''''''''''''輸入配方================================================================================'''''''''''''''''''''''''''''               
            If M1selectRecipeTempLimitUp = "" And M1selectRecipeTempLimitDown = "" Then
                M1selectRecipeTempLimitUp = "999"
                M1selectRecipeTempLimitDown = "0"
            End If
            If M1selectRecipeTempLimitUp = "0" And M1selectRecipeTempLimitDown = "0" Then    '檢查預熱溫度
                M1selectRecipeTempLimitUp = "999"
                M1selectRecipeTempLimitDown = "0"
            End If
            If M1selectRecipeTempLimitUp = "0" Or M1selectRecipeTempLimitUp = "" Then
                M1selectRecipeTempLimitUp = "999"
            End If
            If M1selectRecipeTempLimitDown = "0" Or M1selectRecipeTempLimitDown = "" Then
                M1selectRecipeTempLimitDown = "0"
            End If

            '設定Recipe參數: 目標溫度, 昇溫時間, 昇溫時間警報, 恆溫時間, 恆溫時間警報
            Dim unused45 = plc.SetDevice("D10000", Val(M1targetTemperature(0)))
            Dim unused44 = plc.SetDevice("D10001", Val(M1targetTemperature(1)))
            Dim unused43 = plc.SetDevice("D10002", Val(M1targetTemperature(2)))
            Dim unused42 = plc.SetDevice("D10003", Val(M1targetTemperature(3)))
            Dim unused41 = plc.SetDevice("D10004", Val(M1targetTemperature(4)))
            Dim unused40 = plc.SetDevice("D10005", Val(M1targetTemperature(5)))

            Dim unused39 = plc.SetDevice("D10040", Val(M1heatingTime(0)))
            Dim unused38 = plc.SetDevice("D10041", Val(M1heatingTime(1)))
            Dim unused37 = plc.SetDevice("D10042", Val(M1heatingTime(2)))
            Dim unused36 = plc.SetDevice("D10043", Val(M1heatingTime(3)))
            Dim unused35 = plc.SetDevice("D10044", Val(M1heatingTime(4)))
            Dim unused34 = plc.SetDevice("D10045", Val(M1heatingTime(5)))

            Dim unused33 = plc.SetDevice("D10020", Val(M1heatingAlarmTime(0)))
            Dim unused32 = plc.SetDevice("D10021", Val(M1heatingAlarmTime(1)))
            Dim unused31 = plc.SetDevice("D10022", Val(M1heatingAlarmTime(2)))
            Dim unused30 = plc.SetDevice("D10023", Val(M1heatingAlarmTime(3)))
            Dim unused29 = plc.SetDevice("D10024", Val(M1heatingAlarmTime(4)))
            Dim unused28 = plc.SetDevice("D10025", Val(M1heatingAlarmTime(5)))

            Dim unused27 = plc.SetDevice("D10010", Val(M1thermostaticTime(0)))
            Dim unused26 = plc.SetDevice("D10011", Val(M1thermostaticTime(1)))
            Dim unused25 = plc.SetDevice("D10012", Val(M1thermostaticTime(2)))
            Dim unused24 = plc.SetDevice("D10013", Val(M1thermostaticTime(3)))
            Dim unused23 = plc.SetDevice("D10014", Val(M1thermostaticTime(4)))
            Dim unused22 = plc.SetDevice("D10015", Val(M1thermostaticTime(5)))

            Dim unused21 = plc.SetDevice("D10030", Val(M1thermostaticAlarmTime(0)))
            Dim unused20 = plc.SetDevice("D10031", Val(M1thermostaticAlarmTime(1)))
            Dim unused19 = plc.SetDevice("D10032", Val(M1thermostaticAlarmTime(2)))
            Dim unused18 = plc.SetDevice("D10033", Val(M1thermostaticAlarmTime(3)))
            Dim unused17 = plc.SetDevice("D10034", Val(M1thermostaticAlarmTime(4)))
            Dim unused16 = plc.SetDevice("D10035", Val(M1thermostaticAlarmTime(5)))

            Dim unused15 = plc.SetDevice("D10051", Val(M1dropTempTime)) '降溫時間
            Dim unused14 = plc.SetDevice("D10050", Val(M1useSection)) '使用段數
            'plc.SetDevice("D4556", 1) 'PLC防呆0→1
            Dim result As Integer = If(M1dtRecipe.Rows.Count = 0 OrElse Not M1dtRecipe.Columns.Contains("模式"), 1, 0)
            Dim output As Object
            If result = 1 Then
                output = M1dtRecipe.Rows(0).Item("模式")
            Else
                output = 0
            End If
            myTextLogger.Info($"M1SetRecipe2 模式:" & output)
            Dim unused13 = plc.SetDevice("D10048", CShort(output)) 'myPLC_Mitsubishi.SetDevice("D1089", 0) '氮氣mode→0 M1dtRecipe.Rows(0).Item("模式")
            'If Not DropTimeReCheck(plc, CShort(M1dropTempTime), M1dtRecipe, "D10051") Then
            '    Dim unused12 = MsgBox("降溫時間比對異常." & vbCrLf & " DropTemperature Error.", 16, "警告")
            '    myTextLogger.Info("降溫時間比對異常.")
            '    Return False
            'End If

            '即時更新人機畫面, 使用段數,第一段升溫時間,第一段目標溫度
            'Dim unused11 = plc.SetDevice("D775", Val(M1useSection))
            'Dim unused10 = plc.SetDevice("D75", Val(M1heatingTime(0)))
            'Dim unused9 = plc.SetDevice("D31", Val(M1targetTemperature(0)))

            '20150729 Set RecipeName To PLC
            'If M1recipeName.Length > 0 Then
            '    For i = 0 To 7  'D1080~D1087
            '        Dim unused8 = plc.SetDevice("D" & (i + 1080), SetRecipeNameToPLC(i))
            '    Next
            'End If
            '20250827
            SetStringToPLC(M1recipeName, "D10080", 16, plc)
            myTextLogger.Info($"M1SetRecipe2 配方名:" & M1recipeName)
            ''''''''''''''''''''''================================================================================'''''''''''''''''''''''''''''
            If M1nowTmp > CShort(M1selectRecipeTempLimitUp) Then    '檢查預熱溫度
                Dim unused7 = MsgBox("溫度超過預熱上限, 請檢查." & vbCrLf & "Temperature is over limit.", 16, "警告")
                M1checkOK = False
                Return False
            ElseIf M1nowTmp < CShort(M1selectRecipeTempLimitDown) Then    '檢查預熱溫度
                Dim unused6 = MsgBox("溫度未達到預熱下限, 請檢查." & vbCrLf & "Temperature is down of limit.", 16, "警告")
                M1checkOK = False
                Return False
                'ElseIf M1SelectRecipeNumber <> 1 Then
                '    M1checkOK = False
                '    MsgBox("機台請設定在程式1." & vbCrLf & "Please set to Recipe 1.", CType(64, MsgBoxStyle), "配方選擇錯誤")
                '    Return False
            Else
                Dim unused5 = plc.SetDevice("M6220", 1) 'PLC防呆0→1
                myTextLogger.Info($"M1SetRecipe2 M6220:SET")
                'Dim unused5 = plc.SetDevice("D4556", 1) 'PLC防呆0→1
                'Dim unused4 = plc.SetDevice("M50", 1) '手動切自動20150415
                'Dim unused3 = plc.SetDevice("M7500", 0) '烤箱程式結束訊號Flag
                'myTextLogger.Info("M1 START M7500 OFF.")
                'myTextLogger.Info("M7500:" & Get_DM_Value(plc, "M7500") & " M718:" & Get_DM_Value(plc, "M718"))
                'M1checkOK = False
                ''MsgBox("OK,機台可以啟動", CType(64, MsgBoxStyle), "訊息")
                'If isVisualLot Then
                '    Dim unused2 = MsgBox("使用虛擬批配方,Recipe參數設定完成." & vbCrLf & "Setting VisualLot Recipe Finish.", 64, "設定完成")
                'Else
                '    Dim unused1 = MsgBox("使用正常批配方,Recipe參數設定完成." & vbCrLf & "Setting NormalLot Recipe Finish.", 64, "設定完成")
                'End If
            End If
        Else
            M1checkOK = False
            Dim unused = MsgBox("配方表為空值/M1dtRecipe Is Nothing", 16, "警告")
            Return False
        End If

        Return True
    End Function
    Private Sub M1SetLabelValue(ByVal isVisualLot As Boolean)
        If isVisualLot Then
            '收到VisualLot
            'M1useSection = M1dtRecipe.Columns.Count / 2
            myTextLogger.Info("M1SetRecipe " & isVisualLot & "虛擬批配方")

            'IT給
            For i = 0 To M1useSection - 1
                M1targetTemperature(i) = M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
            Next

            'IT給
            For i = 0 To M1useSection - 1
                'M1heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                M1heatingTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
            Next

            '內建給
            For i = 0 To M1useSection - 1
                M1heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
            Next

            'IT給
            For i = 0 To M1useSection - 1
                M1thermostaticTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
            Next

            '內建給
            For i = 0 To M1useSection - 1
                'M1thermostaticAlarmTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                M1thermostaticAlarmTime(i) = CInt(M1thermostaticTime(i) + 1).ToString '恆溫時間+1
            Next

            '內建給
            'M1dropTempTime = CInt((dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString
            'M1dropTempTime = CInt(5 * 10).ToString
            myTextLogger.Info("使用IT虛擬批降溫時間 " & M1dtRecipe.Rows(0).Item("降溫時間"))
            M1dropTempTime = CInt(M1dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
        Else
            '收到完整配方
            myTextLogger.Info("M1SetRecipe " & isVisualLot & "正常批配方")

            For i = 0 To M1useSection - 1
                M1targetTemperature(i) = M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
            Next

            For i = 0 To M1useSection - 1
                'M1heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                M1heatingTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
            Next

            For i = 0 To M1useSection - 1
                'M1heatingAlarmTime(i) = CInt((M1dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段_升溫警報時間")) * 10).ToString
                M1heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
            Next

            For i = 0 To M1useSection - 1
                M1thermostaticTime(i) = CInt(M1dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
            Next

            For i = 0 To M1useSection - 1
                'M1thermostaticAlarmTime(i) = CInt((M1dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                M1thermostaticAlarmTime(i) = CInt(M1thermostaticTime(i) + 1).ToString '恆溫時間+1
            Next

            If M1dtRecipe.Rows(0).Item("降溫時間") = "-1" Then
                myTextLogger.Info("使用內建降溫時間 " & dtDefaultRecipe.Rows(0).Item("降溫時間"))
                M1dropTempTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString
            Else
                myTextLogger.Info("使用IT降溫時間 " & M1dtRecipe.Rows(0).Item("降溫時間"))
                M1dropTempTime = CInt(M1dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
            End If

        End If

        lab_M1targetTmp1_2.Text = M1targetTemperature(0)
        lab_M1targetTmp2_2.Text = M1targetTemperature(1)
        lab_M1targetTmp3_2.Text = M1targetTemperature(2)
        lab_M1targetTmp4_2.Text = M1targetTemperature(3)
        lab_M1targetTmp5_2.Text = M1targetTemperature(4)
        lab_M1targetTmp6_2.Text = M1targetTemperature(5)

        lab_M1heatingTime1_2.Text = (CInt(M1heatingTime(0)) / 10).ToString
        lab_M1heatingTime2_2.Text = (CInt(M1heatingTime(1)) / 10).ToString
        lab_M1heatingTime3_2.Text = (CInt(M1heatingTime(2)) / 10).ToString
        lab_M1heatingTime4_2.Text = (CInt(M1heatingTime(3)) / 10).ToString
        lab_M1heatingTime5_2.Text = (CInt(M1heatingTime(4)) / 10).ToString
        lab_M1heatingTime6_2.Text = (CInt(M1heatingTime(5)) / 10).ToString

        lab_M1heatingAlarmTime1_2.Text = (CInt(M1heatingAlarmTime(0)) / 10).ToString
        lab_M1heatingAlarmTime2_2.Text = (CInt(M1heatingAlarmTime(1)) / 10).ToString
        lab_M1heatingAlarmTime3_2.Text = (CInt(M1heatingAlarmTime(2)) / 10).ToString
        lab_M1heatingAlarmTime4_2.Text = (CInt(M1heatingAlarmTime(3)) / 10).ToString
        lab_M1heatingAlarmTime5_2.Text = (CInt(M1heatingAlarmTime(4)) / 10).ToString
        lab_M1heatingAlarmTime6_2.Text = (CInt(M1heatingAlarmTime(5)) / 10).ToString

        lab_M1thermostaticTime1_2.Text = (CInt(M1thermostaticTime(0)) / 10).ToString
        lab_M1thermostaticTime2_2.Text = (CInt(M1thermostaticTime(1)) / 10).ToString
        lab_M1thermostaticTime3_2.Text = (CInt(M1thermostaticTime(2)) / 10).ToString
        lab_M1thermostaticTime4_2.Text = (CInt(M1thermostaticTime(3)) / 10).ToString
        lab_M1thermostaticTime5_2.Text = (CInt(M1thermostaticTime(4)) / 10).ToString
        lab_M1thermostaticTime6_2.Text = (CInt(M1thermostaticTime(5)) / 10).ToString

        lab_M1thermostaticAlarmTime1_2.Text = (CInt(M1thermostaticAlarmTime(0)) / 10).ToString
        lab_M1thermostaticAlarmTime2_2.Text = (CInt(M1thermostaticAlarmTime(1)) / 10).ToString
        lab_M1thermostaticAlarmTime3_2.Text = (CInt(M1thermostaticAlarmTime(2)) / 10).ToString
        lab_M1thermostaticAlarmTime4_2.Text = (CInt(M1thermostaticAlarmTime(3)) / 10).ToString
        lab_M1thermostaticAlarmTime5_2.Text = (CInt(M1thermostaticAlarmTime(4)) / 10).ToString
        lab_M1thermostaticAlarmTime6_2.Text = (CInt(M1thermostaticAlarmTime(5)) / 10).ToString

        txt_M1_selectRecipeResult.Text = M1selectRecipeTempLimitUp + "℃預熱上限 " + M1selectRecipeTempLimitDown + "℃預熱下限 " + (CInt(M1dropTempTime) / 10).ToString + "分降溫 " + "使用段數:" + M1useSection.ToString

        lab_M1_resultRecipeName.Text = "RecipeName:" & M1recipeName
    End Sub
    Private Function M2CheckRecipe(ByVal tmpRow As DataRow, ByVal tmpRowIndex As Integer,
                                   ByVal StringAry() As String,
                                   ByVal isVisualLot As Boolean) As Boolean
        M2dtRecipe = GetRecipeTable(StringAry)
        Dim errorMessage = StringAry(6)


        If errorMessage = "" And M2dtRecipe IsNot Nothing Then
            M2machimeNo = StringAry(4)
            M2recipeName = StringAry(9)

            If isVisualLot Then
                M2selectRecipeTempLimitUp = M2dtRecipe.Rows(0).Item("預熱上限") '預熱上限
                M2selectRecipeTempLimitDown = M2dtRecipe.Rows(0).Item("預熱下限") '預熱下限
                M2useSection = CShort(M2dtRecipe.Rows(0).Item("段數")) '段數
            Else
                M2selectRecipeTempLimitUp = M2dtRecipe.Rows(0).Item("預熱上限")
                M2selectRecipeTempLimitDown = M2dtRecipe.Rows(0).Item("預熱下限")
                M2useSection = CShort(M2dtRecipe.Rows(0).Item("段數"))
            End If

            '比對多批配方
            If tmpRowIndex = 0 Then
                FirstLotRecipeTableCompare = Nothing
                FirstLotRecipeTableCompare = M2dtRecipe.Copy
            Else
                For i = 0 To M2useSection - 1
                    If M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString <>
                        FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString Then
                        Dim unused3 = MsgBox(tmpRow.Item("LotNo").ToString & "目標溫度配方不同", 16, "警告")

                        Try
                            Dim unused2 = RecipeService_WS_Baking.InsertEPLAlertSpecLog(dtMachineSetting.Rows(0).Item("MachineNo"),
                                                                          dtFormName.Rows(0).Item("SetName"),
                                                                          M2ReportCH, "E1",
                                                                          txt_M2_批號.Text, txt_M2_料號.Text, txt_M2_UID.Text,
                                                                          InsertEPLAlertSpecLogToString(M2recipeName,
                                                                                                     "第" & (i + 1) & "段_目標溫度",
                                                                                                     M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString, "",
                                                                                                     FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString, ""), "E1(Spec NG)")
                        Catch ex As Exception

                        End Try
                        Return False
                    End If

                    If M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString <>
                       FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString Then
                        Dim unused1 = MsgBox(tmpRow.Item("LotNo").ToString & "恆溫時間配方不同", 16, "警告")

                        Try
                            Dim unused = RecipeService_WS_Baking.InsertEPLAlertSpecLog(dtMachineSetting.Rows(0).Item("MachineNo"),
                                                                          dtFormName.Rows(0).Item("SetName"),
                                                                          M2ReportCH, "E1",
                                                                          txt_M2_批號.Text, txt_M2_料號.Text, txt_M2_UID.Text,
                                                                          InsertEPLAlertSpecLogToString(M2recipeName,
                                                                                                     "第" & (i + 1) & "段_恆溫時間",
                                                                                                     M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString, "",
                                                                                                     FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString, ""), "E1(Spec NG)")
                        Catch ex As Exception

                        End Try
                        Return False
                    End If
                Next
            End If
        Else
            Return False
        End If
        Return True
    End Function

    Private Function M2SetRecipe(ByVal isVisualLot As Boolean) As Boolean
        Dim SetRecipeNameToPLC() As Integer = Nothing

        If M2dtRecipe IsNot Nothing Then
            '20150729 Set RecipeName To PLC
            If M2recipeName.Length > 0 Then
                SetRecipeNameToPLC = BarcodeStringToAsciiHex(M2recipeName, 8) 'D1080~D1087
            End If

            If isVisualLot Then
                '收到VisualLot
                'M2useSection = M2dtRecipe.Columns.Count / 2
                myTextLogger.Info("M2SetRecipe " & isVisualLot & "虛擬批配方")

                'IT給
                For i = 0 To M2useSection - 1
                    M2targetTemperature(i) = M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                'IT給
                For i = 0 To M2useSection - 1
                    'M2heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                    M2heatingTime(i) = CInt(M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M2useSection - 1
                    M2heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                'IT給
                For i = 0 To M2useSection - 1
                    M2thermostaticTime(i) = CInt(M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M2useSection - 1
                    'M2thermostaticAlarmTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                    M2thermostaticAlarmTime(i) = CInt(M2thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                '內建給
                'M2dropTempTime = CInt((dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString
                'M2dropTempTime = CInt(5 * 10).ToString
                myTextLogger.Info("使用IT虛擬批降溫時間 " & M2dtRecipe.Rows(0).Item("降溫時間"))
                M2dropTempTime = CInt(M2dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
            Else
                '收到完整配方
                myTextLogger.Info("M2SetRecipe " & isVisualLot & "正常批配方")

                For i = 0 To M2useSection - 1
                    M2targetTemperature(i) = M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                For i = 0 To M2useSection - 1
                    'M2heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                    M2heatingTime(i) = CInt(M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                For i = 0 To M2useSection - 1
                    'M2heatingAlarmTime(i) = CInt((M2dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段_升溫警報時間")) * 10).ToString
                    M2heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                For i = 0 To M2useSection - 1
                    M2thermostaticTime(i) = CInt(M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                For i = 0 To M2useSection - 1
                    'M2thermostaticAlarmTime(i) = CInt((M2dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                    M2thermostaticAlarmTime(i) = CInt(M2thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                If M2dtRecipe.Rows(0).Item("降溫時間") = "-1" Then
                    myTextLogger.Info("使用內建降溫時間 " & dtDefaultRecipe.Rows(0).Item("降溫時間"))
                    M2dropTempTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString
                Else
                    myTextLogger.Info("使用IT降溫時間 " & M2dtRecipe.Rows(0).Item("降溫時間"))
                    M2dropTempTime = CInt(M2dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
                End If

            End If

            lab_M2targetTmp1_2.Text = M2targetTemperature(0)
            lab_M2targetTmp2_2.Text = M2targetTemperature(1)
            lab_M2targetTmp3_2.Text = M2targetTemperature(2)
            lab_M2targetTmp4_2.Text = M2targetTemperature(3)
            lab_M2targetTmp5_2.Text = M2targetTemperature(4)
            lab_M2targetTmp6_2.Text = M2targetTemperature(5)

            lab_M2heatingTime1_2.Text = (CInt(M2heatingTime(0)) / 10).ToString
            lab_M2heatingTime2_2.Text = (CInt(M2heatingTime(1)) / 10).ToString
            lab_M2heatingTime3_2.Text = (CInt(M2heatingTime(2)) / 10).ToString
            lab_M2heatingTime4_2.Text = (CInt(M2heatingTime(3)) / 10).ToString
            lab_M2heatingTime5_2.Text = (CInt(M2heatingTime(4)) / 10).ToString
            lab_M2heatingTime6_2.Text = (CInt(M2heatingTime(5)) / 10).ToString

            lab_M2heatingAlarmTime1_2.Text = (CInt(M2heatingAlarmTime(0)) / 10).ToString
            lab_M2heatingAlarmTime2_2.Text = (CInt(M2heatingAlarmTime(1)) / 10).ToString
            lab_M2heatingAlarmTime3_2.Text = (CInt(M2heatingAlarmTime(2)) / 10).ToString
            lab_M2heatingAlarmTime4_2.Text = (CInt(M2heatingAlarmTime(3)) / 10).ToString
            lab_M2heatingAlarmTime5_2.Text = (CInt(M2heatingAlarmTime(4)) / 10).ToString
            lab_M2heatingAlarmTime6_2.Text = (CInt(M2heatingAlarmTime(5)) / 10).ToString

            lab_M2thermostaticTime1_2.Text = (CInt(M2thermostaticTime(0)) / 10).ToString
            lab_M2thermostaticTime2_2.Text = (CInt(M2thermostaticTime(1)) / 10).ToString
            lab_M2thermostaticTime3_2.Text = (CInt(M2thermostaticTime(2)) / 10).ToString
            lab_M2thermostaticTime4_2.Text = (CInt(M2thermostaticTime(3)) / 10).ToString
            lab_M2thermostaticTime5_2.Text = (CInt(M2thermostaticTime(4)) / 10).ToString
            lab_M2thermostaticTime6_2.Text = (CInt(M2thermostaticTime(5)) / 10).ToString

            lab_M2thermostaticAlarmTime1_2.Text = (CInt(M2thermostaticAlarmTime(0)) / 10).ToString
            lab_M2thermostaticAlarmTime2_2.Text = (CInt(M2thermostaticAlarmTime(1)) / 10).ToString
            lab_M2thermostaticAlarmTime3_2.Text = (CInt(M2thermostaticAlarmTime(2)) / 10).ToString
            lab_M2thermostaticAlarmTime4_2.Text = (CInt(M2thermostaticAlarmTime(3)) / 10).ToString
            lab_M2thermostaticAlarmTime5_2.Text = (CInt(M2thermostaticAlarmTime(4)) / 10).ToString
            lab_M2thermostaticAlarmTime6_2.Text = (CInt(M2thermostaticAlarmTime(5)) / 10).ToString

            txt_M2_selectRecipeResult.Text = M2selectRecipeTempLimitUp + "℃預熱上限 " + M2selectRecipeTempLimitDown + "℃預熱下限 " + (CInt(M2dropTempTime) / 10).ToString + "分降溫 " + "使用段數:" + M2useSection.ToString

            lab_M2_resultRecipeName.Text = "RecipeName:" & M2recipeName

            ''''''''''''''''''''''輸入配方================================================================================'''''''''''''''''''''''''''''               
            If M2selectRecipeTempLimitUp = "" And M2selectRecipeTempLimitDown = "" Then
                M2selectRecipeTempLimitUp = "999"
                M2selectRecipeTempLimitDown = "0"
            End If
            If M2selectRecipeTempLimitUp = "0" And M2selectRecipeTempLimitDown = "0" Then    '檢查預熱溫度
                M2selectRecipeTempLimitUp = "999"
                M2selectRecipeTempLimitDown = "0"
            End If
            If M2selectRecipeTempLimitUp = "0" Or M2selectRecipeTempLimitUp = "" Then
                M2selectRecipeTempLimitUp = "999"
            End If
            If M2selectRecipeTempLimitDown = "0" Or M2selectRecipeTempLimitDown = "" Then
                M2selectRecipeTempLimitDown = "0"
            End If

            '設定Recipe參數: 目標溫度, 昇溫時間, 昇溫時間警報, 恆溫時間, 恆溫時間警報
            Dim unused45 = myPLC_Mitsubishi_M2.SetDevice("D1000", Val(M2targetTemperature(0)))
            Dim unused44 = myPLC_Mitsubishi_M2.SetDevice("D1001", Val(M2targetTemperature(1)))
            Dim unused43 = myPLC_Mitsubishi_M2.SetDevice("D1002", Val(M2targetTemperature(2)))
            Dim unused42 = myPLC_Mitsubishi_M2.SetDevice("D1003", Val(M2targetTemperature(3)))
            Dim unused41 = myPLC_Mitsubishi_M2.SetDevice("D1004", Val(M2targetTemperature(4)))
            Dim unused40 = myPLC_Mitsubishi_M2.SetDevice("D1005", Val(M2targetTemperature(5)))

            Dim unused39 = myPLC_Mitsubishi_M2.SetDevice("D1060", Val(M2heatingTime(0)))
            Dim unused38 = myPLC_Mitsubishi_M2.SetDevice("D1061", Val(M2heatingTime(1)))
            Dim unused37 = myPLC_Mitsubishi_M2.SetDevice("D1062", Val(M2heatingTime(2)))
            Dim unused36 = myPLC_Mitsubishi_M2.SetDevice("D1063", Val(M2heatingTime(3)))
            Dim unused35 = myPLC_Mitsubishi_M2.SetDevice("D1064", Val(M2heatingTime(4)))
            Dim unused34 = myPLC_Mitsubishi_M2.SetDevice("D1065", Val(M2heatingTime(5)))

            Dim unused33 = myPLC_Mitsubishi_M2.SetDevice("D1030", Val(M2heatingAlarmTime(0)))
            Dim unused32 = myPLC_Mitsubishi_M2.SetDevice("D1031", Val(M2heatingAlarmTime(1)))
            Dim unused31 = myPLC_Mitsubishi_M2.SetDevice("D1032", Val(M2heatingAlarmTime(2)))
            Dim unused30 = myPLC_Mitsubishi_M2.SetDevice("D1033", Val(M2heatingAlarmTime(3)))
            Dim unused29 = myPLC_Mitsubishi_M2.SetDevice("D1034", Val(M2heatingAlarmTime(4)))
            Dim unused28 = myPLC_Mitsubishi_M2.SetDevice("D1035", Val(M2heatingAlarmTime(5)))

            Dim unused27 = myPLC_Mitsubishi_M2.SetDevice("D1015", Val(M2thermostaticTime(0)))
            Dim unused26 = myPLC_Mitsubishi_M2.SetDevice("D1016", Val(M2thermostaticTime(1)))
            Dim unused25 = myPLC_Mitsubishi_M2.SetDevice("D1017", Val(M2thermostaticTime(2)))
            Dim unused24 = myPLC_Mitsubishi_M2.SetDevice("D1018", Val(M2thermostaticTime(3)))
            Dim unused23 = myPLC_Mitsubishi_M2.SetDevice("D1019", Val(M2thermostaticTime(4)))
            Dim unused22 = myPLC_Mitsubishi_M2.SetDevice("D1020", Val(M2thermostaticTime(5)))

            Dim unused21 = myPLC_Mitsubishi_M2.SetDevice("D1045", Val(M2thermostaticAlarmTime(0)))
            Dim unused20 = myPLC_Mitsubishi_M2.SetDevice("D1046", Val(M2thermostaticAlarmTime(1)))
            Dim unused19 = myPLC_Mitsubishi_M2.SetDevice("D1047", Val(M2thermostaticAlarmTime(2)))
            Dim unused18 = myPLC_Mitsubishi_M2.SetDevice("D1048", Val(M2thermostaticAlarmTime(3)))
            Dim unused17 = myPLC_Mitsubishi_M2.SetDevice("D1049", Val(M2thermostaticAlarmTime(4)))
            Dim unused16 = myPLC_Mitsubishi_M2.SetDevice("D1050", Val(M2thermostaticAlarmTime(5)))

            Dim unused15 = myPLC_Mitsubishi_M2.SetDevice("D1076", Val(M2dropTempTime)) '降溫時間
            Dim unused14 = myPLC_Mitsubishi_M2.SetDevice("D1075", Val(M2useSection)) '使用段數
            'myPLC_Mitsubishi_M2.SetDevice("D4556", 1) 'PLC防呆0→1
            Dim unused13 = myPLC_Mitsubishi_M2.SetDevice("D1089", M2dtRecipe.Rows(0).Item("模式")) 'myPLC_Mitsubishi.SetDevice("D1089", 0) '氮氣mode→0
            If Not DropTimeReCheck(myPLC_Mitsubishi_M2, CShort(M2dropTempTime), M2dtRecipe, "D1076") Then
                Dim unused12 = MsgBox("降溫時間比對異常." & vbCrLf & " DropTemperature Error.", 16, "警告")
                myTextLogger.Info("降溫時間比對異常.")
                Return False
            End If

            '即時更新人機畫面, 使用段數,第一段升溫時間,第一段目標溫度
            Dim unused11 = myPLC_Mitsubishi_M2.SetDevice("D775", Val(M2useSection))
            Dim unused10 = myPLC_Mitsubishi_M2.SetDevice("D75", Val(M2heatingTime(0)))
            Dim unused9 = myPLC_Mitsubishi_M2.SetDevice("D31", Val(M2targetTemperature(0)))

            '20150729 Set RecipeName To PLC
            If M2recipeName.Length > 0 Then
                For i = 0 To 7  'D1080~D1087
                    Dim unused8 = myPLC_Mitsubishi_M2.SetDevice("D" & (i + 1080), SetRecipeNameToPLC(i))
                Next
            End If

            '機台可以啟動
            'M2checkOK = True
            'gv_M2_showData.DataSource = ""
            'MessageBox.Show("CheckIN成功" + txt_M2_selectRecipeResult.Text + " Recipe參數設定完成.")

            ''''''''''''''''''''''================================================================================'''''''''''''''''''''''''''''
            If M2nowTmp > CShort(M2selectRecipeTempLimitUp) Then    '檢查預熱溫度
                Dim unused7 = MsgBox("溫度超過預熱上限, 請檢查." & vbCrLf & "Temperature is over limit.", 16, "警告")
                M2checkOK = False
                Return False
            ElseIf M2nowTmp < CShort(M2selectRecipeTempLimitDown) Then    '檢查預熱溫度
                Dim unused6 = MsgBox("溫度未達到預熱下限, 請檢查." & vbCrLf & "Temperature is down of limit.", 16, "警告")
                M2checkOK = False
                Return False
                'ElseIf M2_D531 <> 1 Then
                '    M2checkOK = False
                '    MsgBox("機台請設定在程式1." & vbCrLf & "Please set to Recipe 1.", CType(64, MsgBoxStyle), "配方選擇錯誤")
                '    Return False
            Else
                Dim unused5 = myPLC_Mitsubishi_M2.SetDevice("D4556", 1) 'PLC防呆0→1
                Dim unused4 = myPLC_Mitsubishi_M2.SetDevice("M50", 1) '手動切自動20150415
                Dim unused3 = myPLC_Mitsubishi_M2.SetDevice("M7500", 0) '烤箱程式結束訊號Flag
                myTextLogger.Info("M2 START M7500 OFF.")
                myTextLogger.Info("M7500:" & Get_DM_Value(myPLC_Mitsubishi_M2, "M7500") & " M718:" & Get_DM_Value(myPLC_Mitsubishi_M2, "M718"))
                M2checkOK = False
                'MsgBox("OK,機台可以啟動", CType(64, MsgBoxStyle), "訊息")
                If isVisualLot Then
                    Dim unused2 = MsgBox("使用虛擬批配方,Recipe參數設定完成." & vbCrLf & "Setting VisualLot Recipe Finish.", 64, "設定完成")
                Else
                    Dim unused1 = MsgBox("使用正常批配方,Recipe參數設定完成." & vbCrLf & "Setting NormalLot Recipe Finish.", 64, "設定完成")
                End If
            End If
        Else
            M2checkOK = False
            Dim unused = MsgBox("配方表為空值/M2dtRecipe Is Nothing", 16, "警告")
            Return False
        End If

        Return True
    End Function
    Private Function M2SetLabelValue(ByVal isVisualLot As Boolean)
        If isVisualLot Then
            '收到VisualLot
            'M2useSection = M2dtRecipe.Columns.Count / 2
            myTextLogger.Info("M2SetRecipe " & isVisualLot & "虛擬批配方")

            'IT給
            For i = 0 To M2useSection - 1
                M2targetTemperature(i) = M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
            Next

            'IT給
            For i = 0 To M2useSection - 1
                'M2heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                M2heatingTime(i) = CInt(M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
            Next

            '內建給
            For i = 0 To M2useSection - 1
                M2heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
            Next

            'IT給
            For i = 0 To M2useSection - 1
                M2thermostaticTime(i) = CInt(M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
            Next

            '內建給
            For i = 0 To M2useSection - 1
                'M2thermostaticAlarmTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                M2thermostaticAlarmTime(i) = CInt(M2thermostaticTime(i) + 1).ToString '恆溫時間+1
            Next

            '內建給
            'M2dropTempTime = CInt((dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString
            'M2dropTempTime = CInt(5 * 10).ToString
            myTextLogger.Info("使用IT虛擬批降溫時間 " & M2dtRecipe.Rows(0).Item("降溫時間"))
            M2dropTempTime = CInt(M2dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
        Else
            '收到完整配方
            myTextLogger.Info("M2SetRecipe " & isVisualLot & "正常批配方")

            For i = 0 To M2useSection - 1
                M2targetTemperature(i) = M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
            Next

            For i = 0 To M2useSection - 1
                'M2heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                M2heatingTime(i) = CInt(M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
            Next

            For i = 0 To M2useSection - 1
                'M2heatingAlarmTime(i) = CInt((M2dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段_升溫警報時間")) * 10).ToString
                M2heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
            Next

            For i = 0 To M2useSection - 1
                M2thermostaticTime(i) = CInt(M2dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
            Next

            For i = 0 To M2useSection - 1
                'M2thermostaticAlarmTime(i) = CInt((M2dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                M2thermostaticAlarmTime(i) = CInt(M2thermostaticTime(i) + 1).ToString '恆溫時間+1
            Next

            If M2dtRecipe.Rows(0).Item("降溫時間") = "-1" Then
                myTextLogger.Info("使用內建降溫時間 " & dtDefaultRecipe.Rows(0).Item("降溫時間"))
                M2dropTempTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString
            Else
                myTextLogger.Info("使用IT降溫時間 " & M2dtRecipe.Rows(0).Item("降溫時間"))
                M2dropTempTime = CInt(M2dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
            End If

        End If

        lab_M2targetTmp1_2.Text = M2targetTemperature(0)
        lab_M2targetTmp2_2.Text = M2targetTemperature(1)
        lab_M2targetTmp3_2.Text = M2targetTemperature(2)
        lab_M2targetTmp4_2.Text = M2targetTemperature(3)
        lab_M2targetTmp5_2.Text = M2targetTemperature(4)
        lab_M2targetTmp6_2.Text = M2targetTemperature(5)

        lab_M2heatingTime1_2.Text = (CInt(M2heatingTime(0)) / 10).ToString
        lab_M2heatingTime2_2.Text = (CInt(M2heatingTime(1)) / 10).ToString
        lab_M2heatingTime3_2.Text = (CInt(M2heatingTime(2)) / 10).ToString
        lab_M2heatingTime4_2.Text = (CInt(M2heatingTime(3)) / 10).ToString
        lab_M2heatingTime5_2.Text = (CInt(M2heatingTime(4)) / 10).ToString
        lab_M2heatingTime6_2.Text = (CInt(M2heatingTime(5)) / 10).ToString

        lab_M2heatingAlarmTime1_2.Text = (CInt(M2heatingAlarmTime(0)) / 10).ToString
        lab_M2heatingAlarmTime2_2.Text = (CInt(M2heatingAlarmTime(1)) / 10).ToString
        lab_M2heatingAlarmTime3_2.Text = (CInt(M2heatingAlarmTime(2)) / 10).ToString
        lab_M2heatingAlarmTime4_2.Text = (CInt(M2heatingAlarmTime(3)) / 10).ToString
        lab_M2heatingAlarmTime5_2.Text = (CInt(M2heatingAlarmTime(4)) / 10).ToString
        lab_M2heatingAlarmTime6_2.Text = (CInt(M2heatingAlarmTime(5)) / 10).ToString

        lab_M2thermostaticTime1_2.Text = (CInt(M2thermostaticTime(0)) / 10).ToString
        lab_M2thermostaticTime2_2.Text = (CInt(M2thermostaticTime(1)) / 10).ToString
        lab_M2thermostaticTime3_2.Text = (CInt(M2thermostaticTime(2)) / 10).ToString
        lab_M2thermostaticTime4_2.Text = (CInt(M2thermostaticTime(3)) / 10).ToString
        lab_M2thermostaticTime5_2.Text = (CInt(M2thermostaticTime(4)) / 10).ToString
        lab_M2thermostaticTime6_2.Text = (CInt(M2thermostaticTime(5)) / 10).ToString

        lab_M2thermostaticAlarmTime1_2.Text = (CInt(M2thermostaticAlarmTime(0)) / 10).ToString
        lab_M2thermostaticAlarmTime2_2.Text = (CInt(M2thermostaticAlarmTime(1)) / 10).ToString
        lab_M2thermostaticAlarmTime3_2.Text = (CInt(M2thermostaticAlarmTime(2)) / 10).ToString
        lab_M2thermostaticAlarmTime4_2.Text = (CInt(M2thermostaticAlarmTime(3)) / 10).ToString
        lab_M2thermostaticAlarmTime5_2.Text = (CInt(M2thermostaticAlarmTime(4)) / 10).ToString
        lab_M2thermostaticAlarmTime6_2.Text = (CInt(M2thermostaticAlarmTime(5)) / 10).ToString

        txt_M2_selectRecipeResult.Text = M2selectRecipeTempLimitUp + "℃預熱上限 " + M2selectRecipeTempLimitDown + "℃預熱下限 " + (CInt(M2dropTempTime) / 10).ToString + "分降溫 " + "使用段數:" + M2useSection.ToString

        lab_M2_resultRecipeName.Text = "RecipeName:" & M2recipeName
    End Function

    Private Sub RecordRecipeToLogfile(ByVal dtRecipe As DataTable)
        myTextLogger.Info("↓↓ Webservice Recipe Record ↓↓")
        For i = 0 To dtRecipe.Columns.Count - 1
            myTextLogger.Info(dtRecipe.Columns(i).ColumnName & ":" & dtRecipe.Rows(0).Item(i).ToString)
            'myTextLogger.Info(dtRecipe.Rows(0).Item(i).ToString)
        Next
        myTextLogger.Info("↑↑ Webservice Recipe Record ↑↑")
    End Sub

    Private Sub WIPinfoToLogfile(ByVal dtRecipe As DataTable)
        myTextLogger.Info("↓↓ WIPinfo Record ↓↓")
        For i = 0 To dtRecipe.Columns.Count - 1
            myTextLogger.Info(dtRecipe.Columns(i).ColumnName & ":" & dtRecipe.Rows(0).Item(i).ToString)
        Next
        myTextLogger.Info("↑↑ WIPinfo Record ↑↑")
    End Sub

    Private Function M3CheckRecipe(ByVal tmpRow As DataRow, ByVal tmpRowIndex As Integer,
                                   ByVal StringAry() As String,
                                   ByVal isVisualLot As Boolean) As Boolean
        M3dtRecipe = GetRecipeTable(StringAry)
        Dim errorMessage = StringAry(6)


        If errorMessage = "" And M3dtRecipe IsNot Nothing Then
            M3machimeNo = StringAry(4)
            M3recipeName = StringAry(9)

            If isVisualLot Then
                M3selectRecipeTempLimitUp = M3dtRecipe.Rows(0).Item("預熱上限") '預熱上限
                M3selectRecipeTempLimitDown = M3dtRecipe.Rows(0).Item("預熱下限") '預熱下限
                M3useSection = CShort(M3dtRecipe.Rows(0).Item("段數")) '段數
            Else
                M3selectRecipeTempLimitUp = M3dtRecipe.Rows(0).Item("預熱上限")
                M3selectRecipeTempLimitDown = M3dtRecipe.Rows(0).Item("預熱下限")
                M3useSection = CShort(M3dtRecipe.Rows(0).Item("段數"))
            End If

            '比對多批配方
            If tmpRowIndex = 0 Then
                FirstLotRecipeTableCompare = Nothing
                FirstLotRecipeTableCompare = M3dtRecipe.Copy
            Else
                For i = 0 To M3useSection - 1
                    If M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString <>
                        FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString Then
                        Dim unused3 = MsgBox(tmpRow.Item("LotNo").ToString & "目標溫度配方不同", 16, "警告")

                        Try
                            Dim unused2 = RecipeService_WS_Baking.InsertEPLAlertSpecLog(dtMachineSetting.Rows(0).Item("MachineNo"),
                                                                          dtFormName.Rows(0).Item("SetName"),
                                                                          M3ReportCH, "E1",
                                                                          txt_M3_批號.Text, txt_M3_料號.Text, txt_M3_UID.Text,
                                                                          InsertEPLAlertSpecLogToString(M3recipeName,
                                                                                                     "第" & (i + 1) & "段_目標溫度",
                                                                                                     M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString, "",
                                                                                                     FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString, ""), "E1(Spec NG)")
                        Catch ex As Exception

                        End Try
                        Return False
                    End If

                    If M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString <>
                       FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString Then
                        Dim unused1 = MsgBox(tmpRow.Item("LotNo").ToString & "恆溫時間配方不同", 16, "警告")

                        Try
                            Dim unused = RecipeService_WS_Baking.InsertEPLAlertSpecLog(dtMachineSetting.Rows(0).Item("MachineNo"),
                                                                          dtFormName.Rows(0).Item("SetName"),
                                                                          M3ReportCH, "E1",
                                                                          txt_M3_批號.Text, txt_M3_料號.Text, txt_M3_UID.Text,
                                                                          InsertEPLAlertSpecLogToString(M3recipeName,
                                                                                                     "第" & (i + 1) & "段_恆溫時間",
                                                                                                     M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString, "",
                                                                                                     FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString, ""), "E1(Spec NG)")
                        Catch ex As Exception

                        End Try
                        Return False
                    End If
                Next
            End If
        Else
            Return False
        End If
        Return True
    End Function

    Private Function M3SetRecipe(ByVal isVisualLot As Boolean) As Boolean
        Dim SetRecipeNameToPLC() As Integer = Nothing

        If M3dtRecipe IsNot Nothing Then
            '20150729 Set RecipeName To PLC
            If M3recipeName.Length > 0 Then
                SetRecipeNameToPLC = BarcodeStringToAsciiHex(M3recipeName, 8) 'D1080~D1087
            End If

            If isVisualLot Then
                '收到VisualLot
                'M3useSection = M3dtRecipe.Columns.Count / 2
                myTextLogger.Info("M3SetRecipe " & isVisualLot & "虛擬批配方")

                'IT給
                For i = 0 To M3useSection - 1
                    M3targetTemperature(i) = M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                'IT給
                For i = 0 To M3useSection - 1
                    'M3heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                    M3heatingTime(i) = CInt(M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M3useSection - 1
                    M3heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                'IT給
                For i = 0 To M3useSection - 1
                    M3thermostaticTime(i) = CInt(M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M3useSection - 1
                    'M3thermostaticAlarmTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                    M3thermostaticAlarmTime(i) = CInt(M3thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                '內建給
                'M3dropTempTime = CInt((dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString
                'M3dropTempTime = CInt(5 * 10).ToString
                myTextLogger.Info("使用IT虛擬批降溫時間 " & M3dtRecipe.Rows(0).Item("降溫時間"))
                M3dropTempTime = CInt(M3dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
            Else
                '收到完整配方
                myTextLogger.Info("M3SetRecipe " & isVisualLot & "正常批配方")

                For i = 0 To M3useSection - 1
                    M3targetTemperature(i) = M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                For i = 0 To M3useSection - 1
                    'M3heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                    M3heatingTime(i) = CInt(M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                For i = 0 To M3useSection - 1
                    'M3heatingAlarmTime(i) = CInt((M3dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段_升溫警報時間")) * 10).ToString
                    M3heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                For i = 0 To M3useSection - 1
                    M3thermostaticTime(i) = CInt(M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                For i = 0 To M3useSection - 1
                    'M3thermostaticAlarmTime(i) = CInt((M3dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                    M3thermostaticAlarmTime(i) = CInt(M3thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                If M3dtRecipe.Rows(0).Item("降溫時間") = "-1" Then
                    myTextLogger.Info("使用內建降溫時間 " & dtDefaultRecipe.Rows(0).Item("降溫時間"))
                    M3dropTempTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString
                Else
                    myTextLogger.Info("使用IT降溫時間 " & M3dtRecipe.Rows(0).Item("降溫時間"))
                    M3dropTempTime = CInt(M3dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
                End If

            End If

            lab_M3targetTmp1_2.Text = M3targetTemperature(0)
            lab_M3targetTmp2_2.Text = M3targetTemperature(1)
            lab_M3targetTmp3_2.Text = M3targetTemperature(2)
            lab_M3targetTmp4_2.Text = M3targetTemperature(3)
            lab_M3targetTmp5_2.Text = M3targetTemperature(4)
            lab_M3targetTmp6_2.Text = M3targetTemperature(5)

            lab_M3heatingTime1_2.Text = (CInt(M3heatingTime(0)) / 10).ToString
            lab_M3heatingTime2_2.Text = (CInt(M3heatingTime(1)) / 10).ToString
            lab_M3heatingTime3_2.Text = (CInt(M3heatingTime(2)) / 10).ToString
            lab_M3heatingTime4_2.Text = (CInt(M3heatingTime(3)) / 10).ToString
            lab_M3heatingTime5_2.Text = (CInt(M3heatingTime(4)) / 10).ToString
            lab_M3heatingTime6_2.Text = (CInt(M3heatingTime(5)) / 10).ToString

            lab_M3heatingAlarmTime1_2.Text = (CInt(M3heatingAlarmTime(0)) / 10).ToString
            lab_M3heatingAlarmTime2_2.Text = (CInt(M3heatingAlarmTime(1)) / 10).ToString
            lab_M3heatingAlarmTime3_2.Text = (CInt(M3heatingAlarmTime(2)) / 10).ToString
            lab_M3heatingAlarmTime4_2.Text = (CInt(M3heatingAlarmTime(3)) / 10).ToString
            lab_M3heatingAlarmTime5_2.Text = (CInt(M3heatingAlarmTime(4)) / 10).ToString
            lab_M3heatingAlarmTime6_2.Text = (CInt(M3heatingAlarmTime(5)) / 10).ToString

            lab_M3thermostaticTime1_2.Text = (CInt(M3thermostaticTime(0)) / 10).ToString
            lab_M3thermostaticTime2_2.Text = (CInt(M3thermostaticTime(1)) / 10).ToString
            lab_M3thermostaticTime3_2.Text = (CInt(M3thermostaticTime(2)) / 10).ToString
            lab_M3thermostaticTime4_2.Text = (CInt(M3thermostaticTime(3)) / 10).ToString
            lab_M3thermostaticTime5_2.Text = (CInt(M3thermostaticTime(4)) / 10).ToString
            lab_M3thermostaticTime6_2.Text = (CInt(M3thermostaticTime(5)) / 10).ToString

            lab_M3thermostaticAlarmTime1_2.Text = (CInt(M3thermostaticAlarmTime(0)) / 10).ToString
            lab_M3thermostaticAlarmTime2_2.Text = (CInt(M3thermostaticAlarmTime(1)) / 10).ToString
            lab_M3thermostaticAlarmTime3_2.Text = (CInt(M3thermostaticAlarmTime(2)) / 10).ToString
            lab_M3thermostaticAlarmTime4_2.Text = (CInt(M3thermostaticAlarmTime(3)) / 10).ToString
            lab_M3thermostaticAlarmTime5_2.Text = (CInt(M3thermostaticAlarmTime(4)) / 10).ToString
            lab_M3thermostaticAlarmTime6_2.Text = (CInt(M3thermostaticAlarmTime(5)) / 10).ToString

            txt_M3_selectRecipeResult.Text = M3selectRecipeTempLimitUp + "℃預熱上限 " + M3selectRecipeTempLimitDown + "℃預熱下限 " + (CInt(M3dropTempTime) / 10).ToString + "分降溫 " + "使用段數:" + M3useSection.ToString

            lab_M3_resultRecipeName.Text = "RecipeName:" & M3recipeName

            ''''''''''''''''''''''輸入配方================================================================================'''''''''''''''''''''''''''''               
            If M3selectRecipeTempLimitUp = "" And M3selectRecipeTempLimitDown = "" Then
                M3selectRecipeTempLimitUp = "999"
                M3selectRecipeTempLimitDown = "0"
            End If
            If M3selectRecipeTempLimitUp = "0" And M3selectRecipeTempLimitDown = "0" Then    '檢查預熱溫度
                M3selectRecipeTempLimitUp = "999"
                M3selectRecipeTempLimitDown = "0"
            End If
            If M3selectRecipeTempLimitUp = "0" Or M3selectRecipeTempLimitUp = "" Then
                M3selectRecipeTempLimitUp = "999"
            End If
            If M3selectRecipeTempLimitDown = "0" Or M3selectRecipeTempLimitDown = "" Then
                M3selectRecipeTempLimitDown = "0"
            End If

            '設定Recipe參數: 目標溫度, 昇溫時間, 昇溫時間警報, 恆溫時間, 恆溫時間警報
            Dim unused45 = myPLC_Mitsubishi_M3.SetDevice("D1000", Val(M3targetTemperature(0)))
            Dim unused44 = myPLC_Mitsubishi_M3.SetDevice("D1001", Val(M3targetTemperature(1)))
            Dim unused43 = myPLC_Mitsubishi_M3.SetDevice("D1002", Val(M3targetTemperature(2)))
            Dim unused42 = myPLC_Mitsubishi_M3.SetDevice("D1003", Val(M3targetTemperature(3)))
            Dim unused41 = myPLC_Mitsubishi_M3.SetDevice("D1004", Val(M3targetTemperature(4)))
            Dim unused40 = myPLC_Mitsubishi_M3.SetDevice("D1005", Val(M3targetTemperature(5)))

            Dim unused39 = myPLC_Mitsubishi_M3.SetDevice("D1060", Val(M3heatingTime(0)))
            Dim unused38 = myPLC_Mitsubishi_M3.SetDevice("D1061", Val(M3heatingTime(1)))
            Dim unused37 = myPLC_Mitsubishi_M3.SetDevice("D1062", Val(M3heatingTime(2)))
            Dim unused36 = myPLC_Mitsubishi_M3.SetDevice("D1063", Val(M3heatingTime(3)))
            Dim unused35 = myPLC_Mitsubishi_M3.SetDevice("D1064", Val(M3heatingTime(4)))
            Dim unused34 = myPLC_Mitsubishi_M3.SetDevice("D1065", Val(M3heatingTime(5)))

            Dim unused33 = myPLC_Mitsubishi_M3.SetDevice("D1030", Val(M3heatingAlarmTime(0)))
            Dim unused32 = myPLC_Mitsubishi_M3.SetDevice("D1031", Val(M3heatingAlarmTime(1)))
            Dim unused31 = myPLC_Mitsubishi_M3.SetDevice("D1032", Val(M3heatingAlarmTime(2)))
            Dim unused30 = myPLC_Mitsubishi_M3.SetDevice("D1033", Val(M3heatingAlarmTime(3)))
            Dim unused29 = myPLC_Mitsubishi_M3.SetDevice("D1034", Val(M3heatingAlarmTime(4)))
            Dim unused28 = myPLC_Mitsubishi_M3.SetDevice("D1035", Val(M3heatingAlarmTime(5)))

            Dim unused27 = myPLC_Mitsubishi_M3.SetDevice("D1015", Val(M3thermostaticTime(0)))
            Dim unused26 = myPLC_Mitsubishi_M3.SetDevice("D1016", Val(M3thermostaticTime(1)))
            Dim unused25 = myPLC_Mitsubishi_M3.SetDevice("D1017", Val(M3thermostaticTime(2)))
            Dim unused24 = myPLC_Mitsubishi_M3.SetDevice("D1018", Val(M3thermostaticTime(3)))
            Dim unused23 = myPLC_Mitsubishi_M3.SetDevice("D1019", Val(M3thermostaticTime(4)))
            Dim unused22 = myPLC_Mitsubishi_M3.SetDevice("D1020", Val(M3thermostaticTime(5)))

            Dim unused21 = myPLC_Mitsubishi_M3.SetDevice("D1045", Val(M3thermostaticAlarmTime(0)))
            Dim unused20 = myPLC_Mitsubishi_M3.SetDevice("D1046", Val(M3thermostaticAlarmTime(1)))
            Dim unused19 = myPLC_Mitsubishi_M3.SetDevice("D1047", Val(M3thermostaticAlarmTime(2)))
            Dim unused18 = myPLC_Mitsubishi_M3.SetDevice("D1048", Val(M3thermostaticAlarmTime(3)))
            Dim unused17 = myPLC_Mitsubishi_M3.SetDevice("D1049", Val(M3thermostaticAlarmTime(4)))
            Dim unused16 = myPLC_Mitsubishi_M3.SetDevice("D1050", Val(M3thermostaticAlarmTime(5)))

            Dim unused15 = myPLC_Mitsubishi_M3.SetDevice("D1076", Val(M3dropTempTime)) '降溫時間
            Dim unused14 = myPLC_Mitsubishi_M3.SetDevice("D1075", Val(M3useSection)) '使用段數
            'myPLC_Mitsubishi_M3.SetDevice("D4556", 1) 'PLC防呆0→1
            Dim unused13 = myPLC_Mitsubishi_M3.SetDevice("D1089", M3dtRecipe.Rows(0).Item("模式")) 'myPLC_Mitsubishi.SetDevice("D1089", 0) '氮氣mode→0
            If Not DropTimeReCheck(myPLC_Mitsubishi_M3, CShort(M3dropTempTime), M3dtRecipe, "D1076") Then
                Dim unused12 = MsgBox("降溫時間比對異常." & vbCrLf & " DropTemperature Error.", 16, "警告")
                myTextLogger.Info("降溫時間比對異常.")
                Return False
            End If

            '即時更新人機畫面, 使用段數,第一段升溫時間,第一段目標溫度
            Dim unused11 = myPLC_Mitsubishi_M3.SetDevice("D775", Val(M3useSection))
            Dim unused10 = myPLC_Mitsubishi_M3.SetDevice("D75", Val(M3heatingTime(0)))
            Dim unused9 = myPLC_Mitsubishi_M3.SetDevice("D31", Val(M3targetTemperature(0)))

            '20150729 Set RecipeName To PLC
            If M3recipeName.Length > 0 Then
                For i = 0 To 7  'D1080~D1087
                    Dim unused8 = myPLC_Mitsubishi_M3.SetDevice("D" & (i + 1080), SetRecipeNameToPLC(i))
                Next
            End If

            '機台可以啟動
            'M3checkOK = True
            'gv_M3_showData.DataSource = ""
            'MessageBox.Show("CheckIN成功" + txt_M3_selectRecipeResult.Text + " Recipe參數設定完成.")

            ''''''''''''''''''''''================================================================================'''''''''''''''''''''''''''''
            If M3nowTmp > CShort(M3selectRecipeTempLimitUp) Then    '檢查預熱溫度
                Dim unused7 = MsgBox("溫度超過預熱上限, 請檢查." & vbCrLf & "Temperature is over limit.", 16, "警告")
                M3checkOK = False
                Return False
            ElseIf M3nowTmp < CShort(M3selectRecipeTempLimitDown) Then    '檢查預熱溫度
                Dim unused6 = MsgBox("溫度未達到預熱下限, 請檢查." & vbCrLf & "Temperature is down of limit.", 16, "警告")
                M3checkOK = False
                Return False
                'ElseIf M3_D531 <> 1 Then
                '    M3checkOK = False
                '    MsgBox("機台請設定在程式1." & vbCrLf & "Please set to Recipe 1.", CType(64, MsgBoxStyle), "配方選擇錯誤")
                '    Return False
            Else
                Dim unused5 = myPLC_Mitsubishi_M3.SetDevice("D4556", 1) 'PLC防呆0→1
                Dim unused4 = myPLC_Mitsubishi_M3.SetDevice("M50", 1) '手動切自動20150415
                Dim unused3 = myPLC_Mitsubishi_M3.SetDevice("M7500", 0) '烤箱程式結束訊號Flag
                myTextLogger.Info("M3 START M7500 OFF.")
                myTextLogger.Info("M7500:" & Get_DM_Value(myPLC_Mitsubishi_M3, "M7500") & " M718:" & Get_DM_Value(myPLC_Mitsubishi_M3, "M718"))
                M3checkOK = False
                'MsgBox("OK,機台可以啟動", CType(64, MsgBoxStyle), "訊息")
                If isVisualLot Then
                    Dim unused2 = MsgBox("使用虛擬批配方,Recipe參數設定完成." & vbCrLf & "Setting VisualLot Recipe Finish.", 64, "設定完成")
                Else
                    Dim unused1 = MsgBox("使用正常批配方,Recipe參數設定完成." & vbCrLf & "Setting NormalLot Recipe Finish.", 64, "設定完成")
                End If
            End If
        Else
            M3checkOK = False
            Dim unused = MsgBox("配方表為空值/M3dtRecipe Is Nothing", 16, "警告")
            Return False
        End If

        Return True
    End Function
    Private Function M3SetLabelValue(ByVal isVisualLot As Boolean)
        If isVisualLot Then
            '收到VisualLot
            'M3useSection = M3dtRecipe.Columns.Count / 2
            myTextLogger.Info("M3SetRecipe " & isVisualLot & "虛擬批配方")

            'IT給
            For i = 0 To M3useSection - 1
                M3targetTemperature(i) = M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
            Next

            'IT給
            For i = 0 To M3useSection - 1
                'M3heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                M3heatingTime(i) = CInt(M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
            Next

            '內建給
            For i = 0 To M3useSection - 1
                M3heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
            Next

            'IT給
            For i = 0 To M3useSection - 1
                M3thermostaticTime(i) = CInt(M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
            Next

            '內建給
            For i = 0 To M3useSection - 1
                'M3thermostaticAlarmTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                M3thermostaticAlarmTime(i) = CInt(M3thermostaticTime(i) + 1).ToString '恆溫時間+1
            Next

            '內建給
            'M3dropTempTime = CInt((dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString
            'M3dropTempTime = CInt(5 * 10).ToString
            myTextLogger.Info("使用IT虛擬批降溫時間 " & M3dtRecipe.Rows(0).Item("降溫時間"))
            M3dropTempTime = CInt(M3dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
        Else
            '收到完整配方
            myTextLogger.Info("M3SetRecipe " & isVisualLot & "正常批配方")

            For i = 0 To M3useSection - 1
                M3targetTemperature(i) = M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
            Next

            For i = 0 To M3useSection - 1
                'M3heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                M3heatingTime(i) = CInt(M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
            Next

            For i = 0 To M3useSection - 1
                'M3heatingAlarmTime(i) = CInt((M3dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段_升溫警報時間")) * 10).ToString
                M3heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
            Next

            For i = 0 To M3useSection - 1
                M3thermostaticTime(i) = CInt(M3dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
            Next

            For i = 0 To M3useSection - 1
                'M3thermostaticAlarmTime(i) = CInt((M3dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                M3thermostaticAlarmTime(i) = CInt(M3thermostaticTime(i) + 1).ToString '恆溫時間+1
            Next

            If M3dtRecipe.Rows(0).Item("降溫時間") = "-1" Then
                myTextLogger.Info("使用內建降溫時間 " & dtDefaultRecipe.Rows(0).Item("降溫時間"))
                M3dropTempTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString
            Else
                myTextLogger.Info("使用IT降溫時間 " & M3dtRecipe.Rows(0).Item("降溫時間"))
                M3dropTempTime = CInt(M3dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
            End If

        End If

        lab_M3targetTmp1_2.Text = M3targetTemperature(0)
        lab_M3targetTmp2_2.Text = M3targetTemperature(1)
        lab_M3targetTmp3_2.Text = M3targetTemperature(2)
        lab_M3targetTmp4_2.Text = M3targetTemperature(3)
        lab_M3targetTmp5_2.Text = M3targetTemperature(4)
        lab_M3targetTmp6_2.Text = M3targetTemperature(5)

        lab_M3heatingTime1_2.Text = (CInt(M3heatingTime(0)) / 10).ToString
        lab_M3heatingTime2_2.Text = (CInt(M3heatingTime(1)) / 10).ToString
        lab_M3heatingTime3_2.Text = (CInt(M3heatingTime(2)) / 10).ToString
        lab_M3heatingTime4_2.Text = (CInt(M3heatingTime(3)) / 10).ToString
        lab_M3heatingTime5_2.Text = (CInt(M3heatingTime(4)) / 10).ToString
        lab_M3heatingTime6_2.Text = (CInt(M3heatingTime(5)) / 10).ToString

        lab_M3heatingAlarmTime1_2.Text = (CInt(M3heatingAlarmTime(0)) / 10).ToString
        lab_M3heatingAlarmTime2_2.Text = (CInt(M3heatingAlarmTime(1)) / 10).ToString
        lab_M3heatingAlarmTime3_2.Text = (CInt(M3heatingAlarmTime(2)) / 10).ToString
        lab_M3heatingAlarmTime4_2.Text = (CInt(M3heatingAlarmTime(3)) / 10).ToString
        lab_M3heatingAlarmTime5_2.Text = (CInt(M3heatingAlarmTime(4)) / 10).ToString
        lab_M3heatingAlarmTime6_2.Text = (CInt(M3heatingAlarmTime(5)) / 10).ToString

        lab_M3thermostaticTime1_2.Text = (CInt(M3thermostaticTime(0)) / 10).ToString
        lab_M3thermostaticTime2_2.Text = (CInt(M3thermostaticTime(1)) / 10).ToString
        lab_M3thermostaticTime3_2.Text = (CInt(M3thermostaticTime(2)) / 10).ToString
        lab_M3thermostaticTime4_2.Text = (CInt(M3thermostaticTime(3)) / 10).ToString
        lab_M3thermostaticTime5_2.Text = (CInt(M3thermostaticTime(4)) / 10).ToString
        lab_M3thermostaticTime6_2.Text = (CInt(M3thermostaticTime(5)) / 10).ToString

        lab_M3thermostaticAlarmTime1_2.Text = (CInt(M3thermostaticAlarmTime(0)) / 10).ToString
        lab_M3thermostaticAlarmTime2_2.Text = (CInt(M3thermostaticAlarmTime(1)) / 10).ToString
        lab_M3thermostaticAlarmTime3_2.Text = (CInt(M3thermostaticAlarmTime(2)) / 10).ToString
        lab_M3thermostaticAlarmTime4_2.Text = (CInt(M3thermostaticAlarmTime(3)) / 10).ToString
        lab_M3thermostaticAlarmTime5_2.Text = (CInt(M3thermostaticAlarmTime(4)) / 10).ToString
        lab_M3thermostaticAlarmTime6_2.Text = (CInt(M3thermostaticAlarmTime(5)) / 10).ToString

        txt_M3_selectRecipeResult.Text = M3selectRecipeTempLimitUp + "℃預熱上限 " + M3selectRecipeTempLimitDown + "℃預熱下限 " + (CInt(M3dropTempTime) / 10).ToString + "分降溫 " + "使用段數:" + M3useSection.ToString

        lab_M3_resultRecipeName.Text = "RecipeName:" & M3recipeName
    End Function
    Private Function M4CheckRecipe(ByVal tmpRow As DataRow, ByVal tmpRowIndex As Integer,
                                   ByVal StringAry() As String,
                                   ByVal isVisualLot As Boolean) As Boolean
        M4dtRecipe = GetRecipeTable(StringAry)
        Dim errorMessage = StringAry(6)


        If errorMessage = "" And M4dtRecipe IsNot Nothing Then
            M4machimeNo = StringAry(4)
            M4recipeName = StringAry(9)

            If isVisualLot Then
                M4selectRecipeTempLimitUp = M4dtRecipe.Rows(0).Item("預熱上限") '預熱上限
                M4selectRecipeTempLimitDown = M4dtRecipe.Rows(0).Item("預熱下限") '預熱下限
                M4useSection = CShort(M4dtRecipe.Rows(0).Item("段數")) '段數
            Else
                M4selectRecipeTempLimitUp = M4dtRecipe.Rows(0).Item("預熱上限")
                M4selectRecipeTempLimitDown = M4dtRecipe.Rows(0).Item("預熱下限")
                M4useSection = CShort(M4dtRecipe.Rows(0).Item("段數"))
            End If

            '比對多批配方
            If tmpRowIndex = 0 Then
                FirstLotRecipeTableCompare = Nothing
                FirstLotRecipeTableCompare = M4dtRecipe.Copy
            Else
                For i = 0 To M4useSection - 1
                    If M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString <>
                        FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString Then
                        Dim unused3 = MsgBox(tmpRow.Item("LotNo").ToString & "目標溫度配方不同", 16, "警告")

                        Try
                            Dim unused2 = RecipeService_WS_Baking.InsertEPLAlertSpecLog(dtMachineSetting.Rows(0).Item("MachineNo"),
                                                                          dtFormName.Rows(0).Item("SetName"),
                                                                          M4ReportCH, "E1",
                                                                          txt_M4_批號.Text, txt_M4_料號.Text, txt_M4_UID.Text,
                                                                          InsertEPLAlertSpecLogToString(M4recipeName,
                                                                                                     "第" & (i + 1) & "段_目標溫度",
                                                                                                     M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString, "",
                                                                                                     FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_目標溫度").ToString, ""), "E1(Spec NG)")
                        Catch ex As Exception

                        End Try
                        Return False
                    End If

                    If M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString <>
                       FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString Then
                        Dim unused1 = MsgBox(tmpRow.Item("LotNo").ToString & "恆溫時間配方不同", 16, "警告")

                        Try
                            Dim unused = RecipeService_WS_Baking.InsertEPLAlertSpecLog(dtMachineSetting.Rows(0).Item("MachineNo"),
                                                                          dtFormName.Rows(0).Item("SetName"),
                                                                          M4ReportCH, "E1",
                                                                          txt_M4_批號.Text, txt_M4_料號.Text, txt_M4_UID.Text,
                                                                          InsertEPLAlertSpecLogToString(M4recipeName,
                                                                                                     "第" & (i + 1) & "段_恆溫時間",
                                                                                                     M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString, "",
                                                                                                     FirstLotRecipeTableCompare.Rows(0).Item("第" & (i + 1) & "段_恆溫時間").ToString, ""), "E1(Spec NG)")
                        Catch ex As Exception

                        End Try
                        Return False
                    End If
                Next
            End If
        Else
            Return False
        End If
        Return True
    End Function

    Private Function M4SetRecipe(ByVal isVisualLot As Boolean) As Boolean
        Dim SetRecipeNameToPLC() As Integer = Nothing

        If M4dtRecipe IsNot Nothing Then
            '20150729 Set RecipeName To PLC
            If M4recipeName.Length > 0 Then
                SetRecipeNameToPLC = BarcodeStringToAsciiHex(M4recipeName, 8) 'D1080~D1087
            End If

            If isVisualLot Then
                '收到VisualLot
                'M4useSection = M4dtRecipe.Columns.Count / 2
                myTextLogger.Info("M4SetRecipe " & isVisualLot & "虛擬批配方")

                'IT給
                For i = 0 To M4useSection - 1
                    M4targetTemperature(i) = M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                'IT給
                For i = 0 To M4useSection - 1
                    'M4heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                    M4heatingTime(i) = CInt(M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M4useSection - 1
                    M4heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                'IT給
                For i = 0 To M4useSection - 1
                    M4thermostaticTime(i) = CInt(M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                '內建給
                For i = 0 To M4useSection - 1
                    'M4thermostaticAlarmTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                    M4thermostaticAlarmTime(i) = CInt(M4thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                '內建給
                'M4dropTempTime = CInt((dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString
                myTextLogger.Info("使用IT虛擬批降溫時間 " & M4dtRecipe.Rows(0).Item("降溫時間"))
                M4dropTempTime = CInt(M4dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
            Else
                '收到完整配方
                myTextLogger.Info("M4SetRecipe " & isVisualLot & "正常批配方")

                For i = 0 To M4useSection - 1
                    M4targetTemperature(i) = M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
                Next

                For i = 0 To M4useSection - 1
                    'M4heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                    M4heatingTime(i) = CInt(M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
                Next

                For i = 0 To M4useSection - 1
                    'M4heatingAlarmTime(i) = CInt((M4dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段_升溫警報時間")) * 10).ToString
                    M4heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
                Next

                For i = 0 To M4useSection - 1
                    M4thermostaticTime(i) = CInt(M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
                Next

                For i = 0 To M4useSection - 1
                    'M4thermostaticAlarmTime(i) = CInt((M4dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                    M4thermostaticAlarmTime(i) = CInt(M4thermostaticTime(i) + 1).ToString '恆溫時間+1
                Next

                If M4dtRecipe.Rows(0).Item("降溫時間") = "-1" Then
                    myTextLogger.Info("使用內建降溫時間 " & dtDefaultRecipe.Rows(0).Item("降溫時間"))
                    M4dropTempTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString
                Else
                    myTextLogger.Info("使用IT降溫時間 " & M4dtRecipe.Rows(0).Item("降溫時間"))
                    M4dropTempTime = CInt(M4dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
                End If

            End If

            lab_M4targetTmp1_2.Text = M4targetTemperature(0)
            lab_M4targetTmp2_2.Text = M4targetTemperature(1)
            lab_M4targetTmp3_2.Text = M4targetTemperature(2)
            lab_M4targetTmp4_2.Text = M4targetTemperature(3)
            lab_M4targetTmp5_2.Text = M4targetTemperature(4)
            lab_M4targetTmp6_2.Text = M4targetTemperature(5)

            lab_M4heatingTime1_2.Text = (CInt(M4heatingTime(0)) / 10).ToString
            lab_M4heatingTime2_2.Text = (CInt(M4heatingTime(1)) / 10).ToString
            lab_M4heatingTime3_2.Text = (CInt(M4heatingTime(2)) / 10).ToString
            lab_M4heatingTime4_2.Text = (CInt(M4heatingTime(3)) / 10).ToString
            lab_M4heatingTime5_2.Text = (CInt(M4heatingTime(4)) / 10).ToString
            lab_M4heatingTime6_2.Text = (CInt(M4heatingTime(5)) / 10).ToString

            lab_M4heatingAlarmTime1_2.Text = (CInt(M4heatingAlarmTime(0)) / 10).ToString
            lab_M4heatingAlarmTime2_2.Text = (CInt(M4heatingAlarmTime(1)) / 10).ToString
            lab_M4heatingAlarmTime3_2.Text = (CInt(M4heatingAlarmTime(2)) / 10).ToString
            lab_M4heatingAlarmTime4_2.Text = (CInt(M4heatingAlarmTime(3)) / 10).ToString
            lab_M4heatingAlarmTime5_2.Text = (CInt(M4heatingAlarmTime(4)) / 10).ToString
            lab_M4heatingAlarmTime6_2.Text = (CInt(M4heatingAlarmTime(5)) / 10).ToString

            lab_M4thermostaticTime1_2.Text = (CInt(M4thermostaticTime(0)) / 10).ToString
            lab_M4thermostaticTime2_2.Text = (CInt(M4thermostaticTime(1)) / 10).ToString
            lab_M4thermostaticTime3_2.Text = (CInt(M4thermostaticTime(2)) / 10).ToString
            lab_M4thermostaticTime4_2.Text = (CInt(M4thermostaticTime(3)) / 10).ToString
            lab_M4thermostaticTime5_2.Text = (CInt(M4thermostaticTime(4)) / 10).ToString
            lab_M4thermostaticTime6_2.Text = (CInt(M4thermostaticTime(5)) / 10).ToString

            lab_M4thermostaticAlarmTime1_2.Text = (CInt(M4thermostaticAlarmTime(0)) / 10).ToString
            lab_M4thermostaticAlarmTime2_2.Text = (CInt(M4thermostaticAlarmTime(1)) / 10).ToString
            lab_M4thermostaticAlarmTime3_2.Text = (CInt(M4thermostaticAlarmTime(2)) / 10).ToString
            lab_M4thermostaticAlarmTime4_2.Text = (CInt(M4thermostaticAlarmTime(3)) / 10).ToString
            lab_M4thermostaticAlarmTime5_2.Text = (CInt(M4thermostaticAlarmTime(4)) / 10).ToString
            lab_M4thermostaticAlarmTime6_2.Text = (CInt(M4thermostaticAlarmTime(5)) / 10).ToString

            txt_M4_selectRecipeResult.Text = M4selectRecipeTempLimitUp + "℃預熱上限 " + M4selectRecipeTempLimitDown + "℃預熱下限 " + (CInt(M4dropTempTime) / 10).ToString + "分降溫 " + "使用段數:" + M4useSection.ToString

            lab_M4_resultRecipeName.Text = "RecipeName:" & M4recipeName

            ''''''''''''''''''''''輸入配方================================================================================'''''''''''''''''''''''''''''               
            If M4selectRecipeTempLimitUp = "" And M4selectRecipeTempLimitDown = "" Then
                M4selectRecipeTempLimitUp = "999"
                M4selectRecipeTempLimitDown = "0"
            End If
            If M4selectRecipeTempLimitUp = "0" And M4selectRecipeTempLimitDown = "0" Then    '檢查預熱溫度
                M4selectRecipeTempLimitUp = "999"
                M4selectRecipeTempLimitDown = "0"
            End If
            If M4selectRecipeTempLimitUp = "0" Or M4selectRecipeTempLimitUp = "" Then
                M4selectRecipeTempLimitUp = "999"
            End If
            If M4selectRecipeTempLimitDown = "0" Or M4selectRecipeTempLimitDown = "" Then
                M4selectRecipeTempLimitDown = "0"
            End If

            '設定Recipe參數: 目標溫度, 昇溫時間, 昇溫時間警報, 恆溫時間, 恆溫時間警報
            Dim unused45 = myPLC_Mitsubishi_M4.SetDevice("D1000", Val(M4targetTemperature(0)))
            Dim unused44 = myPLC_Mitsubishi_M4.SetDevice("D1001", Val(M4targetTemperature(1)))
            Dim unused43 = myPLC_Mitsubishi_M4.SetDevice("D1002", Val(M4targetTemperature(2)))
            Dim unused42 = myPLC_Mitsubishi_M4.SetDevice("D1003", Val(M4targetTemperature(3)))
            Dim unused41 = myPLC_Mitsubishi_M4.SetDevice("D1004", Val(M4targetTemperature(4)))
            Dim unused40 = myPLC_Mitsubishi_M4.SetDevice("D1005", Val(M4targetTemperature(5)))

            Dim unused39 = myPLC_Mitsubishi_M4.SetDevice("D1060", Val(M4heatingTime(0)))
            Dim unused38 = myPLC_Mitsubishi_M4.SetDevice("D1061", Val(M4heatingTime(1)))
            Dim unused37 = myPLC_Mitsubishi_M4.SetDevice("D1062", Val(M4heatingTime(2)))
            Dim unused36 = myPLC_Mitsubishi_M4.SetDevice("D1063", Val(M4heatingTime(3)))
            Dim unused35 = myPLC_Mitsubishi_M4.SetDevice("D1064", Val(M4heatingTime(4)))
            Dim unused34 = myPLC_Mitsubishi_M4.SetDevice("D1065", Val(M4heatingTime(5)))

            Dim unused33 = myPLC_Mitsubishi_M4.SetDevice("D1030", Val(M4heatingAlarmTime(0)))
            Dim unused32 = myPLC_Mitsubishi_M4.SetDevice("D1031", Val(M4heatingAlarmTime(1)))
            Dim unused31 = myPLC_Mitsubishi_M4.SetDevice("D1032", Val(M4heatingAlarmTime(2)))
            Dim unused30 = myPLC_Mitsubishi_M4.SetDevice("D1033", Val(M4heatingAlarmTime(3)))
            Dim unused29 = myPLC_Mitsubishi_M4.SetDevice("D1034", Val(M4heatingAlarmTime(4)))
            Dim unused28 = myPLC_Mitsubishi_M4.SetDevice("D1035", Val(M4heatingAlarmTime(5)))

            Dim unused27 = myPLC_Mitsubishi_M4.SetDevice("D1015", Val(M4thermostaticTime(0)))
            Dim unused26 = myPLC_Mitsubishi_M4.SetDevice("D1016", Val(M4thermostaticTime(1)))
            Dim unused25 = myPLC_Mitsubishi_M4.SetDevice("D1017", Val(M4thermostaticTime(2)))
            Dim unused24 = myPLC_Mitsubishi_M4.SetDevice("D1018", Val(M4thermostaticTime(3)))
            Dim unused23 = myPLC_Mitsubishi_M4.SetDevice("D1019", Val(M4thermostaticTime(4)))
            Dim unused22 = myPLC_Mitsubishi_M4.SetDevice("D1020", Val(M4thermostaticTime(5)))

            Dim unused21 = myPLC_Mitsubishi_M4.SetDevice("D1045", Val(M4thermostaticAlarmTime(0)))
            Dim unused20 = myPLC_Mitsubishi_M4.SetDevice("D1046", Val(M4thermostaticAlarmTime(1)))
            Dim unused19 = myPLC_Mitsubishi_M4.SetDevice("D1047", Val(M4thermostaticAlarmTime(2)))
            Dim unused18 = myPLC_Mitsubishi_M4.SetDevice("D1048", Val(M4thermostaticAlarmTime(3)))
            Dim unused17 = myPLC_Mitsubishi_M4.SetDevice("D1049", Val(M4thermostaticAlarmTime(4)))
            Dim unused16 = myPLC_Mitsubishi_M4.SetDevice("D1050", Val(M4thermostaticAlarmTime(5)))

            Dim unused15 = myPLC_Mitsubishi_M4.SetDevice("D1076", Val(M4dropTempTime)) '降溫時間
            Dim unused14 = myPLC_Mitsubishi_M4.SetDevice("D1075", Val(M4useSection)) '使用段數
            'myPLC_Mitsubishi_M4.SetDevice("D4556", 1) 'PLC防呆0→1
            Dim unused13 = myPLC_Mitsubishi_M4.SetDevice("D1089", M4dtRecipe.Rows(0).Item("模式")) 'myPLC_Mitsubishi.SetDevice("D1089", 0) '氮氣mode→0
            If Not DropTimeReCheck(myPLC_Mitsubishi_M4, CShort(M4dropTempTime), M4dtRecipe, "D1076") Then
                Dim unused12 = MsgBox("降溫時間比對異常." & vbCrLf & " DropTemperature Error.", 16, "警告")
                myTextLogger.Info("降溫時間比對異常.")
                Return False
            End If

            '即時更新人機畫面, 使用段數,第一段升溫時間,第一段目標溫度
            Dim unused11 = myPLC_Mitsubishi_M4.SetDevice("D775", Val(M4useSection))
            Dim unused10 = myPLC_Mitsubishi_M4.SetDevice("D75", Val(M4heatingTime(0)))
            Dim unused9 = myPLC_Mitsubishi_M4.SetDevice("D31", Val(M4targetTemperature(0)))

            '20150729 Set RecipeName To PLC
            If M4recipeName.Length > 0 Then
                For i = 0 To 7  'D1080~D1087
                    Dim unused8 = myPLC_Mitsubishi_M4.SetDevice("D" & (i + 1080), SetRecipeNameToPLC(i))
                Next
            End If

            '機台可以啟動
            'M4checkOK = True
            'gv_M4_showData.DataSource = ""
            'MessageBox.Show("CheckIN成功" + txt_M4_selectRecipeResult.Text + " Recipe參數設定完成.")

            ''''''''''''''''''''''================================================================================'''''''''''''''''''''''''''''
            If M4nowTmp > CShort(M4selectRecipeTempLimitUp) Then    '檢查預熱溫度
                Dim unused7 = MsgBox("溫度超過預熱上限, 請檢查." & vbCrLf & "Temperature is over limit.", 16, "警告")
                M4checkOK = False
                Return False
            ElseIf M4nowTmp < CShort(M4selectRecipeTempLimitDown) Then    '檢查預熱溫度
                Dim unused6 = MsgBox("溫度未達到預熱下限, 請檢查." & vbCrLf & "Temperature is down of limit.", 16, "警告")
                M4checkOK = False
                Return False
                'ElseIf M4_D531 <> 1 Then
                '    M4checkOK = False
                '    MsgBox("機台請設定在程式1." & vbCrLf & "Please set to Recipe 1.", CType(64, MsgBoxStyle), "配方選擇錯誤")
                '    Return False
            Else
                Dim unused5 = myPLC_Mitsubishi_M4.SetDevice("D4556", 1) 'PLC防呆0→1
                Dim unused4 = myPLC_Mitsubishi_M4.SetDevice("M50", 1) '手動切自動20150415
                Dim unused3 = myPLC_Mitsubishi_M4.SetDevice("M7500", 0) '烤箱程式結束訊號Flag
                myTextLogger.Info("M4 START M7500 OFF.")
                myTextLogger.Info("M7500:" & Get_DM_Value(myPLC_Mitsubishi_M4, "M7500") & " M718:" & Get_DM_Value(myPLC_Mitsubishi_M4, "M718"))
                M4checkOK = False
                'MsgBox("OK,機台可以啟動", CType(64, MsgBoxStyle), "訊息")
                If isVisualLot Then
                    Dim unused2 = MsgBox("使用虛擬批配方,Recipe參數設定完成." & vbCrLf & "Setting VisualLot Recipe Finish.", 64, "設定完成")
                Else
                    Dim unused1 = MsgBox("使用正常批配方,Recipe參數設定完成." & vbCrLf & "Setting NormalLot Recipe Finish.", 64, "設定完成")
                End If
            End If
        Else
            M4checkOK = False
            Dim unused = MsgBox("配方表為空值/M4dtRecipe Is Nothing", 16, "警告")
            Return False
        End If

        Return True
    End Function
    Private Function M4SetLabelValue(ByVal isVisualLot As Boolean)
        If isVisualLot Then
            '收到VisualLot
            'M4useSection = M4dtRecipe.Columns.Count / 2
            myTextLogger.Info("M4SetRecipe " & isVisualLot & "虛擬批配方")

            'IT給
            For i = 0 To M4useSection - 1
                M4targetTemperature(i) = M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
            Next

            'IT給
            For i = 0 To M4useSection - 1
                'M4heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                M4heatingTime(i) = CInt(M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
            Next

            '內建給
            For i = 0 To M4useSection - 1
                M4heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
            Next

            'IT給
            For i = 0 To M4useSection - 1
                M4thermostaticTime(i) = CInt(M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
            Next

            '內建給
            For i = 0 To M4useSection - 1
                'M4thermostaticAlarmTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                M4thermostaticAlarmTime(i) = CInt(M4thermostaticTime(i) + 1).ToString '恆溫時間+1
            Next

            '內建給
            'M4dropTempTime = CInt((dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString
            myTextLogger.Info("使用IT虛擬批降溫時間 " & M4dtRecipe.Rows(0).Item("降溫時間"))
            M4dropTempTime = CInt(M4dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
        Else
            '收到完整配方
            myTextLogger.Info("M4SetRecipe " & isVisualLot & "正常批配方")

            For i = 0 To M4useSection - 1
                M4targetTemperature(i) = M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_目標溫度")
            Next

            For i = 0 To M4useSection - 1
                'M4heatingTime(i) = CInt((dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫時間")) * 10).ToString
                M4heatingTime(i) = CInt(M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_升溫時間") * 10).ToString
            Next

            For i = 0 To M4useSection - 1
                'M4heatingAlarmTime(i) = CInt((M4dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段_升溫警報時間")) * 10).ToString
                M4heatingAlarmTime(i) = CInt(dtDefaultRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段升溫警報時間") * 10).ToString
            Next

            For i = 0 To M4useSection - 1
                M4thermostaticTime(i) = CInt(M4dtRecipe.Rows(0).Item("第" & (i + 1) & "段_恆溫時間") * 10).ToString
            Next

            For i = 0 To M4useSection - 1
                'M4thermostaticAlarmTime(i) = CInt((M4dtRecipe.Rows(0).Item("第" & dtNumTable.Rows(i).Item("Num").ToString & "段恆溫警報時間")) * 10).ToString
                M4thermostaticAlarmTime(i) = CInt(M4thermostaticTime(i) + 1).ToString '恆溫時間+1
            Next

            If M4dtRecipe.Rows(0).Item("降溫時間") = "-1" Then
                myTextLogger.Info("使用內建降溫時間 " & dtDefaultRecipe.Rows(0).Item("降溫時間"))
                M4dropTempTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString
            Else
                myTextLogger.Info("使用IT降溫時間 " & M4dtRecipe.Rows(0).Item("降溫時間"))
                M4dropTempTime = CInt(M4dtRecipe.Rows(0).Item("降溫時間") * 10).ToString
            End If

        End If

        lab_M4targetTmp1_2.Text = M4targetTemperature(0)
        lab_M4targetTmp2_2.Text = M4targetTemperature(1)
        lab_M4targetTmp3_2.Text = M4targetTemperature(2)
        lab_M4targetTmp4_2.Text = M4targetTemperature(3)
        lab_M4targetTmp5_2.Text = M4targetTemperature(4)
        lab_M4targetTmp6_2.Text = M4targetTemperature(5)

        lab_M4heatingTime1_2.Text = (CInt(M4heatingTime(0)) / 10).ToString
        lab_M4heatingTime2_2.Text = (CInt(M4heatingTime(1)) / 10).ToString
        lab_M4heatingTime3_2.Text = (CInt(M4heatingTime(2)) / 10).ToString
        lab_M4heatingTime4_2.Text = (CInt(M4heatingTime(3)) / 10).ToString
        lab_M4heatingTime5_2.Text = (CInt(M4heatingTime(4)) / 10).ToString
        lab_M4heatingTime6_2.Text = (CInt(M4heatingTime(5)) / 10).ToString

        lab_M4heatingAlarmTime1_2.Text = (CInt(M4heatingAlarmTime(0)) / 10).ToString
        lab_M4heatingAlarmTime2_2.Text = (CInt(M4heatingAlarmTime(1)) / 10).ToString
        lab_M4heatingAlarmTime3_2.Text = (CInt(M4heatingAlarmTime(2)) / 10).ToString
        lab_M4heatingAlarmTime4_2.Text = (CInt(M4heatingAlarmTime(3)) / 10).ToString
        lab_M4heatingAlarmTime5_2.Text = (CInt(M4heatingAlarmTime(4)) / 10).ToString
        lab_M4heatingAlarmTime6_2.Text = (CInt(M4heatingAlarmTime(5)) / 10).ToString

        lab_M4thermostaticTime1_2.Text = (CInt(M4thermostaticTime(0)) / 10).ToString
        lab_M4thermostaticTime2_2.Text = (CInt(M4thermostaticTime(1)) / 10).ToString
        lab_M4thermostaticTime3_2.Text = (CInt(M4thermostaticTime(2)) / 10).ToString
        lab_M4thermostaticTime4_2.Text = (CInt(M4thermostaticTime(3)) / 10).ToString
        lab_M4thermostaticTime5_2.Text = (CInt(M4thermostaticTime(4)) / 10).ToString
        lab_M4thermostaticTime6_2.Text = (CInt(M4thermostaticTime(5)) / 10).ToString

        lab_M4thermostaticAlarmTime1_2.Text = (CInt(M4thermostaticAlarmTime(0)) / 10).ToString
        lab_M4thermostaticAlarmTime2_2.Text = (CInt(M4thermostaticAlarmTime(1)) / 10).ToString
        lab_M4thermostaticAlarmTime3_2.Text = (CInt(M4thermostaticAlarmTime(2)) / 10).ToString
        lab_M4thermostaticAlarmTime4_2.Text = (CInt(M4thermostaticAlarmTime(3)) / 10).ToString
        lab_M4thermostaticAlarmTime5_2.Text = (CInt(M4thermostaticAlarmTime(4)) / 10).ToString
        lab_M4thermostaticAlarmTime6_2.Text = (CInt(M4thermostaticAlarmTime(5)) / 10).ToString

        txt_M4_selectRecipeResult.Text = M4selectRecipeTempLimitUp + "℃預熱上限 " + M4selectRecipeTempLimitDown + "℃預熱下限 " + (CInt(M4dropTempTime) / 10).ToString + "分降溫 " + "使用段數:" + M4useSection.ToString

        lab_M4_resultRecipeName.Text = "RecipeName:" & M4recipeName
    End Function

    Private Function DropTimeReCheck(ByVal plc As PLC_MITSUBISHI, ByVal DropTime As String, ByVal rp_tb As DataTable, ByVal DropTimeReg As String)
        Dim tmpShort As Short
        Dim tmpDropTime As String

        Dim GetValue As Integer = plc.GetDevice(DropTimeReg, tmpShort)

        If rp_tb.Rows(0).Item("降溫時間") = "-1" Then
            tmpDropTime = CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString

            If tmpDropTime <> DropTime Then
                myTextLogger.Info("預設降溫時間錯誤" & DropTime & " 預設" & tmpDropTime)
                Return False
            End If
        End If

        If CShort(DropTime) <> GetValue Then
            myTextLogger.Info("降溫時間寫入" & DropTime & " 讀出" & GetValue)
            Return False
        Else
            myTextLogger.Info("降溫時間寫入" & DropTime & " 讀出" & GetValue)
            Return True
        End If
    End Function

    Private Function GetProducingTime(ByVal plc As PLC_MITSUBISHI) As Integer
        Dim tmpShort As Short

        Dim GetValue As Integer = plc.GetDevice("D69", tmpShort)
        Return GetValue / 10
    End Function

    Private Function GetProducingTime(ByVal dt As DataTable) As Integer

        Dim result As Integer = 0

        For i = 0 To dt.Columns.Count - 1
            If dt.Columns(i).ColumnName.IndexOf("時間") > 0 Then
                result += CInt(dt.Rows(0).Item(i).ToString)
            End If

            If dt.Columns(i).ColumnName.IndexOf("升溫時間") > 0 Then
                If dt.Rows(0).Item(i).ToString = "0" Then
                    result += 5
                End If
            End If
        Next

        If dt.Rows(0).Item("降溫時間").ToString = -1 Then
            result = result + 1 + CInt(dtDefaultRecipe.Rows(0).Item("降溫時間"))
        End If

        Return result
    End Function


    Private Function BarcodeStringToAsciiHex(ByVal BarcodeString As String, ByVal WordCount As Integer) As Integer()
        Dim tmpString((WordCount * 2) - 1) As String
        Dim tmpResult(WordCount - 1) As String
        Dim result(WordCount - 1) As Integer

        '20150729
        Dim tmpPartNumberText As String = BarcodeString

        '字串長度補到WordCount * 2
        Do
            tmpPartNumberText &= " "
        Loop Until tmpPartNumberText.Length = WordCount * 2

        '切字串
        For i = 0 To tmpString.Count - 1
            tmpString(i) = tmpPartNumberText.Substring(i, 1)
        Next

        For i = 0 To tmpResult.Count - 1
            'tmpString -> AsciiDec(10) -> AsciiHex(16)
            tmpResult(i) = Conversion.Hex(AscW(tmpString((i * 2) + 1))) & Conversion.Hex(AscW(tmpString(i * 2)))
            'AsciiHex(16) -> Int32
            result(i) = Convert.ToInt32(tmpResult(i), 16)
        Next

        Return result

    End Function
#End Region



#Region "註解"

    'Public Sub csvToDataTable()

    '    'Dim srCSV As StreamReader = New StreamReader("D:\BokaiFiles\專案\欣興\UMTC_GOL-814DPXS\RecipeSample.csv")
    '    Dim line As String = srCSV.ReadLine()
    '    Dim strAry As String() = line.Split(",")
    '    'Dim dtCSV As DataTable = New DataTable()
    '    Dim row As DataRow

    '    For Each s As String In strAry
    '        dtCSV.Columns.Add(New DataColumn(s))
    '    Next

    '    Do
    '        line = srCSV.ReadLine
    '        row = dtCSV.NewRow()
    '        row.ItemArray = line.Split(",")
    '        dtCSV.Rows.Add(row)
    '        DataGridView1.DataSource = dtCSV
    '    Loop While Not line = String.Empty

    'End Sub


    Private Function ReadCsvDataFromCsvTable_2(ByVal csvTable As DataTable) As String
        'Data寫入資料
        '寫入資料, 把從PLC讀取到的resultValue()字串陣列加上逗點轉成一條字串
        Dim dataToCsv As String = Nothing
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataToCsv += csvTable.Rows(dataCount).Item("Value") + ","
        Next

        'Dim allDataToCssv As String = dataTime + "," + clockTime + "," + txt_料號.Text + "," + txt_批號.Text + "," + txt_barcodeJobNo.Text + "," + txt_工號.Text + "," + selectRecipeID + "," + dataToCsv
        Dim allDataToCsv As String = dataToCsv.Remove(dataToCsv.Length - 1, 1)

        Return allDataToCsv

    End Function

    Private Function ReadCsvHeaderFromCsvTable_2(ByVal csvTable As DataTable) As String
        'CSV標頭
        Dim dataContent(csvTable.Rows.Count - 1) As String

        'dataContent(0) = Index
        'dataContent(1) = 日期(Date)
        'dataContent(2) = 時間(Time)
        ' .....
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataContent(dataCount) = csvTable.Rows(dataCount).Item("Content")
        Next

        Dim dataCsvHead As String = Nothing                                 'CSV標頭, 把從PLC讀取到的szDeviceName2()字串陣列加上逗點轉成一條字串
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataCsvHead += dataContent(dataCount) + ","
        Next

        ' dataCsvHead = Index,日期(Date),時間(Time),......,

        'Dim dataCsvHeadNewline As String = "日期(Date)," + "時間(Time)," + "料號(Part No.)," + "批號(Lot ID)," + "Job No. (or Quarter information)," + "工號(OP ID)," + "生產程式(Recipe No.)," + dataCsvHead + Environment.NewLine    'CSV標頭 + 寫入新一行, 避免寫入資料時, 第一筆資料和標頭合在第一行

        'CSV標頭 + 寫入新一行, 避免寫入資料時, 第一筆資料和標頭合在第一行
        Dim dataCsvHeadNewline As String = dataCsvHead.Remove(dataCsvHead.Length - 1, 1)

        'dataCsvHeadNewLine = Index,日期(Date),時間(Time),...... & NewLine
        Return dataCsvHeadNewline

    End Function


    Private Function ReadCsvDataFromCsvTable_4(ByVal csvTable As DataTable) As String
        'Data寫入資料
        '寫入資料, 把從PLC讀取到的resultValue()字串陣列加上逗點轉成一條字串
        Dim dataToCsv As String = Nothing
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataToCsv += csvTable.Rows(dataCount).Item("Value") + ","
        Next

        'Dim allDataToCssv As String = dataTime + "," + clockTime + "," + txt_料號.Text + "," + txt_批號.Text + "," + txt_barcodeJobNo.Text + "," + txt_工號.Text + "," + selectRecipeID + "," + dataToCsv
        Dim allDataToCsv As String = dataToCsv.Remove(dataToCsv.Length - 1, 1)

        Return allDataToCsv

    End Function

    Private Function ReadCsvHeaderFromCsvTable_4(ByVal csvTable As DataTable) As String
        'CSV標頭
        Dim dataContent(csvTable.Rows.Count - 1) As String

        'dataContent(0) = Index
        'dataContent(1) = 日期(Date)
        'dataContent(2) = 時間(Time)
        ' .....
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataContent(dataCount) = csvTable.Rows(dataCount).Item("Content")
        Next

        Dim dataCsvHead As String = Nothing                                 'CSV標頭, 把從PLC讀取到的szDeviceName2()字串陣列加上逗點轉成一條字串
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataCsvHead += dataContent(dataCount) + ","
        Next

        ' dataCsvHead = Index,日期(Date),時間(Time),......,

        'Dim dataCsvHeadNewline As String = "日期(Date)," + "時間(Time)," + "料號(Part No.)," + "批號(Lot ID)," + "Job No. (or Quarter information)," + "工號(OP ID)," + "生產程式(Recipe No.)," + dataCsvHead + Environment.NewLine    'CSV標頭 + 寫入新一行, 避免寫入資料時, 第一筆資料和標頭合在第一行

        'CSV標頭 + 寫入新一行, 避免寫入資料時, 第一筆資料和標頭合在第一行
        Dim dataCsvHeadNewline As String = dataCsvHead.Remove(dataCsvHead.Length - 1, 1)

        'dataCsvHeadNewLine = Index,日期(Date),時間(Time),...... & NewLine
        Return dataCsvHeadNewline

    End Function

    Private Function ReadCsvDataFromCsvTable_3(ByVal csvTable As DataTable) As String
        'Data寫入資料
        '寫入資料, 把從PLC讀取到的resultValue()字串陣列加上逗點轉成一條字串
        Dim dataToCsv As String = Nothing
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataToCsv += csvTable.Rows(dataCount).Item("Value") + ","
        Next

        'Dim allDataToCssv As String = dataTime + "," + clockTime + "," + txt_料號.Text + "," + txt_批號.Text + "," + txt_barcodeJobNo.Text + "," + txt_工號.Text + "," + selectRecipeID + "," + dataToCsv
        Dim allDataToCsv As String = dataToCsv.Remove(dataToCsv.Length - 1, 1)

        Return allDataToCsv

    End Function

    Private Function ReadCsvHeaderFromCsvTable_3(ByVal csvTable As DataTable) As String
        'CSV標頭
        Dim dataContent(csvTable.Rows.Count - 1) As String

        'dataContent(0) = Index
        'dataContent(1) = 日期(Date)
        'dataContent(2) = 時間(Time)
        ' .....
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataContent(dataCount) = csvTable.Rows(dataCount).Item("Content")
        Next

        'CSV標頭, 把從PLC讀取到的szDeviceName2()字串陣列加上逗點轉成一條字串
        Dim dataCsvHead As String = Nothing
        For dataCount = 0 To csvTable.Rows.Count - 1
            dataCsvHead += dataContent(dataCount) + ","
        Next

        ' dataCsvHead = Index,日期(Date),時間(Time),......,

        'Dim dataCsvHeadNewline As String = "日期(Date)," + "時間(Time)," + "料號(Part No.)," + "批號(Lot ID)," + "Job No. (or Quarter information)," + "工號(OP ID)," + "生產程式(Recipe No.)," + dataCsvHead + Environment.NewLine    'CSV標頭 + 寫入新一行, 避免寫入資料時, 第一筆資料和標頭合在第一行

        'CSV標頭 + 寫入新一行, 避免寫入資料時, 第一筆資料和標頭合在第一行
        Dim dataCsvHeadNewline As String = dataCsvHead.Remove(dataCsvHead.Length - 1, 1)

        'dataCsvHeadNewLine = Index,日期(Date),時間(Time),...... & NewLine
        Return dataCsvHeadNewline

    End Function

    Private Sub WriteToDataCsv_M1(ByVal FilePath As String)
        Dim dtDataCsv As DataTable = M1dsDataCsv.Tables("tb1")
        Dim allDataToCsv As String = ReadCsvDataFromCsvTable(dtDataCsv)
        Dim dataCsvHeadNewline As String = ReadCsvHeaderFromCsvTable(dtDataCsv)

        'WriteToCsv(FilePath, dataCsvHeadNewline, allDataToCsv)

        CsvFileIO.WriteToCsv(FilePath, dataCsvHeadNewline, allDataToCsv)
    End Sub

    Private Sub WriteToDataCsv_M2(ByVal FilePath As String)
        Dim dtDataCsv As DataTable = M2dsDataCsv.Tables("tb1")
        Dim allDataToCsv As String = ReadCsvDataFromCsvTable(dtDataCsv)
        Dim dataCsvHeadNewline As String = ReadCsvHeaderFromCsvTable(dtDataCsv)

        'WriteToCsv(FilePath, dataCsvHeadNewline, allDataToCsv)

        CsvFileIO.WriteToCsv(FilePath, dataCsvHeadNewline, allDataToCsv)
    End Sub

    Private Sub WriteToDataCsv_M3(ByVal FilePath As String)

        Dim dtDataCsv As DataTable = M3dsDataCsv.Tables("tb1")
        Dim allDataToCsv As String = ReadCsvDataFromCsvTable(dtDataCsv)
        Dim dataCsvHeadNewline As String = ReadCsvHeaderFromCsvTable(dtDataCsv)

        'WriteToCsv(FilePath, dataCsvHeadNewline, allDataToCsv)
        CsvFileIO.WriteToCsv(FilePath, dataCsvHeadNewline, allDataToCsv)

    End Sub

    Private Sub WriteToDataCsv_M4(ByVal FilePath As String)

        Dim dtDataCsv As DataTable = M4dsDataCsv.Tables("tb1")
        Dim allDataToCsv As String = ReadCsvDataFromCsvTable(dtDataCsv)
        Dim dataCsvHeadNewline As String = ReadCsvHeaderFromCsvTable(dtDataCsv)

        'WriteToCsv(FilePath, dataCsvHeadNewline, allDataToCsv)

        CsvFileIO.WriteToCsv(FilePath, dataCsvHeadNewline, allDataToCsv)

    End Sub

#End Region

    Private Sub btn_M1_AddDataToProductionList_Click(sender As Object, e As EventArgs) Handles btn_M1_AddDataToProductionList.Click
        If Not CompareDoor2D(txt_M1_Door2DCode.Text, M1Door2DCode) Then
            MessageBox.Show("爐門條碼錯誤", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        LimitInputPiece(txt_M1_批號, txt_M1_InputPiece, M1input)

        If M1tmpProducingTable.Rows.Count = 0 Then
            M1tmpProducingTable.Clear()
            M1tmpProducingTable.AcceptChanges()

            RemoveTmpProduceFromXML(M1dsTmpProduceData, M1dtTmpProduceData,
                                  My.Application.Info.DirectoryPath & "\M1\tmpProduceData.xml")
        End If

        Dim Check72 As Integer
        Check72 = CheckMax72(M1tmpProducingTable, txt_M1_InputPiece.Text)
        If Check72 <> 0 Then
            Dim unused10 = MessageBox.Show("超過最大生產數量72.", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If M1resultValueStatus2(4) = 1 Then 'M1resultValueStatus2(4) = 1
            Dim totalPiece As String = "0"
            Dim currProc As String = ""

            If txt_M1_InputPiece.Text = "" Then
                Dim unused9 = MsgBox("輸入片數不可空白." & vbCrLf & "Enter Number of Input Pieces.", 64, "訊息")
                Exit Sub
            End If

            If txt_M1_工號.Text = "" Then
                Dim unused8 = MsgBox("工號不可空白." & vbCrLf & "Please Enter OPID", 64, "訊息")
                Exit Sub
            End If

            If txt_M1_料號.Text = "dummy" Then
                'M1dummyCounter += 1
                Dim unused7 = MsgBox("禁用dummy.," & vbCrLf & "Can't using dummy.", 16, "警告")
                Exit Sub
            End If

            If isVisualLot(txt_M1_批號.Text) Then '虛擬批字串裡沒有"-"
                If CheckLotNoIsNew(QueryLotNoFromTmpTable(M1tmpProducingTable, txt_M1_批號.Text)) Then
                    InsertNewDataToTmpTable(M1tmpProducingTable, txt_M1_machineNo.Text, currProc, txt_M1_料號.Text, txt_M1_批號.Text.ToUpper,
                                  totalPiece, "0", "0", txt_M1_InputPiece.Text, txt_M1_工號.Text, txt_M1_CarrierID.Text)
                Else
                    Dim unused6 = MsgBox("批號重覆," & vbCrLf & "LotNo Existence.", 16, "警告")
                End If
            Else
                'txt_M1_批號.Text = txt_M1_批號.Text + "0" '2019/11/26 群策專用,批號沒有帶層別,預設0
                ConnectToDB() 'update dtProducingDB
                ConnectToDetailDB()

                If txt_M1_批號.TextLength < 14 Then
                    Dim unused5 = MsgBox("批號長度小於14," & vbCrLf & "LotNum TextLength < 14.", 16, "警告")
                    Exit Sub
                End If

                '取得Total片數
                Dim rtn_WIPinfo As DataSet
                rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(txt_M1_批號.Text.Substring(0, 14).ToString, 0) '群策層別強制0 CInt(txt_M1_批號.Text.Remove(0, 14))
                If rtn_WIPinfo.Tables(0).Rows.Count = 0 Then
                    Dim unused4 = MsgBox("網頁服務器訊息:愉進系統上查無WIPinfo生產資料," & vbCrLf & "Webservice:WIPinfo have no data.", 16, "警告")
                    Exit Sub
                End If

                Dim pop As String = rtn_WIPinfo.Tables(0).Rows(0).Item("pop").ToString
                If pop = "PNL   " Or pop = "DPNL  " Or pop = "Strip " Then
                    totalPiece = rtn_WIPinfo.Tables(0).Rows(0).Item("qnty").ToString
                    currProc = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc").ToString
                    M1EXEcurrProc = currProc

                    If myUtmcWebService.CheckCurrProcess(dtMachineSetting.Rows(0).Item("ProcCode"), currProc) = 0 Then
                        Dim unused3 = MsgBox("網頁服務器訊息:站點錯誤,確認批號在愉進系統上是否MoveIn." & currProc & vbCrLf & "Webservice:ProcCode Error, Already MoveIn?", 16, "警告")
                        Exit Sub
                    End If
                Else
                    Dim unused2 = MsgBox("網頁服務器訊息:愉進系統上該批生產物料單位不是PNL," & vbCrLf & "請查詢愉進或洽IT人員," & vbCrLf & "Webservice:qnty not equal PNL.", 16, "警告_Webservice")
                    Exit Sub
                End If

                If CheckLotNoIsNew(QueryLotNoFromTmpTable(M1tmpProducingTable, txt_M1_批號.Text)) Then
                    InsertNewDataToTmpTable(M1tmpProducingTable, txt_M1_machineNo.Text, currProc, txt_M1_料號.Text, txt_M1_批號.Text.ToUpper,
                                  totalPiece, "0", "0", txt_M1_InputPiece.Text, txt_M1_工號.Text, txt_M1_CarrierID.Text)

                    myTextLogger.Info(txt_M1_批號.Text & " " & txt_M1_InputPiece.Text & "片加入生產列表.")

                    'InsertDataToDetailsAccess(txt_M1_批號.Text, currProc, txt_M1_machineNo.Text, M1ReportCH, txt_M1_InputPiece.Text, "")
                    'myTextLogger.Info(M1ReportCH & " InsertDataToDetailsAccess")
                Else
                    Dim unused1 = MsgBox("批號重覆," & vbCrLf & "LotNo Existence.", 16, "警告")
                End If
            End If
        Else
            Dim unused = MsgBox("機台ByPass" & vbCrLf & "EPL Disconnect.", 16, "警告")
        End If
    End Sub

    Private Sub btn_M2_AddDataToProductionList_Click(sender As Object, e As EventArgs) Handles btn_M2_AddDataToProductionList.Click
        If Not CompareDoor2D(txt_M2_Door2DCode.Text, M2Door2DCode) Then
            MessageBox.Show("爐門條碼錯誤", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        LimitInputPiece(txt_M2_批號, txt_M2_InputPiece, M2input)

        If M2tmpProducingTable.Rows.Count = 0 Then
            M2tmpProducingTable.Clear()
            M2tmpProducingTable.AcceptChanges()

            RemoveTmpProduceFromXML(M2dsTmpProduceData, M2dtTmpProduceData,
                                  My.Application.Info.DirectoryPath & "\M2\tmpProduceData.xml")
        End If

        Dim Check72 As Integer
        Check72 = CheckMax72(M2tmpProducingTable, txt_M2_InputPiece.Text)
        If Check72 <> 0 Then
            Dim unused10 = MessageBox.Show("超過最大生產數量72.", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If M2resultValueStatus2(4) = 1 Then
            Dim totalPiece As String = "0"
            Dim currProc As String = ""

            If txt_M2_InputPiece.Text = "" Then
                Dim unused9 = MsgBox("輸入片數不可空白." & vbCrLf & "Enter Number of Input Pieces.", 64, "訊息")
                Exit Sub
            End If

            If txt_M2_工號.Text = "" Then
                Dim unused8 = MsgBox("工號不可空白." & vbCrLf & "Please Enter OPID", 64, "訊息")
                Exit Sub
            End If

            If txt_M2_料號.Text = "dummy" Then
                'M2dummyCounter += 1
                Dim unused7 = MsgBox("禁用dummy.," & vbCrLf & "Can't using dummy.", 16, "警告")
                Exit Sub
            End If

            If isVisualLot(txt_M2_批號.Text) Then '虛擬批字串裡沒有"-"
                If CheckLotNoIsNew(QueryLotNoFromTmpTable(M2tmpProducingTable, txt_M2_批號.Text)) Then
                    InsertNewDataToTmpTable(M2tmpProducingTable, txt_M2_machineNo.Text, currProc, txt_M2_料號.Text, txt_M2_批號.Text.ToUpper,
                                  totalPiece, "0", "0", txt_M2_InputPiece.Text, txt_M2_工號.Text, txt_M2_CarrierID.Text)
                Else
                    Dim unused6 = MsgBox("批號重覆," & vbCrLf & "LotNo Existence.", 16, "警告")
                End If
            Else
                'txt_M2_批號.Text = txt_M2_批號.Text + "0" '2019/11/26 群策專用,批號沒有帶層別,預設0
                ConnectToDB() 'update dtProducingDB
                ConnectToDetailDB()

                If txt_M2_批號.TextLength < 14 Then
                    Dim unused5 = MsgBox("批號長度小於14," & vbCrLf & "LotNum TextLength < 14.", 16, "警告")
                    Exit Sub
                End If

                '取得Total片數
                Dim rtn_WIPinfo As DataSet
                rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(txt_M2_批號.Text.Substring(0, 14).ToString, 0) '群策層別強制0 CInt(txt_M2_批號.Text.Remove(0, 14))
                If rtn_WIPinfo.Tables(0).Rows.Count = 0 Then
                    Dim unused4 = MsgBox("網頁服務器訊息:愉進系統上查無WIPinfo生產資料," & vbCrLf & "Webservice:WIPinfo have no data.", 16, "警告")
                    Exit Sub
                End If

                Dim pop As String = rtn_WIPinfo.Tables(0).Rows(0).Item("pop").ToString
                If pop = "PNL   " Or pop = "DPNL  " Or pop = "Strip " Then
                    totalPiece = rtn_WIPinfo.Tables(0).Rows(0).Item("qnty").ToString
                    currProc = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc").ToString
                    M2EXEcurrProc = currProc

                    If myUtmcWebService.CheckCurrProcess(dtMachineSetting.Rows(0).Item("ProcCode"), currProc) = 0 Then
                        Dim unused3 = MsgBox("網頁服務器訊息:站點錯誤,確認批號在愉進系統上是否MoveIn." & currProc & vbCrLf & "Webservice:ProcCode Error, Already MoveIn?", 16, "警告")
                        Exit Sub
                    End If
                Else
                    Dim unused2 = MsgBox("網頁服務器訊息:愉進系統上該批生產物料單位不是PNL," & vbCrLf & "請查詢愉進或洽IT人員," & vbCrLf & "Webservice:qnty not equal PNL.", 16, "警告_Webservice")
                    Exit Sub
                End If

                If CheckLotNoIsNew(QueryLotNoFromTmpTable(M2tmpProducingTable, txt_M2_批號.Text)) Then
                    InsertNewDataToTmpTable(M2tmpProducingTable, txt_M2_machineNo.Text, currProc, txt_M2_料號.Text, txt_M2_批號.Text.ToUpper,
                                      totalPiece, "0", "0", txt_M2_InputPiece.Text, txt_M2_工號.Text, txt_M2_CarrierID.Text)

                    myTextLogger.Info(txt_M2_批號.Text & " " & txt_M2_InputPiece.Text & "片加入生產列表.")

                    'InsertDataToDetailsAccess(txt_M2_批號.Text, currProc, txt_M2_machineNo.Text, M2ReportCH, txt_M2_InputPiece.Text, "")
                    'myTextLogger.Info(M2ReportCH & " InsertDataToDetailsAccess")
                Else
                    Dim unused1 = MsgBox("批號重覆," & vbCrLf & "LotNo Existence.", 16, "警告")
                End If
            End If
        Else
            Dim unused = MsgBox("機台ByPass" & vbCrLf & "EPL Disconnect.", 16, "警告")
        End If
    End Sub

    Private Sub btn_M3_AddDataToProductionList_Click(sender As Object, e As EventArgs) Handles btn_M3_AddDataToProductionList.Click
        If Not CompareDoor2D(txt_M3_Door2DCode.Text, M3Door2DCode) Then
            MessageBox.Show("爐門條碼錯誤", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        LimitInputPiece(txt_M3_批號, txt_M3_InputPiece, M3input)

        If M3tmpProducingTable.Rows.Count = 0 Then
            M3tmpProducingTable.Clear()
            M3tmpProducingTable.AcceptChanges()

            RemoveTmpProduceFromXML(M3dsTmpProduceData, M3dtTmpProduceData,
                                  My.Application.Info.DirectoryPath & "\M3\tmpProduceData.xml")
        End If

        Dim Check72 As Integer
        Check72 = CheckMax72(M3tmpProducingTable, txt_M3_InputPiece.Text)
        If Check72 <> 0 Then
            Dim unused10 = MessageBox.Show("超過最大生產數量72.", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If M3resultValueStatus2(4) = 1 Then
            Dim totalPiece As String = "0"
            Dim currProc As String = ""

            If txt_M3_InputPiece.Text = "" Then
                Dim unused9 = MsgBox("輸入片數不可空白." & vbCrLf & "Enter Number of Input Pieces.", 64, "訊息")
                Exit Sub
            End If

            If txt_M3_工號.Text = "" Then
                Dim unused8 = MsgBox("工號不可空白." & vbCrLf & "Please Enter OPID", 64, "訊息")
                Exit Sub
            End If

            If txt_M3_料號.Text = "dummy" Then
                'M3dummyCounter += 1
                Dim unused7 = MsgBox("禁用dummy.," & vbCrLf & "Can't using dummy.", 16, "警告")
                Exit Sub
            End If

            If isVisualLot(txt_M3_批號.Text) Then '虛擬批字串裡沒有"-"
                If CheckLotNoIsNew(QueryLotNoFromTmpTable(M3tmpProducingTable, txt_M3_批號.Text)) Then
                    InsertNewDataToTmpTable(M3tmpProducingTable, txt_M3_machineNo.Text, currProc, txt_M3_料號.Text, txt_M3_批號.Text.ToUpper,
                                  totalPiece, "0", "0", txt_M3_InputPiece.Text, txt_M3_工號.Text, txt_M3_CarrierID.Text)
                Else
                    Dim unused6 = MsgBox("批號重覆," & vbCrLf & "LotNo Existence.", 16, "警告")
                End If
            Else
                'txt_M3_批號.Text = txt_M3_批號.Text + "0" '2019/11/26 群策專用,批號沒有帶層別,預設0
                ConnectToDB() 'update dtProducingDB
                ConnectToDetailDB()

                If txt_M3_批號.TextLength < 14 Then
                    Dim unused5 = MsgBox("批號長度小於14," & vbCrLf & "LotNum TextLength < 14.", 16, "警告")
                    Exit Sub
                End If

                '取得Total片數
                Dim rtn_WIPinfo As DataSet
                rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(txt_M3_批號.Text.Substring(0, 14).ToString, 0) '群策層別強制0 CInt(txt_M3_批號.Text.Remove(0, 14))
                If rtn_WIPinfo.Tables(0).Rows.Count = 0 Then
                    Dim unused4 = MsgBox("網頁服務器訊息:愉進系統上查無WIPinfo生產資料," & vbCrLf & "Webservice:WIPinfo have no data.", 16, "警告")
                    Exit Sub
                End If

                Dim pop As String = rtn_WIPinfo.Tables(0).Rows(0).Item("pop").ToString
                If pop = "PNL   " Or pop = "DPNL  " Or pop = "Strip " Then
                    totalPiece = rtn_WIPinfo.Tables(0).Rows(0).Item("qnty").ToString
                    currProc = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc").ToString
                    M3EXEcurrProc = currProc

                    If myUtmcWebService.CheckCurrProcess(dtMachineSetting.Rows(0).Item("ProcCode"), currProc) = 0 Then
                        Dim unused3 = MsgBox("網頁服務器訊息:站點錯誤,確認批號在愉進系統上是否MoveIn." & currProc & vbCrLf & "Webservice:ProcCode Error, Already MoveIn?", 16, "警告")
                        Exit Sub
                    End If
                Else
                    Dim unused2 = MsgBox("網頁服務器訊息:愉進系統上該批生產物料單位不是PNL," & vbCrLf & "請查詢愉進或洽IT人員," & vbCrLf & "Webservice:qnty not equal PNL.", 16, "警告_Webservice")
                    Exit Sub
                End If

                If CheckLotNoIsNew(QueryLotNoFromTmpTable(M3tmpProducingTable, txt_M3_批號.Text)) Then
                    InsertNewDataToTmpTable(M3tmpProducingTable, txt_M3_machineNo.Text, currProc, txt_M3_料號.Text, txt_M3_批號.Text.ToUpper,
                                      totalPiece, "0", "0", txt_M3_InputPiece.Text, txt_M3_工號.Text, txt_M3_CarrierID.Text)

                    myTextLogger.Info(txt_M3_批號.Text & " " & txt_M3_InputPiece.Text & "片加入生產列表.")

                    'InsertDataToDetailsAccess(txt_M3_批號.Text, currProc, txt_M3_machineNo.Text, M3ReportCH, txt_M3_InputPiece.Text, "")
                    'myTextLogger.Info(M3ReportCH & " InsertDataToDetailsAccess")
                Else
                    Dim unused1 = MsgBox("批號重覆," & vbCrLf & "LotNo Existence.", 16, "警告")
                End If
            End If
        Else
            Dim unused = MsgBox("機台ByPass" & vbCrLf & "EPL Disconnect.", 16, "警告")
        End If
    End Sub

    Private Sub btn_M4_AddDataToProductionList_Click(sender As Object, e As EventArgs) Handles btn_M4_AddDataToProductionList.Click
        If Not CompareDoor2D(txt_M4_Door2DCode.Text, M4Door2DCode) Then
            MessageBox.Show("爐門條碼錯誤", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        LimitInputPiece(txt_M4_批號, txt_M4_InputPiece, M4input)

        If M4tmpProducingTable.Rows.Count = 0 Then
            M4tmpProducingTable.Clear()
            M4tmpProducingTable.AcceptChanges()

            RemoveTmpProduceFromXML(M4dsTmpProduceData, M4dtTmpProduceData,
                                  My.Application.Info.DirectoryPath & "\M4\tmpProduceData.xml")
        End If

        Dim Check72 As Integer
        Check72 = CheckMax72(M4tmpProducingTable, txt_M4_InputPiece.Text)
        If Check72 <> 0 Then
            Dim unused10 = MessageBox.Show("超過最大生產數量72.", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If M4resultValueStatus2(4) = 1 Then
            Dim totalPiece As String = "0"
            Dim currProc As String = ""

            If txt_M4_InputPiece.Text = "" Then
                Dim unused9 = MsgBox("輸入片數不可空白." & vbCrLf & "Enter Number of Input Pieces.", 64, "訊息")
                Exit Sub
            End If

            If txt_M4_工號.Text = "" Then
                Dim unused8 = MsgBox("工號不可空白." & vbCrLf & "Please Enter OPID", 64, "訊息")
                Exit Sub
            End If

            If txt_M4_料號.Text = "dummy" Then
                'M4dummyCounter += 1
                Dim unused7 = MsgBox("禁用dummy.," & vbCrLf & "Can't using dummy.", 16, "警告")
                Exit Sub
            End If

            If isVisualLot(txt_M4_批號.Text) Then '虛擬批字串裡沒有"-"
                If CheckLotNoIsNew(QueryLotNoFromTmpTable(M4tmpProducingTable, txt_M4_批號.Text)) Then
                    InsertNewDataToTmpTable(M4tmpProducingTable, txt_M4_machineNo.Text, currProc, txt_M4_料號.Text, txt_M4_批號.Text.ToUpper,
                                  totalPiece, "0", "0", txt_M4_InputPiece.Text, txt_M4_工號.Text, txt_M4_CarrierID.Text)
                Else
                    Dim unused6 = MsgBox("批號重覆," & vbCrLf & "LotNo Existence.", 16, "警告")
                End If
            Else
                'txt_M4_批號.Text = txt_M4_批號.Text + "0" '2019/11/26 群策專用,批號沒有帶層別,預設0
                ConnectToDB() 'update dtProducingDB
                ConnectToDetailDB()

                If txt_M4_批號.TextLength < 14 Then
                    Dim unused5 = MsgBox("批號長度小於14," & vbCrLf & "LotNum TextLength < 14.", 16, "警告")
                    Exit Sub
                End If

                '取得Total片數
                Dim rtn_WIPinfo As DataSet
                rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(txt_M4_批號.Text.Substring(0, 14).ToString, 0) '群策層別強制0 CInt(txt_M4_批號.Text.Remove(0, 14))
                If rtn_WIPinfo.Tables(0).Rows.Count = 0 Then
                    Dim unused4 = MsgBox("網頁服務器訊息:愉進系統上查無WIPinfo生產資料," & vbCrLf & "Webservice:WIPinfo have no data.", 16, "警告")
                    Exit Sub
                End If

                Dim pop As String = rtn_WIPinfo.Tables(0).Rows(0).Item("pop").ToString
                If pop = "PNL   " Or pop = "DPNL  " Or pop = "Strip " Then
                    totalPiece = rtn_WIPinfo.Tables(0).Rows(0).Item("qnty").ToString
                    currProc = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc").ToString
                    M4EXEcurrProc = currProc

                    If myUtmcWebService.CheckCurrProcess(dtMachineSetting.Rows(0).Item("ProcCode"), currProc) = 0 Then
                        Dim unused3 = MsgBox("網頁服務器訊息:站點錯誤,確認批號在愉進系統上是否MoveIn." & currProc & vbCrLf & "Webservice:ProcCode Error, Already MoveIn?", 16, "警告")
                        Exit Sub
                    End If
                Else
                    Dim unused2 = MsgBox("網頁服務器訊息:愉進系統上該批生產物料單位不是PNL," & vbCrLf & "請查詢愉進或洽IT人員," & vbCrLf & "Webservice:qnty not equal PNL.", 16, "警告_Webservice")
                    Exit Sub
                End If

                If CheckLotNoIsNew(QueryLotNoFromTmpTable(M4tmpProducingTable, txt_M4_批號.Text)) Then
                    InsertNewDataToTmpTable(M4tmpProducingTable, txt_M4_machineNo.Text, currProc, txt_M4_料號.Text, txt_M4_批號.Text.ToUpper,
                                      totalPiece, "0", "0", txt_M4_InputPiece.Text, txt_M4_工號.Text, txt_M4_CarrierID.Text)

                    myTextLogger.Info(txt_M4_批號.Text & " " & txt_M4_InputPiece.Text & "片加入生產列表.")

                    'InsertDataToDetailsAccess(txt_M4_批號.Text, currProc, txt_M4_machineNo.Text, M4ReportCH, txt_M4_InputPiece.Text, "")
                    'myTextLogger.Info(M4ReportCH & " InsertDataToDetailsAccess")
                Else
                    Dim unused1 = MsgBox("批號重覆," & vbCrLf & "LotNo Existence.", 16, "警告")
                End If
            End If
        Else
            Dim unused = MsgBox("機台ByPass" & vbCrLf & "EPL Disconnect.", 16, "警告")
        End If
    End Sub


    Private Sub dv_M1_ProductionList_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dv_M1_ProductionList.CellClick
        If e.RowIndex < 0 Then
            'e.RowIndex < 0的時候表示按到標題欄,所以直接Exit Sub
            Exit Sub
        End If

        If e.ColumnIndex = 0 Then
            DeletetmpProducingTableRow(M1tmpProducingTable, e.RowIndex)
        End If
    End Sub

    Private Sub dv_M2_ProductionList_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dv_M2_ProductionList.CellClick
        If e.RowIndex < 0 Then
            'e.RowIndex < 0的時候表示按到標題欄,所以直接Exit Sub
            Exit Sub
        End If

        If e.ColumnIndex = 0 Then
            DeletetmpProducingTableRow(M2tmpProducingTable, e.RowIndex)
        End If
    End Sub

    Private Sub dv_M3_ProductionList_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dv_M3_ProductionList.CellClick
        If e.RowIndex < 0 Then
            'e.RowIndex < 0的時候表示按到標題欄,所以直接Exit Sub
            Exit Sub
        End If

        If e.ColumnIndex = 0 Then
            DeletetmpProducingTableRow(M3tmpProducingTable, e.RowIndex)
        End If
    End Sub

    Private Sub dv_M4_ProductionList_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dv_M4_ProductionList.CellClick
        If e.RowIndex < 0 Then
            'e.RowIndex < 0的時候表示按到標題欄,所以直接Exit Sub
            Exit Sub
        End If

        If e.ColumnIndex = 0 Then
            DeletetmpProducingTableRow(M4tmpProducingTable, e.RowIndex)
        End If
    End Sub

    Private Sub M1RecipeTextBoxInitial()
        M1targetTemperature(0) = "0"
        M1targetTemperature(1) = "0"
        M1targetTemperature(2) = "0"
        M1targetTemperature(3) = "0"
        M1targetTemperature(4) = "0"
        M1targetTemperature(5) = "0"

        M1heatingTime(0) = "0"
        M1heatingTime(1) = "0"
        M1heatingTime(2) = "0"
        M1heatingTime(3) = "0"
        M1heatingTime(4) = "0"
        M1heatingTime(5) = "0"

        M1heatingAlarmTime(0) = "0"
        M1heatingAlarmTime(1) = "0"
        M1heatingAlarmTime(2) = "0"
        M1heatingAlarmTime(3) = "0"
        M1heatingAlarmTime(4) = "0"
        M1heatingAlarmTime(5) = "0"

        M1thermostaticTime(0) = "0"
        M1thermostaticTime(1) = "0"
        M1thermostaticTime(2) = "0"
        M1thermostaticTime(3) = "0"
        M1thermostaticTime(4) = "0"
        M1thermostaticTime(5) = "0"

        M1thermostaticAlarmTime(0) = "0"
        M1thermostaticAlarmTime(1) = "0"
        M1thermostaticAlarmTime(2) = "0"
        M1thermostaticAlarmTime(3) = "0"
        M1thermostaticAlarmTime(4) = "0"
        M1thermostaticAlarmTime(5) = "0"


        lab_M1targetTmp1_2.Text = ""
        lab_M1targetTmp2_2.Text = ""
        lab_M1targetTmp3_2.Text = ""
        lab_M1targetTmp4_2.Text = ""
        lab_M1targetTmp5_2.Text = ""
        lab_M1targetTmp6_2.Text = ""

        lab_M1heatingTime1_2.Text = ""
        lab_M1heatingTime2_2.Text = ""
        lab_M1heatingTime3_2.Text = ""
        lab_M1heatingTime4_2.Text = ""
        lab_M1heatingTime5_2.Text = ""
        lab_M1heatingTime6_2.Text = ""

        lab_M1heatingAlarmTime1_2.Text = ""
        lab_M1heatingAlarmTime2_2.Text = ""
        lab_M1heatingAlarmTime3_2.Text = ""
        lab_M1heatingAlarmTime4_2.Text = ""
        lab_M1heatingAlarmTime5_2.Text = ""
        lab_M1heatingAlarmTime6_2.Text = ""

        lab_M1thermostaticTime1_2.Text = ""
        lab_M1thermostaticTime2_2.Text = ""
        lab_M1thermostaticTime3_2.Text = ""
        lab_M1thermostaticTime4_2.Text = ""
        lab_M1thermostaticTime5_2.Text = ""
        lab_M1thermostaticTime6_2.Text = ""

        lab_M1thermostaticAlarmTime1_2.Text = ""
        lab_M1thermostaticAlarmTime2_2.Text = ""
        lab_M1thermostaticAlarmTime3_2.Text = ""
        lab_M1thermostaticAlarmTime4_2.Text = ""
        lab_M1thermostaticAlarmTime5_2.Text = ""
        lab_M1thermostaticAlarmTime6_2.Text = ""
    End Sub

    Private Sub M2RecipeTextBoxInitial()
        M2targetTemperature(0) = "0"
        M2targetTemperature(1) = "0"
        M2targetTemperature(2) = "0"
        M2targetTemperature(3) = "0"
        M2targetTemperature(4) = "0"
        M2targetTemperature(5) = "0"

        M2heatingTime(0) = "0"
        M2heatingTime(1) = "0"
        M2heatingTime(2) = "0"
        M2heatingTime(3) = "0"
        M2heatingTime(4) = "0"
        M2heatingTime(5) = "0"

        M2heatingAlarmTime(0) = "0"
        M2heatingAlarmTime(1) = "0"
        M2heatingAlarmTime(2) = "0"
        M2heatingAlarmTime(3) = "0"
        M2heatingAlarmTime(4) = "0"
        M2heatingAlarmTime(5) = "0"

        M2thermostaticTime(0) = "0"
        M2thermostaticTime(1) = "0"
        M2thermostaticTime(2) = "0"
        M2thermostaticTime(3) = "0"
        M2thermostaticTime(4) = "0"
        M2thermostaticTime(5) = "0"

        M2thermostaticAlarmTime(0) = "0"
        M2thermostaticAlarmTime(1) = "0"
        M2thermostaticAlarmTime(2) = "0"
        M2thermostaticAlarmTime(3) = "0"
        M2thermostaticAlarmTime(4) = "0"
        M2thermostaticAlarmTime(5) = "0"


        lab_M2targetTmp1_2.Text = ""
        lab_M2targetTmp2_2.Text = ""
        lab_M2targetTmp3_2.Text = ""
        lab_M2targetTmp4_2.Text = ""
        lab_M2targetTmp5_2.Text = ""
        lab_M2targetTmp6_2.Text = ""

        lab_M2heatingTime1_2.Text = ""
        lab_M2heatingTime2_2.Text = ""
        lab_M2heatingTime3_2.Text = ""
        lab_M2heatingTime4_2.Text = ""
        lab_M2heatingTime5_2.Text = ""
        lab_M2heatingTime6_2.Text = ""

        lab_M2heatingAlarmTime1_2.Text = ""
        lab_M2heatingAlarmTime2_2.Text = ""
        lab_M2heatingAlarmTime3_2.Text = ""
        lab_M2heatingAlarmTime4_2.Text = ""
        lab_M2heatingAlarmTime5_2.Text = ""
        lab_M2heatingAlarmTime6_2.Text = ""

        lab_M2thermostaticTime1_2.Text = ""
        lab_M2thermostaticTime2_2.Text = ""
        lab_M2thermostaticTime3_2.Text = ""
        lab_M2thermostaticTime4_2.Text = ""
        lab_M2thermostaticTime5_2.Text = ""
        lab_M2thermostaticTime6_2.Text = ""

        lab_M2thermostaticAlarmTime1_2.Text = ""
        lab_M2thermostaticAlarmTime2_2.Text = ""
        lab_M2thermostaticAlarmTime3_2.Text = ""
        lab_M2thermostaticAlarmTime4_2.Text = ""
        lab_M2thermostaticAlarmTime5_2.Text = ""
        lab_M2thermostaticAlarmTime6_2.Text = ""
    End Sub

    Private Sub M3RecipeTextBoxInitial()
        M3targetTemperature(0) = "0"
        M3targetTemperature(1) = "0"
        M3targetTemperature(2) = "0"
        M3targetTemperature(3) = "0"
        M3targetTemperature(4) = "0"
        M3targetTemperature(5) = "0"

        M3heatingTime(0) = "0"
        M3heatingTime(1) = "0"
        M3heatingTime(2) = "0"
        M3heatingTime(3) = "0"
        M3heatingTime(4) = "0"
        M3heatingTime(5) = "0"

        M3heatingAlarmTime(0) = "0"
        M3heatingAlarmTime(1) = "0"
        M3heatingAlarmTime(2) = "0"
        M3heatingAlarmTime(3) = "0"
        M3heatingAlarmTime(4) = "0"
        M3heatingAlarmTime(5) = "0"

        M3thermostaticTime(0) = "0"
        M3thermostaticTime(1) = "0"
        M3thermostaticTime(2) = "0"
        M3thermostaticTime(3) = "0"
        M3thermostaticTime(4) = "0"
        M3thermostaticTime(5) = "0"

        M3thermostaticAlarmTime(0) = "0"
        M3thermostaticAlarmTime(1) = "0"
        M3thermostaticAlarmTime(2) = "0"
        M3thermostaticAlarmTime(3) = "0"
        M3thermostaticAlarmTime(4) = "0"
        M3thermostaticAlarmTime(5) = "0"


        lab_M3targetTmp1_2.Text = ""
        lab_M3targetTmp2_2.Text = ""
        lab_M3targetTmp3_2.Text = ""
        lab_M3targetTmp4_2.Text = ""
        lab_M3targetTmp5_2.Text = ""
        lab_M3targetTmp6_2.Text = ""

        lab_M3heatingTime1_2.Text = ""
        lab_M3heatingTime2_2.Text = ""
        lab_M3heatingTime3_2.Text = ""
        lab_M3heatingTime4_2.Text = ""
        lab_M3heatingTime5_2.Text = ""
        lab_M3heatingTime6_2.Text = ""

        lab_M3heatingAlarmTime1_2.Text = ""
        lab_M3heatingAlarmTime2_2.Text = ""
        lab_M3heatingAlarmTime3_2.Text = ""
        lab_M3heatingAlarmTime4_2.Text = ""
        lab_M3heatingAlarmTime5_2.Text = ""
        lab_M3heatingAlarmTime6_2.Text = ""

        lab_M3thermostaticTime1_2.Text = ""
        lab_M3thermostaticTime2_2.Text = ""
        lab_M3thermostaticTime3_2.Text = ""
        lab_M3thermostaticTime4_2.Text = ""
        lab_M3thermostaticTime5_2.Text = ""
        lab_M3thermostaticTime6_2.Text = ""

        lab_M3thermostaticAlarmTime1_2.Text = ""
        lab_M3thermostaticAlarmTime2_2.Text = ""
        lab_M3thermostaticAlarmTime3_2.Text = ""
        lab_M3thermostaticAlarmTime4_2.Text = ""
        lab_M3thermostaticAlarmTime5_2.Text = ""
        lab_M3thermostaticAlarmTime6_2.Text = ""
    End Sub

    Private Sub M4RecipeTextBoxInitial()
        M4targetTemperature(0) = "0"
        M4targetTemperature(1) = "0"
        M4targetTemperature(2) = "0"
        M4targetTemperature(3) = "0"
        M4targetTemperature(4) = "0"
        M4targetTemperature(5) = "0"

        M4heatingTime(0) = "0"
        M4heatingTime(1) = "0"
        M4heatingTime(2) = "0"
        M4heatingTime(3) = "0"
        M4heatingTime(4) = "0"
        M4heatingTime(5) = "0"

        M4heatingAlarmTime(0) = "0"
        M4heatingAlarmTime(1) = "0"
        M4heatingAlarmTime(2) = "0"
        M4heatingAlarmTime(3) = "0"
        M4heatingAlarmTime(4) = "0"
        M4heatingAlarmTime(5) = "0"

        M4thermostaticTime(0) = "0"
        M4thermostaticTime(1) = "0"
        M4thermostaticTime(2) = "0"
        M4thermostaticTime(3) = "0"
        M4thermostaticTime(4) = "0"
        M4thermostaticTime(5) = "0"

        M4thermostaticAlarmTime(0) = "0"
        M4thermostaticAlarmTime(1) = "0"
        M4thermostaticAlarmTime(2) = "0"
        M4thermostaticAlarmTime(3) = "0"
        M4thermostaticAlarmTime(4) = "0"
        M4thermostaticAlarmTime(5) = "0"


        lab_M4targetTmp1_2.Text = ""
        lab_M4targetTmp2_2.Text = ""
        lab_M4targetTmp3_2.Text = ""
        lab_M4targetTmp4_2.Text = ""
        lab_M4targetTmp5_2.Text = ""
        lab_M4targetTmp6_2.Text = ""

        lab_M4heatingTime1_2.Text = ""
        lab_M4heatingTime2_2.Text = ""
        lab_M4heatingTime3_2.Text = ""
        lab_M4heatingTime4_2.Text = ""
        lab_M4heatingTime5_2.Text = ""
        lab_M4heatingTime6_2.Text = ""

        lab_M4heatingAlarmTime1_2.Text = ""
        lab_M4heatingAlarmTime2_2.Text = ""
        lab_M4heatingAlarmTime3_2.Text = ""
        lab_M4heatingAlarmTime4_2.Text = ""
        lab_M4heatingAlarmTime5_2.Text = ""
        lab_M4heatingAlarmTime6_2.Text = ""

        lab_M4thermostaticTime1_2.Text = ""
        lab_M4thermostaticTime2_2.Text = ""
        lab_M4thermostaticTime3_2.Text = ""
        lab_M4thermostaticTime4_2.Text = ""
        lab_M4thermostaticTime5_2.Text = ""
        lab_M4thermostaticTime6_2.Text = ""

        lab_M4thermostaticAlarmTime1_2.Text = ""
        lab_M4thermostaticAlarmTime2_2.Text = ""
        lab_M4thermostaticAlarmTime3_2.Text = ""
        lab_M4thermostaticAlarmTime4_2.Text = ""
        lab_M4thermostaticAlarmTime5_2.Text = ""
        lab_M4thermostaticAlarmTime6_2.Text = ""
    End Sub

    Private Sub btn_M1_EnforcingCheckout_Click(sender As Object, e As EventArgs) Handles btn_M1_EnforcingCheckout.Click
        If MessageBox.Show("此功能為強制CheckOut, 確定要繼續嗎？" & vbCrLf & "This Function is Enforcing Checkout, Agree？", "強制CheckOut",
                           MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = Windows.Forms.DialogResult.OK Then
            Panel_M1_Auth.Visible = True
            M1CheckInSW = False
            M1CheckOutSW = True
            txt_M1_PWD.Text = ""

            txt_M1_UID.Text = txt_M1_工號.Text
            myTextLogger.Info(txt_M1_工號.Text & "使用強制CheckOut")
        End If
    End Sub

    Private Sub btn_M2_EnforcingCheckout_Click(sender As Object, e As EventArgs) Handles btn_M2_EnforcingCheckout.Click
        If MessageBox.Show("此功能為強制CheckOut, 確定要繼續嗎？" & vbCrLf & "This Function is Enforcing Checkout, Agree？", "強制CheckOut",
                           MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = Windows.Forms.DialogResult.OK Then
            Panel_M2_Auth.Visible = True
            M2CheckInSW = False
            M2CheckOutSW = True
            txt_M2_PWD.Text = ""

            txt_M2_UID.Text = txt_M2_工號.Text
            myTextLogger.Info(txt_M2_工號.Text & "使用強制CheckOut")
        End If
    End Sub

    Private Sub btn_M3_EnforcingCheckout_Click(sender As Object, e As EventArgs) Handles btn_M3_EnforcingCheckout.Click
        If MessageBox.Show("此功能為強制CheckOut, 確定要繼續嗎？" & vbCrLf & "This Function is Enforcing Checkout, Agree？", "強制CheckOut",
                           MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = Windows.Forms.DialogResult.OK Then
            Panel_M3_Auth.Visible = True
            M3CheckInSW = False
            M3CheckOutSW = True
            txt_M3_PWD.Text = ""

            txt_M3_UID.Text = txt_M3_工號.Text
            myTextLogger.Info(txt_M3_工號.Text & "使用強制CheckOut")
        End If
    End Sub

    Private Sub btn_M4_EnforcingCheckout_Click(sender As Object, e As EventArgs) Handles btn_M4_EnforcingCheckout.Click
        If MessageBox.Show("此功能為強制CheckOut, 確定要繼續嗎？" & vbCrLf & "This Function is Enforcing Checkout, Agree？", "強制CheckOut",
                           MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = Windows.Forms.DialogResult.OK Then
            Panel_M4_Auth.Visible = True
            M4CheckInSW = False
            M4CheckOutSW = True
            txt_M4_PWD.Text = ""

            txt_M4_UID.Text = txt_M4_工號.Text
            myTextLogger.Info(txt_M4_工號.Text & "使用強制CheckOut")
        End If
    End Sub

    Private Sub btn_SqlQueryTest_Click(sender As Object, e As EventArgs) Handles btn_SqlQueryTest.Click

        ProducingDbPath = "D:\ProducingDatabase2.mdb"
        ConnectAndInitialAccessProducingDb()
        ConnectToDB()

        Dim queryResult As EnumerableRowCollection(Of DataRow) = Nothing
        'queryResult = QueryLotNoCurrProcFromDB(dtDB, tmpRow(i))

        Dim dr As DataRow = M1tmpProducingTable.NewRow

        dr("LotNo") = "168C7010-01-0066" '"167k7018-02-000" '"167m7002-01-000"
        dr("currProc") = "ABF04"
        M1tmpProducingTable.Rows.Add(dr)

        For r = 0 To 3
            queryResult = QueryLotNoCurrProcFromDB(dtProducingDB, M1tmpProducingTable.Rows(0))

            If queryResult.Count > 0 Then
                Exit For
            End If
        Next

        If Not queryResult.Count > 0 Then
            Dim unused = MsgBox(M1tmpProducingTable.Rows(0).Item("LotNo"))
        End If

    End Sub

    Private Sub btn_DetailSQL_Click(sender As Object, e As EventArgs) Handles btn_DetailSQL.Click

        'RecipeService_WS_Baking.APMonitor(Process.GetCurrentProcess().MainModule.ModuleName, Environment.MachineName,
        '                                      My.Application.Info.DirectoryPath, Now, "", Me.Text)


        'DetailsDbPath = "\\192.9.178.54\gpline\Detail22.mdb"
        DetailsDbPath = "D:\Detail.mdb"
        ConnectAndInitialAccessDetailsDb()
        ConnectToDetailDB()

        'InsertDataToDetailsAccess("99770", "ABF01", txt_M1_machineNo.Text, M1ReportCH, txt_M1_InputPiece.Text, "Recipe1")
        Dim unused = UpdateEndTimeToDetailsAccess("99770", "ABF01", "ABFPRC3001", M1ReportCH)
        'UpdateRecipeNameProducingTimeToDetailsAccess("99770", "ABF01", txt_M1_machineNo.Text, M1ReportCH, "Recipe2", GetProducingTime(18000))
    End Sub

    Private Sub txt_M1_批號_Leave(sender As Object, e As EventArgs) Handles txt_M1_批號.Leave
        txt_M1_批號.Text = txt_M1_批號.Text.Trim
        Dim lot As String = txt_M1_批號.Text
        Trip0(lot)
        M1input = Nothing
        TipInputPiece(lot, txt_M1_InputPiece, M1input)
    End Sub

    Private Sub txt_M2_批號_Leave(sender As Object, e As EventArgs) Handles txt_M2_批號.Leave
        txt_M2_批號.Text = txt_M2_批號.Text.Trim
        Dim lot As String = txt_M2_批號.Text
        Trip0(lot)
        M2input = Nothing
        TipInputPiece(lot, txt_M2_InputPiece, M2input)
    End Sub

    Private Sub txt_M3_批號_Leave(sender As Object, e As EventArgs) Handles txt_M3_批號.Leave
        txt_M3_批號.Text = txt_M3_批號.Text.Trim
        Dim lot As String = txt_M3_批號.Text
        Trip0(lot)
        M3input = Nothing
        TipInputPiece(lot, txt_M3_InputPiece, M3input)
    End Sub

    Private Sub txt_M4_批號_Leave(sender As Object, e As EventArgs) Handles txt_M4_批號.Leave
        txt_M4_批號.Text = txt_M4_批號.Text.Trim
        Dim lot As String = txt_M4_批號.Text
        Trip0(lot)
        M4input = Nothing
        TipInputPiece(lot, txt_M4_InputPiece, M4input)
    End Sub

    Private Sub Trip0(ByVal LotNo As String)
        If LotNo.Length > 14 Then
            If LotNo.Remove(0, 12) = "0000" Then
                Dim unused1 = MsgBox("層別=0000 正確嗎?," & vbCrLf & "Layer=0000 OK?", MsgBoxStyle.Information, "提示")
                myTextLogger.Info("層別=0000 " & LotNo)
            ElseIf LotNo.Remove(0, 12) = "00000" Then
                Dim unused = MsgBox("層別=00000 正確嗎?," & vbCrLf & "Layer=00000 OK?", MsgBoxStyle.Information, "提示")
                myTextLogger.Info("層別=00000 " & LotNo)
            End If
        End If
    End Sub

    Private Sub txt_M1_料號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M1_料號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M2_料號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M2_料號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M3_料號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M3_料號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M4_料號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M4_料號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M1_批號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M1_批號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M2_批號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M2_批號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M3_批號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M3_批號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M4_批號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M4_批號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M1_工號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M1_工號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M2_工號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M2_工號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M3_工號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M3_工號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txt_M4_工號_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M4_工號.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub TipInputPiece(ByVal LotNo As String, ByVal txtBox_InputPiece As TextBox, ByVal InputPiece As String)
        If LotNo.Length < 14 Then
            'Do Nothing
        Else
            If isVisualLot(LotNo) Then
                'Do Nothing
            Else
                Try
                    '取得Total片數
                    Dim rtn_WIPinfo As DataSet
                    rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(LotNo.Substring(0, 14).ToString, 0) '群策層別強制0 LotNo.Remove(0, 14)
                    If rtn_WIPinfo.Tables(0).Rows.Count = 0 Then
                        Dim unused2 = MsgBox("網頁服務器訊息:愉進系統上查無WIPinfo生產資料," & vbCrLf & "Webservice:WIPinfo have no data.", MsgBoxStyle.Information, "警告")
                        Exit Sub
                    End If

                    Dim pop As String = rtn_WIPinfo.Tables(0).Rows(0).Item("pop").ToString
                    If pop = "PNL   " Or pop = "DPNL  " Or pop = "Strip " Then
                        Dim totalPiece As String = rtn_WIPinfo.Tables(0).Rows(0).Item("qnty").ToString
                        Dim currProc As String = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc").ToString

                        If myUtmcWebService.CheckCurrProcess(dtMachineSetting.Rows(0).Item("ProcCode"), currProc) = 0 Then
                            Dim unused1 = MsgBox("網頁服務器訊息:站點錯誤,確認此批號在愉進系統上是否已經在當站MoveIn." & currProc & vbCrLf & "Webservice:ProcCode Error, Already MoveIn?", MsgBoxStyle.Information, "警告")
                            Exit Sub
                        Else
                            Dim queryResult As EnumerableRowCollection(Of DataRow) = Nothing
                            InputPiece = 0

                            ConnectToDB()

                            queryResult = QueryLotNoCurrProcFromDB(dtProducingDB, LotNo, currProc)
                            myTextLogger.Info(LotNo & " 片數輔助資料查詢筆數:" & queryResult.Count)

                            If queryResult.Count > 0 Then
                                Dim drDB As DataRow
                                drDB = queryResult(0)

                                '剩餘片數 = TotalPiece - 生產中
                                InputPiece = CInt(totalPiece) - CInt(drDB.Item("ProducingPiece"))

                                '剩餘片數最少 = 1
                                If CInt(InputPiece) <= 0 Then
                                    InputPiece = 1
                                End If

                                '剩餘片數大於預設片數則等於預設片數
                                If CInt(InputPiece) >= CInt(myDefaultInputPiece) Then
                                    InputPiece = myDefaultInputPiece
                                End If

                                txtBox_InputPiece.Text = InputPiece
                            Else
                                If CInt(totalPiece) <= CInt(myDefaultInputPiece) Then
                                    '總片數小於預設片數就帶總片數
                                    txtBox_InputPiece.Text = totalPiece
                                Else
                                    '剩餘片數在資料庫查不到時直接帶預設片數
                                    txtBox_InputPiece.Text = myDefaultInputPiece
                                End If
                            End If
                        End If
                    Else
                        Dim unused = MsgBox("網頁服務器訊息:愉進系統上該批生產物料單位不是PNL," & vbCrLf & "Webservice:qnty not equal PNL.", MsgBoxStyle.Information, "警告")
                        Exit Sub
                    End If
                Catch ex As Exception
                    myTextLogger.Info(ex.ToString)
                End Try
            End If
        End If
    End Sub

    Private Sub LimitInputPiece(ByVal txtBox_LotNo As TextBox, ByVal txtBox_InputPiece As TextBox, ByVal InputPiece As String)
        Try
            If txtBox_InputPiece.TextLength > 0 Then
                If txtBox_LotNo.TextLength < 14 Then
                    Dim unused2 = MsgBox("請先輸入批號再輸入片數,批號長度不能低於14" & vbCrLf & "First Step Enter LotNo, Second Step Enter InputPiece. LotNo TextLength can't less than 14.", MsgBoxStyle.Information, "警告")
                    Exit Sub
                End If

                If CInt(txtBox_InputPiece.Text) < CInt(InputPiece) Then
                    If CInt(InputPiece) = CInt(txtBox_InputPiece.Text) Then
                        Exit Sub
                    End If

                    Dim unused1 = MsgBox("輸入生產片數小於此批剩餘片數," & vbCrLf & "Enter InputPiece Is Less Than SurplusPiece.", MsgBoxStyle.Information, "警告")
                    Exit Sub
                End If

                If CInt(txtBox_InputPiece.Text) > CInt(myDefaultInputPiece) Then
                    txtBox_InputPiece.Text = myDefaultInputPiece
                    Dim unused = MsgBox("輸入片數不能多於預設最大片數" & vbCrLf & "Enter InputPiece Is Over Than DefaultMaxPiece.", MsgBoxStyle.Information, "警告")
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            myTextLogger.Info(ex.ToString)
        End Try
    End Sub

    Private Function CompareDoor2D(ByVal tb As String, ByVal ch As String) As Boolean
        Dim result = False

        If ch = "NA" Then
            result = True
        ElseIf tb = ch Then
            result = True
        End If

        Return result
    End Function

    Private Sub btn_TestCheckin_Click(sender As Object, e As EventArgs) Handles btn_TestCheckin.Click
        Dim rtn_checkInOK As String = myUtmcWebService.webserviceCheckIn("admin", "123", "198U9027-01-030",
                                                            "PSPNOV001", "氮氣壓烤烤箱#1（C2A）", M1ReportCH, M1ProcName, txt_M1_procCode.Text)

        'Dim xml_WS_QuerySql As New ServiceReference4.Service1SoapClient
        'Dim rtn_WIPinfo As DataSet
        'rtn_WIPinfo = xml_WS_QuerySql.ARMS_WIPinfo("198U9027-01-03", 0)
    End Sub










#Region "DB"
    Private Sub ConnectToDB()
        Try
            Dim unused3 = ProducingDb.ConnectionClose()
            Dim unused2 = ProducingDb.ConnectionOpen()
            ProducingDb.Fill(dtProducingDB)
            Dim unused1 = ProducingDb.ConnectionClose()
        Catch ex As Exception
            'MsgBox("網路連線異常,ProducingDb資料庫連線錯誤." & vbCrLf & "ProducingDb Connect Error.", 16, "警告")
            myTextLogger.Info("網路連線異常,ProducingDb資料庫連線錯誤.")
            Dim unused = ProducingDb.ConnectionClose()
            Exit Sub
        End Try
    End Sub

    Private Sub ConnectToDetailDB()
        Try
            Dim unused3 = DetailsDb.ConnectionClose()
            Dim unused2 = DetailsDb.ConnectionOpen()
            DetailsDb.Fill(dtDetailsDB)
            Dim unused1 = DetailsDb.ConnectionClose()
        Catch ex As Exception
            'MsgBox("網路連線異常,DetailsDb資料庫連線錯誤." & vbCrLf & "DetailsDb Connect Error.", 16, "警告")
            myTextLogger.Info("網路連線異常,ProducingDb資料庫連線錯誤.")
            Dim unused = DetailsDb.ConnectionClose()
            Exit Sub
        End Try
    End Sub

    Private Function CheckLotNoIsNew(ByVal query As EnumerableRowCollection(Of DataRow)) As Boolean

        If query.Count = 0 Then
            Return True
        Else
            If query(0).Item("PartNo").ToString = "dummy" Then
                Return True
                Exit Function
            End If
            Return False
        End If
    End Function

    Private Function QueryLotNoFromTmpTable(ByVal dt As DataTable, ByVal LotNo As String) As EnumerableRowCollection(Of DataRow)
        Dim query = From dataRow In dt
                    Where dataRow.Item("LotNo").ToString = LotNo
                    Select dataRow

        Return query
    End Function

    Private Sub btn_RP_Test_Click(sender As Object, e As EventArgs) Handles btn_RP_Test.Click
        Dim TestInt As Integer = 1

        If TestInt = 0 Then
#Region "TestInt = 0"
            Dim tmpFirstCurrPoc() As String
            tmpFirstCurrPoc = txt_M1_procCode.Text.Split("'")
            Dim lot As String = txt_M1_批號.Text '"198U9027-01-030" 'SMKANLRSD160802
            Dim Uid As String = txt_M1_UID.Text '"U100149"  

            'Dim rp As String = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(lot.Substring(0, 14),
            '                                0, "PSP08",
            '                                "PSPNOV001", "氮氣壓烤烤箱#1（C2A）" + "_" + M1ReportCH, False,
            '                                Uid, "Bb12345")
            Dim rp As String = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(lot.Substring(0, 14),
                                                            0, tmpFirstCurrPoc(1),
                                                            dtMachineSetting.Rows(0).Item("MachineNo"), M1machimeName + "_" + M1ReportCH, False,
                                                            Uid, " ")
            myTextLogger.Info(rp)
            'Dim rp As String = "1,False,47,正常批,SMKANL3001,T2E 防焊MEC前烘烤_001_CH3,,PD_Run,10,,,預熱上限,,,,,,0,,,,,,預熱下限,,,,,,0,,,,,,段數,,,,,,1,,,,,,第1段_升溫時間,,,,,,0,,,,,,第1段_目標溫度,,,,,,170,,,,,,第1段_恆溫時間,,,,,,60,,,,,,第2段_升溫時間,,,,,,0,,,,,,第2段_目標溫度,,,,,,0,,,,,,第2段_恆溫時間,,,,,,0,,,,,,降溫時間,,,,,,-1,,,"
            Dim rp_ary As String() = rp.Split(",")
            Dim rp_tb As DataTable = GetRecipeTable(rp_ary)

            Try
                'Dim rp_dropTime As String = If(rp_tb.Rows(0).Item("降溫時間") = "-1",
                'CInt(dtDefaultRecipe.Rows(0).Item("降溫時間") * 10).ToString,
                'CInt(rp_tb.Rows(0).Item("降溫時間") * 10).ToString)
                Dim dropTimeValue As Object = rp_tb.Rows(0).Item("降溫時間")
                Dim rp_dropTime As String

                If dropTimeValue IsNot Nothing AndAlso dropTimeValue.ToString() = "-1" Then
                    rp_dropTime = CInt(Convert.ToDouble(dtDefaultRecipe.Rows(0).Item("降溫時間")) * 10).ToString()
                Else
                    rp_dropTime = CInt(Convert.ToDouble(dropTimeValue) * 10).ToString()
                End If

                Dim msg As New StringBuilder()

                ' 假設你的 DataTable 名為 dt
                For Each row As DataRow In rp_tb.Rows
                    For Each col As DataColumn In rp_tb.Columns
                        msg.Append(col.ColumnName & ": " & row(col).ToString() & vbTab)
                    Next
                    msg.AppendLine()
                Next

                MessageBox.Show(msg.ToString(), "配方內容")

            Catch ex As Exception
                MessageBox.Show(ex.ToString & ex.StackTrace)
                MessageBox.Show(rp)
            End Try
#End Region
        ElseIf TestInt = 1 Then
#Region "TestInt = 1"
            'Dim tmp As Integer = 21825
            'Dim tmpstring1, tmpstring2, result As String
            'tmpstring1 = Conversion.Hex(tmp)
            'If tmpstring1.Length = 4 Then
            '    tmpstring2 += HexStringToAsciiString(tmpstring1.Substring(2, 2))
            '    tmpstring2 += HexStringToAsciiString(tmpstring1.Substring(0, 2))
            '    result += tmpstring2
            'End If
            Dim tmpFirstCurrPoc() As String
            tmpFirstCurrPoc = txt_M1_procCode.Text.Split("'")
            Dim lot As String = txt_M1_批號.Text '"198U9027-01-030" 'SMKANLRSD160802
            Dim Uid As String = txt_M1_UID.Text '"U100149"  
            'Dim rp As String = RecipeService_WS_Baking.CheckExperimentLotAndGetRecipeSpec(lot.Substring(0, 14),
            '                                                0, tmpFirstCurrPoc(1),
            '                                                dtMachineSetting.Rows(0).Item("MachineNo"), M1machimeName + "_" + M1ReportCH, False,
            '                                                Uid, " ")

            InitEqpRecipeTable()
            UpdateEqpRecipeTableValue(myPLC_Mitsubishi_M1, tmpEqpRpList)

            Dim rp As String = "btn_M2_cmd_Auth_Click 1,False,24,正常批,SMKPOS012,C2A POS烤箱A_CH2,,SB_Idle,13,410,,段數,34,,3,,1.00,3,,=,,410,,降溫時間,31,,30,,1.00,30,,=,,410,,第1段_目標溫度,10,,100,,1.00,100,,=,,410,,第1段_升溫時間,25,,5,,1.00,5,,=,,410,,第1段_恆溫時間,16,,10,,1.00,10,,=,,410,,第2段_目標溫度,33,,130,,1.00,130,,=,,410,,第2段_升溫時間,32,,5,,1.00,5,,=,,410,,第2段_恆溫時間,30,,20,,1.00,20,,=,,410,,第3段_目標溫度,40,,155,,1.00,155,,=,,410,,第3段_升溫時間,39,,5,,1.00,5,,=,,410,,第3段_恆溫時間,38,,60,,1.00,60,,=,,410,,預熱下限,37,,0,,1.00,0,,=,,410,,預熱上限,36,,0,,1.00,0,,=,"
            Dim s As Short
            M1recipeName = "OTHER"
            Dim rp_ary As String() = rp.Split(",")
            'M1recipeName = rp_ary(9)
            M1dtRecipe = GetRecipeTable(rp_ary)

            s = CompareRp(M1recipeName, M1dtRecipe, dsMachineRp)
            If s <> -1 Then
            Else

            End If
#End Region
        ElseIf TestInt = 2 Then
#Region "TestInt = 2"
            For i = 0 To dsMachineRp.Tables.Count - 1
                Dim tmp As String = ""
                Dim jr As Integer = 0
                For j = 0 To dsMachineRp.Tables(i).Rows.Count - 1
                    For k = 0 To dsMachineRp.Tables(i).Columns.Count - 1
                        'myTextLogger.Info(dsMachineRp.Tables(i).Columns(k).ColumnName & ":" & dsMachineRp.Tables(i).Rows(j).Item(k).ToString)
                        If j <> jr Then
                            jr = j
                            tmp += tmp + "\r\n"
                        End If

                    Next
                Next
                If Not MessageBox.Show(tmp, "EqRecipeTable", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) Then
                    Exit For
                End If
            Next
#End Region
        ElseIf TestInt = 3 Then

            'Dim resule As String = RecipeService_WS_QuerySql.Get_QueryQntyNGOK("lot", "layer", "cProcess", "machineNo", "MachineName", False, 99, 0)
            'If D700Item3 <> "D0" And TestInt = 3 Then
            '    TestInt = 0

            'End If
            'Dim strArray() As String = {"W510", "W511", "W512", "W513", "W514", "W515"}
            'Dim shortArray(strArray.Length - 1) As Short
            'Dim w1 = myPLC_Mitsubishi_M1.ReadDeviceRandom(strArray, shortArray)
            'Dim w2 = ASCIIfromShorts(shortArray)

            Dim LotIDshortArray(7) As Short
            Dim UIDshortArray(4) As Short
            'Dim w1 = myPLC_Mitsubishi_M1.ReadDeviceRandom(strArray, shortArray)
            Dim w1 = myPLC_Mitsubishi_M1.ReadDeviceBlock(M1LotID1, LotIDshortArray.Length, LotIDshortArray)
            Dim w2 = ASCIIfromShorts(LotIDshortArray)
            Dim w3 = myPLC_Mitsubishi_M1.ReadDeviceBlock(M1UID, UIDshortArray.Length, UIDshortArray)
            Dim w4 = ASCIIfromShorts(UIDshortArray)

            'SetStringToPLC("555688", "W0", 10, myPLC_Mitsubishi_M1)

            'Dim h6227 As Short
            'Dim a = myPLC_Mitsubishi_M1.GetDevice("M6227", h6227)
        ElseIf TestInt = 4 Then
            Dim RecipeSpec As String = "1,False,24,正常批,MASANL010,MASANL烤箱E-2_CH1,,PD_Run,8,OTHER,,段數,34,,1,,1.00,1,,=,,OTHER,,降溫時間,31,,5,,1.00,5,,=,,OTHER,,第1段_目標溫度,10,,180,,1.00,180,,=,,OTHER,,第1段_升溫時間,25,,30,,1.00,30,,=,,OTHER,,第1段_恆溫時間,16,,120,,1.00,120,,=,,OTHER,,預熱下限,33,,0,,1.00,0,,=,,OTHER,,預熱上限,32,,120,,1.00,120,,=,,OTHER,,模式,44,,1,,1.00,1,,=,"

            'tmpRecipeAry = Nothing
            Dim tmpRecipeAry As String() = RecipeSpec.Split(",")

            M1recipeName = tmpRecipeAry(9)

            M1dtRecipe = GetRecipeTable(tmpRecipeAry)
            'If Not M1CheckRecipe(M1tmpRow(i), i, tmpRecipeAry, isVisualLotM1) Then
            '    Panel_M1_Auth.Visible = False
            '    Exit Sub
            'End If
            myTextLogger.Info("定時Timer9")
            M1SetRecipe2(isVisualLot("W2"), myPLC_Mitsubishi_M1)
        End If
    End Sub

    Private Function QueryLotNoCurrProcFromDB(ByVal dt As DataTable, ByVal row As DataRow) As EnumerableRowCollection(Of DataRow)

        Dim query = From dataRow In dt
                    Where dataRow.Item("currProc").ToString = row.Item("currProc").ToString
                    Select dataRow

        Dim query2 = From dataRow2 In query
                     Where dataRow2.Item("LotNo").ToString = row.Item("LotNo").ToString.ToUpper
                     Select dataRow2

        If query2.Count = 0 Then
            query2 = From dataRow2 In query
                     Where dataRow2.Item("LotNo").ToString = row.Item("LotNo").ToString.ToLower
                     Select dataRow2
        End If

        Return query2
    End Function

    Private Function QueryLotNoCurrProcFromDB(ByVal dt As DataTable, ByVal LotNo As String, ByVal currProc As String)
        Dim query = From dataRow In dt
                    Where dataRow.Item("currProc").ToString = currProc
                    Select dataRow

        Dim query2 = From dataRow2 In query
                     Where dataRow2.Item("LotNo").ToString = LotNo.ToUpper
                     Select dataRow2

        If query2.Count = 0 Then
            query2 = From dataRow2 In query
                     Where dataRow2.Item("LotNo").ToString = LotNo.ToLower
                     Select dataRow2
        End If

        Return query2
    End Function

    Private Function UpdateProduceStatus(ByVal tmpRow As DataRow, ByVal Status As String) As Boolean

        Dim result As Boolean = False
        Dim query = From dr In dtDetailsDB
                    Where dr.Item("LotNo") = tmpRow.Item("LotNo")
                    Select dr

        If query.Count > 0 Then
            Dim updateRow(query.Count - 1) As DataRow

            Select Case Status
                Case "EXE"
                    For i = 0 To query.Count - 1
                        query(i).Item("Status") = "EXE"
                        updateRow(i) = query(i)
                    Next

                Case "FIN"
                    For i = 0 To query.Count - 1
                        query(i).Item("Status") = "FIN"
                        updateRow(i) = query(i)
                    Next

                Case "Error"
                    For i = 0 To query.Count - 1
                        query(i).Item("Status") = "Error"
                        updateRow(i) = query(i)
                    Next

                Case Else
                    Return False
            End Select

            Try
                Dim unused3 = DetailsDb.ConnectionClose()
                Dim unused2 = DetailsDb.ConnectionOpen()
                DetailsDb.Update(updateRow)
                Dim unused1 = DetailsDb.ConnectionClose()
                result = True
            Catch ex As Exception
                Dim unused = DetailsDb.ConnectionClose()
                result = False
            End Try
        End If

        Return result
    End Function

    Private Sub InsertNewDataToTmpTable(ByVal dt As DataTable, ByVal CheckinMachineNo As String, ByVal currProc As String, ByVal PartNo As String,
                                  ByVal LotNo As String, ByVal TotalPiece As String, ByVal FinishPiece As String,
                                  ByVal ProducingPiece As String, ByVal InputPiece As String, ByVal Operators As String, ByVal Carriers As String)
        Dim Dr As DataRow = dt.NewRow

        Dr("CheckinMachineNo") = CheckinMachineNo
        Dr("currProc") = currProc
        Dr("KeyinCounter") = "0"
        Dr("PartNo") = PartNo
        Dr("LotNo") = LotNo
        Dr("TotalPiece") = TotalPiece
        Dr("FinishPiece") = FinishPiece
        Dr("ProducingPiece") = ProducingPiece
        Dr("InputPiece") = InputPiece
        Dr("Operator") = Operators
        Dr("Checkin") = Now.ToString("yyyy/MM/dd HH:mm:ss")
        Dr("Checkout") = Now.ToString("yyyy/MM/dd HH:mm:ss")
        Dr("CarrierID") = Carriers

        dt.Rows.Add(Dr)
    End Sub
    Private Function InsertTmpDataToDB(ByVal drTmp As DataRow) As Boolean

        Dim InsertDr(0) As DataRow
        drTmp.Item("ProducingPiece") = drTmp.Item("InputPiece")
        drTmp.Item("Checkin") = Now.ToString("yyyy/MM/dd HH:mm:ss")

        InsertDr(0) = drTmp

        Try
            Dim unused3 = ProducingDb.ConnectionClose()
            Dim unused2 = ProducingDb.ConnectionOpen()
            ProducingDb.Update(InsertDr)
            Dim unused1 = ProducingDb.ConnectionClose()
            Return True
        Catch ex As Exception
            myTextLogger.Info("網路連線異常,InsertTmpDataToDB Fail.")
            Dim unused = ProducingDb.ConnectionClose()
            myTextLogger.Info(ex.ToString)
            Return False
        End Try
    End Function

    Private Function UpdateTmpDataFromDB(ByVal dtDB As DataTable, ByVal query As EnumerableRowCollection(Of DataRow),
                                          ByVal drTmp As DataRow) As Boolean
        If query.Count >= 1 Then
            Dim UpdateDr(0) As DataRow
            Dim dr As DataRow
            dr = query(0)

            dr.Item("KeyinCounter") = CInt(dr.Item("KeyinCounter")) + 1
            dr.Item("ProducingPiece") = CInt(dr.Item("ProducingPiece")) + CInt(drTmp.Item("InputPiece").ToString)
            dr.Item("InputPiece") = "0"
            drTmp.Item("KeyinCounter") = dr.Item("KeyinCounter")
            drTmp.Item("FinishPiece") = dr.Item("FinishPiece")
            drTmp.Item("ProducingPiece") = dr.Item("ProducingPiece")
            drTmp.Item("CheckinMachineNo") = dr.Item("CheckinMachineNo")
            drTmp.Item("Checkin") = dr.Item("Checkin")

            UpdateDr(0) = dr

            Try
                Dim unused3 = ProducingDb.ConnectionClose()
                Dim unused2 = ProducingDb.ConnectionOpen()
                ProducingDb.Update(UpdateDr)
                Dim unused1 = ProducingDb.ConnectionClose()
                Return True
            Catch ex As Exception
                myTextLogger.Info("網路連線異常,UpdateTmpDataFromDB Fail.")
                Dim unused = ProducingDb.ConnectionClose()
                myTextLogger.Info(ex.ToString)
            End Try
        End If

        Return False
    End Function

    Private Function AutoCheckoutWhenProcessEnd(ByVal dtDB As DataTable, ByVal dtMechineTmp As DataTable, ByVal procCode As String, ByVal Channel As String, ByVal ProcName As String, ByVal LocalMachineNo As String) As String

        myTextLogger.Info(Channel & "收到結束訊號.")

        Dim resultAutoCheckout As String = Nothing
        Dim tmpRow() As DataRow = Nothing
        ReDim tmpRow(dtMechineTmp.Rows.Count - 1)
        Dim dbConnect As Boolean = False
        Dim dbConnectCounter As Integer = 0
        Dim UID_OP As String = Nothing

        For i = 0 To dtMechineTmp.Rows.Count - 1
            tmpRow(i) = dtMechineTmp.Rows(i)
        Next

        Do Until dbConnect = True Or dbConnectCounter = 3
            Try
                dbConnectCounter += 1
                Dim unused6 = ProducingDb.ConnectionClose()
                Dim unused5 = ProducingDb.ConnectionOpen()
                dbConnect = True
            Catch ex As Exception
                myTextLogger.Info(ex.ToString)
            End Try
        Loop

        If dbConnect = False Then
            Dim unused4 = ProducingDb.ConnectionClose()
            myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & " 網路連線異常,AutoCheckOut資料庫連線無法正常執行.")
        End If
        dbConnect = False
        dbConnectCounter = 0


        Select Case Channel
            Case "CH1"
                M1CanRemoveData = True
                UID_OP = txt_M1_UID.Text
            Case "CH2"
                M2CanRemoveData = True
                UID_OP = txt_M2_UID.Text
            Case "CH3"
                M3CanRemoveData = True
                UID_OP = txt_M3_UID.Text
            Case "CH4"
                M4CanRemoveData = True
                UID_OP = txt_M4_UID.Text
        End Select

        If tmpRow.Count = 0 Then
            myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & Channel & " ProcessEnd tmpRow.Count = 0 " & dtMechineTmp.Rows.Count)
            Return Channel & " ProcessEnd tmpRow.Count = 0 " & dtMechineTmp.Rows.Count
        End If

        Try
            ConnectToDetailDB()
            For i = 0 To tmpRow.Count - 1
                If UpdateEndTimeToDetailsAccess(tmpRow(i).Item("LotNo"), tmpRow(i).Item("currProc"), LocalMachineNo, Channel) Then 'tmpRow(i).Item("CheckinMachineNo")
                    myTextLogger.Info(M1ReportCH & " UpdateEndTimeToDetailsAccess")
                Else
                    myTextLogger.Info(M1tmpRow(i).Item("LotNo") & " Not Update EndTime")
                End If
            Next
        Catch ex As Exception
            myTextLogger.Info(ex.ToString)
        End Try

        For i = 0 To tmpRow.Count - 1
            Dim queryResult As EnumerableRowCollection(Of DataRow) = Nothing
            'queryResult = QueryLotNoCurrProcFromDB(dtDB, tmpRow(i))

            For r As Integer = 0 To r = 3
                queryResult = QueryLotNoCurrProcFromDB(dtDB, tmpRow(i))

                If queryResult.Count > 0 Then
                    Exit For
                End If
            Next

            If queryResult.Count > 0 Then
                Dim UpdateDr(0) As DataRow
                Dim drDB As DataRow
                drDB = queryResult(0)

                Dim previousFinishPiece As Integer = drDB.Item("FinishPiece")
                Dim presentFinishPiece As Integer = 0
                Dim loopCounter As Integer = 0
                Dim DataHaveBeenUpdate As Boolean = False

                Do Until DataHaveBeenUpdate = True Or loopCounter = 5
                    UpdataRowWhenProcessEnd(drDB, tmpRow(i))
                    presentFinishPiece = CInt(drDB.Item("FinishPiece"))
                    loopCounter += 1

                    If presentFinishPiece > previousFinishPiece Then
                        DataHaveBeenUpdate = True
                        'myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & Channel & " 資料庫更新烘烤完成片數完成.")
                    End If
                Loop

                If DataHaveBeenUpdate = False Then
                    resultAutoCheckout = Channel & " 資料庫更新烘烤完成片數失敗. " & previousFinishPiece & " " & presentFinishPiece & " " & tmpRow(i).Item("InputPiece")
                    myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & resultAutoCheckout)

                    For t = 0 To tmpRow.Count - 1
                        myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & Channel & "InputPiece:" & tmpRow(t).Item("InputPiece"))
                    Next

                    drDB.Item("FinishPiece") = CInt(drDB.Item("FinishPiece")) + 24 'For test
                End If

                UpdateDr(0) = drDB

                Do Until dbConnect = True Or dbConnectCounter = 3
                    Try
                        dbConnectCounter += 1
                        ProducingDb.Update(UpdateDr)
                        dbConnect = True
                    Catch ex As Exception
                        myTextLogger.Info(ex.ToString)
                        'System.Threading.Thread.Sleep(1000)
                        Dim unused3 = Threading.SpinWait.SpinUntil(Function() False, 1000)
                    End Try
                Loop

                If dbConnect = False Then
                    resultAutoCheckout = Channel & " 網路連線異常,資料庫更新烘烤完成片數錯誤. AutoCheckout Update Finish DbData Fail."
                    Dim unused2 = ProducingDb.ConnectionClose()
                    myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & resultAutoCheckout)
                End If
                dbConnect = False
                dbConnectCounter = 0

                If DataHaveBeenUpdate Then
                    myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & Channel & " 資料庫更新烘烤完成片數完成." & tmpRow(i).Item("LotNo"))
                End If

                'AutoCheckout
                If CInt(drDB.Item("FinishPiece")) >= CInt(drDB.Item("TotalPiece")) - 3 Then

                    UpdateProducingDbDataWhenProcessEnd(dtDB, drDB)
                    myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & Channel & " UpdateChkoutTimeSuccess.")

                    Try
                        myTextLogger.Info(drDB.Item("LotNo") & " CheckIn:" & drDB.Item("CheckinMachineNo") & " CheckOut:" & tmpRow(i).Item("CheckinMachineNo"))

                        resultAutoCheckout = myUtmcWebService.webserviceCheckOut(UID_OP, drDB.Item("PartNo"),
                                                                    drDB.Item("LotNo"), drDB.Item("CheckinMachineNo"),
                                                                    dtFormName.Rows(0).Item("SetName"), Channel, ProcName,
                                                                    procCode) 'tmpRow(i).Item("CheckinMachineNo"), dtUnimicronInsertEPLAlertSpecLog ,drDB.Item("Operator")

                        resultAutoCheckout = " Webservice:" & Channel & " " & resultAutoCheckout & " " & tmpRow(i).Item("LotNo")
                        myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & resultAutoCheckout)

                    Catch ex As Exception
                        resultAutoCheckout = Channel & ex.ToString
                        myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & resultAutoCheckout)

                        Dim rtn_WIPinfo As DataSet = Nothing
                        rtn_WIPinfo = RecipeService_WS_QuerySql.ARMS_WIPinfo(tmpRow(i).Item("LotNo").Substring(0, 14).ToString, 0) '群策層別強制0 CInt(tmpRow(i).Item("LotNo").Remove(0, 14))
                        myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & rtn_WIPinfo.Tables(0).Rows(0).Item("status"))
                    End Try

                Else
                    'CInt(drDB.Item("FinishPiece")) >= CInt(drDB.Item("TotalPiece"))
                    Dim tmpFin As Integer = 0
                    Dim tmpTotal As Integer = 0
                    tmpFin = CInt(drDB.Item("FinishPiece"))
                    tmpTotal = CInt(drDB.Item("TotalPiece"))
                    If tmpFin >= tmpTotal Then
                        tmpFin = tmpTotal
                    End If

                    resultAutoCheckout = Channel & " " & tmpRow(i).Item("LotNo") & "已生產完成 " & tmpFin & "/" & tmpTotal & "片,等待AutoChkOut. FinishPiece " & tmpFin & "/" & tmpTotal & ",Wait AutoCheckout."
                    myTextLogger.Info(resultAutoCheckout)
                End If
            Else
                resultAutoCheckout = Channel & " 資料庫查無可用於CheckOut批號. No Data AutoCheckOut. " & tmpRow(i).Item("LotNo")
                myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & resultAutoCheckout)
            End If
        Next

        CleanTxet(Channel)

        For i = 0 To tmpRow.Count - 1
            tmpRow(i).Delete()
            dtMechineTmp.AcceptChanges()
        Next

        Do Until dbConnect = True Or dbConnectCounter = 3
            Try
                dbConnectCounter += 1
                Dim unused1 = ProducingDb.ConnectionClose()
                dbConnect = True
            Catch ex As Exception
                myTextLogger.Info(ex.ToString)
            End Try
        Loop

        If dbConnect = False Then
            Dim unused = ProducingDb.ConnectionClose()
            myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & " 網路連線異常,關閉資料庫連線無法正常執行.")
        End If
        dbConnect = False
        dbConnectCounter = 0

        Return resultAutoCheckout

    End Function
    Private Function AutoCheckoutWhenProcessEnd(ByVal dtMechineTmp As DataTable, ByVal procCode As String, ByVal Channel As String, ByVal ProcName As String, ByVal LocalMachineNo As String) As String
        myTextLogger.Info(Channel & "收到結束訊號.")

        Dim resultAutoCheckout As String = Nothing
        Dim tmpRow As DataRow()
        ReDim tmpRow(dtMechineTmp.Rows.Count - 1)
        Dim UID_OP As String = Nothing

        Select Case Channel
            Case "CH1"
                M1CanRemoveData = True
                UID_OP = txt_M1_UID.Text
            Case "CH2"
                M2CanRemoveData = True
                UID_OP = txt_M2_UID.Text
            Case "CH3"
                M3CanRemoveData = True
                UID_OP = txt_M3_UID.Text
            Case "CH4"
                M4CanRemoveData = True
                UID_OP = txt_M4_UID.Text
        End Select


        For i = 0 To dtMechineTmp.Rows.Count - 1
            tmpRow(i) = dtMechineTmp.Rows(i)
        Next

        For i = 0 To tmpRow.Count - 1
            Try
                resultAutoCheckout = myUtmcWebService.webserviceCheckOut(UID_OP, tmpRow(i).Item("PartNo"),
                                                            tmpRow(i).Item("LotNo"), tmpRow(i).Item("CheckinMachineNo"),
                                                            dtFormName.Rows(0).Item("SetName"), Channel, ProcName,
                                                            procCode) 'tmpRow(i).Item("CheckinMachineNo"), dtUnimicronInsertEPLAlertSpecLog ,drDB.Item("Operator")

                resultAutoCheckout = " Webservice:" & Channel & " " & resultAutoCheckout & " " & tmpRow(i).Item("LotNo")
                myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & resultAutoCheckout)

            Catch ex As Exception
                myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & resultAutoCheckout)
                Dim rtn_WIPinfo As DataSet = RecipeService_WS_QuerySql.ARMS_WIPinfo(tmpRow(i).Item("LotNo").Substring(0, 14).ToString, 0)
                myTextLogger.Info(Now.ToString("yyyy/MM/dd HH:mm:ss ") & rtn_WIPinfo.Tables(0).Rows(0).Item("status"))
                resultAutoCheckout = Channel & " " & rtn_WIPinfo.Tables(0).Rows(0).Item("status")
            End Try
        Next

        CleanTxet(Channel)

        For i = 0 To tmpRow.Count - 1
            tmpRow(i).Delete()
            dtMechineTmp.AcceptChanges()
        Next

        Return resultAutoCheckout
    End Function

    Private Sub UpdateProducingDbDataWhenProcessEnd(ByVal dtDB As DataTable, ByVal drDB As DataRow)
        Dim UpdateDr(0) As DataRow
        Dim dbConnect As Boolean = False
        Dim dbConnectCounter As Integer = 0

        drDB.Item("Checkout") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkout Time.
        UpdateDr(0) = drDB

        Do Until dbConnect = True Or dbConnectCounter = 3
            Try
                dbConnectCounter += 1
                ProducingDb.Update(UpdateDr)
                dbConnect = True
            Catch ex As Exception
                myTextLogger.Info(ex.ToString)
            End Try
        Loop

        If dbConnect = False Then
            Dim unused1 = MsgBox("網路連線異常,資料庫更新ChkOut時間錯誤." & vbCrLf & "Update Checkout Time DbData Fail.", 16, "警告")
            Dim unused = ProducingDb.ConnectionClose()
        End If
    End Sub

    Private Sub UpdataRowWhenProcessEnd(ByVal drDB As DataRow, ByVal tmpRow As DataRow)
        drDB.Item("FinishPiece") = CInt(drDB.Item("FinishPiece")) + CInt(tmpRow.Item("InputPiece"))
        drDB.Item("ProducingPiece") = CInt(drDB.Item("ProducingPiece")) - CInt(tmpRow.Item("InputPiece"))
    End Sub

    Private Sub DeleteTmpRow(ByVal tmpRow() As DataRow)
        For i = 0 To tmpRow.Count - 1
            tmpRow(i).Delete()
            tmpRow(i).AcceptChanges()
        Next
    End Sub

    Private Function InsertDataToAccess(ByVal tmpRow As DataRow) As Boolean
        Dim queryResult As EnumerableRowCollection(Of DataRow)

        queryResult = QueryLotNoCurrProcFromDB(dtProducingDB, tmpRow)


        Dim result As Boolean
        If CheckLotNoIsNew(queryResult) Then
            If Not InsertTmpDataToDB(tmpRow) Then
                result = False
                Dim unused1 = MsgBox(tmpRow.Item("LotNo").ToString & "Insert New DbData Fail.", 16, "警告")
            Else
                result = True
            End If
        Else
            If Not UpdateTmpDataFromDB(dtProducingDB, queryResult, tmpRow) Then
                result = False
                Dim unused = MsgBox(tmpRow.Item("LotNo").ToString & "Update Insert DbData Fail.", 16, "警告")
            Else
                result = True
            End If
        End If

        Return result
    End Function

    Private Sub InsertDataToDetailsAccess(ByVal LotNo As String, ByVal currProc As String,
                                          ByVal MachineNo As String, ByVal Channel As String,
                                          ByVal InputPiece As String, ByVal RecipeName As String)
        If InputPiece = "" Then
            InputPiece = 1
        End If

        Dim queryResult As EnumerableRowCollection(Of DataRow)
        queryResult = QueryDataFromDetailDB(LotNo, currProc, MachineNo, Channel)

        If queryResult.Count = 0 Then
            '只insert
            If Not InsertDataToDetailsDB(LotNo, currProc, MachineNo, Channel, InputPiece, RecipeName) Then
                'MsgBox("LotNo" & "Insert New DetailData Fail.", 16, "警告")
                myTextLogger.Info("DetailsDB Insert " & LotNo & Channel & InputPiece & " Fail.")
            End If
        Else
            If Not UpdateInputPieceToDetailsAccess(queryResult, InputPiece) Then
                'MsgBox("LotNo" & "Update DetailData Fail.", 16, "警告")
                myTextLogger.Info("DetailsDB Update InputPiece Fail.")
            End If
        End If
    End Sub

    Private Function InsertDataToDetailsDB(ByVal LotNo As String, ByVal currProc As String,
                                              ByVal MachineNo As String, ByVal Channel As String,
                                              ByVal InputPiece As String, ByVal RecipeName As String) As Boolean
        Dim dtTmp As New DataTable
        Dim dr As DataRow = dtTmp.NewRow
        Dim InsertDr(0) As DataRow

        dtTmp = CreateTempDetailsTable(dtTmp)

        dr("LotNo") = LotNo.ToUpper
        dr("currProc") = currProc
        dr("MachineNo") = MachineNo
        dr("Channel") = Channel
        dr("InputPiece") = InputPiece
        dr("RecipeName") = RecipeName
        dr("ProducingTime") = DBNull.Value 'Now.ToString("yyyy/MM/dd HH:mm:ss")
        dr("StartTime") = Now.ToString("yyyy/MM/dd HH:mm:ss")
        dr("EndTime") = DBNull.Value 'Now.ToString("yyyy/MM/dd HH:mm:ss")

        dtTmp.Rows.Add(dr)

        If dtTmp.Rows.Count > 0 Then
            InsertDr(0) = dtTmp.Rows(0)

            Try
                Dim unused3 = DetailsDb.ConnectionClose()
                Dim unused2 = DetailsDb.ConnectionOpen()
                DetailsDb.Update(InsertDr)
                Dim unused1 = DetailsDb.ConnectionClose()
                myTextLogger.Info("DetailsDb Insert NewData Success.")
                Return True
            Catch ex As Exception
                Dim unused = DetailsDb.ConnectionClose()
                myTextLogger.Info("DetailsDb Insert NewData DBLinkFail.")
                Return False
            End Try
        Else
            Return False
        End If
    End Function

    Private Function UpdateInputPieceToDetailsAccess(ByVal query As EnumerableRowCollection(Of DataRow),
                                               ByVal InputPiece As String) As Boolean
        Dim dr(0) As DataRow

        If query.Count > 0 Then
            dr(0) = query(0)
            dr(0).Item("InputPiece") = InputPiece

            Try
                Dim unused3 = DetailsDb.ConnectionClose()
                Dim unused2 = DetailsDb.ConnectionOpen()
                DetailsDb.Update(dr)
                Dim unused1 = DetailsDb.ConnectionClose()
                myTextLogger.Info("DetailsDb Update InputPiece Success.")
                Return True
            Catch ex As Exception
                Dim unused = DetailsDb.ConnectionClose()
                myTextLogger.Info("DetailsDb Update InputPiece DBLinkFail.")
                Return False
            End Try
        Else
            myTextLogger.Info("DetailsDb No Data To Update InputPiece.")
            Return False
        End If
    End Function

    Private Function UpdateRecipeNameProducingTimeToDetailsAccess(ByVal LotNo As String, ByVal currProc As String,
                                                  ByVal MachineNo As String, ByVal Channel As String,
                                                  ByVal RecipeName As String, ByVal ProducingTime As String) As Boolean
        Dim queryResult As EnumerableRowCollection(Of DataRow)
        queryResult = QueryDataFromDetailDB(LotNo.ToUpper, currProc, MachineNo, Channel)

        Dim dr(0) As DataRow

        If queryResult.Count > 0 Then
            dr(0) = queryResult(0)
            dr(0).Item("RecipeName") = RecipeName
            dr(0).Item("ProducingTime") = ProducingTime

            Try
                Dim unused3 = DetailsDb.ConnectionClose()
                Dim unused2 = DetailsDb.ConnectionOpen()
                DetailsDb.Update(dr)
                Dim unused1 = DetailsDb.ConnectionClose()
                myTextLogger.Info("DetailsDb Update RecipeNameProducingTime Success.")
                Return True
            Catch ex As Exception
                Dim unused = DetailsDb.ConnectionClose()
                myTextLogger.Info("DetailsDb Update RecipeNameProducingTime DBLinkFail.")
                Return False
            End Try
        Else
            myTextLogger.Info("DetailsDb No Data To Update RecipeNameProducingTime.")
            Return False
        End If
    End Function

    Private Function UpdateEndTimeToDetailsAccess(ByVal LotNo As String, ByVal currProc As String,
                                                  ByVal MachineNo As String, ByVal Channel As String) As Boolean
        Dim queryResult As EnumerableRowCollection(Of DataRow)
        Dim CheckqueryResult As EnumerableRowCollection(Of DataRow)
        queryResult = QueryDataFromDetailDB(LotNo.ToUpper, currProc, MachineNo, Channel)

        Dim dr(0) As DataRow

        'EndProcessLot = RecipeService_WS_Baking.EndProcessLot(M1tmpRow(i).Item("CheckinMachineNo"), Me.Text + "_" + M1ReportCH, M1tmpRow(i).Item("LotNo"), Now)
        Dim result As Boolean
        If queryResult.Count > 0 Then
            dr(0) = queryResult(queryResult.Count - 1)
            dr(0).Item("EndTime") = Now.ToString("yyyy/MM/dd HH:mm:ss")

            'myTextLogger.Info("EndTime:" & Now.ToString("yyyy/MM/dd HH:mm:ss"))

            Try
                myTextLogger.Info("LotNo:" & dr(0).Item("LotNo"))
                myTextLogger.Info("currProc:" & dr(0).Item("currProc"))
                myTextLogger.Info("MachineNo:" & dr(0).Item("MachineNo"))
                myTextLogger.Info("Channel:" & dr(0).Item("Channel"))
                myTextLogger.Info("EndTime:" & dr(0).Item("EndTime"))
                Dim unused3 = DetailsDb.ConnectionClose()
                Dim unused2 = DetailsDb.ConnectionOpen()
                DetailsDb.Update(dr)

                ''''''''''''''''''''''''''''
                DetailsDb.Fill(dtDetailsDB)
                'CheckqueryResult = QueryDataFromDetailDB(dr(0).Item("LotNo").ToUpper, dr(0).Item("currProc"), dr(0).Item("MachineNo"), dr(0).Item("Channel"))
                CheckqueryResult = QueryDataFromDetailDB(LotNo.ToUpper, currProc, MachineNo, Channel)
                If CheckqueryResult.Count > 0 Then
                    dr(0) = CheckqueryResult(0)
                    If IsDBNull(dr(0).Item("EndTime")) Then
                        dr(0).Item("EndTime") = Now.ToString("yyyy/MM/dd HH:mm:ss")
                        DetailsDb.Update(dr)
                        myTextLogger.Info("ReUpdate EndTime:" & dr(0).Item("EndTime"))
                    Else
                        myTextLogger.Info("2Check EndTime:" & dr(0).Item("EndTime"))
                    End If
                Else
                    myTextLogger.Info("2Check EndTime Query Fail.")
                End If
                '''''''''''''''''''''''''''

                Dim unused1 = DetailsDb.ConnectionClose()
                myTextLogger.Info("DetailsDb Update EndTime Success...") '沒有這行 卻回傳T的情況...
                result = True
            Catch ex As Exception
                myTextLogger.Info("EndTime異常" & ex.ToString)
                Dim unused = DetailsDb.ConnectionClose()
                myTextLogger.Info("DetailsDb Update EndTime DBLinkFail.")
                result = False
            End Try
        Else
            myTextLogger.Info("DetailsDb No Data To Update EndTime.")
            result = False
        End If

        Return result
    End Function

    Private Function QueryDataFromDetailDB(ByVal LotNo As String, ByVal currProc As String,
                                           ByVal MachineNo As String, ByVal Channel As String)
        Try
            Dim query = From dataRow In dtDetailsDB
                        Where dataRow.Item("MachineNo").ToString = MachineNo
                        Select dataRow

            Dim query2 = From dataRow2 In query
                         Where dataRow2.Item("currProc").ToString = currProc
                         Select dataRow2

            Dim query3 = From dataRow3 In query2
                         Where dataRow3.Item("Channel").ToString = Channel
                         Select dataRow3

            Dim query4 = From dataRow4 In query3
                         Where dataRow4.Item("LotNo").ToString = LotNo.ToUpper
                         Select dataRow4

            If query4.Count = 0 Then
                query4 = From dataRow4 In query3
                         Where dataRow4.Item("LotNo").ToString = LotNo.ToLower
                         Select dataRow4
            End If

            Return query4
        Catch ex As Exception
            myTextLogger.Info("QueryDataFromDetailDB Exception:" & ex.ToString)
            Return Nothing
        End Try

    End Function

    Private Sub DeletetmpProducingTableRow(ByVal tmpProducingTable As DataTable, ByVal RowIndex As Integer)
        tmpProducingTable.Rows(RowIndex).Delete()
        tmpProducingTable.AcceptChanges()
    End Sub

    Private Sub DeleteDbProducingPieceWhenUnnormalStop(ByVal dtDB As DataTable, ByVal tmpRow() As DataRow)
        If tmpRow IsNot Nothing Then '2016/01/08暫時全部停用檢討或改用其他方法
            If tmpRow.Count > 0 Then
                For i = 0 To tmpRow.Count - 1
                    Dim queryResult As EnumerableRowCollection(Of DataRow)
                    queryResult = QueryLotNoCurrProcFromDB(dtDB, tmpRow(i))

                    If queryResult.Count = 1 Then
                        Dim drDB As DataRow
                        drDB = queryResult(0)

                        drDB.Item("ProducingPiece") = CInt(drDB.Item("ProducingPiece")) - CInt(tmpRow(i).Item("InputPiece"))
                    End If
                    tmpRow(i).Delete()
                Next

                Try
                    Dim unused3 = ProducingDb.ConnectionClose()
                    Dim unused2 = ProducingDb.ConnectionOpen()
                    ProducingDb.Update(dtDB)
                    Dim unused1 = ProducingDb.ConnectionClose()
                Catch ex As Exception
                    Dim unused = ProducingDb.ConnectionClose()
                    'MsgBox("Update Finish DbData Fail.", 16, "警告"
                End Try
            End If
        End If
    End Sub

#End Region

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not myMultiOpen Then
            If MessageBox.Show("烤箱啟動前關閉本程式會造成RunCard資料遺失,程式重啟後請重新輸入RunCard資料." & vbCrLf &
                           "Close the EPL program before oven autorun will cause EPL loss data of RunCard, after restart the EPL, please enter RunCard information again.",
                           "關閉程式 Close program", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) = Windows.Forms.DialogResult.OK Then

                Dim UID, PWD As String
                UID = InputBox("Please Enter UID.", "輸入工號/Enter UID")
                PWD = InputBox("Please Enter PWD.", "輸入密碼/Enter PWD")

                If (UID = "gp") Or RecipeService_WS_Baking.CheckPassword(UID, PWD) Then
                    myTextLogger.Info(Text & " Process Close." & UID)

                    Try
                        Dim unused1 = RecipeService_WS_Baking.InsertEPLStateLog(dtMachineSetting.Rows(0).Item("MachineNo"), dtFormName.Rows(0).Item("SetName"), "S2", UID & " EPL Close")
                    Catch ex As Exception

                    End Try
                Else
                    Dim unused = MsgBox("工號或密碼錯誤/UID or PWD error.", MsgBoxStyle.Information, "Message")
                    e.Cancel = True
                End If
            Else
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub txt_M1_InputPiece_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M1_InputPiece.KeyPress
        '限制txt_scanSec只能輸入數字和小數點,小數點只能出現一次
        If Char.IsDigit(e.KeyChar) Or e.KeyChar = Chr(8) Then  ' Or e.KeyChar = "."
            'If e.KeyChar = "." And InStr(txt_scanSec.Text, ".") > 0 Then
            '    e.Handled = True
            'End If
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txt_M2_InputPiece_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M2_InputPiece.KeyPress
        '限制txt_scanSec只能輸入數字和小數點,小數點只能出現一次
        If Char.IsDigit(e.KeyChar) Or e.KeyChar = Chr(8) Then  ' Or e.KeyChar = "."
            'If e.KeyChar = "." And InStr(txt_scanSec.Text, ".") > 0 Then
            '    e.Handled = True
            'End If
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txt_M3_InputPiece_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M3_InputPiece.KeyPress
        '限制txt_scanSec只能輸入數字和小數點,小數點只能出現一次
        If Char.IsDigit(e.KeyChar) Or e.KeyChar = Chr(8) Then  ' Or e.KeyChar = "."
            'If e.KeyChar = "." And InStr(txt_scanSec.Text, ".") > 0 Then
            '    e.Handled = True
            'End If
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txt_M4_InputPiece_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_M4_InputPiece.KeyPress
        '限制txt_scanSec只能輸入數字和小數點,小數點只能出現一次
        If Char.IsDigit(e.KeyChar) Or e.KeyChar = Chr(8) Then  ' Or e.KeyChar = "."
            'If e.KeyChar = "." And InStr(txt_scanSec.Text, ".") > 0 Then
            '    e.Handled = True
            'End If
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Function InsertEPLAlertSpecLogToString(ByVal RecipeName As String,
                                                ByVal ParameterName As String, ByVal CurrentValue As String,
                                                ByVal UCL As String, ByVal CL As String, ByVal LCL As String) As String
        If RecipeName = "" Then
            RecipeName = "-1"
        End If

        Dim result As String = RecipeName & "," & ParameterName & "," & CurrentValue & "," &
Now.ToString("yyyy/MM/dd HH:mm:ss") & "," & UCL & "," & CL & "," & LCL

        Return result
    End Function

    Private Function isConnectWithPLC(ByVal PLC As PLC_MITSUBISHI) As Boolean
        Dim value As Short = 0
        Dim result As Integer = PLC.GetDevice("D4560", value)

        '
        Dim resultBool As Boolean
        If result = 0 Then
            Dim unused3 = PLC.SetDevice("D4560", 1)
            result = PLC.GetDevice("D4560", value)
            If result <> 1 Then
                Dim connectFlag As Integer
                Dim unused2 = PLC.Disconnect()

                Try
                    connectFlag = PLC.Connect()

                    If connectFlag = 0 Then
                        myTextLogger.Info("PLC Reconnect." & PLC.StationNumber)
                        resultBool = True
                    Else
                        myTextLogger.Info("PLC Reconnect Fail." & PLC.StationNumber)
                        resultBool = False
                    End If
                Catch ex As Exception
                    myTextLogger.Info("PLC Reconnect Fail." & PLC.StationNumber)
                    resultBool = False
                End Try
            Else
                resultBool = True
            End If
        Else
            Dim unused1 = PLC.SetDevice("D4560", 0)
            result = PLC.GetDevice("D4560", value)
            If result <> 0 Then
                Dim connectFlag As Integer
                Dim unused = PLC.Disconnect()

                Try
                    connectFlag = PLC.Connect()

                    If connectFlag = 0 Then
                        myTextLogger.Info("PLC Reconnect." & PLC.StationNumber)
                        resultBool = True
                    Else
                        myTextLogger.Info("PLC Reconnect Fail." & PLC.StationNumber)
                        resultBool = False
                    End If
                Catch ex As Exception
                    myTextLogger.Info("PLC Reconnect Fail." & PLC.StationNumber)
                    resultBool = False
                End Try
            Else
                resultBool = True
            End If
        End If

        Return resultBool
    End Function

    Private Function Get_DM_Value(ByVal PLC As PLC_MITSUBISHI, ByVal DM_Value As String) As Integer
        Dim value As Short = 0
        Dim result As Integer = PLC.GetDevice(DM_Value, value)

        Return result
    End Function

    Private Sub AddTmpProduceToXML(ByVal ds As DataSet, ByVal dt As DataTable, ByVal FilePath As String,
                                   ByVal tmpProducingTable As DataTable)
        'dt = ds.Tables("tmpData")
        'dt.TableName = "tmpData"
        If tmpProducingTable.Rows.Count > 0 Then
            For i = 0 To tmpProducingTable.Rows.Count - 1

                Dim Dr As DataRow = dt.NewRow

                Dr("CheckinMachineNo") = tmpProducingTable.Rows(i).Item("CheckinMachineNo")
                Dr("currProc") = tmpProducingTable.Rows(i).Item("currProc")
                Dr("KeyinCounter") = tmpProducingTable.Rows(i).Item("KeyinCounter")
                Dr("PartNo") = tmpProducingTable.Rows(i).Item("PartNo")
                Dr("LotNo") = tmpProducingTable.Rows(i).Item("LotNo")
                Dr("TotalPiece") = tmpProducingTable.Rows(i).Item("TotalPiece")
                Dr("FinishPiece") = tmpProducingTable.Rows(i).Item("FinishPiece")
                Dr("ProducingPiece") = tmpProducingTable.Rows(i).Item("ProducingPiece")
                Dr("InputPiece") = tmpProducingTable.Rows(i).Item("InputPiece")
                Dr("Operator") = tmpProducingTable.Rows(i).Item("Operator")
                Dr("Checkin") = tmpProducingTable.Rows(i).Item("Checkin")
                Dr("Checkout") = tmpProducingTable.Rows(i).Item("Checkout")
                dt.Rows.Add(Dr)
            Next
        End If

        ds.WriteXml(FilePath)
    End Sub

    Private Sub RemoveTmpProduceFromXML(ByVal ds As DataSet, ByVal dt As DataTable, ByVal FilePath As String)
        If dt.Rows.Count > 1 Then
            For i = 1 To dt.Rows.Count - 1
                dt.Rows(i).Delete()
            Next
        End If
        'dt.Clear()
        ds.WriteXml(FilePath)
    End Sub

    Private Sub ResetTmpProduceFromXML(ByVal dtTmpProducingTable As DataTable, ByVal dtTmp As DataTable)
        If dtTmp.Rows.Count > 1 Then
            For i = 1 To dtTmp.Rows.Count - 1
                InsertNewDataToTmpTable(dtTmpProducingTable, dtTmp.Rows(i).Item("CheckinMachineNo"),
                                        dtTmp.Rows(i).Item("currProc"), dtTmp.Rows(i).Item("PartNo"),
                                        dtTmp.Rows(i).Item("LotNo").ToString.ToUpper, dtTmp.Rows(i).Item("TotalPiece"),
                                        "0", "0", dtTmp.Rows(i).Item("InputPiece"), dtTmp.Rows(i).Item("Operator"), dtTmp.Rows(i).Item("CarrierID"))
            Next
        End If
    End Sub

    Private Function isVisualLot(ByVal LotNo As String) As Boolean
        Return LotNo.IndexOf("-") < 0
    End Function

    Private Function isOkProcName(ByVal TotalString As String, ByVal TargetString As String) As Boolean
        Return TotalString.IndexOf(TargetString) >= 0
    End Function

    Private Function GetRecipeTable(ByVal StringAry() As String) As DataTable
        Dim dt As New DataTable
        'dt.Clear()

        For i = 0 To ((StringAry.Length - 9) / 12) - 1
            Dim unused1 = dt.Columns.Add(StringAry(11 + (i * 12)))
            If i = ((StringAry.Length - 9) / 12) - 1 Then
                For j = 0 To dt.Columns.Count - 1
                    If j = 0 Then
                        Dim unused = dt.Rows.Add()
                    End If
                    dt.Rows(0).Item(j) = StringAry(17 + (j * 12))
                Next
            End If
        Next

        Return dt
    End Function

    Private Function isCrossLot(tmpProducingTable As DataTable) As Boolean
        Dim NormalCounter As Integer = 0
        Dim VisualCounter As Integer = 0
        Try
            If tmpProducingTable.Rows.Count > 0 Then
                For i = 0 To tmpProducingTable.Rows.Count - 1
                    If isVisualLot(tmpProducingTable.Rows(i).Item("LotNo")) Then
                        VisualCounter += 1
                    Else
                        NormalCounter += 1
                    End If
                Next

                If VisualCounter > 0 Then
                    Return NormalCounter > 0 AndAlso NormalCounter > 0
                Else
                    If NormalCounter > 0 Then
                        Return False
                    Else
                        Return False ''VisualCounter=0 NormalCounter=0
                    End If
                End If
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub CleanTxet(ByVal CH As String)
        Select Case CH
            Case "CH1"
                txt_M1_料號.Text = ""
                txt_M1_批號.Text = ""
                txt_M1_工號.Text = ""
                txt_M1_barcodeJobNo.Text = ""
                txt_M1_InputPiece.Text = ""
            Case "CH2"
                txt_M2_料號.Text = ""
                txt_M2_批號.Text = ""
                txt_M2_工號.Text = ""
                txt_M2_barcodeJobNo.Text = ""
                txt_M2_InputPiece.Text = ""
            Case "CH3"
                txt_M3_料號.Text = ""
                txt_M3_批號.Text = ""
                txt_M3_工號.Text = ""
                txt_M3_barcodeJobNo.Text = ""
                txt_M3_InputPiece.Text = ""
            Case "CH4"
                txt_M4_料號.Text = ""
                txt_M4_批號.Text = ""
                txt_M4_工號.Text = ""
                txt_M4_barcodeJobNo.Text = ""
                txt_M4_InputPiece.Text = ""
        End Select
    End Sub
    'Private Sub TableToLogfile(ByVal dtRecipe As DataTable)
    '    For o = 0 To dtRecipe.Rows.Count - 1
    '        For i = 0 To dtRecipe.Columns.Count - 1
    '            myTextLogger.Info(dtRecipe.Columns(i).ColumnName & ":" & dtRecipe.Rows(0).Item(i).ToString)
    '        Next
    '    Next
    'End Sub
    Private Sub TableToLogfile(ByVal dtRecipe As DataTable)
        For i = 0 To dtRecipe.Rows.Count - 1
            For j = 0 To dtRecipe.Columns.Count - 1
                myTextLogger.Info(dtRecipe.Columns(j).ColumnName & ":" & dtRecipe.Rows(i).Item(j).ToString)
            Next
        Next
    End Sub

    Private Sub InitEqpRecipeTable()

        tmpEqpRpList.Clear()
        dsMachineRp.Tables.Clear()
        Dim unused14 = dsDefaultConfig.ReadXml(xmlDefaultConfig)
        RpCount = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(0))
        RpSpacing = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(1))
        RpNameMaxLength = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(2))
        RpSection = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(3))
        RpName = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(4))
        SectionSpacing = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(5))
        TargetTemperature = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(6))
        ThermostaticTemperature = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(7))
        ThermostaticTime = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(8))
        ColdingTime = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(9))
        UseSection = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(10))
        RpTableSort = CInt(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(11))
        TemperatureMagnify = Convert.ToDouble(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(12))
        TimeMagnify = Convert.ToDouble(dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(13))
        RpNumber = dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(14)
        RpSelected = dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(15)
        PlcSelected = dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(16)
        N2Mode = dsDefaultConfig.Tables("EqtRecipeList").Rows(0).Item(17)

        If RpTableSort = 0 Then
            For i = 0 To RpCount - 1
                tmpEqpRpList.Add("D" & (RpName + (i * RpSpacing)))
                tmpEqpRpList.Add("D" & (ColdingTime + (i * RpSpacing)))
                tmpEqpRpList.Add("D" & (UseSection + (i * RpSpacing)))
                tmpEqpRpList.Add("D" & (N2Mode + (i * RpSpacing)))

                For j = 0 To RpSection - 1
                    tmpEqpRpList.Add("D" & (TargetTemperature + ((i * RpSpacing) + (j * SectionSpacing))))
                    tmpEqpRpList.Add("D" & (ThermostaticTemperature + ((i * RpSpacing) + (j * SectionSpacing))))
                    tmpEqpRpList.Add("D" & (ThermostaticTime + ((i * RpSpacing) + (j * SectionSpacing))))
                Next
            Next

            For i = 0 To RpCount - 1
                Dim _RpName As String = "GP" & (101 + i)
                Dim dt As New DataTable((i + 1) & "-" & _RpName)
                Dim unused13 = dt.Columns.Add("RpName")
                Dim unused12 = dt.Columns.Add("ColdingTime")
                Dim unused11 = dt.Columns.Add("UseSection")
                Dim unused10 = dt.Columns.Add("N2Mode")
                Dim unused9 = dt.Columns.Add("TargetTemperature")
                Dim unused8 = dt.Columns.Add("ThermostaticTemperature")
                Dim unused7 = dt.Columns.Add("ThermostaticTime")

                For j = 0 To RpSection - 1
                    Dim dr As DataRow = dt.NewRow
                    If j = 0 Then
                        dr("RpName") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 0))
                        dr("ColdingTime") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 1))
                        dr("UseSection") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 2))
                        dr("N2Mode") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 3))
                    Else
                        dr("RpName") = ""
                        dr("ColdingTime") = ""
                        dr("UseSection") = ""
                    End If

                    dr("TargetTemperature") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + ((j * 3) + 4))
                    dr("ThermostaticTemperature") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + ((j * 3) + 5))
                    dr("ThermostaticTime") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + ((j * 3) + 6))

                    dt.Rows.Add(dr)
                Next
                dsMachineRp.Tables.Add(dt)
            Next
        Else
            For i = 0 To RpCount - 1
                tmpEqpRpList.Add("D" & (RpName + (i * RpSpacing)))
                tmpEqpRpList.Add("D" & (ColdingTime + (i * RpSpacing)))
                tmpEqpRpList.Add("D" & (UseSection + (i * RpSpacing)))
                tmpEqpRpList.Add("D" & (N2Mode + (i * RpSpacing)))

                For j = 0 To RpSection - 1
                    tmpEqpRpList.Add("D" & (TargetTemperature + ((i * RpSpacing) + j)))
                Next
                For j = 0 To RpSection - 1
                    tmpEqpRpList.Add("D" & (ThermostaticTemperature + ((i * RpSpacing) + j))) '((i * RpSpacing) + ((i * RpSpacing) + j))
                Next
                For j = 0 To RpSection - 1
                    tmpEqpRpList.Add("D" & (ThermostaticTime + ((i * RpSpacing) + j))) '((i * RpSpacing) + ((i * RpSpacing) + j))
                Next
            Next

            For i = 0 To RpCount - 1
                Dim _RpName As String = "GP" & (101 + i)
                Dim dt As New DataTable((i + 1) & "-" & _RpName)
                Dim unused6 = dt.Columns.Add("RpName")
                Dim unused5 = dt.Columns.Add("ColdingTime")
                Dim unused4 = dt.Columns.Add("UseSection")
                Dim unused3 = dt.Columns.Add("N2Mode")
                Dim unused2 = dt.Columns.Add("TargetTemperature")
                Dim unused1 = dt.Columns.Add("ThermostaticTemperature")
                Dim unused = dt.Columns.Add("ThermostaticTime")

                For j = 0 To RpSection - 1
                    Dim dr As DataRow = dt.NewRow
                    If j = 0 Then
                        dr("RpName") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 0))
                        dr("ColdingTime") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 1))
                        dr("UseSection") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 2))
                        dr("N2Mode") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 3))
                    Else
                        dr("RpName") = ""
                        dr("ColdingTime") = ""
                        dr("UseSection") = ""
                    End If

                    dr("TargetTemperature") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 4))
                    dr("ThermostaticTemperature") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 4 + RpSection))
                    dr("ThermostaticTime") = tmpEqpRpList((tmpEqpRpList.Count / RpCount * i) + (j + 4 + RpSection + RpSection))

                    dt.Rows.Add(dr)
                Next
                dsMachineRp.Tables.Add(dt)
            Next
        End If

    End Sub

    Private Sub UpdateEqpRecipeTableValue(ByVal plc As PLC_MITSUBISHI, ByVal _tmpEqpRpList As List(Of String))

        ReDim tmpEqpRpListResult(_tmpEqpRpList.Count - 1)
        Dim unused = plc.ReadDeviceRandom(_tmpEqpRpList.ToArray, tmpEqpRpListResult)

        If RpTableSort = 0 Then
            For i = 0 To RpCount - 1
                'dsMachineRp.Tables(i).Clear()
                For j = 0 To RpSection - 1
                    If j = 0 Then
                        dsMachineRp.Tables(i).Rows(j).Item("RpName") = ReadEqRpname(plc, i, RpNameMaxLength) 'tmpEqpRpListResult(((tmpEqpRpList.Count / RpCount) * i) + (j + 0))
                        dsMachineRp.Tables(i).Rows(j).Item("ColdingTime") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + (j + 1))
                        dsMachineRp.Tables(i).Rows(j).Item("UseSection") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + (j + 2))
                        dsMachineRp.Tables(i).Rows(j).Item("N2Mode") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + (j + 3))
                    Else
                        dsMachineRp.Tables(i).Rows(j).Item("RpName") = ""
                        dsMachineRp.Tables(i).Rows(j).Item("ColdingTime") = ""
                        dsMachineRp.Tables(i).Rows(j).Item("UseSection") = ""
                        dsMachineRp.Tables(i).Rows(j).Item("N2Mode") = ""
                    End If

                    dsMachineRp.Tables(i).Rows(j).Item("TargetTemperature") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + ((j * 3) + 4))
                    dsMachineRp.Tables(i).Rows(j).Item("ThermostaticTemperature") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + ((j * 3) + 5))
                    dsMachineRp.Tables(i).Rows(j).Item("ThermostaticTime") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + ((j * 3) + 6))
                Next
            Next

        Else
            For i = 0 To RpCount - 1
                'dsMachineRp.Tables(i).Clear()
                For j = 0 To RpSection - 1

                    If j = 0 Then
                        dsMachineRp.Tables(i).Rows(j).Item("RpName") = ReadEqRpname(plc, i, RpNameMaxLength) 'tmpEqpRpListResult(((tmpEqpRpList.Count / RpCount) * i) + (j + 0))
                        dsMachineRp.Tables(i).Rows(j).Item("ColdingTime") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + (j + 1))
                        dsMachineRp.Tables(i).Rows(j).Item("UseSection") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + (j + 2))
                        dsMachineRp.Tables(i).Rows(j).Item("N2Mode") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + (j + 3))
                    Else
                        dsMachineRp.Tables(i).Rows(j).Item("RpName") = ""
                        dsMachineRp.Tables(i).Rows(j).Item("ColdingTime") = ""
                        dsMachineRp.Tables(i).Rows(j).Item("UseSection") = ""
                        dsMachineRp.Tables(i).Rows(j).Item("N2Mode") = ""
                    End If

                    dsMachineRp.Tables(i).Rows(j).Item("TargetTemperature") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + (j + 4))
                    dsMachineRp.Tables(i).Rows(j).Item("ThermostaticTemperature") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + (j + 4 + RpSection))
                    dsMachineRp.Tables(i).Rows(j).Item("ThermostaticTime") = tmpEqpRpListResult((tmpEqpRpList.Count / RpCount * i) + (j + 4 + RpSection + RpSection))
                Next
            Next
        End If
    End Sub
    Private Sub InitD700List()
        D700RpList.Clear()
        D700RpList.Add(D700Item1) '段數
        D700RpList.Add(D700Item2) '降溫
        D700RpList.Add(D700Item3) '模式778 889

        D700RpList.Add(D700Item4) '溫度1
        D700RpList.Add(D700Item5) '溫度2
        D700RpList.Add(D700Item6) '溫度3
        'D700RpList.Add("D703") '溫度4
        'D700RpList.Add("D704") '溫度5
        'D700RpList.Add("D705") '溫度6

        D700RpList.Add(D700Item7) '時間1
        D700RpList.Add(D700Item8) '時間2
        D700RpList.Add(D700Item9) '時間3
        'D700RpList.Add("D718") '時間4
        'D700RpList.Add("D719") '時間5
        'D700RpList.Add("D720") '時間6
    End Sub
    Private Sub UpdateD700RpListValue(ByVal plc As PLC_MITSUBISHI, ByVal _tmpEqpRpList As List(Of String))
        ReDim D700RpListResult(_tmpEqpRpList.Count - 1)
        Dim unused = plc.ReadDeviceRandom(_tmpEqpRpList.ToArray, D700RpListResult)
    End Sub
    Private Function ReadEqRpname(ByVal plc As PLC_MITSUBISHI, ByVal RpIndex As Integer, ByVal RpNameMaxLength As Integer) As String
        Dim tmpstring1, tmpstring2 As String
        Dim result As String = ""
        Dim tmp As Short
        Dim readplc As Integer

        For i = 0 To (RpNameMaxLength / 2) - 1
            readplc = plc.GetDevice("D" & (RpName + (RpIndex * RpSpacing) + i), tmp) 'RpSpacing 100
            tmpstring1 = Conversion.Hex(readplc)
            If tmpstring1.Length = 4 Then
                tmpstring2 = ""
                tmpstring2 += HexStringToAsciiString(tmpstring1.Substring(2, 2))
                tmpstring2 += HexStringToAsciiString(tmpstring1.Substring(0, 2))
                result += tmpstring2
            End If
        Next

        result = result.Trim
        Return result
    End Function

    Public Function HexStringToAsciiString(ByVal hexString As String) As String
        Dim array() As String = hexString.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        For idx As Integer = 0 To array.Length - 1
            array(idx) = Chr(String.Format("&h{0}", array(idx)))
        Next
        Return String.Join(String.Empty, array)
    End Function

    ''' <summary>
    ''' Compare WebserviceRecipe and EquipmentRecipe(20Sets)
    ''' </summary>
    ''' <param name="WebRpName">M1recipeName</param>
    ''' <param name="WebRpTable">M1dtRecipe</param>
    ''' <param name="MachineRp">dsMachineRp</param>
    ''' <returns></returns>
    Private Function CompareRp(ByVal WebRpName As String, ByVal WebRpTable As DataTable, ByVal MachineRp As DataSet) As Short
        Dim BoolRpName As Boolean
        Dim MatchRpTableIndex As Short = -1
        Dim DefaultColdingTime As String

        'Compare RecipeName
        For i = 0 To MachineRp.Tables.Count - 1
            myTextLogger.Info(tmpEqpRpList(i * 22) & ":" & MachineRp.Tables(i).Rows(0).Item("RpName").ToString) '(i * 22) 一組配方用22個點
            If MachineRp.Tables(i).Rows(0).Item("RpName").ToString = WebRpName Then
                MatchRpTableIndex = i
                BoolRpName = True
                myTextLogger.Info("↓↓ EquipmentRecipe Recipe Record ↓↓")
                TableToLogfile(MachineRp.Tables(i))
                myTextLogger.Info("↑↑ EquipmentRecipe Recipe Record ↑↑")
                myTextLogger.Info("↓↓ WebRpTable Record ↓↓")
                TableToLogfile(WebRpTable)
                myTextLogger.Info("↑↑ WebRpTable Record ↑↑")
            End If
        Next

        'Compare RecipeName
        If BoolRpName = False Then
            myTextLogger.Info("配方比對異常:" + WebRpName + " ,機台無此配方名稱")
            Return -1
        End If

        'Compare N2Mode
        Dim result As Integer = If(WebRpTable.Columns.Contains("模式"), 1, 0)
        'Dim output As Object
        If result = 1 Then
            'output = M1dtRecipe.Rows(0).Item("模式")
            If MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("N2Mode").ToString <> WebRpTable.Rows(0).Item("模式").ToString Then
                myTextLogger.Info("模式比對異常:" + WebRpName + ":" + WebRpTable.Rows(0).Item("模式").ToString + " " +
                                      MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("RpName").ToString + ":" +
                                      MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("N2Mode").ToString + " ,模式比對不合")
                MessageBox.Show(WebRpName + " ,模式比對異常", "配方比對異常", MessageBoxButtons.OK)
                Return -1
            End If
        Else
            'output = 0
        End If
        'If MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("N2Mode").ToString <> WebRpTable.Rows(0).Item("模式").ToString Then
        '    myTextLogger.Info("模式比對異常:" + WebRpName + ":" + WebRpTable.Rows(0).Item("模式").ToString + " " +
        '                          MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("RpName").ToString + ":" +
        '                          MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("N2Mode").ToString + " ,模式比對不合")
        '    Return -1
        'End If

        'Compare UseSection
        If MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("UseSection").ToString <> WebRpTable.Rows(0).Item("段數").ToString Then
            myTextLogger.Info("配方比對異常:" + WebRpName + ":" + WebRpTable.Rows(0).Item("段數").ToString + " " +
                              MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("RpName").ToString + ":" +
                              MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("UseSection").ToString + " ,段數比對不合")
            MessageBox.Show(WebRpName + " ,段數比對不合", "配方比對異常", MessageBoxButtons.OK)
            Return -1
        End If

        Dim UseSection As Integer = WebRpTable.Rows(0).Item("段數").ToString
        'Compare TargetTemperature
        For i = 0 To UseSection - 1
            If MachineRp.Tables(MatchRpTableIndex).Rows(i).Item("TargetTemperature").ToString <> (Convert.ToDouble(WebRpTable.Rows(0)(2 + (3 * i))) / TemperatureMagnify).ToString() Then
                Dim tmp1 As String = MachineRp.Tables(MatchRpTableIndex).Rows(i).Item("TargetTemperature").ToString
                Dim tmp2 As String = (Convert.ToDouble(WebRpTable.Rows(0)(2 + (3 * i))) / TemperatureMagnify).ToString 'TemperatureMagnify:1
                myTextLogger.Info(tmp1 + "," + tmp2 + " ,目標溫度比對不合")
                MessageBox.Show(WebRpName + " ,目標溫度比對不合", "配方比對異常", MessageBoxButtons.OK)
                Return -1
            End If
            If MachineRp.Tables(MatchRpTableIndex).Rows(i).Item("ThermostaticTemperature").ToString <> (Convert.ToDouble(WebRpTable.Rows(0)(2 + (3 * i))) / TemperatureMagnify).ToString() Then
                Dim tmp1 As String = MachineRp.Tables(MatchRpTableIndex).Rows(i).Item("ThermostaticTemperature").ToString
                Dim tmp2 As String = (Convert.ToDouble(WebRpTable.Rows(0)(2 + (3 * i))) / TemperatureMagnify).ToString 'TemperatureMagnify:1
                myTextLogger.Info(tmp1 + "," + tmp2 + " ,恆溫溫度比對不合")
                Return -1
            End If
        Next
        'Compare ThermostaticTime
        For i = 0 To UseSection - 1
            If MachineRp.Tables(MatchRpTableIndex).Rows(i).Item("ThermostaticTime").ToString <> (Convert.ToDouble(WebRpTable.Rows(0)(4 + (3 * i))) / TimeMagnify).ToString Then '時間*10
                Dim tmp1 As String = MachineRp.Tables(MatchRpTableIndex).Rows(i).Item("ThermostaticTime").ToString
                Dim tmp2 As String = (Convert.ToDouble(WebRpTable.Rows(0)(4 + (3 * i))) / TimeMagnify).ToString 'TimeMagnify:0.1
                myTextLogger.Info(tmp1 + "," + tmp2 + " ,恆溫時間比對不合")
                MessageBox.Show(WebRpName + " ,恆溫時間比對不合", "配方比對異常", MessageBoxButtons.OK)
                Return -1
            End If
        Next

        DefaultColdingTime = If(WebRpTable.Rows(0).Item("降溫時間").ToString() = "-1", "30", WebRpTable.Rows(0).Item("降溫時間").ToString)
        'Compare ColdingTime
        If MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("ColdingTime").ToString <> (Convert.ToDouble(DefaultColdingTime) / TimeMagnify).ToString Then '時間*10
            Dim tmp1 As String = MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("ColdingTime").ToString
            Dim tmp2 As String = (Convert.ToDouble(DefaultColdingTime) / TimeMagnify).ToString 'TimeMagnify:0.1
            myTextLogger.Info(tmp1 + "," + tmp2 + " ,降溫時間比對不合")
            MessageBox.Show(WebRpName + " ,降溫時間比對不合", "配方比對異常", MessageBoxButtons.OK)
            Return -1
        End If

        Return MatchRpTableIndex + 1 '人機配方從1開始
    End Function

    ''' <summary>
    ''' CompareRp
    ''' </summary>
    ''' <param name="WebRpName"></param>
    ''' <param name="plc"></param>
    ''' <returns></returns>
    Private Function CompareRpBeforeCheckin(ByVal WebRpName As String, ByVal WebRpTable As DataTable, ByVal plc As PLC_MITSUBISHI) As Short
        '更新
        UpdateEqpRecipeTableValue(plc, tmpEqpRpList)
        '比對
        Dim tmpIndex As Short
        tmpIndex = CompareRp(WebRpName, WebRpTable, dsMachineRp)

        Return tmpIndex
    End Function

    Private Function CompareD700(ByVal WebRpTable As DataTable, ByVal plc As PLC_MITSUBISHI, ByVal _tmpEqpRpList As List(Of String)) As Short

        'D700RpList.Clear()
        'D700RpList.Add("D775") '段數
        'D700RpList.Add("D776") '降溫
        'D700RpList.Add("D778") '模式

        'D700RpList.Add("D700") '溫度1
        'D700RpList.Add("D701") '溫度2
        'D700RpList.Add("D702") '溫度3


        'D700RpList.Add("D715") '時間1
        'D700RpList.Add("D716") '時間2
        'D700RpList.Add("D717") '時間3

        UpdateD700RpListValue(plc, _tmpEqpRpList)
        Dim WTL As New List(Of String)
        For i = 0 To WebRpTable.Columns.Count - 1
            WTL.Add(WebRpTable.Columns.Item(i).ColumnName)
        Next

        'Compare UseSection
        If D700Item1 <> "D0" And WTL.Contains("段數") Then
            'myTextLogger.Info("配方比對異常:" + WebRpName + ":" + WebRpTable.Rows(0).Item("段數").ToString + " " +
            '                  MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("RpName").ToString + ":" +
            '                  MachineRp.Tables(MatchRpTableIndex).Rows(0).Item("UseSection").ToString + " ,段數比對不合")
            'MessageBox.Show(WebRpName + " ,段數比對不合", "配方比對異常", MessageBoxButtons.OK)
            If D700RpListResult(0).ToString <> WebRpTable.Rows(0).Item("段數").ToString Then
                myTextLogger.Info("段數比對不合:" & D700RpListResult(0).ToString & " ," & WebRpTable.Rows(0).Item("段數").ToString)
                Return -1
            End If
        End If

        If D700Item2 <> "D0" And WTL.Contains("降溫時間") Then
            If D700RpListResult(1).ToString <> (Convert.ToDouble(WebRpTable.Rows(0).Item("降溫時間").ToString) / TimeMagnify).ToString Then
                myTextLogger.Info("降溫時間比對不合:" & D700RpListResult(1).ToString & " ," & (Convert.ToDouble(WebRpTable.Rows(0).Item("降溫時間").ToString) / TimeMagnify))
                Return -1
            End If
        End If

        If D700Item3 <> "D0" And WTL.Contains("模式") Then
            If D700RpListResult(2).ToString <> WebRpTable.Rows(0).Item("模式").ToString Then
                myTextLogger.Info("模式比對不合:" & D700RpListResult(2).ToString & " ," & WebRpTable.Rows(0).Item("模式").ToString)
                Return -1
            End If
        End If

        If D700Item4 <> "D0" And WTL.Contains("第1段_目標溫度") Then
            If D700RpListResult(3).ToString <> (Convert.ToDouble(WebRpTable.Rows(0).Item("第1段_目標溫度").ToString) / TemperatureMagnify).ToString Then
                myTextLogger.Info("第1段_目標溫度比對不合:" & D700RpListResult(3).ToString & " ," & (Convert.ToDouble(WebRpTable.Rows(0).Item("第1段_目標溫度").ToString) / TemperatureMagnify))
                Return -1
            End If
        End If

        If D700Item5 <> "D0" And WTL.Contains("第2段_目標溫度") Then
            If D700RpListResult(4).ToString <> (Convert.ToDouble(WebRpTable.Rows(0).Item("第2段_目標溫度").ToString) / TemperatureMagnify).ToString Then
                myTextLogger.Info("第2段_目標溫度比對不合:" & D700RpListResult(4).ToString & " ," & (Convert.ToDouble(WebRpTable.Rows(0).Item("第2段_目標溫度").ToString) / TemperatureMagnify))
                Return -1
            End If
        End If

        If D700Item6 <> "D0" And WTL.Contains("第3段_目標溫度") Then
            If D700RpListResult(5).ToString <> (Convert.ToDouble(WebRpTable.Rows(0).Item("第3段_目標溫度").ToString) / TemperatureMagnify).ToString Then
                myTextLogger.Info("第3段_目標溫度比對不合:" & D700RpListResult(5).ToString & " ," & (Convert.ToDouble(WebRpTable.Rows(0).Item("第3段_目標溫度").ToString) / TemperatureMagnify))
                Return -1
            End If
        End If

        If D700Item7 <> "D0" And WTL.Contains("第1段_恆溫時間") Then
            If D700RpListResult(6).ToString <> (Convert.ToDouble(WebRpTable.Rows(0).Item("第1段_恆溫時間").ToString) / TimeMagnify).ToString Then
                myTextLogger.Info("第1段_恆溫時間比對不合:" & D700RpListResult(6).ToString & " ," & (Convert.ToDouble(WebRpTable.Rows(0).Item("第1段_恆溫時間").ToString) / TemperatureMagnify))
                Return -1
            End If
        End If

        If D700Item8 <> "D0" And WTL.Contains("第2段_恆溫時間") Then
            If D700RpListResult(7).ToString <> (Convert.ToDouble(WebRpTable.Rows(0).Item("第2段_恆溫時間").ToString) / TimeMagnify).ToString Then
                myTextLogger.Info("第2段_恆溫時間比對不合:" & D700RpListResult(7).ToString & " ," & (Convert.ToDouble(WebRpTable.Rows(0).Item("第2段_恆溫時間").ToString) / TemperatureMagnify))
                Return -1
            End If
        End If

        If D700Item9 <> "D0" And WTL.Contains("第3段_恆溫時間") Then
            If D700RpListResult(8).ToString <> (Convert.ToDouble(WebRpTable.Rows(0).Item("第3段_恆溫時間").ToString) / TimeMagnify).ToString Then
                myTextLogger.Info("第3段_恆溫時間比對不合:" & D700RpListResult(8).ToString & " ," & (Convert.ToDouble(WebRpTable.Rows(0).Item("第3段_恆溫時間").ToString) / TemperatureMagnify))
                Return -1
            End If
        End If

        Return 0
    End Function

    Private Function SetRecipe_SZ(ByVal WebRpName As String, ByVal WebRecipe As DataTable, ByVal CurrentTemperature As Short, ByVal plc As PLC_MITSUBISHI) As Boolean
        Dim LimitUp, LimitDown As String
        Dim result As Boolean

        Try
            LimitUp = WebRecipe.Rows(0).Item("預熱上限").ToString '預熱上限
            LimitDown = WebRecipe.Rows(0).Item("預熱下限").ToString '預熱下限

            If LimitUp = "0" Or LimitUp = "" Then
                LimitUp = "999"
            End If
            If LimitDown = "0" Or LimitDown = "" Then
                LimitDown = "0"
            End If

            If CurrentTemperature > CShort(LimitUp) Then    '檢查預熱溫度
                Dim unused5 = MessageBox.Show("溫度超過預熱上限, 請檢查." & vbCrLf & "Temperature is over limit.", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            ElseIf CurrentTemperature < CShort(LimitDown) Then    '檢查預熱溫度
                Dim unused4 = MessageBox.Show("溫度超過預熱下限, 請檢查." & vbCrLf & "Temperature is down of limit.", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            Else
                If TmpRpIndex <> -1 Then
                    'plc.SetDevice("M52", 1) 'PC -> PLC 切手動
                    Dim unused3 = plc.SetDevice(RpNumber, (TmpRpIndex))  'PC -> PLC D4563 配方組別:1~20
                    'Dim unused2 = plc.SetDevice(RpSelected, 1)           'PC -> PLC D4564 配方選定:OK->1
                    'Dim unused20 = plc.SetDevice(PlcSelected, 1)           'PLC -> PC D4565 配方選定:OK->1
                    'Dim unused1 = plc.SetDevice("D4556", 1) 'PLC防呆0→1
                    myTextLogger.Info($"{RpNumber}, 配方選定:" + (TmpRpIndex).ToString + " ,OK")
                    Threading.SpinWait.SpinUntil(Function() False, 2000)
                    'myTextLogger.Info("PC等待2sec.")
                    Dim unused = plc.SetDevice(M1PcSetAutoRun, 1) '烤箱程式啟動訊號
                    result = True
                Else
                    myTextLogger.Info("TmpRpIndex:" + TmpRpIndex.ToString)
                    result = False
                End If
            End If
        Catch ex As Exception
            myTextLogger.Info("SetRecipe_SZ Exception:" + ex.Message)
            result = False
        End Try

        Return result
    End Function

    Private Function WaitAutoRun(ByVal plc As PLC_MITSUBISHI) As Boolean

        myTextLogger.Info(PlcSelected + ", 配方選定:OK") 'D4565
        Dim unused2 = plc.SetDevice("M50", 1) '手動切自動20150415
        Dim unused1 = plc.SetDevice("M1", 1) '烤箱自動啟動
        Dim unused = plc.SetDevice(PlcSelected, 0) 'RST D4565

        '比對D700和web

        Return True
    End Function

    Private Function Get_QueryQntyNGOK(ByVal tmpRow As DataRow(), ByVal machimeName As String) As Integer
        Try
            Dim checkinResult As Integer
            For i = 0 To tmpRow.Count - 1
                myTextLogger.Info("Get_QueryQntyNGOK. For i = " + i.ToString + " ,LotNo:" + tmpRow(i).Item("LotNo").Substring(0, 14).ToString)
                Dim rtn_WIPinfo As DataSet = RecipeService_WS_QuerySql.ARMS_WIPinfo(tmpRow(i).Item("LotNo").Substring(0, 14).ToString, 0) '群策層別強制0 CInt(M1tmpRow(i).Item("LotNo").Remove(0, 14))
                Dim WIPCurrPoc As String = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc")
                Dim InputPiece As Integer = tmpRow(i).Item("InputPiece")
                myTextLogger.Info("Get_QueryQntyNGOK. currProc = " + WIPCurrPoc + " ,InputPiece:" + InputPiece.ToString)
                Dim result As String = RecipeService_WS_QuerySql.Get_QueryQntyNGOK(tmpRow(i).Item("LotNo").Substring(0, 14),
                                   0, WIPCurrPoc, dtMachineSetting.Rows(0).Item("MachineNo"),
                                   machimeName, False, InputPiece, 0)
                Dim result2 As String() = result.Split(",")

                myTextLogger.Info("Get_QueryQntyNGOK:" + result)
                If result2(0) = "NG" Then
                    Dim unused1 = MessageBox.Show("漏烘烤比對有誤," + result2(1).ToString, "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Return -1
                End If
                checkinResult = CInt(result2(1)) '1 checkin, 2 not checkin
            Next

            Return checkinResult
        Catch ex As Exception
            myTextLogger.Info("Get_QueryQntyNGOK:" + ex.ToString)
            Dim unused = MessageBox.Show("Webservice服務Get_QueryQntyNGOK異常:" + ex.ToString, "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return -1
        End Try
    End Function

    Private Function Get_QueryQntyNGOK(ByVal tmpRow As DataRow, ByVal machimeName As String) As Integer
        Try
            Dim checkinResult As Integer

            'myTextLogger.Info("Get_QueryQntyNGOK. For i = " + i.ToString + " ,LotNo:" + (tmpRow(i).Item("LotNo").Substring(0, 14)).ToString)
            Dim rtn_WIPinfo As DataSet = RecipeService_WS_QuerySql.ARMS_WIPinfo(tmpRow.Item("LotNo").Substring(0, 14).ToString, 0) '群策層別強制0 CInt(M1tmpRow(i).Item("LotNo").Remove(0, 14))
            Dim WIPCurrPoc As String = rtn_WIPinfo.Tables(0).Rows(0).Item("currProc")
            Dim InputPiece As Integer = tmpRow.Item("InputPiece")
            'myTextLogger.Info("Get_QueryQntyNGOK. currProc = " + WIPCurrPoc + " ,InputPiece:" + InputPiece.ToString)
            Dim result As String = RecipeService_WS_QuerySql.Get_QueryQntyNGOK(tmpRow.Item("LotNo").Substring(0, 14),
                               0, WIPCurrPoc, dtMachineSetting.Rows(0).Item("MachineNo"),
                               machimeName, False, InputPiece, 0)
            Dim result2 As String() = result.Split(",")

            myTextLogger.Info("Get_QueryQntyNGOK:" + result)
            If result2(0) = "NG" Then
                Dim unused1 = MessageBox.Show("漏烘烤比對有誤," + result2(1).ToString, "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return -1
            End If
            checkinResult = CInt(result2(1)) '1 checkin, 2 not checkin

            Return checkinResult
        Catch ex As Exception
            myTextLogger.Info("Get_QueryQntyNGOK:" + ex.ToString)
            Dim unused = MessageBox.Show("Webservice服務Get_QueryQntyNGOK異常:" + ex.ToString, "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return -1
        End Try
    End Function

    Private Function CheckMax72(ByVal tmpRow As DataRow()) As Integer
        Dim o As Integer = 0
        Dim sum As Integer = 0

        Try
            For i = 0 To tmpRow.Count - 1
                sum += Convert.ToInt32(tmpRow(i).Item("InputPiece").ToString)
            Next

            If sum > 72 Then
                o = -1
            End If
            myTextLogger.Info("CheckMax72:" + sum)
        Catch ex As Exception
            o = -1
            Dim unused = MessageBox.Show(ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return o
    End Function
    Private Function CheckMax72(ByVal dt As DataTable, ByVal inp As String) As Integer
        Dim o As Integer = 0
        Dim sum As Integer = 0

        Try
            If Convert.ToInt32(inp) > Convert.ToInt32(myMaxInput) Then
                myTextLogger.Info($"CheckMax{myMaxInput}:inp={sum.ToString}")
                o = 9
                Return o
            End If

            sum += Convert.ToInt32(inp)
            myTextLogger.Info($"CheckMax72 dt:{dt.Rows.Count.ToString}")
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    sum += Convert.ToInt32(dt.Rows(i).Item("InputPiece").ToString)
                Next

                If sum > Convert.ToInt32(myMaxInput) Then
                    o = -1
                End If
                myTextLogger.Info($"CheckMax{myMaxInput}:{sum.ToString}")
            End If

        Catch ex As Exception
            o = -1
            myTextLogger.Info("CheckMax72 Ex:" & ex.ToString())
            Dim unused = MessageBox.Show(ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return o
    End Function
    Public Function ASCIIfromShorts(vals As Short()) As String
        ' 建立 Byte 陣列，長度為 Short 陣列的兩倍
        Dim byteCount As Integer = vals.Length * 2
        Dim bytes(byteCount - 1) As Byte

        ' 使用 Buffer.BlockCopy 將 Short 陣列轉成 Byte 陣列
        Buffer.BlockCopy(vals, 0, bytes, 0, byteCount)

        ' 將 Byte 陣列轉成 ASCII 字串，並移除結尾的 Null 字元
        Return Encoding.ASCII.GetString(bytes).TrimEnd(ChrW(0))
    End Function
    Public Function ASCIItoShorts(val As String) As Short()
        ' 將字串轉成 ASCII 編碼的 Byte 陣列
        Dim bytes() As Byte = Encoding.ASCII.GetBytes(val)

        ' 若 Byte 陣列長度為奇數，補一個 0
        If bytes.Length Mod 2 <> 0 Then
            Array.Resize(bytes, bytes.Length + 1)
        End If

        ' 建立 Short 陣列，長度為 Byte 陣列的一半
        Dim shorts(bytes.Length \ 2 - 1) As Short

        ' 將 Byte 陣列內容複製到 Short 陣列
        Buffer.BlockCopy(bytes, 0, shorts, 0, bytes.Length)

        Return shorts
    End Function
    Public Sub SetStringToPLC(_string As String, _strbegin As String, _stringLength As Integer, ByVal plc As PLC_MITSUBISHI)
        ' 將字串補齊到指定長度並轉成 Short 陣列
        Dim paddedString As String = _string.PadRight(_stringLength)
        Dim Tmp As Short() = ASCIItoShorts(paddedString)

        ' 宣告寫入位置
        Dim strbegin() As String = {_strbegin}

        ' 呼叫 PLC 寫入方法
        'GPServiceClien.GPServiceClient.SetDeviceBlockShort(CInt(PLCStation.GOLH_R).ToString(), strbegin, Tmp)
        Dim result = plc.WriteDeviceBlock(_strbegin, Tmp.Length, Tmp)
    End Sub
    Public Sub DoCheckin(OP As String, Part As String, Lot As String, MachineNo As String, SetName As String, ReportCH As String, ProcName As String, procCode As String)
        If defaultCheckIn = 1 Then
            Dim rtn_checkInOK As String
            myTextLogger.Info("AutoCheckin")
            ''AutoCheckin
            rtn_checkInOK = Nothing
            Try
                rtn_checkInOK = myUtmcWebService.webserviceCheckIn(OP, Part, Lot, MachineNo, SetName, ReportCH, ProcName, procCode)
                If rtn_checkInOK = "OK" Then
                    'If M1tmpRow(i).Item("Checkin").ToString = "" Then
                    '    M1tmpRow(i).Item("Checkin") = Now.ToString("yyyy/MM/dd HH:mm:ss") 'Update Checkin Time.
                    'End If

                    myTextLogger.Info(Lot & " AutoCheckIn OK")
                    lab_M1_CheckInResult.Text = "自動CheckIn成功/AutoCheckIn OK"
                Else
                    lab_M1_CheckInResult.Text = Lot & " " & rtn_checkInOK & " CheckinError."
                    myTextLogger.Info("愉進Webservice:" & rtn_checkInOK)
                    Dim unused12 = MsgBox("網頁服務器訊息:" & rtn_checkInOK & "請到愉進系統確認.", MsgBoxStyle.Information, "警告_Webservice")
                    Exit Sub
                End If
            Catch ex As Exception
                'lab_M1_CheckInResult.Text = M1tmpRow(i).Item("LotNo") & " " & rtn_checkInOK & (" CheckinException:" + ex.ToString)
                lab_M1_CheckInResult.Text = "CheckinException " & rtn_checkInOK
                myTextLogger.Info("CheckinException " & rtn_checkInOK)
                myTextLogger.Info(ex.ToString)
                Exit Sub
            End Try


            'For i = 0 To M1tmpRow.Count - 1
            '    iGet = Get_QueryQntyNGOK(M1tmpRow(i), M1machimeName)
            '    If iGet < 0 Then
            '        Exit Sub
            '    End If
            '    If iGet <> 1 Then '1 checkin, 2 not checkin
            '        myTextLogger.Info("AutoCheckin Continue For. " + M1tmpRow(i).Item("LotNo"))
            '        Continue For
            '    End If


            'Next
            lab_M1_CheckInResult.Text = rtn_checkInOK
            M1checkOK = True
        Else
            M1checkOK = True '不做Checkin
            lab_M1_CheckInResult.Text = "不做Checkin"
        End If
    End Sub

End Class

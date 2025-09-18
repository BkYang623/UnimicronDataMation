<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form 覆寫 Dispose 以清除元件清單。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    '為 Windows Form 設計工具的必要項
    Private components As System.ComponentModel.IContainer

    '注意: 以下為 Windows Form 設計工具所需的程序
    '可以使用 Windows Form 設計工具進行修改。
    '請不要使用程式碼編輯器進行修改。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.timer_M1_Datamation = New System.Windows.Forms.Timer(Me.components)
        Me.timer_M1_Event = New System.Windows.Forms.Timer(Me.components)
        Me.btn_Machine4 = New System.Windows.Forms.Button()
        Me.btn_Machine2 = New System.Windows.Forms.Button()
        Me.btn_Machine3 = New System.Windows.Forms.Button()
        Me.btn_Machine1 = New System.Windows.Forms.Button()
        Me.Tabcontrol1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.gb_M1_Datamation = New System.Windows.Forms.GroupBox()
        Me.gv_M1_showEvent = New System.Windows.Forms.DataGridView()
        Me.gv_M1_showData = New System.Windows.Forms.DataGridView()
        Me.btn_M1_Disconnect = New System.Windows.Forms.Button()
        Me.txt_M1_dataPath = New System.Windows.Forms.TextBox()
        Me.btn_M1_selectPath = New System.Windows.Forms.Button()
        Me.txt_M1_scanSec = New System.Windows.Forms.TextBox()
        Me.lab_M1_scanSec = New System.Windows.Forms.Label()
        Me.btn_M1_Connect = New System.Windows.Forms.Button()
        Me.Combo_M1_StationNo = New System.Windows.Forms.ComboBox()
        Me.lab_M1_plcStationNo = New System.Windows.Forms.Label()
        Me.gb_M1_Recipe = New System.Windows.Forms.GroupBox()
        Me.M1_TrigerWriteRecpie = New System.Windows.Forms.CheckBox()
        Me.txt_M1_Door2DCode = New System.Windows.Forms.TextBox()
        Me.lab_M1_Door2DCode = New System.Windows.Forms.Label()
        Me.lab_M1_CarrierID = New System.Windows.Forms.Label()
        Me.txt_M1_CarrierID = New System.Windows.Forms.TextBox()
        Me.txt_M1_InputPiece = New System.Windows.Forms.TextBox()
        Me.lab_M1_InputPiece = New System.Windows.Forms.Label()
        Me.btn_M1_AddDataToProductionList = New System.Windows.Forms.Button()
        Me.dv_M1_ProductionList = New System.Windows.Forms.DataGridView()
        Me.lab_M1_CheckInResult = New System.Windows.Forms.Label()
        Me.btn_M1_Clean = New System.Windows.Forms.Button()
        Me.Panel_M1_Auth = New System.Windows.Forms.Panel()
        Me.lab_M1_PWD = New System.Windows.Forms.Label()
        Me.lab_M1_UID = New System.Windows.Forms.Label()
        Me.btn_M1_cmd_Auth = New System.Windows.Forms.Button()
        Me.btn_M1_cmd_Cancel = New System.Windows.Forms.Button()
        Me.txt_M1_PWD = New System.Windows.Forms.TextBox()
        Me.txt_M1_UID = New System.Windows.Forms.TextBox()
        Me.lab_M1_Acme = New System.Windows.Forms.Label()
        Me.btn_M1_checkOK = New System.Windows.Forms.Button()
        Me.lab_M1_resultRecipeName = New System.Windows.Forms.Label()
        Me.txt_M1_lineID = New System.Windows.Forms.TextBox()
        Me.lab_M1_lineID = New System.Windows.Forms.Label()
        Me.txt_M1_procCode = New System.Windows.Forms.TextBox()
        Me.lab_M1_procCode = New System.Windows.Forms.Label()
        Me.txt_M1_machineNo = New System.Windows.Forms.TextBox()
        Me.lab_M1_machineNo = New System.Windows.Forms.Label()
        Me.lab_M1_nowTmpNowSection = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticAlarmTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M1thermostaticTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingAlarmTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M1heatingTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp6_2 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp5_2 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp4_2 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp3_2 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp2_2 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp1_2 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp6_1 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp5_1 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp4_1 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp3_1 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp2_1 = New System.Windows.Forms.Label()
        Me.lab_M1targetTmp1_1 = New System.Windows.Forms.Label()
        Me.txt_M1_selectRecipeResult = New System.Windows.Forms.TextBox()
        Me.txt_M1_工號 = New System.Windows.Forms.TextBox()
        Me.lab_M1_barcodeOPID = New System.Windows.Forms.Label()
        Me.txt_M1_barcodeJobNo = New System.Windows.Forms.TextBox()
        Me.lab_M1_barcodeJobNo = New System.Windows.Forms.Label()
        Me.txt_M1_批號 = New System.Windows.Forms.TextBox()
        Me.txt_M1_料號 = New System.Windows.Forms.TextBox()
        Me.lab_M1_barcodeLotID = New System.Windows.Forms.Label()
        Me.lab_M1_barcodePartNo = New System.Windows.Forms.Label()
        Me.btn_M1_EnforcingCheckout = New System.Windows.Forms.Button()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.gb_M2_Recipe = New System.Windows.Forms.GroupBox()
        Me.txt_M2_Door2DCode = New System.Windows.Forms.TextBox()
        Me.lab_M2_Door2DCode = New System.Windows.Forms.Label()
        Me.lab_M2_CarrierID = New System.Windows.Forms.Label()
        Me.txt_M2_CarrierID = New System.Windows.Forms.TextBox()
        Me.txt_M2_InputPiece = New System.Windows.Forms.TextBox()
        Me.lab_M2_InputPiece = New System.Windows.Forms.Label()
        Me.btn_M2_AddDataToProductionList = New System.Windows.Forms.Button()
        Me.dv_M2_ProductionList = New System.Windows.Forms.DataGridView()
        Me.lab_M2_CheckInResult = New System.Windows.Forms.Label()
        Me.btn_M2_Clean = New System.Windows.Forms.Button()
        Me.Panel_M2_Auth = New System.Windows.Forms.Panel()
        Me.lab_M2_PWD = New System.Windows.Forms.Label()
        Me.lab_M2_UID = New System.Windows.Forms.Label()
        Me.btn_M2_cmd_Auth = New System.Windows.Forms.Button()
        Me.btn_M2_cmd_Cancel = New System.Windows.Forms.Button()
        Me.txt_M2_PWD = New System.Windows.Forms.TextBox()
        Me.txt_M2_UID = New System.Windows.Forms.TextBox()
        Me.lab_M2_Acme = New System.Windows.Forms.Label()
        Me.lab_M2_resultRecipeName = New System.Windows.Forms.Label()
        Me.txt_M2_lineID = New System.Windows.Forms.TextBox()
        Me.lab_M2_lineID = New System.Windows.Forms.Label()
        Me.txt_M2_procCode = New System.Windows.Forms.TextBox()
        Me.lab_M2_procCode = New System.Windows.Forms.Label()
        Me.txt_M2_machineNo = New System.Windows.Forms.TextBox()
        Me.lab_M2_machineNo = New System.Windows.Forms.Label()
        Me.lab_M2_nowTmpNowSection = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticAlarmTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M2thermostaticTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingAlarmTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M2heatingTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp6_2 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp5_2 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp4_2 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp3_2 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp2_2 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp1_2 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp6_1 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp5_1 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp4_1 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp3_1 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp2_1 = New System.Windows.Forms.Label()
        Me.lab_M2targetTmp1_1 = New System.Windows.Forms.Label()
        Me.txt_M2_selectRecipeResult = New System.Windows.Forms.TextBox()
        Me.txt_M2_工號 = New System.Windows.Forms.TextBox()
        Me.lab_M2_barcodeOPID = New System.Windows.Forms.Label()
        Me.txt_M2_barcodeJobNo = New System.Windows.Forms.TextBox()
        Me.lab_M2_barcodeJobNo = New System.Windows.Forms.Label()
        Me.txt_M2_批號 = New System.Windows.Forms.TextBox()
        Me.txt_M2_料號 = New System.Windows.Forms.TextBox()
        Me.lab_M2_barcodeLotID = New System.Windows.Forms.Label()
        Me.lab_M2_barcodePartNo = New System.Windows.Forms.Label()
        Me.btn_M2_checkOK = New System.Windows.Forms.Button()
        Me.btn_M2_EnforcingCheckout = New System.Windows.Forms.Button()
        Me.gb_M2_Datamation = New System.Windows.Forms.GroupBox()
        Me.gv_M2_showEvent = New System.Windows.Forms.DataGridView()
        Me.gv_M2_showData = New System.Windows.Forms.DataGridView()
        Me.btn_M2_Disconnect = New System.Windows.Forms.Button()
        Me.txt_M2_dataPath = New System.Windows.Forms.TextBox()
        Me.btn_M2_selectPath = New System.Windows.Forms.Button()
        Me.txt_M2_scanSec = New System.Windows.Forms.TextBox()
        Me.lab_M2_scanSec = New System.Windows.Forms.Label()
        Me.btn_M2_Connect = New System.Windows.Forms.Button()
        Me.Combo_M2_StationNo = New System.Windows.Forms.ComboBox()
        Me.lab_M2_plcStationNo = New System.Windows.Forms.Label()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.gb_M3_Datamation = New System.Windows.Forms.GroupBox()
        Me.gv_M3_showEvent = New System.Windows.Forms.DataGridView()
        Me.gv_M3_showData = New System.Windows.Forms.DataGridView()
        Me.btn_M3_Disconnect = New System.Windows.Forms.Button()
        Me.txt_M3_dataPath = New System.Windows.Forms.TextBox()
        Me.btn_M3_selectPath = New System.Windows.Forms.Button()
        Me.txt_M3_scanSec = New System.Windows.Forms.TextBox()
        Me.lab_M3_scanSec = New System.Windows.Forms.Label()
        Me.btn_M3_Connect = New System.Windows.Forms.Button()
        Me.Combo_M3_StationNo = New System.Windows.Forms.ComboBox()
        Me.lab_M3_plcStationNo = New System.Windows.Forms.Label()
        Me.gb_M3_Recipe = New System.Windows.Forms.GroupBox()
        Me.txt_M3_Door2DCode = New System.Windows.Forms.TextBox()
        Me.lab_M3_Door2DCode = New System.Windows.Forms.Label()
        Me.lab_M3_CarrierID = New System.Windows.Forms.Label()
        Me.txt_M3_CarrierID = New System.Windows.Forms.TextBox()
        Me.btn_M3_AddDataToProductionList = New System.Windows.Forms.Button()
        Me.txt_M3_InputPiece = New System.Windows.Forms.TextBox()
        Me.lab_M3_InputPiece = New System.Windows.Forms.Label()
        Me.dv_M3_ProductionList = New System.Windows.Forms.DataGridView()
        Me.lab_M3_CheckInResult = New System.Windows.Forms.Label()
        Me.btn_M3_Clean = New System.Windows.Forms.Button()
        Me.Panel_M3_Auth = New System.Windows.Forms.Panel()
        Me.lab_M3_PWD = New System.Windows.Forms.Label()
        Me.lab_M3_UID = New System.Windows.Forms.Label()
        Me.btn_M3_cmd_Auth = New System.Windows.Forms.Button()
        Me.btn_M3_cmd_Cancel = New System.Windows.Forms.Button()
        Me.txt_M3_PWD = New System.Windows.Forms.TextBox()
        Me.txt_M3_UID = New System.Windows.Forms.TextBox()
        Me.lab_M3_Acme = New System.Windows.Forms.Label()
        Me.lab_M3_resultRecipeName = New System.Windows.Forms.Label()
        Me.btn_M3_checkOK = New System.Windows.Forms.Button()
        Me.txt_M3_lineID = New System.Windows.Forms.TextBox()
        Me.lab_M3_lineID = New System.Windows.Forms.Label()
        Me.txt_M3_procCode = New System.Windows.Forms.TextBox()
        Me.lab_M3_procCode = New System.Windows.Forms.Label()
        Me.txt_M3_machineNo = New System.Windows.Forms.TextBox()
        Me.lab_M3_machineNo = New System.Windows.Forms.Label()
        Me.lab_M3_nowTmpNowSection = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticAlarmTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M3thermostaticTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingAlarmTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M3heatingTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp6_2 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp5_2 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp4_2 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp3_2 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp2_2 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp1_2 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp6_1 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp5_1 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp4_1 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp3_1 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp2_1 = New System.Windows.Forms.Label()
        Me.lab_M3targetTmp1_1 = New System.Windows.Forms.Label()
        Me.txt_M3_selectRecipeResult = New System.Windows.Forms.TextBox()
        Me.txt_M3_工號 = New System.Windows.Forms.TextBox()
        Me.lab_M3_barcodeOPID = New System.Windows.Forms.Label()
        Me.txt_M3_barcodeJobNo = New System.Windows.Forms.TextBox()
        Me.lab_M3_barcodeJobNo = New System.Windows.Forms.Label()
        Me.txt_M3_批號 = New System.Windows.Forms.TextBox()
        Me.txt_M3_料號 = New System.Windows.Forms.TextBox()
        Me.lab_M3_barcodeLotID = New System.Windows.Forms.Label()
        Me.lab_M3_barcodePartNo = New System.Windows.Forms.Label()
        Me.btn_M3_EnforcingCheckout = New System.Windows.Forms.Button()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.gb_M4_Datamation = New System.Windows.Forms.GroupBox()
        Me.gv_M4_showEvent = New System.Windows.Forms.DataGridView()
        Me.gv_M4_showData = New System.Windows.Forms.DataGridView()
        Me.btn_M4_Disconnect = New System.Windows.Forms.Button()
        Me.txt_M4_dataPath = New System.Windows.Forms.TextBox()
        Me.btn_M4_selectPath = New System.Windows.Forms.Button()
        Me.txt_M4_scanSec = New System.Windows.Forms.TextBox()
        Me.lab_M4_scanSec = New System.Windows.Forms.Label()
        Me.btn_M4_Connect = New System.Windows.Forms.Button()
        Me.Combo_M4_StationNo = New System.Windows.Forms.ComboBox()
        Me.lab_M4_plcStationNo = New System.Windows.Forms.Label()
        Me.gb_M4_Recipe = New System.Windows.Forms.GroupBox()
        Me.txt_M4_Door2DCode = New System.Windows.Forms.TextBox()
        Me.lab_M4_Door2DCode = New System.Windows.Forms.Label()
        Me.lab_M4_CarrierID = New System.Windows.Forms.Label()
        Me.txt_M4_CarrierID = New System.Windows.Forms.TextBox()
        Me.btn_M4_AddDataToProductionList = New System.Windows.Forms.Button()
        Me.txt_M4_InputPiece = New System.Windows.Forms.TextBox()
        Me.lab_M4_InputPiece = New System.Windows.Forms.Label()
        Me.dv_M4_ProductionList = New System.Windows.Forms.DataGridView()
        Me.lab_M4_CheckInResult = New System.Windows.Forms.Label()
        Me.btn_M4_Clean = New System.Windows.Forms.Button()
        Me.Panel_M4_Auth = New System.Windows.Forms.Panel()
        Me.lab_M4_PWD = New System.Windows.Forms.Label()
        Me.lab_M4_UID = New System.Windows.Forms.Label()
        Me.btn_M4_cmd_Auth = New System.Windows.Forms.Button()
        Me.btn_M4_cmd_Cancel = New System.Windows.Forms.Button()
        Me.txt_M4_PWD = New System.Windows.Forms.TextBox()
        Me.txt_M4_UID = New System.Windows.Forms.TextBox()
        Me.lab_M4_Acme = New System.Windows.Forms.Label()
        Me.lab_M4_resultRecipeName = New System.Windows.Forms.Label()
        Me.btn_M4_checkOK = New System.Windows.Forms.Button()
        Me.txt_M4_lineID = New System.Windows.Forms.TextBox()
        Me.lab_M4_lineID = New System.Windows.Forms.Label()
        Me.txt_M4_procCode = New System.Windows.Forms.TextBox()
        Me.lab_M4_procCode = New System.Windows.Forms.Label()
        Me.txt_M4_machineNo = New System.Windows.Forms.TextBox()
        Me.lab_M4_machineNo = New System.Windows.Forms.Label()
        Me.lab_M4_nowTmpNowSection = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticAlarmTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M4thermostaticTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingAlarmTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime6_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime5_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime4_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime3_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime2_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime1_2 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime6_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime5_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime4_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime3_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime2_1 = New System.Windows.Forms.Label()
        Me.lab_M4heatingTime1_1 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp6_2 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp5_2 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp4_2 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp3_2 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp2_2 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp1_2 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp6_1 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp5_1 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp4_1 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp3_1 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp2_1 = New System.Windows.Forms.Label()
        Me.lab_M4targetTmp1_1 = New System.Windows.Forms.Label()
        Me.txt_M4_selectRecipeResult = New System.Windows.Forms.TextBox()
        Me.txt_M4_工號 = New System.Windows.Forms.TextBox()
        Me.lab_M4_barcodeOPID = New System.Windows.Forms.Label()
        Me.txt_M4_barcodeJobNo = New System.Windows.Forms.TextBox()
        Me.lab_M4_barcodeJobNo = New System.Windows.Forms.Label()
        Me.txt_M4_批號 = New System.Windows.Forms.TextBox()
        Me.txt_M4_料號 = New System.Windows.Forms.TextBox()
        Me.lab_M4_barcodeLotID = New System.Windows.Forms.Label()
        Me.lab_M4_barcodePartNo = New System.Windows.Forms.Label()
        Me.btn_M4_EnforcingCheckout = New System.Windows.Forms.Button()
        Me.timer_M2_Datamation = New System.Windows.Forms.Timer(Me.components)
        Me.timer_M2_Event = New System.Windows.Forms.Timer(Me.components)
        Me.timer_M3_Datamation = New System.Windows.Forms.Timer(Me.components)
        Me.timer_M3_Event = New System.Windows.Forms.Timer(Me.components)
        Me.timer_M4_Datamation = New System.Windows.Forms.Timer(Me.components)
        Me.timer_M4_Event = New System.Windows.Forms.Timer(Me.components)
        Me.btn_SqlQueryTest = New System.Windows.Forms.Button()
        Me.btn_DetailSQL = New System.Windows.Forms.Button()
        Me.btn_RP_Test = New System.Windows.Forms.Button()
        Me.btn_TestCheckin = New System.Windows.Forms.Button()
        Me.Tabcontrol1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.gb_M1_Datamation.SuspendLayout()
        CType(Me.gv_M1_showEvent, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_M1_showData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gb_M1_Recipe.SuspendLayout()
        CType(Me.dv_M1_ProductionList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel_M1_Auth.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.gb_M2_Recipe.SuspendLayout()
        CType(Me.dv_M2_ProductionList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel_M2_Auth.SuspendLayout()
        Me.gb_M2_Datamation.SuspendLayout()
        CType(Me.gv_M2_showEvent, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_M2_showData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        Me.gb_M3_Datamation.SuspendLayout()
        CType(Me.gv_M3_showEvent, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_M3_showData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gb_M3_Recipe.SuspendLayout()
        CType(Me.dv_M3_ProductionList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel_M3_Auth.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        Me.gb_M4_Datamation.SuspendLayout()
        CType(Me.gv_M4_showEvent, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_M4_showData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gb_M4_Recipe.SuspendLayout()
        CType(Me.dv_M4_ProductionList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel_M4_Auth.SuspendLayout()
        Me.SuspendLayout()
        '
        'timer_M1_Datamation
        '
        Me.timer_M1_Datamation.Interval = 1000
        '
        'timer_M1_Event
        '
        Me.timer_M1_Event.Interval = 1000
        '
        'btn_Machine4
        '
        Me.btn_Machine4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_Machine4.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_Machine4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_Machine4.Location = New System.Drawing.Point(1161, 329)
        Me.btn_Machine4.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Machine4.Name = "btn_Machine4"
        Me.btn_Machine4.Size = New System.Drawing.Size(171, 100)
        Me.btn_Machine4.TabIndex = 17
        Me.btn_Machine4.UseVisualStyleBackColor = True
        '
        'btn_Machine2
        '
        Me.btn_Machine2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_Machine2.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_Machine2.Location = New System.Drawing.Point(1161, 114)
        Me.btn_Machine2.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Machine2.Name = "btn_Machine2"
        Me.btn_Machine2.Size = New System.Drawing.Size(171, 100)
        Me.btn_Machine2.TabIndex = 15
        Me.btn_Machine2.UseVisualStyleBackColor = True
        '
        'btn_Machine3
        '
        Me.btn_Machine3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_Machine3.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_Machine3.Location = New System.Drawing.Point(1161, 221)
        Me.btn_Machine3.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Machine3.Name = "btn_Machine3"
        Me.btn_Machine3.Size = New System.Drawing.Size(171, 100)
        Me.btn_Machine3.TabIndex = 16
        Me.btn_Machine3.UseVisualStyleBackColor = True
        '
        'btn_Machine1
        '
        Me.btn_Machine1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_Machine1.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_Machine1.ForeColor = System.Drawing.Color.Red
        Me.btn_Machine1.Location = New System.Drawing.Point(1161, 6)
        Me.btn_Machine1.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Machine1.Name = "btn_Machine1"
        Me.btn_Machine1.Size = New System.Drawing.Size(171, 100)
        Me.btn_Machine1.TabIndex = 14
        Me.btn_Machine1.UseVisualStyleBackColor = True
        '
        'Tabcontrol1
        '
        Me.Tabcontrol1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.Tabcontrol1.Controls.Add(Me.TabPage1)
        Me.Tabcontrol1.Controls.Add(Me.TabPage2)
        Me.Tabcontrol1.Controls.Add(Me.TabPage3)
        Me.Tabcontrol1.Controls.Add(Me.TabPage4)
        Me.Tabcontrol1.Location = New System.Drawing.Point(-3, -28)
        Me.Tabcontrol1.Margin = New System.Windows.Forms.Padding(4)
        Me.Tabcontrol1.Name = "Tabcontrol1"
        Me.Tabcontrol1.SelectedIndex = 0
        Me.Tabcontrol1.Size = New System.Drawing.Size(1156, 974)
        Me.Tabcontrol1.TabIndex = 13
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.gb_M1_Datamation)
        Me.TabPage1.Controls.Add(Me.gb_M1_Recipe)
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(4)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(4)
        Me.TabPage1.Size = New System.Drawing.Size(1148, 945)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "TabPage1"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'gb_M1_Datamation
        '
        Me.gb_M1_Datamation.Controls.Add(Me.gv_M1_showEvent)
        Me.gb_M1_Datamation.Controls.Add(Me.gv_M1_showData)
        Me.gb_M1_Datamation.Controls.Add(Me.btn_M1_Disconnect)
        Me.gb_M1_Datamation.Controls.Add(Me.txt_M1_dataPath)
        Me.gb_M1_Datamation.Controls.Add(Me.btn_M1_selectPath)
        Me.gb_M1_Datamation.Controls.Add(Me.txt_M1_scanSec)
        Me.gb_M1_Datamation.Controls.Add(Me.lab_M1_scanSec)
        Me.gb_M1_Datamation.Controls.Add(Me.btn_M1_Connect)
        Me.gb_M1_Datamation.Controls.Add(Me.Combo_M1_StationNo)
        Me.gb_M1_Datamation.Controls.Add(Me.lab_M1_plcStationNo)
        Me.gb_M1_Datamation.Location = New System.Drawing.Point(8, 589)
        Me.gb_M1_Datamation.Margin = New System.Windows.Forms.Padding(4)
        Me.gb_M1_Datamation.Name = "gb_M1_Datamation"
        Me.gb_M1_Datamation.Padding = New System.Windows.Forms.Padding(4)
        Me.gb_M1_Datamation.Size = New System.Drawing.Size(1128, 274)
        Me.gb_M1_Datamation.TabIndex = 24
        Me.gb_M1_Datamation.TabStop = False
        Me.gb_M1_Datamation.Text = "Datamation"
        '
        'gv_M1_showEvent
        '
        Me.gv_M1_showEvent.AllowUserToAddRows = False
        Me.gv_M1_showEvent.AllowUserToDeleteRows = False
        Me.gv_M1_showEvent.AllowUserToResizeColumns = False
        Me.gv_M1_showEvent.AllowUserToResizeRows = False
        Me.gv_M1_showEvent.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gv_M1_showEvent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.gv_M1_showEvent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gv_M1_showEvent.Location = New System.Drawing.Point(515, 26)
        Me.gv_M1_showEvent.Margin = New System.Windows.Forms.Padding(4)
        Me.gv_M1_showEvent.Name = "gv_M1_showEvent"
        Me.gv_M1_showEvent.ReadOnly = True
        Me.gv_M1_showEvent.RowHeadersWidth = 51
        Me.gv_M1_showEvent.RowTemplate.Height = 24
        Me.gv_M1_showEvent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gv_M1_showEvent.Size = New System.Drawing.Size(601, 151)
        Me.gv_M1_showEvent.TabIndex = 21
        '
        'gv_M1_showData
        '
        Me.gv_M1_showData.AllowUserToAddRows = False
        Me.gv_M1_showData.AllowUserToDeleteRows = False
        Me.gv_M1_showData.AllowUserToResizeColumns = False
        Me.gv_M1_showData.AllowUserToResizeRows = False
        Me.gv_M1_showData.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gv_M1_showData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.gv_M1_showData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gv_M1_showData.Location = New System.Drawing.Point(7, 26)
        Me.gv_M1_showData.Margin = New System.Windows.Forms.Padding(4)
        Me.gv_M1_showData.Name = "gv_M1_showData"
        Me.gv_M1_showData.ReadOnly = True
        Me.gv_M1_showData.RowHeadersWidth = 51
        Me.gv_M1_showData.RowTemplate.Height = 24
        Me.gv_M1_showData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gv_M1_showData.Size = New System.Drawing.Size(500, 235)
        Me.gv_M1_showData.TabIndex = 19
        '
        'btn_M1_Disconnect
        '
        Me.btn_M1_Disconnect.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M1_Disconnect.Enabled = False
        Me.btn_M1_Disconnect.Location = New System.Drawing.Point(1007, 185)
        Me.btn_M1_Disconnect.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M1_Disconnect.Name = "btn_M1_Disconnect"
        Me.btn_M1_Disconnect.Size = New System.Drawing.Size(109, 75)
        Me.btn_M1_Disconnect.TabIndex = 13
        Me.btn_M1_Disconnect.Text = "Disconnect"
        Me.btn_M1_Disconnect.UseVisualStyleBackColor = True
        '
        'txt_M1_dataPath
        '
        Me.txt_M1_dataPath.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_M1_dataPath.Location = New System.Drawing.Point(525, 234)
        Me.txt_M1_dataPath.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_dataPath.Name = "txt_M1_dataPath"
        Me.txt_M1_dataPath.Size = New System.Drawing.Size(259, 25)
        Me.txt_M1_dataPath.TabIndex = 11
        '
        'btn_M1_selectPath
        '
        Me.btn_M1_selectPath.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M1_selectPath.Location = New System.Drawing.Point(793, 231)
        Me.btn_M1_selectPath.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M1_selectPath.Name = "btn_M1_selectPath"
        Me.btn_M1_selectPath.Size = New System.Drawing.Size(88, 29)
        Me.btn_M1_selectPath.TabIndex = 12
        Me.btn_M1_selectPath.Text = "選擇路徑"
        Me.btn_M1_selectPath.UseVisualStyleBackColor = True
        '
        'txt_M1_scanSec
        '
        Me.txt_M1_scanSec.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_M1_scanSec.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_scanSec.Location = New System.Drawing.Point(637, 196)
        Me.txt_M1_scanSec.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_scanSec.Name = "txt_M1_scanSec"
        Me.txt_M1_scanSec.Size = New System.Drawing.Size(37, 25)
        Me.txt_M1_scanSec.TabIndex = 14
        '
        'lab_M1_scanSec
        '
        Me.lab_M1_scanSec.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lab_M1_scanSec.AutoSize = True
        Me.lab_M1_scanSec.Font = New System.Drawing.Font("新細明體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_scanSec.Location = New System.Drawing.Point(521, 200)
        Me.lab_M1_scanSec.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_scanSec.Name = "lab_M1_scanSec"
        Me.lab_M1_scanSec.Size = New System.Drawing.Size(120, 17)
        Me.lab_M1_scanSec.TabIndex = 15
        Me.lab_M1_scanSec.Text = "寫入間隔(秒)："
        '
        'btn_M1_Connect
        '
        Me.btn_M1_Connect.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M1_Connect.Location = New System.Drawing.Point(889, 185)
        Me.btn_M1_Connect.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M1_Connect.Name = "btn_M1_Connect"
        Me.btn_M1_Connect.Size = New System.Drawing.Size(109, 75)
        Me.btn_M1_Connect.TabIndex = 16
        Me.btn_M1_Connect.Text = "Connect"
        Me.btn_M1_Connect.UseVisualStyleBackColor = True
        '
        'Combo_M1_StationNo
        '
        Me.Combo_M1_StationNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Combo_M1_StationNo.FormattingEnabled = True
        Me.Combo_M1_StationNo.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8"})
        Me.Combo_M1_StationNo.Location = New System.Drawing.Point(823, 196)
        Me.Combo_M1_StationNo.Margin = New System.Windows.Forms.Padding(4)
        Me.Combo_M1_StationNo.Name = "Combo_M1_StationNo"
        Me.Combo_M1_StationNo.Size = New System.Drawing.Size(57, 23)
        Me.Combo_M1_StationNo.TabIndex = 18
        '
        'lab_M1_plcStationNo
        '
        Me.lab_M1_plcStationNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lab_M1_plcStationNo.AutoSize = True
        Me.lab_M1_plcStationNo.Font = New System.Drawing.Font("新細明體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_plcStationNo.Location = New System.Drawing.Point(696, 200)
        Me.lab_M1_plcStationNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_plcStationNo.Name = "lab_M1_plcStationNo"
        Me.lab_M1_plcStationNo.Size = New System.Drawing.Size(131, 17)
        Me.lab_M1_plcStationNo.TabIndex = 17
        Me.lab_M1_plcStationNo.Text = "PLC Station No.："
        '
        'gb_M1_Recipe
        '
        Me.gb_M1_Recipe.Controls.Add(Me.M1_TrigerWriteRecpie)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_Door2DCode)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_Door2DCode)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_CarrierID)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_CarrierID)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_InputPiece)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_InputPiece)
        Me.gb_M1_Recipe.Controls.Add(Me.btn_M1_AddDataToProductionList)
        Me.gb_M1_Recipe.Controls.Add(Me.dv_M1_ProductionList)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_CheckInResult)
        Me.gb_M1_Recipe.Controls.Add(Me.btn_M1_Clean)
        Me.gb_M1_Recipe.Controls.Add(Me.Panel_M1_Auth)
        Me.gb_M1_Recipe.Controls.Add(Me.btn_M1_checkOK)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_resultRecipeName)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_lineID)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_lineID)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_procCode)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_procCode)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_machineNo)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_machineNo)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_nowTmpNowSection)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime6_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime5_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime4_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime3_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime2_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime1_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime6_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime5_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime4_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime3_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime2_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticAlarmTime1_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime6_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime5_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime4_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime3_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime2_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime1_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime6_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime5_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime4_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime3_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime2_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1thermostaticTime1_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime6_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime5_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime4_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime3_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime2_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime1_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime6_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime5_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime4_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime3_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime2_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingAlarmTime1_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime6_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime5_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime4_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime3_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime2_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime1_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime6_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime5_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime4_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime3_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime2_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1heatingTime1_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp6_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp5_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp4_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp3_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp2_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp1_2)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp6_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp5_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp4_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp3_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp2_1)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1targetTmp1_1)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_selectRecipeResult)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_工號)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_barcodeOPID)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_barcodeJobNo)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_barcodeJobNo)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_批號)
        Me.gb_M1_Recipe.Controls.Add(Me.txt_M1_料號)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_barcodeLotID)
        Me.gb_M1_Recipe.Controls.Add(Me.lab_M1_barcodePartNo)
        Me.gb_M1_Recipe.Controls.Add(Me.btn_M1_EnforcingCheckout)
        Me.gb_M1_Recipe.Location = New System.Drawing.Point(8, 4)
        Me.gb_M1_Recipe.Margin = New System.Windows.Forms.Padding(4)
        Me.gb_M1_Recipe.Name = "gb_M1_Recipe"
        Me.gb_M1_Recipe.Padding = New System.Windows.Forms.Padding(4)
        Me.gb_M1_Recipe.Size = New System.Drawing.Size(1128, 578)
        Me.gb_M1_Recipe.TabIndex = 23
        Me.gb_M1_Recipe.TabStop = False
        Me.gb_M1_Recipe.Text = "Recipe"
        '
        'M1_TrigerWriteRecpie
        '
        Me.M1_TrigerWriteRecpie.AutoSize = True
        Me.M1_TrigerWriteRecpie.Location = New System.Drawing.Point(292, 310)
        Me.M1_TrigerWriteRecpie.Name = "M1_TrigerWriteRecpie"
        Me.M1_TrigerWriteRecpie.Size = New System.Drawing.Size(104, 19)
        Me.M1_TrigerWriteRecpie.TabIndex = 133
        Me.M1_TrigerWriteRecpie.Text = "重新取配方"
        Me.M1_TrigerWriteRecpie.UseVisualStyleBackColor = True
        '
        'txt_M1_Door2DCode
        '
        Me.txt_M1_Door2DCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_Door2DCode.Location = New System.Drawing.Point(101, 265)
        Me.txt_M1_Door2DCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_Door2DCode.Name = "txt_M1_Door2DCode"
        Me.txt_M1_Door2DCode.Size = New System.Drawing.Size(167, 25)
        Me.txt_M1_Door2DCode.TabIndex = 131
        '
        'lab_M1_Door2DCode
        '
        Me.lab_M1_Door2DCode.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_Door2DCode.Location = New System.Drawing.Point(2, 267)
        Me.lab_M1_Door2DCode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_Door2DCode.Name = "lab_M1_Door2DCode"
        Me.lab_M1_Door2DCode.Size = New System.Drawing.Size(89, 30)
        Me.lab_M1_Door2DCode.TabIndex = 132
        Me.lab_M1_Door2DCode.Text = "爐門條碼Door2D"
        '
        'lab_M1_CarrierID
        '
        Me.lab_M1_CarrierID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_CarrierID.Location = New System.Drawing.Point(4, 132)
        Me.lab_M1_CarrierID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_CarrierID.Name = "lab_M1_CarrierID"
        Me.lab_M1_CarrierID.Size = New System.Drawing.Size(49, 31)
        Me.lab_M1_CarrierID.TabIndex = 130
        Me.lab_M1_CarrierID.Text = "載具Carrier"
        '
        'txt_M1_CarrierID
        '
        Me.txt_M1_CarrierID.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_CarrierID.Location = New System.Drawing.Point(63, 130)
        Me.txt_M1_CarrierID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_CarrierID.Name = "txt_M1_CarrierID"
        Me.txt_M1_CarrierID.Size = New System.Drawing.Size(205, 25)
        Me.txt_M1_CarrierID.TabIndex = 129
        '
        'txt_M1_InputPiece
        '
        Me.txt_M1_InputPiece.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_InputPiece.Location = New System.Drawing.Point(101, 238)
        Me.txt_M1_InputPiece.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_InputPiece.Name = "txt_M1_InputPiece"
        Me.txt_M1_InputPiece.Size = New System.Drawing.Size(167, 25)
        Me.txt_M1_InputPiece.TabIndex = 34
        '
        'lab_M1_InputPiece
        '
        Me.lab_M1_InputPiece.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_InputPiece.Location = New System.Drawing.Point(4, 240)
        Me.lab_M1_InputPiece.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_InputPiece.Name = "lab_M1_InputPiece"
        Me.lab_M1_InputPiece.Size = New System.Drawing.Size(89, 30)
        Me.lab_M1_InputPiece.TabIndex = 121
        Me.lab_M1_InputPiece.Text = "放入數量InputUnits"
        '
        'btn_M1_AddDataToProductionList
        '
        Me.btn_M1_AddDataToProductionList.Location = New System.Drawing.Point(116, 303)
        Me.btn_M1_AddDataToProductionList.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M1_AddDataToProductionList.Name = "btn_M1_AddDataToProductionList"
        Me.btn_M1_AddDataToProductionList.Size = New System.Drawing.Size(153, 50)
        Me.btn_M1_AddDataToProductionList.TabIndex = 120
        Me.btn_M1_AddDataToProductionList.Text = "加入生產列表       Add to Production list"
        Me.btn_M1_AddDataToProductionList.UseVisualStyleBackColor = True
        '
        'dv_M1_ProductionList
        '
        Me.dv_M1_ProductionList.AllowUserToAddRows = False
        Me.dv_M1_ProductionList.AllowUserToDeleteRows = False
        Me.dv_M1_ProductionList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dv_M1_ProductionList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dv_M1_ProductionList.Location = New System.Drawing.Point(7, 390)
        Me.dv_M1_ProductionList.Margin = New System.Windows.Forms.Padding(4)
        Me.dv_M1_ProductionList.Name = "dv_M1_ProductionList"
        Me.dv_M1_ProductionList.ReadOnly = True
        Me.dv_M1_ProductionList.RowHeadersWidth = 51
        Me.dv_M1_ProductionList.RowTemplate.Height = 24
        Me.dv_M1_ProductionList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dv_M1_ProductionList.Size = New System.Drawing.Size(1108, 175)
        Me.dv_M1_ProductionList.TabIndex = 119
        '
        'lab_M1_CheckInResult
        '
        Me.lab_M1_CheckInResult.AutoSize = True
        Me.lab_M1_CheckInResult.Font = New System.Drawing.Font("微軟正黑體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_CheckInResult.ForeColor = System.Drawing.Color.Red
        Me.lab_M1_CheckInResult.Location = New System.Drawing.Point(8, 365)
        Me.lab_M1_CheckInResult.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_CheckInResult.Name = "lab_M1_CheckInResult"
        Me.lab_M1_CheckInResult.Size = New System.Drawing.Size(122, 22)
        Me.lab_M1_CheckInResult.TabIndex = 118
        Me.lab_M1_CheckInResult.Text = "CheckInResult"
        Me.lab_M1_CheckInResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btn_M1_Clean
        '
        Me.btn_M1_Clean.Location = New System.Drawing.Point(8, 303)
        Me.btn_M1_Clean.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M1_Clean.Name = "btn_M1_Clean"
        Me.btn_M1_Clean.Size = New System.Drawing.Size(100, 29)
        Me.btn_M1_Clean.TabIndex = 128
        Me.btn_M1_Clean.Text = "CleanText"
        Me.btn_M1_Clean.UseVisualStyleBackColor = True
        '
        'Panel_M1_Auth
        '
        Me.Panel_M1_Auth.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel_M1_Auth.Controls.Add(Me.lab_M1_PWD)
        Me.Panel_M1_Auth.Controls.Add(Me.lab_M1_UID)
        Me.Panel_M1_Auth.Controls.Add(Me.btn_M1_cmd_Auth)
        Me.Panel_M1_Auth.Controls.Add(Me.btn_M1_cmd_Cancel)
        Me.Panel_M1_Auth.Controls.Add(Me.txt_M1_PWD)
        Me.Panel_M1_Auth.Controls.Add(Me.txt_M1_UID)
        Me.Panel_M1_Auth.Controls.Add(Me.lab_M1_Acme)
        Me.Panel_M1_Auth.Location = New System.Drawing.Point(435, 191)
        Me.Panel_M1_Auth.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel_M1_Auth.Name = "Panel_M1_Auth"
        Me.Panel_M1_Auth.Size = New System.Drawing.Size(349, 178)
        Me.Panel_M1_Auth.TabIndex = 116
        Me.Panel_M1_Auth.Visible = False
        '
        'lab_M1_PWD
        '
        Me.lab_M1_PWD.AutoSize = True
        Me.lab_M1_PWD.Font = New System.Drawing.Font("新細明體", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_PWD.Location = New System.Drawing.Point(20, 86)
        Me.lab_M1_PWD.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_PWD.Name = "lab_M1_PWD"
        Me.lab_M1_PWD.Size = New System.Drawing.Size(98, 24)
        Me.lab_M1_PWD.TabIndex = 6
        Me.lab_M1_PWD.Text = "密碼 PW"
        '
        'lab_M1_UID
        '
        Me.lab_M1_UID.AutoSize = True
        Me.lab_M1_UID.Font = New System.Drawing.Font("新細明體", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_UID.Location = New System.Drawing.Point(20, 51)
        Me.lab_M1_UID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_UID.Name = "lab_M1_UID"
        Me.lab_M1_UID.Size = New System.Drawing.Size(88, 24)
        Me.lab_M1_UID.TabIndex = 5
        Me.lab_M1_UID.Text = "帳號 ID"
        '
        'btn_M1_cmd_Auth
        '
        Me.btn_M1_cmd_Auth.Font = New System.Drawing.Font("新細明體", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_M1_cmd_Auth.Location = New System.Drawing.Point(221, 120)
        Me.btn_M1_cmd_Auth.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M1_cmd_Auth.Name = "btn_M1_cmd_Auth"
        Me.btn_M1_cmd_Auth.Size = New System.Drawing.Size(97, 39)
        Me.btn_M1_cmd_Auth.TabIndex = 4
        Me.btn_M1_cmd_Auth.Text = "OK"
        Me.btn_M1_cmd_Auth.UseVisualStyleBackColor = True
        '
        'btn_M1_cmd_Cancel
        '
        Me.btn_M1_cmd_Cancel.Font = New System.Drawing.Font("新細明體", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_M1_cmd_Cancel.Location = New System.Drawing.Point(109, 121)
        Me.btn_M1_cmd_Cancel.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M1_cmd_Cancel.Name = "btn_M1_cmd_Cancel"
        Me.btn_M1_cmd_Cancel.Size = New System.Drawing.Size(97, 39)
        Me.btn_M1_cmd_Cancel.TabIndex = 3
        Me.btn_M1_cmd_Cancel.Text = "Cancel"
        Me.btn_M1_cmd_Cancel.UseVisualStyleBackColor = True
        '
        'txt_M1_PWD
        '
        Me.txt_M1_PWD.Location = New System.Drawing.Point(125, 82)
        Me.txt_M1_PWD.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_PWD.Name = "txt_M1_PWD"
        Me.txt_M1_PWD.Size = New System.Drawing.Size(192, 25)
        Me.txt_M1_PWD.TabIndex = 2
        Me.txt_M1_PWD.UseSystemPasswordChar = True
        '
        'txt_M1_UID
        '
        Me.txt_M1_UID.Location = New System.Drawing.Point(125, 48)
        Me.txt_M1_UID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_UID.Name = "txt_M1_UID"
        Me.txt_M1_UID.Size = New System.Drawing.Size(192, 25)
        Me.txt_M1_UID.TabIndex = 1
        '
        'lab_M1_Acme
        '
        Me.lab_M1_Acme.BackColor = System.Drawing.SystemColors.Highlight
        Me.lab_M1_Acme.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_Acme.ForeColor = System.Drawing.Color.White
        Me.lab_M1_Acme.Location = New System.Drawing.Point(-3, 0)
        Me.lab_M1_Acme.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_Acme.Name = "lab_M1_Acme"
        Me.lab_M1_Acme.Size = New System.Drawing.Size(351, 31)
        Me.lab_M1_Acme.TabIndex = 0
        Me.lab_M1_Acme.Text = "請輸入愉進 帳號/密碼"
        Me.lab_M1_Acme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btn_M1_checkOK
        '
        Me.btn_M1_checkOK.Location = New System.Drawing.Point(292, 191)
        Me.btn_M1_checkOK.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M1_checkOK.Name = "btn_M1_checkOK"
        Me.btn_M1_checkOK.Size = New System.Drawing.Size(109, 69)
        Me.btn_M1_checkOK.TabIndex = 115
        Me.btn_M1_checkOK.Text = "MES 過帳"
        Me.btn_M1_checkOK.UseVisualStyleBackColor = True
        '
        'lab_M1_resultRecipeName
        '
        Me.lab_M1_resultRecipeName.AutoSize = True
        Me.lab_M1_resultRecipeName.Font = New System.Drawing.Font("新細明體", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_resultRecipeName.Location = New System.Drawing.Point(580, 201)
        Me.lab_M1_resultRecipeName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_resultRecipeName.Name = "lab_M1_resultRecipeName"
        Me.lab_M1_resultRecipeName.Size = New System.Drawing.Size(206, 44)
        Me.lab_M1_resultRecipeName.TabIndex = 114
        Me.lab_M1_resultRecipeName.Text = "配方名稱:"
        '
        'txt_M1_lineID
        '
        Me.txt_M1_lineID.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_lineID.Location = New System.Drawing.Point(63, 211)
        Me.txt_M1_lineID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_lineID.Name = "txt_M1_lineID"
        Me.txt_M1_lineID.ReadOnly = True
        Me.txt_M1_lineID.Size = New System.Drawing.Size(205, 25)
        Me.txt_M1_lineID.TabIndex = 113
        '
        'lab_M1_lineID
        '
        Me.lab_M1_lineID.AutoSize = True
        Me.lab_M1_lineID.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_lineID.Location = New System.Drawing.Point(4, 213)
        Me.lab_M1_lineID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_lineID.Name = "lab_M1_lineID"
        Me.lab_M1_lineID.Size = New System.Drawing.Size(54, 17)
        Me.lab_M1_lineID.TabIndex = 112
        Me.lab_M1_lineID.Text = "LineID"
        '
        'txt_M1_procCode
        '
        Me.txt_M1_procCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_procCode.Location = New System.Drawing.Point(63, 184)
        Me.txt_M1_procCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_procCode.Name = "txt_M1_procCode"
        Me.txt_M1_procCode.ReadOnly = True
        Me.txt_M1_procCode.Size = New System.Drawing.Size(205, 25)
        Me.txt_M1_procCode.TabIndex = 111
        '
        'lab_M1_procCode
        '
        Me.lab_M1_procCode.AutoSize = True
        Me.lab_M1_procCode.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_procCode.Location = New System.Drawing.Point(4, 186)
        Me.lab_M1_procCode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_procCode.Name = "lab_M1_procCode"
        Me.lab_M1_procCode.Size = New System.Drawing.Size(42, 17)
        Me.lab_M1_procCode.TabIndex = 110
        Me.lab_M1_procCode.Text = "站別"
        '
        'txt_M1_machineNo
        '
        Me.txt_M1_machineNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_machineNo.Location = New System.Drawing.Point(101, 157)
        Me.txt_M1_machineNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_machineNo.Name = "txt_M1_machineNo"
        Me.txt_M1_machineNo.ReadOnly = True
        Me.txt_M1_machineNo.Size = New System.Drawing.Size(167, 25)
        Me.txt_M1_machineNo.TabIndex = 109
        '
        'lab_M1_machineNo
        '
        Me.lab_M1_machineNo.AutoSize = True
        Me.lab_M1_machineNo.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_machineNo.Location = New System.Drawing.Point(4, 159)
        Me.lab_M1_machineNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_machineNo.Name = "lab_M1_machineNo"
        Me.lab_M1_machineNo.Size = New System.Drawing.Size(76, 17)
        Me.lab_M1_machineNo.TabIndex = 108
        Me.lab_M1_machineNo.Text = "機台代碼"
        '
        'lab_M1_nowTmpNowSection
        '
        Me.lab_M1_nowTmpNowSection.AutoSize = True
        Me.lab_M1_nowTmpNowSection.Font = New System.Drawing.Font("新細明體", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_nowTmpNowSection.Location = New System.Drawing.Point(287, 332)
        Me.lab_M1_nowTmpNowSection.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_nowTmpNowSection.Name = "lab_M1_nowTmpNowSection"
        Me.lab_M1_nowTmpNowSection.Size = New System.Drawing.Size(445, 30)
        Me.lab_M1_nowTmpNowSection.TabIndex = 107
        Me.lab_M1_nowTmpNowSection.Text = "目前溫度:   目前段數:   使用段數:"
        '
        'lab_M1thermostaticAlarmTime6_2
        '
        Me.lab_M1thermostaticAlarmTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticAlarmTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime6_2.Location = New System.Drawing.Point(1065, 148)
        Me.lab_M1thermostaticAlarmTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime6_2.Name = "lab_M1thermostaticAlarmTime6_2"
        Me.lab_M1thermostaticAlarmTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticAlarmTime6_2.TabIndex = 106
        Me.lab_M1thermostaticAlarmTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticAlarmTime5_2
        '
        Me.lab_M1thermostaticAlarmTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticAlarmTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime5_2.Location = New System.Drawing.Point(1065, 122)
        Me.lab_M1thermostaticAlarmTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime5_2.Name = "lab_M1thermostaticAlarmTime5_2"
        Me.lab_M1thermostaticAlarmTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticAlarmTime5_2.TabIndex = 105
        Me.lab_M1thermostaticAlarmTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticAlarmTime4_2
        '
        Me.lab_M1thermostaticAlarmTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticAlarmTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime4_2.Location = New System.Drawing.Point(1065, 98)
        Me.lab_M1thermostaticAlarmTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime4_2.Name = "lab_M1thermostaticAlarmTime4_2"
        Me.lab_M1thermostaticAlarmTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticAlarmTime4_2.TabIndex = 104
        Me.lab_M1thermostaticAlarmTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticAlarmTime3_2
        '
        Me.lab_M1thermostaticAlarmTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticAlarmTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime3_2.Location = New System.Drawing.Point(1065, 72)
        Me.lab_M1thermostaticAlarmTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime3_2.Name = "lab_M1thermostaticAlarmTime3_2"
        Me.lab_M1thermostaticAlarmTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticAlarmTime3_2.TabIndex = 103
        Me.lab_M1thermostaticAlarmTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticAlarmTime2_2
        '
        Me.lab_M1thermostaticAlarmTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticAlarmTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime2_2.Location = New System.Drawing.Point(1065, 48)
        Me.lab_M1thermostaticAlarmTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime2_2.Name = "lab_M1thermostaticAlarmTime2_2"
        Me.lab_M1thermostaticAlarmTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticAlarmTime2_2.TabIndex = 102
        Me.lab_M1thermostaticAlarmTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticAlarmTime1_2
        '
        Me.lab_M1thermostaticAlarmTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticAlarmTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime1_2.Location = New System.Drawing.Point(1065, 22)
        Me.lab_M1thermostaticAlarmTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime1_2.Name = "lab_M1thermostaticAlarmTime1_2"
        Me.lab_M1thermostaticAlarmTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticAlarmTime1_2.TabIndex = 101
        Me.lab_M1thermostaticAlarmTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticAlarmTime6_1
        '
        Me.lab_M1thermostaticAlarmTime6_1.AutoSize = True
        Me.lab_M1thermostaticAlarmTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime6_1.Location = New System.Drawing.Point(931, 148)
        Me.lab_M1thermostaticAlarmTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime6_1.Name = "lab_M1thermostaticAlarmTime6_1"
        Me.lab_M1thermostaticAlarmTime6_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1thermostaticAlarmTime6_1.TabIndex = 100
        Me.lab_M1thermostaticAlarmTime6_1.Text = "恆溫警報時間6"
        '
        'lab_M1thermostaticAlarmTime5_1
        '
        Me.lab_M1thermostaticAlarmTime5_1.AutoSize = True
        Me.lab_M1thermostaticAlarmTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime5_1.Location = New System.Drawing.Point(931, 122)
        Me.lab_M1thermostaticAlarmTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime5_1.Name = "lab_M1thermostaticAlarmTime5_1"
        Me.lab_M1thermostaticAlarmTime5_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1thermostaticAlarmTime5_1.TabIndex = 99
        Me.lab_M1thermostaticAlarmTime5_1.Text = "恆溫警報時間5"
        '
        'lab_M1thermostaticAlarmTime4_1
        '
        Me.lab_M1thermostaticAlarmTime4_1.AutoSize = True
        Me.lab_M1thermostaticAlarmTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime4_1.Location = New System.Drawing.Point(931, 98)
        Me.lab_M1thermostaticAlarmTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime4_1.Name = "lab_M1thermostaticAlarmTime4_1"
        Me.lab_M1thermostaticAlarmTime4_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1thermostaticAlarmTime4_1.TabIndex = 98
        Me.lab_M1thermostaticAlarmTime4_1.Text = "恆溫警報時間4"
        '
        'lab_M1thermostaticAlarmTime3_1
        '
        Me.lab_M1thermostaticAlarmTime3_1.AutoSize = True
        Me.lab_M1thermostaticAlarmTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime3_1.Location = New System.Drawing.Point(931, 72)
        Me.lab_M1thermostaticAlarmTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime3_1.Name = "lab_M1thermostaticAlarmTime3_1"
        Me.lab_M1thermostaticAlarmTime3_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1thermostaticAlarmTime3_1.TabIndex = 97
        Me.lab_M1thermostaticAlarmTime3_1.Text = "恆溫警報時間3"
        '
        'lab_M1thermostaticAlarmTime2_1
        '
        Me.lab_M1thermostaticAlarmTime2_1.AutoSize = True
        Me.lab_M1thermostaticAlarmTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime2_1.Location = New System.Drawing.Point(931, 48)
        Me.lab_M1thermostaticAlarmTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime2_1.Name = "lab_M1thermostaticAlarmTime2_1"
        Me.lab_M1thermostaticAlarmTime2_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1thermostaticAlarmTime2_1.TabIndex = 96
        Me.lab_M1thermostaticAlarmTime2_1.Text = "恆溫警報時間2"
        '
        'lab_M1thermostaticAlarmTime1_1
        '
        Me.lab_M1thermostaticAlarmTime1_1.AutoSize = True
        Me.lab_M1thermostaticAlarmTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticAlarmTime1_1.Location = New System.Drawing.Point(931, 22)
        Me.lab_M1thermostaticAlarmTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticAlarmTime1_1.Name = "lab_M1thermostaticAlarmTime1_1"
        Me.lab_M1thermostaticAlarmTime1_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1thermostaticAlarmTime1_1.TabIndex = 95
        Me.lab_M1thermostaticAlarmTime1_1.Text = "恆溫警報時間1"
        '
        'lab_M1thermostaticTime6_2
        '
        Me.lab_M1thermostaticTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime6_2.Location = New System.Drawing.Point(872, 148)
        Me.lab_M1thermostaticTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime6_2.Name = "lab_M1thermostaticTime6_2"
        Me.lab_M1thermostaticTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticTime6_2.TabIndex = 94
        Me.lab_M1thermostaticTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticTime5_2
        '
        Me.lab_M1thermostaticTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime5_2.Location = New System.Drawing.Point(872, 122)
        Me.lab_M1thermostaticTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime5_2.Name = "lab_M1thermostaticTime5_2"
        Me.lab_M1thermostaticTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticTime5_2.TabIndex = 93
        Me.lab_M1thermostaticTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticTime4_2
        '
        Me.lab_M1thermostaticTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime4_2.Location = New System.Drawing.Point(872, 98)
        Me.lab_M1thermostaticTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime4_2.Name = "lab_M1thermostaticTime4_2"
        Me.lab_M1thermostaticTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticTime4_2.TabIndex = 92
        Me.lab_M1thermostaticTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticTime3_2
        '
        Me.lab_M1thermostaticTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime3_2.Location = New System.Drawing.Point(872, 72)
        Me.lab_M1thermostaticTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime3_2.Name = "lab_M1thermostaticTime3_2"
        Me.lab_M1thermostaticTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticTime3_2.TabIndex = 91
        Me.lab_M1thermostaticTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticTime2_2
        '
        Me.lab_M1thermostaticTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime2_2.Location = New System.Drawing.Point(872, 48)
        Me.lab_M1thermostaticTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime2_2.Name = "lab_M1thermostaticTime2_2"
        Me.lab_M1thermostaticTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticTime2_2.TabIndex = 90
        Me.lab_M1thermostaticTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticTime1_2
        '
        Me.lab_M1thermostaticTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1thermostaticTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime1_2.Location = New System.Drawing.Point(872, 22)
        Me.lab_M1thermostaticTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime1_2.Name = "lab_M1thermostaticTime1_2"
        Me.lab_M1thermostaticTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1thermostaticTime1_2.TabIndex = 89
        Me.lab_M1thermostaticTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1thermostaticTime6_1
        '
        Me.lab_M1thermostaticTime6_1.AutoSize = True
        Me.lab_M1thermostaticTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime6_1.Location = New System.Drawing.Point(777, 148)
        Me.lab_M1thermostaticTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime6_1.Name = "lab_M1thermostaticTime6_1"
        Me.lab_M1thermostaticTime6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1thermostaticTime6_1.TabIndex = 88
        Me.lab_M1thermostaticTime6_1.Text = "恆溫時間6"
        '
        'lab_M1thermostaticTime5_1
        '
        Me.lab_M1thermostaticTime5_1.AutoSize = True
        Me.lab_M1thermostaticTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime5_1.Location = New System.Drawing.Point(777, 122)
        Me.lab_M1thermostaticTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime5_1.Name = "lab_M1thermostaticTime5_1"
        Me.lab_M1thermostaticTime5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1thermostaticTime5_1.TabIndex = 87
        Me.lab_M1thermostaticTime5_1.Text = "恆溫時間5"
        '
        'lab_M1thermostaticTime4_1
        '
        Me.lab_M1thermostaticTime4_1.AutoSize = True
        Me.lab_M1thermostaticTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime4_1.Location = New System.Drawing.Point(777, 98)
        Me.lab_M1thermostaticTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime4_1.Name = "lab_M1thermostaticTime4_1"
        Me.lab_M1thermostaticTime4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1thermostaticTime4_1.TabIndex = 86
        Me.lab_M1thermostaticTime4_1.Text = "恆溫時間4"
        '
        'lab_M1thermostaticTime3_1
        '
        Me.lab_M1thermostaticTime3_1.AutoSize = True
        Me.lab_M1thermostaticTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime3_1.Location = New System.Drawing.Point(777, 72)
        Me.lab_M1thermostaticTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime3_1.Name = "lab_M1thermostaticTime3_1"
        Me.lab_M1thermostaticTime3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1thermostaticTime3_1.TabIndex = 85
        Me.lab_M1thermostaticTime3_1.Text = "恆溫時間3"
        '
        'lab_M1thermostaticTime2_1
        '
        Me.lab_M1thermostaticTime2_1.AutoSize = True
        Me.lab_M1thermostaticTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime2_1.Location = New System.Drawing.Point(777, 48)
        Me.lab_M1thermostaticTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime2_1.Name = "lab_M1thermostaticTime2_1"
        Me.lab_M1thermostaticTime2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1thermostaticTime2_1.TabIndex = 84
        Me.lab_M1thermostaticTime2_1.Text = "恆溫時間2"
        '
        'lab_M1thermostaticTime1_1
        '
        Me.lab_M1thermostaticTime1_1.AutoSize = True
        Me.lab_M1thermostaticTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1thermostaticTime1_1.Location = New System.Drawing.Point(777, 22)
        Me.lab_M1thermostaticTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1thermostaticTime1_1.Name = "lab_M1thermostaticTime1_1"
        Me.lab_M1thermostaticTime1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1thermostaticTime1_1.TabIndex = 83
        Me.lab_M1thermostaticTime1_1.Text = "恆溫時間1"
        '
        'lab_M1heatingAlarmTime6_2
        '
        Me.lab_M1heatingAlarmTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingAlarmTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime6_2.Location = New System.Drawing.Point(719, 148)
        Me.lab_M1heatingAlarmTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime6_2.Name = "lab_M1heatingAlarmTime6_2"
        Me.lab_M1heatingAlarmTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingAlarmTime6_2.TabIndex = 82
        Me.lab_M1heatingAlarmTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingAlarmTime5_2
        '
        Me.lab_M1heatingAlarmTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingAlarmTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime5_2.Location = New System.Drawing.Point(719, 122)
        Me.lab_M1heatingAlarmTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime5_2.Name = "lab_M1heatingAlarmTime5_2"
        Me.lab_M1heatingAlarmTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingAlarmTime5_2.TabIndex = 81
        Me.lab_M1heatingAlarmTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingAlarmTime4_2
        '
        Me.lab_M1heatingAlarmTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingAlarmTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime4_2.Location = New System.Drawing.Point(719, 98)
        Me.lab_M1heatingAlarmTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime4_2.Name = "lab_M1heatingAlarmTime4_2"
        Me.lab_M1heatingAlarmTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingAlarmTime4_2.TabIndex = 80
        Me.lab_M1heatingAlarmTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingAlarmTime3_2
        '
        Me.lab_M1heatingAlarmTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingAlarmTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime3_2.Location = New System.Drawing.Point(719, 72)
        Me.lab_M1heatingAlarmTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime3_2.Name = "lab_M1heatingAlarmTime3_2"
        Me.lab_M1heatingAlarmTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingAlarmTime3_2.TabIndex = 79
        Me.lab_M1heatingAlarmTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingAlarmTime2_2
        '
        Me.lab_M1heatingAlarmTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingAlarmTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime2_2.Location = New System.Drawing.Point(719, 48)
        Me.lab_M1heatingAlarmTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime2_2.Name = "lab_M1heatingAlarmTime2_2"
        Me.lab_M1heatingAlarmTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingAlarmTime2_2.TabIndex = 78
        Me.lab_M1heatingAlarmTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingAlarmTime1_2
        '
        Me.lab_M1heatingAlarmTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingAlarmTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime1_2.Location = New System.Drawing.Point(719, 22)
        Me.lab_M1heatingAlarmTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime1_2.Name = "lab_M1heatingAlarmTime1_2"
        Me.lab_M1heatingAlarmTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingAlarmTime1_2.TabIndex = 77
        Me.lab_M1heatingAlarmTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingAlarmTime6_1
        '
        Me.lab_M1heatingAlarmTime6_1.AutoSize = True
        Me.lab_M1heatingAlarmTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime6_1.Location = New System.Drawing.Point(584, 148)
        Me.lab_M1heatingAlarmTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime6_1.Name = "lab_M1heatingAlarmTime6_1"
        Me.lab_M1heatingAlarmTime6_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1heatingAlarmTime6_1.TabIndex = 76
        Me.lab_M1heatingAlarmTime6_1.Text = "昇溫警報時間6"
        '
        'lab_M1heatingAlarmTime5_1
        '
        Me.lab_M1heatingAlarmTime5_1.AutoSize = True
        Me.lab_M1heatingAlarmTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime5_1.Location = New System.Drawing.Point(584, 122)
        Me.lab_M1heatingAlarmTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime5_1.Name = "lab_M1heatingAlarmTime5_1"
        Me.lab_M1heatingAlarmTime5_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1heatingAlarmTime5_1.TabIndex = 75
        Me.lab_M1heatingAlarmTime5_1.Text = "昇溫警報時間5"
        '
        'lab_M1heatingAlarmTime4_1
        '
        Me.lab_M1heatingAlarmTime4_1.AutoSize = True
        Me.lab_M1heatingAlarmTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime4_1.Location = New System.Drawing.Point(584, 98)
        Me.lab_M1heatingAlarmTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime4_1.Name = "lab_M1heatingAlarmTime4_1"
        Me.lab_M1heatingAlarmTime4_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1heatingAlarmTime4_1.TabIndex = 74
        Me.lab_M1heatingAlarmTime4_1.Text = "昇溫警報時間4"
        '
        'lab_M1heatingAlarmTime3_1
        '
        Me.lab_M1heatingAlarmTime3_1.AutoSize = True
        Me.lab_M1heatingAlarmTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime3_1.Location = New System.Drawing.Point(584, 72)
        Me.lab_M1heatingAlarmTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime3_1.Name = "lab_M1heatingAlarmTime3_1"
        Me.lab_M1heatingAlarmTime3_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1heatingAlarmTime3_1.TabIndex = 73
        Me.lab_M1heatingAlarmTime3_1.Text = "昇溫警報時間3"
        '
        'lab_M1heatingAlarmTime2_1
        '
        Me.lab_M1heatingAlarmTime2_1.AutoSize = True
        Me.lab_M1heatingAlarmTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime2_1.Location = New System.Drawing.Point(584, 48)
        Me.lab_M1heatingAlarmTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime2_1.Name = "lab_M1heatingAlarmTime2_1"
        Me.lab_M1heatingAlarmTime2_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1heatingAlarmTime2_1.TabIndex = 72
        Me.lab_M1heatingAlarmTime2_1.Text = "昇溫警報時間2"
        '
        'lab_M1heatingAlarmTime1_1
        '
        Me.lab_M1heatingAlarmTime1_1.AutoSize = True
        Me.lab_M1heatingAlarmTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingAlarmTime1_1.Location = New System.Drawing.Point(584, 22)
        Me.lab_M1heatingAlarmTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingAlarmTime1_1.Name = "lab_M1heatingAlarmTime1_1"
        Me.lab_M1heatingAlarmTime1_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M1heatingAlarmTime1_1.TabIndex = 71
        Me.lab_M1heatingAlarmTime1_1.Text = "昇溫警報時間1"
        '
        'lab_M1heatingTime6_2
        '
        Me.lab_M1heatingTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime6_2.Location = New System.Drawing.Point(525, 148)
        Me.lab_M1heatingTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime6_2.Name = "lab_M1heatingTime6_2"
        Me.lab_M1heatingTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingTime6_2.TabIndex = 70
        Me.lab_M1heatingTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingTime5_2
        '
        Me.lab_M1heatingTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime5_2.Location = New System.Drawing.Point(525, 122)
        Me.lab_M1heatingTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime5_2.Name = "lab_M1heatingTime5_2"
        Me.lab_M1heatingTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingTime5_2.TabIndex = 69
        Me.lab_M1heatingTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingTime4_2
        '
        Me.lab_M1heatingTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime4_2.Location = New System.Drawing.Point(525, 98)
        Me.lab_M1heatingTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime4_2.Name = "lab_M1heatingTime4_2"
        Me.lab_M1heatingTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingTime4_2.TabIndex = 68
        Me.lab_M1heatingTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingTime3_2
        '
        Me.lab_M1heatingTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime3_2.Location = New System.Drawing.Point(525, 72)
        Me.lab_M1heatingTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime3_2.Name = "lab_M1heatingTime3_2"
        Me.lab_M1heatingTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingTime3_2.TabIndex = 67
        Me.lab_M1heatingTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingTime2_2
        '
        Me.lab_M1heatingTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime2_2.Location = New System.Drawing.Point(525, 48)
        Me.lab_M1heatingTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime2_2.Name = "lab_M1heatingTime2_2"
        Me.lab_M1heatingTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingTime2_2.TabIndex = 66
        Me.lab_M1heatingTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingTime1_2
        '
        Me.lab_M1heatingTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1heatingTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime1_2.Location = New System.Drawing.Point(525, 22)
        Me.lab_M1heatingTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime1_2.Name = "lab_M1heatingTime1_2"
        Me.lab_M1heatingTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1heatingTime1_2.TabIndex = 65
        Me.lab_M1heatingTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1heatingTime6_1
        '
        Me.lab_M1heatingTime6_1.AutoSize = True
        Me.lab_M1heatingTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime6_1.Location = New System.Drawing.Point(431, 148)
        Me.lab_M1heatingTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime6_1.Name = "lab_M1heatingTime6_1"
        Me.lab_M1heatingTime6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1heatingTime6_1.TabIndex = 64
        Me.lab_M1heatingTime6_1.Text = "昇溫時間6"
        '
        'lab_M1heatingTime5_1
        '
        Me.lab_M1heatingTime5_1.AutoSize = True
        Me.lab_M1heatingTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime5_1.Location = New System.Drawing.Point(431, 122)
        Me.lab_M1heatingTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime5_1.Name = "lab_M1heatingTime5_1"
        Me.lab_M1heatingTime5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1heatingTime5_1.TabIndex = 63
        Me.lab_M1heatingTime5_1.Text = "昇溫時間5"
        '
        'lab_M1heatingTime4_1
        '
        Me.lab_M1heatingTime4_1.AutoSize = True
        Me.lab_M1heatingTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime4_1.Location = New System.Drawing.Point(431, 98)
        Me.lab_M1heatingTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime4_1.Name = "lab_M1heatingTime4_1"
        Me.lab_M1heatingTime4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1heatingTime4_1.TabIndex = 62
        Me.lab_M1heatingTime4_1.Text = "昇溫時間4"
        '
        'lab_M1heatingTime3_1
        '
        Me.lab_M1heatingTime3_1.AutoSize = True
        Me.lab_M1heatingTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime3_1.Location = New System.Drawing.Point(431, 72)
        Me.lab_M1heatingTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime3_1.Name = "lab_M1heatingTime3_1"
        Me.lab_M1heatingTime3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1heatingTime3_1.TabIndex = 61
        Me.lab_M1heatingTime3_1.Text = "昇溫時間3"
        '
        'lab_M1heatingTime2_1
        '
        Me.lab_M1heatingTime2_1.AutoSize = True
        Me.lab_M1heatingTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime2_1.Location = New System.Drawing.Point(431, 48)
        Me.lab_M1heatingTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime2_1.Name = "lab_M1heatingTime2_1"
        Me.lab_M1heatingTime2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1heatingTime2_1.TabIndex = 60
        Me.lab_M1heatingTime2_1.Text = "昇溫時間2"
        '
        'lab_M1heatingTime1_1
        '
        Me.lab_M1heatingTime1_1.AutoSize = True
        Me.lab_M1heatingTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1heatingTime1_1.Location = New System.Drawing.Point(431, 22)
        Me.lab_M1heatingTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1heatingTime1_1.Name = "lab_M1heatingTime1_1"
        Me.lab_M1heatingTime1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1heatingTime1_1.TabIndex = 59
        Me.lab_M1heatingTime1_1.Text = "昇溫時間1"
        '
        'lab_M1targetTmp6_2
        '
        Me.lab_M1targetTmp6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1targetTmp6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp6_2.Location = New System.Drawing.Point(372, 148)
        Me.lab_M1targetTmp6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp6_2.Name = "lab_M1targetTmp6_2"
        Me.lab_M1targetTmp6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1targetTmp6_2.TabIndex = 58
        Me.lab_M1targetTmp6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1targetTmp5_2
        '
        Me.lab_M1targetTmp5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1targetTmp5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp5_2.Location = New System.Drawing.Point(372, 122)
        Me.lab_M1targetTmp5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp5_2.Name = "lab_M1targetTmp5_2"
        Me.lab_M1targetTmp5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1targetTmp5_2.TabIndex = 57
        Me.lab_M1targetTmp5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1targetTmp4_2
        '
        Me.lab_M1targetTmp4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1targetTmp4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp4_2.Location = New System.Drawing.Point(372, 98)
        Me.lab_M1targetTmp4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp4_2.Name = "lab_M1targetTmp4_2"
        Me.lab_M1targetTmp4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1targetTmp4_2.TabIndex = 56
        Me.lab_M1targetTmp4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1targetTmp3_2
        '
        Me.lab_M1targetTmp3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1targetTmp3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp3_2.Location = New System.Drawing.Point(372, 72)
        Me.lab_M1targetTmp3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp3_2.Name = "lab_M1targetTmp3_2"
        Me.lab_M1targetTmp3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1targetTmp3_2.TabIndex = 55
        Me.lab_M1targetTmp3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1targetTmp2_2
        '
        Me.lab_M1targetTmp2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1targetTmp2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp2_2.Location = New System.Drawing.Point(372, 48)
        Me.lab_M1targetTmp2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp2_2.Name = "lab_M1targetTmp2_2"
        Me.lab_M1targetTmp2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1targetTmp2_2.TabIndex = 54
        Me.lab_M1targetTmp2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1targetTmp1_2
        '
        Me.lab_M1targetTmp1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M1targetTmp1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp1_2.Location = New System.Drawing.Point(372, 22)
        Me.lab_M1targetTmp1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp1_2.Name = "lab_M1targetTmp1_2"
        Me.lab_M1targetTmp1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M1targetTmp1_2.TabIndex = 53
        Me.lab_M1targetTmp1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M1targetTmp6_1
        '
        Me.lab_M1targetTmp6_1.AutoSize = True
        Me.lab_M1targetTmp6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp6_1.Location = New System.Drawing.Point(277, 148)
        Me.lab_M1targetTmp6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp6_1.Name = "lab_M1targetTmp6_1"
        Me.lab_M1targetTmp6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1targetTmp6_1.TabIndex = 52
        Me.lab_M1targetTmp6_1.Text = "目標溫度6"
        '
        'lab_M1targetTmp5_1
        '
        Me.lab_M1targetTmp5_1.AutoSize = True
        Me.lab_M1targetTmp5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp5_1.Location = New System.Drawing.Point(277, 122)
        Me.lab_M1targetTmp5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp5_1.Name = "lab_M1targetTmp5_1"
        Me.lab_M1targetTmp5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1targetTmp5_1.TabIndex = 51
        Me.lab_M1targetTmp5_1.Text = "目標溫度5"
        '
        'lab_M1targetTmp4_1
        '
        Me.lab_M1targetTmp4_1.AutoSize = True
        Me.lab_M1targetTmp4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp4_1.Location = New System.Drawing.Point(277, 98)
        Me.lab_M1targetTmp4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp4_1.Name = "lab_M1targetTmp4_1"
        Me.lab_M1targetTmp4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1targetTmp4_1.TabIndex = 50
        Me.lab_M1targetTmp4_1.Text = "目標溫度4"
        '
        'lab_M1targetTmp3_1
        '
        Me.lab_M1targetTmp3_1.AutoSize = True
        Me.lab_M1targetTmp3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp3_1.Location = New System.Drawing.Point(277, 72)
        Me.lab_M1targetTmp3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp3_1.Name = "lab_M1targetTmp3_1"
        Me.lab_M1targetTmp3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1targetTmp3_1.TabIndex = 49
        Me.lab_M1targetTmp3_1.Text = "目標溫度3"
        '
        'lab_M1targetTmp2_1
        '
        Me.lab_M1targetTmp2_1.AutoSize = True
        Me.lab_M1targetTmp2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp2_1.Location = New System.Drawing.Point(277, 48)
        Me.lab_M1targetTmp2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp2_1.Name = "lab_M1targetTmp2_1"
        Me.lab_M1targetTmp2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1targetTmp2_1.TabIndex = 48
        Me.lab_M1targetTmp2_1.Text = "目標溫度2"
        '
        'lab_M1targetTmp1_1
        '
        Me.lab_M1targetTmp1_1.AutoSize = True
        Me.lab_M1targetTmp1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1targetTmp1_1.Location = New System.Drawing.Point(277, 22)
        Me.lab_M1targetTmp1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1targetTmp1_1.Name = "lab_M1targetTmp1_1"
        Me.lab_M1targetTmp1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M1targetTmp1_1.TabIndex = 47
        Me.lab_M1targetTmp1_1.Text = "目標溫度1"
        '
        'txt_M1_selectRecipeResult
        '
        Me.txt_M1_selectRecipeResult.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_M1_selectRecipeResult.Font = New System.Drawing.Font("新細明體", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txt_M1_selectRecipeResult.Location = New System.Drawing.Point(292, 268)
        Me.txt_M1_selectRecipeResult.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_selectRecipeResult.Name = "txt_M1_selectRecipeResult"
        Me.txt_M1_selectRecipeResult.ReadOnly = True
        Me.txt_M1_selectRecipeResult.Size = New System.Drawing.Size(824, 36)
        Me.txt_M1_selectRecipeResult.TabIndex = 45
        '
        'txt_M1_工號
        '
        Me.txt_M1_工號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_工號.Location = New System.Drawing.Point(63, 76)
        Me.txt_M1_工號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_工號.Name = "txt_M1_工號"
        Me.txt_M1_工號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M1_工號.TabIndex = 33
        '
        'lab_M1_barcodeOPID
        '
        Me.lab_M1_barcodeOPID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_barcodeOPID.Location = New System.Drawing.Point(4, 78)
        Me.lab_M1_barcodeOPID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_barcodeOPID.Name = "lab_M1_barcodeOPID"
        Me.lab_M1_barcodeOPID.Size = New System.Drawing.Size(47, 28)
        Me.lab_M1_barcodeOPID.TabIndex = 38
        Me.lab_M1_barcodeOPID.Text = "工號ID"
        '
        'txt_M1_barcodeJobNo
        '
        Me.txt_M1_barcodeJobNo.Enabled = False
        Me.txt_M1_barcodeJobNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_barcodeJobNo.Location = New System.Drawing.Point(63, 103)
        Me.txt_M1_barcodeJobNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_barcodeJobNo.Name = "txt_M1_barcodeJobNo"
        Me.txt_M1_barcodeJobNo.Size = New System.Drawing.Size(205, 25)
        Me.txt_M1_barcodeJobNo.TabIndex = 34
        '
        'lab_M1_barcodeJobNo
        '
        Me.lab_M1_barcodeJobNo.AutoSize = True
        Me.lab_M1_barcodeJobNo.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_barcodeJobNo.Location = New System.Drawing.Point(4, 105)
        Me.lab_M1_barcodeJobNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_barcodeJobNo.Name = "lab_M1_barcodeJobNo"
        Me.lab_M1_barcodeJobNo.Size = New System.Drawing.Size(54, 17)
        Me.lab_M1_barcodeJobNo.TabIndex = 35
        Me.lab_M1_barcodeJobNo.Text = "JobNo."
        '
        'txt_M1_批號
        '
        Me.txt_M1_批號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_批號.Location = New System.Drawing.Point(63, 49)
        Me.txt_M1_批號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_批號.Name = "txt_M1_批號"
        Me.txt_M1_批號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M1_批號.TabIndex = 32
        '
        'txt_M1_料號
        '
        Me.txt_M1_料號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M1_料號.Location = New System.Drawing.Point(63, 22)
        Me.txt_M1_料號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M1_料號.Name = "txt_M1_料號"
        Me.txt_M1_料號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M1_料號.TabIndex = 31
        '
        'lab_M1_barcodeLotID
        '
        Me.lab_M1_barcodeLotID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_barcodeLotID.Location = New System.Drawing.Point(4, 51)
        Me.lab_M1_barcodeLotID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_barcodeLotID.Name = "lab_M1_barcodeLotID"
        Me.lab_M1_barcodeLotID.Size = New System.Drawing.Size(49, 32)
        Me.lab_M1_barcodeLotID.TabIndex = 28
        Me.lab_M1_barcodeLotID.Text = "批號Lot"
        '
        'lab_M1_barcodePartNo
        '
        Me.lab_M1_barcodePartNo.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M1_barcodePartNo.Location = New System.Drawing.Point(4, 24)
        Me.lab_M1_barcodePartNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M1_barcodePartNo.Name = "lab_M1_barcodePartNo"
        Me.lab_M1_barcodePartNo.Size = New System.Drawing.Size(49, 35)
        Me.lab_M1_barcodePartNo.TabIndex = 29
        Me.lab_M1_barcodePartNo.Text = "料號Part"
        '
        'btn_M1_EnforcingCheckout
        '
        Me.btn_M1_EnforcingCheckout.ForeColor = System.Drawing.Color.DarkRed
        Me.btn_M1_EnforcingCheckout.Location = New System.Drawing.Point(409, 191)
        Me.btn_M1_EnforcingCheckout.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M1_EnforcingCheckout.Name = "btn_M1_EnforcingCheckout"
        Me.btn_M1_EnforcingCheckout.Size = New System.Drawing.Size(109, 69)
        Me.btn_M1_EnforcingCheckout.TabIndex = 123
        Me.btn_M1_EnforcingCheckout.Text = "Enforcing Checkout"
        Me.btn_M1_EnforcingCheckout.UseVisualStyleBackColor = True
        Me.btn_M1_EnforcingCheckout.Visible = False
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.gb_M2_Recipe)
        Me.TabPage2.Controls.Add(Me.gb_M2_Datamation)
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Margin = New System.Windows.Forms.Padding(4)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(4)
        Me.TabPage2.Size = New System.Drawing.Size(1148, 945)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "TabPage2"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'gb_M2_Recipe
        '
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_Door2DCode)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_Door2DCode)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_CarrierID)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_CarrierID)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_InputPiece)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_InputPiece)
        Me.gb_M2_Recipe.Controls.Add(Me.btn_M2_AddDataToProductionList)
        Me.gb_M2_Recipe.Controls.Add(Me.dv_M2_ProductionList)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_CheckInResult)
        Me.gb_M2_Recipe.Controls.Add(Me.btn_M2_Clean)
        Me.gb_M2_Recipe.Controls.Add(Me.Panel_M2_Auth)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_resultRecipeName)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_lineID)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_lineID)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_procCode)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_procCode)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_machineNo)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_machineNo)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_nowTmpNowSection)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime6_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime5_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime4_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime3_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime2_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime1_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime6_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime5_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime4_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime3_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime2_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticAlarmTime1_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime6_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime5_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime4_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime3_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime2_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime1_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime6_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime5_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime4_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime3_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime2_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2thermostaticTime1_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime6_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime5_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime4_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime3_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime2_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime1_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime6_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime5_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime4_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime3_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime2_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingAlarmTime1_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime6_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime5_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime4_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime3_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime2_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime1_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime6_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime5_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime4_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime3_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime2_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2heatingTime1_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp6_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp5_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp4_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp3_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp2_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp1_2)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp6_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp5_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp4_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp3_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp2_1)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2targetTmp1_1)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_selectRecipeResult)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_工號)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_barcodeOPID)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_barcodeJobNo)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_barcodeJobNo)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_批號)
        Me.gb_M2_Recipe.Controls.Add(Me.txt_M2_料號)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_barcodeLotID)
        Me.gb_M2_Recipe.Controls.Add(Me.lab_M2_barcodePartNo)
        Me.gb_M2_Recipe.Controls.Add(Me.btn_M2_checkOK)
        Me.gb_M2_Recipe.Controls.Add(Me.btn_M2_EnforcingCheckout)
        Me.gb_M2_Recipe.Location = New System.Drawing.Point(8, 4)
        Me.gb_M2_Recipe.Margin = New System.Windows.Forms.Padding(4)
        Me.gb_M2_Recipe.Name = "gb_M2_Recipe"
        Me.gb_M2_Recipe.Padding = New System.Windows.Forms.Padding(4)
        Me.gb_M2_Recipe.Size = New System.Drawing.Size(1128, 578)
        Me.gb_M2_Recipe.TabIndex = 27
        Me.gb_M2_Recipe.TabStop = False
        Me.gb_M2_Recipe.Text = "Recipe"
        '
        'txt_M2_Door2DCode
        '
        Me.txt_M2_Door2DCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_Door2DCode.Location = New System.Drawing.Point(101, 265)
        Me.txt_M2_Door2DCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_Door2DCode.Name = "txt_M2_Door2DCode"
        Me.txt_M2_Door2DCode.Size = New System.Drawing.Size(167, 25)
        Me.txt_M2_Door2DCode.TabIndex = 133
        '
        'lab_M2_Door2DCode
        '
        Me.lab_M2_Door2DCode.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_Door2DCode.Location = New System.Drawing.Point(2, 267)
        Me.lab_M2_Door2DCode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_Door2DCode.Name = "lab_M2_Door2DCode"
        Me.lab_M2_Door2DCode.Size = New System.Drawing.Size(89, 30)
        Me.lab_M2_Door2DCode.TabIndex = 134
        Me.lab_M2_Door2DCode.Text = "爐門條碼Door2D"
        '
        'lab_M2_CarrierID
        '
        Me.lab_M2_CarrierID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_CarrierID.Location = New System.Drawing.Point(4, 132)
        Me.lab_M2_CarrierID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_CarrierID.Name = "lab_M2_CarrierID"
        Me.lab_M2_CarrierID.Size = New System.Drawing.Size(49, 31)
        Me.lab_M2_CarrierID.TabIndex = 132
        Me.lab_M2_CarrierID.Text = "載具Carrier"
        '
        'txt_M2_CarrierID
        '
        Me.txt_M2_CarrierID.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_CarrierID.Location = New System.Drawing.Point(63, 130)
        Me.txt_M2_CarrierID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_CarrierID.Name = "txt_M2_CarrierID"
        Me.txt_M2_CarrierID.Size = New System.Drawing.Size(205, 25)
        Me.txt_M2_CarrierID.TabIndex = 131
        '
        'txt_M2_InputPiece
        '
        Me.txt_M2_InputPiece.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_InputPiece.Location = New System.Drawing.Point(101, 238)
        Me.txt_M2_InputPiece.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_InputPiece.Name = "txt_M2_InputPiece"
        Me.txt_M2_InputPiece.Size = New System.Drawing.Size(167, 25)
        Me.txt_M2_InputPiece.TabIndex = 128
        '
        'lab_M2_InputPiece
        '
        Me.lab_M2_InputPiece.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_InputPiece.Location = New System.Drawing.Point(4, 240)
        Me.lab_M2_InputPiece.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_InputPiece.Name = "lab_M2_InputPiece"
        Me.lab_M2_InputPiece.Size = New System.Drawing.Size(89, 30)
        Me.lab_M2_InputPiece.TabIndex = 127
        Me.lab_M2_InputPiece.Text = "放入數量InputUnits"
        '
        'btn_M2_AddDataToProductionList
        '
        Me.btn_M2_AddDataToProductionList.Location = New System.Drawing.Point(116, 303)
        Me.btn_M2_AddDataToProductionList.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M2_AddDataToProductionList.Name = "btn_M2_AddDataToProductionList"
        Me.btn_M2_AddDataToProductionList.Size = New System.Drawing.Size(153, 50)
        Me.btn_M2_AddDataToProductionList.TabIndex = 126
        Me.btn_M2_AddDataToProductionList.Text = "加入生產列表       Add to Production list"
        Me.btn_M2_AddDataToProductionList.UseVisualStyleBackColor = True
        '
        'dv_M2_ProductionList
        '
        Me.dv_M2_ProductionList.AllowUserToAddRows = False
        Me.dv_M2_ProductionList.AllowUserToDeleteRows = False
        Me.dv_M2_ProductionList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dv_M2_ProductionList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dv_M2_ProductionList.Location = New System.Drawing.Point(7, 390)
        Me.dv_M2_ProductionList.Margin = New System.Windows.Forms.Padding(4)
        Me.dv_M2_ProductionList.Name = "dv_M2_ProductionList"
        Me.dv_M2_ProductionList.ReadOnly = True
        Me.dv_M2_ProductionList.RowHeadersWidth = 51
        Me.dv_M2_ProductionList.RowTemplate.Height = 24
        Me.dv_M2_ProductionList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dv_M2_ProductionList.Size = New System.Drawing.Size(1108, 175)
        Me.dv_M2_ProductionList.TabIndex = 125
        '
        'lab_M2_CheckInResult
        '
        Me.lab_M2_CheckInResult.AutoSize = True
        Me.lab_M2_CheckInResult.Font = New System.Drawing.Font("微軟正黑體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_CheckInResult.ForeColor = System.Drawing.Color.Red
        Me.lab_M2_CheckInResult.Location = New System.Drawing.Point(8, 365)
        Me.lab_M2_CheckInResult.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_CheckInResult.Name = "lab_M2_CheckInResult"
        Me.lab_M2_CheckInResult.Size = New System.Drawing.Size(122, 22)
        Me.lab_M2_CheckInResult.TabIndex = 124
        Me.lab_M2_CheckInResult.Text = "CheckInResult"
        Me.lab_M2_CheckInResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btn_M2_Clean
        '
        Me.btn_M2_Clean.Location = New System.Drawing.Point(8, 303)
        Me.btn_M2_Clean.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M2_Clean.Name = "btn_M2_Clean"
        Me.btn_M2_Clean.Size = New System.Drawing.Size(100, 29)
        Me.btn_M2_Clean.TabIndex = 123
        Me.btn_M2_Clean.Text = "CleanText"
        Me.btn_M2_Clean.UseVisualStyleBackColor = True
        '
        'Panel_M2_Auth
        '
        Me.Panel_M2_Auth.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel_M2_Auth.Controls.Add(Me.lab_M2_PWD)
        Me.Panel_M2_Auth.Controls.Add(Me.lab_M2_UID)
        Me.Panel_M2_Auth.Controls.Add(Me.btn_M2_cmd_Auth)
        Me.Panel_M2_Auth.Controls.Add(Me.btn_M2_cmd_Cancel)
        Me.Panel_M2_Auth.Controls.Add(Me.txt_M2_PWD)
        Me.Panel_M2_Auth.Controls.Add(Me.txt_M2_UID)
        Me.Panel_M2_Auth.Controls.Add(Me.lab_M2_Acme)
        Me.Panel_M2_Auth.Location = New System.Drawing.Point(445, 191)
        Me.Panel_M2_Auth.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel_M2_Auth.Name = "Panel_M2_Auth"
        Me.Panel_M2_Auth.Size = New System.Drawing.Size(349, 178)
        Me.Panel_M2_Auth.TabIndex = 122
        Me.Panel_M2_Auth.Visible = False
        '
        'lab_M2_PWD
        '
        Me.lab_M2_PWD.AutoSize = True
        Me.lab_M2_PWD.Font = New System.Drawing.Font("新細明體", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_PWD.Location = New System.Drawing.Point(20, 86)
        Me.lab_M2_PWD.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_PWD.Name = "lab_M2_PWD"
        Me.lab_M2_PWD.Size = New System.Drawing.Size(98, 24)
        Me.lab_M2_PWD.TabIndex = 6
        Me.lab_M2_PWD.Text = "密碼 PW"
        '
        'lab_M2_UID
        '
        Me.lab_M2_UID.AutoSize = True
        Me.lab_M2_UID.Font = New System.Drawing.Font("新細明體", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_UID.Location = New System.Drawing.Point(20, 51)
        Me.lab_M2_UID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_UID.Name = "lab_M2_UID"
        Me.lab_M2_UID.Size = New System.Drawing.Size(88, 24)
        Me.lab_M2_UID.TabIndex = 5
        Me.lab_M2_UID.Text = "帳號 ID"
        '
        'btn_M2_cmd_Auth
        '
        Me.btn_M2_cmd_Auth.Font = New System.Drawing.Font("新細明體", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_M2_cmd_Auth.Location = New System.Drawing.Point(221, 120)
        Me.btn_M2_cmd_Auth.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M2_cmd_Auth.Name = "btn_M2_cmd_Auth"
        Me.btn_M2_cmd_Auth.Size = New System.Drawing.Size(97, 39)
        Me.btn_M2_cmd_Auth.TabIndex = 4
        Me.btn_M2_cmd_Auth.Text = "OK"
        Me.btn_M2_cmd_Auth.UseVisualStyleBackColor = True
        '
        'btn_M2_cmd_Cancel
        '
        Me.btn_M2_cmd_Cancel.Font = New System.Drawing.Font("新細明體", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_M2_cmd_Cancel.Location = New System.Drawing.Point(109, 121)
        Me.btn_M2_cmd_Cancel.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M2_cmd_Cancel.Name = "btn_M2_cmd_Cancel"
        Me.btn_M2_cmd_Cancel.Size = New System.Drawing.Size(97, 39)
        Me.btn_M2_cmd_Cancel.TabIndex = 3
        Me.btn_M2_cmd_Cancel.Text = "Cancel"
        Me.btn_M2_cmd_Cancel.UseVisualStyleBackColor = True
        '
        'txt_M2_PWD
        '
        Me.txt_M2_PWD.Location = New System.Drawing.Point(125, 82)
        Me.txt_M2_PWD.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_PWD.Name = "txt_M2_PWD"
        Me.txt_M2_PWD.Size = New System.Drawing.Size(192, 25)
        Me.txt_M2_PWD.TabIndex = 2
        Me.txt_M2_PWD.UseSystemPasswordChar = True
        '
        'txt_M2_UID
        '
        Me.txt_M2_UID.Location = New System.Drawing.Point(125, 48)
        Me.txt_M2_UID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_UID.Name = "txt_M2_UID"
        Me.txt_M2_UID.Size = New System.Drawing.Size(192, 25)
        Me.txt_M2_UID.TabIndex = 1
        '
        'lab_M2_Acme
        '
        Me.lab_M2_Acme.BackColor = System.Drawing.SystemColors.Highlight
        Me.lab_M2_Acme.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_Acme.ForeColor = System.Drawing.Color.White
        Me.lab_M2_Acme.Location = New System.Drawing.Point(-3, 0)
        Me.lab_M2_Acme.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_Acme.Name = "lab_M2_Acme"
        Me.lab_M2_Acme.Size = New System.Drawing.Size(351, 31)
        Me.lab_M2_Acme.TabIndex = 0
        Me.lab_M2_Acme.Text = "請輸入愉進 帳號/密碼"
        Me.lab_M2_Acme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lab_M2_resultRecipeName
        '
        Me.lab_M2_resultRecipeName.AutoSize = True
        Me.lab_M2_resultRecipeName.Font = New System.Drawing.Font("新細明體", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_resultRecipeName.Location = New System.Drawing.Point(580, 201)
        Me.lab_M2_resultRecipeName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_resultRecipeName.Name = "lab_M2_resultRecipeName"
        Me.lab_M2_resultRecipeName.Size = New System.Drawing.Size(206, 44)
        Me.lab_M2_resultRecipeName.TabIndex = 121
        Me.lab_M2_resultRecipeName.Text = "配方名稱:"
        '
        'txt_M2_lineID
        '
        Me.txt_M2_lineID.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_lineID.Location = New System.Drawing.Point(63, 211)
        Me.txt_M2_lineID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_lineID.Name = "txt_M2_lineID"
        Me.txt_M2_lineID.ReadOnly = True
        Me.txt_M2_lineID.Size = New System.Drawing.Size(205, 25)
        Me.txt_M2_lineID.TabIndex = 119
        '
        'lab_M2_lineID
        '
        Me.lab_M2_lineID.AutoSize = True
        Me.lab_M2_lineID.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_lineID.Location = New System.Drawing.Point(4, 213)
        Me.lab_M2_lineID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_lineID.Name = "lab_M2_lineID"
        Me.lab_M2_lineID.Size = New System.Drawing.Size(54, 17)
        Me.lab_M2_lineID.TabIndex = 118
        Me.lab_M2_lineID.Text = "LineID"
        '
        'txt_M2_procCode
        '
        Me.txt_M2_procCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_procCode.Location = New System.Drawing.Point(63, 184)
        Me.txt_M2_procCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_procCode.Name = "txt_M2_procCode"
        Me.txt_M2_procCode.ReadOnly = True
        Me.txt_M2_procCode.Size = New System.Drawing.Size(205, 25)
        Me.txt_M2_procCode.TabIndex = 117
        '
        'lab_M2_procCode
        '
        Me.lab_M2_procCode.AutoSize = True
        Me.lab_M2_procCode.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_procCode.Location = New System.Drawing.Point(4, 186)
        Me.lab_M2_procCode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_procCode.Name = "lab_M2_procCode"
        Me.lab_M2_procCode.Size = New System.Drawing.Size(42, 17)
        Me.lab_M2_procCode.TabIndex = 116
        Me.lab_M2_procCode.Text = "站別"
        '
        'txt_M2_machineNo
        '
        Me.txt_M2_machineNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_machineNo.Location = New System.Drawing.Point(101, 157)
        Me.txt_M2_machineNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_machineNo.Name = "txt_M2_machineNo"
        Me.txt_M2_machineNo.ReadOnly = True
        Me.txt_M2_machineNo.Size = New System.Drawing.Size(167, 25)
        Me.txt_M2_machineNo.TabIndex = 115
        '
        'lab_M2_machineNo
        '
        Me.lab_M2_machineNo.AutoSize = True
        Me.lab_M2_machineNo.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_machineNo.Location = New System.Drawing.Point(4, 159)
        Me.lab_M2_machineNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_machineNo.Name = "lab_M2_machineNo"
        Me.lab_M2_machineNo.Size = New System.Drawing.Size(76, 17)
        Me.lab_M2_machineNo.TabIndex = 114
        Me.lab_M2_machineNo.Text = "機台代碼"
        '
        'lab_M2_nowTmpNowSection
        '
        Me.lab_M2_nowTmpNowSection.AutoSize = True
        Me.lab_M2_nowTmpNowSection.Font = New System.Drawing.Font("新細明體", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_nowTmpNowSection.Location = New System.Drawing.Point(287, 332)
        Me.lab_M2_nowTmpNowSection.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_nowTmpNowSection.Name = "lab_M2_nowTmpNowSection"
        Me.lab_M2_nowTmpNowSection.Size = New System.Drawing.Size(445, 30)
        Me.lab_M2_nowTmpNowSection.TabIndex = 108
        Me.lab_M2_nowTmpNowSection.Text = "目前溫度:   目前段數:   使用段數:"
        '
        'lab_M2thermostaticAlarmTime6_2
        '
        Me.lab_M2thermostaticAlarmTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticAlarmTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime6_2.Location = New System.Drawing.Point(1065, 148)
        Me.lab_M2thermostaticAlarmTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime6_2.Name = "lab_M2thermostaticAlarmTime6_2"
        Me.lab_M2thermostaticAlarmTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticAlarmTime6_2.TabIndex = 106
        Me.lab_M2thermostaticAlarmTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticAlarmTime5_2
        '
        Me.lab_M2thermostaticAlarmTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticAlarmTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime5_2.Location = New System.Drawing.Point(1065, 122)
        Me.lab_M2thermostaticAlarmTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime5_2.Name = "lab_M2thermostaticAlarmTime5_2"
        Me.lab_M2thermostaticAlarmTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticAlarmTime5_2.TabIndex = 105
        Me.lab_M2thermostaticAlarmTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticAlarmTime4_2
        '
        Me.lab_M2thermostaticAlarmTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticAlarmTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime4_2.Location = New System.Drawing.Point(1065, 98)
        Me.lab_M2thermostaticAlarmTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime4_2.Name = "lab_M2thermostaticAlarmTime4_2"
        Me.lab_M2thermostaticAlarmTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticAlarmTime4_2.TabIndex = 104
        Me.lab_M2thermostaticAlarmTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticAlarmTime3_2
        '
        Me.lab_M2thermostaticAlarmTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticAlarmTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime3_2.Location = New System.Drawing.Point(1065, 72)
        Me.lab_M2thermostaticAlarmTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime3_2.Name = "lab_M2thermostaticAlarmTime3_2"
        Me.lab_M2thermostaticAlarmTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticAlarmTime3_2.TabIndex = 103
        Me.lab_M2thermostaticAlarmTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticAlarmTime2_2
        '
        Me.lab_M2thermostaticAlarmTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticAlarmTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime2_2.Location = New System.Drawing.Point(1065, 48)
        Me.lab_M2thermostaticAlarmTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime2_2.Name = "lab_M2thermostaticAlarmTime2_2"
        Me.lab_M2thermostaticAlarmTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticAlarmTime2_2.TabIndex = 102
        Me.lab_M2thermostaticAlarmTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticAlarmTime1_2
        '
        Me.lab_M2thermostaticAlarmTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticAlarmTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime1_2.Location = New System.Drawing.Point(1065, 22)
        Me.lab_M2thermostaticAlarmTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime1_2.Name = "lab_M2thermostaticAlarmTime1_2"
        Me.lab_M2thermostaticAlarmTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticAlarmTime1_2.TabIndex = 101
        Me.lab_M2thermostaticAlarmTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticAlarmTime6_1
        '
        Me.lab_M2thermostaticAlarmTime6_1.AutoSize = True
        Me.lab_M2thermostaticAlarmTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime6_1.Location = New System.Drawing.Point(931, 148)
        Me.lab_M2thermostaticAlarmTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime6_1.Name = "lab_M2thermostaticAlarmTime6_1"
        Me.lab_M2thermostaticAlarmTime6_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2thermostaticAlarmTime6_1.TabIndex = 100
        Me.lab_M2thermostaticAlarmTime6_1.Text = "恆溫警報時間6"
        '
        'lab_M2thermostaticAlarmTime5_1
        '
        Me.lab_M2thermostaticAlarmTime5_1.AutoSize = True
        Me.lab_M2thermostaticAlarmTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime5_1.Location = New System.Drawing.Point(931, 122)
        Me.lab_M2thermostaticAlarmTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime5_1.Name = "lab_M2thermostaticAlarmTime5_1"
        Me.lab_M2thermostaticAlarmTime5_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2thermostaticAlarmTime5_1.TabIndex = 99
        Me.lab_M2thermostaticAlarmTime5_1.Text = "恆溫警報時間5"
        '
        'lab_M2thermostaticAlarmTime4_1
        '
        Me.lab_M2thermostaticAlarmTime4_1.AutoSize = True
        Me.lab_M2thermostaticAlarmTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime4_1.Location = New System.Drawing.Point(931, 98)
        Me.lab_M2thermostaticAlarmTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime4_1.Name = "lab_M2thermostaticAlarmTime4_1"
        Me.lab_M2thermostaticAlarmTime4_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2thermostaticAlarmTime4_1.TabIndex = 98
        Me.lab_M2thermostaticAlarmTime4_1.Text = "恆溫警報時間4"
        '
        'lab_M2thermostaticAlarmTime3_1
        '
        Me.lab_M2thermostaticAlarmTime3_1.AutoSize = True
        Me.lab_M2thermostaticAlarmTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime3_1.Location = New System.Drawing.Point(931, 72)
        Me.lab_M2thermostaticAlarmTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime3_1.Name = "lab_M2thermostaticAlarmTime3_1"
        Me.lab_M2thermostaticAlarmTime3_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2thermostaticAlarmTime3_1.TabIndex = 97
        Me.lab_M2thermostaticAlarmTime3_1.Text = "恆溫警報時間3"
        '
        'lab_M2thermostaticAlarmTime2_1
        '
        Me.lab_M2thermostaticAlarmTime2_1.AutoSize = True
        Me.lab_M2thermostaticAlarmTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime2_1.Location = New System.Drawing.Point(931, 48)
        Me.lab_M2thermostaticAlarmTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime2_1.Name = "lab_M2thermostaticAlarmTime2_1"
        Me.lab_M2thermostaticAlarmTime2_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2thermostaticAlarmTime2_1.TabIndex = 96
        Me.lab_M2thermostaticAlarmTime2_1.Text = "恆溫警報時間2"
        '
        'lab_M2thermostaticAlarmTime1_1
        '
        Me.lab_M2thermostaticAlarmTime1_1.AutoSize = True
        Me.lab_M2thermostaticAlarmTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticAlarmTime1_1.Location = New System.Drawing.Point(931, 22)
        Me.lab_M2thermostaticAlarmTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticAlarmTime1_1.Name = "lab_M2thermostaticAlarmTime1_1"
        Me.lab_M2thermostaticAlarmTime1_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2thermostaticAlarmTime1_1.TabIndex = 95
        Me.lab_M2thermostaticAlarmTime1_1.Text = "恆溫警報時間1"
        '
        'lab_M2thermostaticTime6_2
        '
        Me.lab_M2thermostaticTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime6_2.Location = New System.Drawing.Point(872, 148)
        Me.lab_M2thermostaticTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime6_2.Name = "lab_M2thermostaticTime6_2"
        Me.lab_M2thermostaticTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticTime6_2.TabIndex = 94
        Me.lab_M2thermostaticTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticTime5_2
        '
        Me.lab_M2thermostaticTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime5_2.Location = New System.Drawing.Point(872, 122)
        Me.lab_M2thermostaticTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime5_2.Name = "lab_M2thermostaticTime5_2"
        Me.lab_M2thermostaticTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticTime5_2.TabIndex = 93
        Me.lab_M2thermostaticTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticTime4_2
        '
        Me.lab_M2thermostaticTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime4_2.Location = New System.Drawing.Point(872, 98)
        Me.lab_M2thermostaticTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime4_2.Name = "lab_M2thermostaticTime4_2"
        Me.lab_M2thermostaticTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticTime4_2.TabIndex = 92
        Me.lab_M2thermostaticTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticTime3_2
        '
        Me.lab_M2thermostaticTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime3_2.Location = New System.Drawing.Point(872, 72)
        Me.lab_M2thermostaticTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime3_2.Name = "lab_M2thermostaticTime3_2"
        Me.lab_M2thermostaticTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticTime3_2.TabIndex = 91
        Me.lab_M2thermostaticTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticTime2_2
        '
        Me.lab_M2thermostaticTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime2_2.Location = New System.Drawing.Point(872, 48)
        Me.lab_M2thermostaticTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime2_2.Name = "lab_M2thermostaticTime2_2"
        Me.lab_M2thermostaticTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticTime2_2.TabIndex = 90
        Me.lab_M2thermostaticTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticTime1_2
        '
        Me.lab_M2thermostaticTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2thermostaticTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime1_2.Location = New System.Drawing.Point(872, 22)
        Me.lab_M2thermostaticTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime1_2.Name = "lab_M2thermostaticTime1_2"
        Me.lab_M2thermostaticTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2thermostaticTime1_2.TabIndex = 89
        Me.lab_M2thermostaticTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2thermostaticTime6_1
        '
        Me.lab_M2thermostaticTime6_1.AutoSize = True
        Me.lab_M2thermostaticTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime6_1.Location = New System.Drawing.Point(777, 148)
        Me.lab_M2thermostaticTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime6_1.Name = "lab_M2thermostaticTime6_1"
        Me.lab_M2thermostaticTime6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2thermostaticTime6_1.TabIndex = 88
        Me.lab_M2thermostaticTime6_1.Text = "恆溫時間6"
        '
        'lab_M2thermostaticTime5_1
        '
        Me.lab_M2thermostaticTime5_1.AutoSize = True
        Me.lab_M2thermostaticTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime5_1.Location = New System.Drawing.Point(777, 122)
        Me.lab_M2thermostaticTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime5_1.Name = "lab_M2thermostaticTime5_1"
        Me.lab_M2thermostaticTime5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2thermostaticTime5_1.TabIndex = 87
        Me.lab_M2thermostaticTime5_1.Text = "恆溫時間5"
        '
        'lab_M2thermostaticTime4_1
        '
        Me.lab_M2thermostaticTime4_1.AutoSize = True
        Me.lab_M2thermostaticTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime4_1.Location = New System.Drawing.Point(777, 98)
        Me.lab_M2thermostaticTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime4_1.Name = "lab_M2thermostaticTime4_1"
        Me.lab_M2thermostaticTime4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2thermostaticTime4_1.TabIndex = 86
        Me.lab_M2thermostaticTime4_1.Text = "恆溫時間4"
        '
        'lab_M2thermostaticTime3_1
        '
        Me.lab_M2thermostaticTime3_1.AutoSize = True
        Me.lab_M2thermostaticTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime3_1.Location = New System.Drawing.Point(777, 72)
        Me.lab_M2thermostaticTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime3_1.Name = "lab_M2thermostaticTime3_1"
        Me.lab_M2thermostaticTime3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2thermostaticTime3_1.TabIndex = 85
        Me.lab_M2thermostaticTime3_1.Text = "恆溫時間3"
        '
        'lab_M2thermostaticTime2_1
        '
        Me.lab_M2thermostaticTime2_1.AutoSize = True
        Me.lab_M2thermostaticTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime2_1.Location = New System.Drawing.Point(777, 48)
        Me.lab_M2thermostaticTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime2_1.Name = "lab_M2thermostaticTime2_1"
        Me.lab_M2thermostaticTime2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2thermostaticTime2_1.TabIndex = 84
        Me.lab_M2thermostaticTime2_1.Text = "恆溫時間2"
        '
        'lab_M2thermostaticTime1_1
        '
        Me.lab_M2thermostaticTime1_1.AutoSize = True
        Me.lab_M2thermostaticTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2thermostaticTime1_1.Location = New System.Drawing.Point(777, 22)
        Me.lab_M2thermostaticTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2thermostaticTime1_1.Name = "lab_M2thermostaticTime1_1"
        Me.lab_M2thermostaticTime1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2thermostaticTime1_1.TabIndex = 83
        Me.lab_M2thermostaticTime1_1.Text = "恆溫時間1"
        '
        'lab_M2heatingAlarmTime6_2
        '
        Me.lab_M2heatingAlarmTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingAlarmTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime6_2.Location = New System.Drawing.Point(719, 148)
        Me.lab_M2heatingAlarmTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime6_2.Name = "lab_M2heatingAlarmTime6_2"
        Me.lab_M2heatingAlarmTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingAlarmTime6_2.TabIndex = 82
        Me.lab_M2heatingAlarmTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingAlarmTime5_2
        '
        Me.lab_M2heatingAlarmTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingAlarmTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime5_2.Location = New System.Drawing.Point(719, 122)
        Me.lab_M2heatingAlarmTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime5_2.Name = "lab_M2heatingAlarmTime5_2"
        Me.lab_M2heatingAlarmTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingAlarmTime5_2.TabIndex = 81
        Me.lab_M2heatingAlarmTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingAlarmTime4_2
        '
        Me.lab_M2heatingAlarmTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingAlarmTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime4_2.Location = New System.Drawing.Point(719, 98)
        Me.lab_M2heatingAlarmTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime4_2.Name = "lab_M2heatingAlarmTime4_2"
        Me.lab_M2heatingAlarmTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingAlarmTime4_2.TabIndex = 80
        Me.lab_M2heatingAlarmTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingAlarmTime3_2
        '
        Me.lab_M2heatingAlarmTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingAlarmTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime3_2.Location = New System.Drawing.Point(719, 72)
        Me.lab_M2heatingAlarmTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime3_2.Name = "lab_M2heatingAlarmTime3_2"
        Me.lab_M2heatingAlarmTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingAlarmTime3_2.TabIndex = 79
        Me.lab_M2heatingAlarmTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingAlarmTime2_2
        '
        Me.lab_M2heatingAlarmTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingAlarmTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime2_2.Location = New System.Drawing.Point(719, 48)
        Me.lab_M2heatingAlarmTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime2_2.Name = "lab_M2heatingAlarmTime2_2"
        Me.lab_M2heatingAlarmTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingAlarmTime2_2.TabIndex = 78
        Me.lab_M2heatingAlarmTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingAlarmTime1_2
        '
        Me.lab_M2heatingAlarmTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingAlarmTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime1_2.Location = New System.Drawing.Point(719, 22)
        Me.lab_M2heatingAlarmTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime1_2.Name = "lab_M2heatingAlarmTime1_2"
        Me.lab_M2heatingAlarmTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingAlarmTime1_2.TabIndex = 77
        Me.lab_M2heatingAlarmTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingAlarmTime6_1
        '
        Me.lab_M2heatingAlarmTime6_1.AutoSize = True
        Me.lab_M2heatingAlarmTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime6_1.Location = New System.Drawing.Point(584, 148)
        Me.lab_M2heatingAlarmTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime6_1.Name = "lab_M2heatingAlarmTime6_1"
        Me.lab_M2heatingAlarmTime6_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2heatingAlarmTime6_1.TabIndex = 76
        Me.lab_M2heatingAlarmTime6_1.Text = "昇溫警報時間6"
        '
        'lab_M2heatingAlarmTime5_1
        '
        Me.lab_M2heatingAlarmTime5_1.AutoSize = True
        Me.lab_M2heatingAlarmTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime5_1.Location = New System.Drawing.Point(584, 122)
        Me.lab_M2heatingAlarmTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime5_1.Name = "lab_M2heatingAlarmTime5_1"
        Me.lab_M2heatingAlarmTime5_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2heatingAlarmTime5_1.TabIndex = 75
        Me.lab_M2heatingAlarmTime5_1.Text = "昇溫警報時間5"
        '
        'lab_M2heatingAlarmTime4_1
        '
        Me.lab_M2heatingAlarmTime4_1.AutoSize = True
        Me.lab_M2heatingAlarmTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime4_1.Location = New System.Drawing.Point(584, 98)
        Me.lab_M2heatingAlarmTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime4_1.Name = "lab_M2heatingAlarmTime4_1"
        Me.lab_M2heatingAlarmTime4_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2heatingAlarmTime4_1.TabIndex = 74
        Me.lab_M2heatingAlarmTime4_1.Text = "昇溫警報時間4"
        '
        'lab_M2heatingAlarmTime3_1
        '
        Me.lab_M2heatingAlarmTime3_1.AutoSize = True
        Me.lab_M2heatingAlarmTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime3_1.Location = New System.Drawing.Point(584, 72)
        Me.lab_M2heatingAlarmTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime3_1.Name = "lab_M2heatingAlarmTime3_1"
        Me.lab_M2heatingAlarmTime3_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2heatingAlarmTime3_1.TabIndex = 73
        Me.lab_M2heatingAlarmTime3_1.Text = "昇溫警報時間3"
        '
        'lab_M2heatingAlarmTime2_1
        '
        Me.lab_M2heatingAlarmTime2_1.AutoSize = True
        Me.lab_M2heatingAlarmTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime2_1.Location = New System.Drawing.Point(584, 48)
        Me.lab_M2heatingAlarmTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime2_1.Name = "lab_M2heatingAlarmTime2_1"
        Me.lab_M2heatingAlarmTime2_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2heatingAlarmTime2_1.TabIndex = 72
        Me.lab_M2heatingAlarmTime2_1.Text = "昇溫警報時間2"
        '
        'lab_M2heatingAlarmTime1_1
        '
        Me.lab_M2heatingAlarmTime1_1.AutoSize = True
        Me.lab_M2heatingAlarmTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingAlarmTime1_1.Location = New System.Drawing.Point(584, 22)
        Me.lab_M2heatingAlarmTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingAlarmTime1_1.Name = "lab_M2heatingAlarmTime1_1"
        Me.lab_M2heatingAlarmTime1_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M2heatingAlarmTime1_1.TabIndex = 71
        Me.lab_M2heatingAlarmTime1_1.Text = "昇溫警報時間1"
        '
        'lab_M2heatingTime6_2
        '
        Me.lab_M2heatingTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime6_2.Location = New System.Drawing.Point(525, 148)
        Me.lab_M2heatingTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime6_2.Name = "lab_M2heatingTime6_2"
        Me.lab_M2heatingTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingTime6_2.TabIndex = 70
        Me.lab_M2heatingTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingTime5_2
        '
        Me.lab_M2heatingTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime5_2.Location = New System.Drawing.Point(525, 122)
        Me.lab_M2heatingTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime5_2.Name = "lab_M2heatingTime5_2"
        Me.lab_M2heatingTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingTime5_2.TabIndex = 69
        Me.lab_M2heatingTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingTime4_2
        '
        Me.lab_M2heatingTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime4_2.Location = New System.Drawing.Point(525, 98)
        Me.lab_M2heatingTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime4_2.Name = "lab_M2heatingTime4_2"
        Me.lab_M2heatingTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingTime4_2.TabIndex = 68
        Me.lab_M2heatingTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingTime3_2
        '
        Me.lab_M2heatingTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime3_2.Location = New System.Drawing.Point(525, 72)
        Me.lab_M2heatingTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime3_2.Name = "lab_M2heatingTime3_2"
        Me.lab_M2heatingTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingTime3_2.TabIndex = 67
        Me.lab_M2heatingTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingTime2_2
        '
        Me.lab_M2heatingTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime2_2.Location = New System.Drawing.Point(525, 48)
        Me.lab_M2heatingTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime2_2.Name = "lab_M2heatingTime2_2"
        Me.lab_M2heatingTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingTime2_2.TabIndex = 66
        Me.lab_M2heatingTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingTime1_2
        '
        Me.lab_M2heatingTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2heatingTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime1_2.Location = New System.Drawing.Point(525, 22)
        Me.lab_M2heatingTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime1_2.Name = "lab_M2heatingTime1_2"
        Me.lab_M2heatingTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2heatingTime1_2.TabIndex = 65
        Me.lab_M2heatingTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2heatingTime6_1
        '
        Me.lab_M2heatingTime6_1.AutoSize = True
        Me.lab_M2heatingTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime6_1.Location = New System.Drawing.Point(431, 148)
        Me.lab_M2heatingTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime6_1.Name = "lab_M2heatingTime6_1"
        Me.lab_M2heatingTime6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2heatingTime6_1.TabIndex = 64
        Me.lab_M2heatingTime6_1.Text = "昇溫時間6"
        '
        'lab_M2heatingTime5_1
        '
        Me.lab_M2heatingTime5_1.AutoSize = True
        Me.lab_M2heatingTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime5_1.Location = New System.Drawing.Point(431, 122)
        Me.lab_M2heatingTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime5_1.Name = "lab_M2heatingTime5_1"
        Me.lab_M2heatingTime5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2heatingTime5_1.TabIndex = 63
        Me.lab_M2heatingTime5_1.Text = "昇溫時間5"
        '
        'lab_M2heatingTime4_1
        '
        Me.lab_M2heatingTime4_1.AutoSize = True
        Me.lab_M2heatingTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime4_1.Location = New System.Drawing.Point(431, 98)
        Me.lab_M2heatingTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime4_1.Name = "lab_M2heatingTime4_1"
        Me.lab_M2heatingTime4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2heatingTime4_1.TabIndex = 62
        Me.lab_M2heatingTime4_1.Text = "昇溫時間4"
        '
        'lab_M2heatingTime3_1
        '
        Me.lab_M2heatingTime3_1.AutoSize = True
        Me.lab_M2heatingTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime3_1.Location = New System.Drawing.Point(431, 72)
        Me.lab_M2heatingTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime3_1.Name = "lab_M2heatingTime3_1"
        Me.lab_M2heatingTime3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2heatingTime3_1.TabIndex = 61
        Me.lab_M2heatingTime3_1.Text = "昇溫時間3"
        '
        'lab_M2heatingTime2_1
        '
        Me.lab_M2heatingTime2_1.AutoSize = True
        Me.lab_M2heatingTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime2_1.Location = New System.Drawing.Point(431, 48)
        Me.lab_M2heatingTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime2_1.Name = "lab_M2heatingTime2_1"
        Me.lab_M2heatingTime2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2heatingTime2_1.TabIndex = 60
        Me.lab_M2heatingTime2_1.Text = "昇溫時間2"
        '
        'lab_M2heatingTime1_1
        '
        Me.lab_M2heatingTime1_1.AutoSize = True
        Me.lab_M2heatingTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2heatingTime1_1.Location = New System.Drawing.Point(431, 22)
        Me.lab_M2heatingTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2heatingTime1_1.Name = "lab_M2heatingTime1_1"
        Me.lab_M2heatingTime1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2heatingTime1_1.TabIndex = 59
        Me.lab_M2heatingTime1_1.Text = "昇溫時間1"
        '
        'lab_M2targetTmp6_2
        '
        Me.lab_M2targetTmp6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2targetTmp6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp6_2.Location = New System.Drawing.Point(372, 148)
        Me.lab_M2targetTmp6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp6_2.Name = "lab_M2targetTmp6_2"
        Me.lab_M2targetTmp6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2targetTmp6_2.TabIndex = 58
        Me.lab_M2targetTmp6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2targetTmp5_2
        '
        Me.lab_M2targetTmp5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2targetTmp5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp5_2.Location = New System.Drawing.Point(372, 122)
        Me.lab_M2targetTmp5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp5_2.Name = "lab_M2targetTmp5_2"
        Me.lab_M2targetTmp5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2targetTmp5_2.TabIndex = 57
        Me.lab_M2targetTmp5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2targetTmp4_2
        '
        Me.lab_M2targetTmp4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2targetTmp4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp4_2.Location = New System.Drawing.Point(372, 98)
        Me.lab_M2targetTmp4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp4_2.Name = "lab_M2targetTmp4_2"
        Me.lab_M2targetTmp4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2targetTmp4_2.TabIndex = 56
        Me.lab_M2targetTmp4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2targetTmp3_2
        '
        Me.lab_M2targetTmp3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2targetTmp3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp3_2.Location = New System.Drawing.Point(372, 72)
        Me.lab_M2targetTmp3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp3_2.Name = "lab_M2targetTmp3_2"
        Me.lab_M2targetTmp3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2targetTmp3_2.TabIndex = 55
        Me.lab_M2targetTmp3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2targetTmp2_2
        '
        Me.lab_M2targetTmp2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2targetTmp2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp2_2.Location = New System.Drawing.Point(372, 48)
        Me.lab_M2targetTmp2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp2_2.Name = "lab_M2targetTmp2_2"
        Me.lab_M2targetTmp2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2targetTmp2_2.TabIndex = 54
        Me.lab_M2targetTmp2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2targetTmp1_2
        '
        Me.lab_M2targetTmp1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M2targetTmp1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp1_2.Location = New System.Drawing.Point(372, 22)
        Me.lab_M2targetTmp1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp1_2.Name = "lab_M2targetTmp1_2"
        Me.lab_M2targetTmp1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M2targetTmp1_2.TabIndex = 53
        Me.lab_M2targetTmp1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M2targetTmp6_1
        '
        Me.lab_M2targetTmp6_1.AutoSize = True
        Me.lab_M2targetTmp6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp6_1.Location = New System.Drawing.Point(277, 148)
        Me.lab_M2targetTmp6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp6_1.Name = "lab_M2targetTmp6_1"
        Me.lab_M2targetTmp6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2targetTmp6_1.TabIndex = 52
        Me.lab_M2targetTmp6_1.Text = "目標溫度6"
        '
        'lab_M2targetTmp5_1
        '
        Me.lab_M2targetTmp5_1.AutoSize = True
        Me.lab_M2targetTmp5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp5_1.Location = New System.Drawing.Point(277, 122)
        Me.lab_M2targetTmp5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp5_1.Name = "lab_M2targetTmp5_1"
        Me.lab_M2targetTmp5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2targetTmp5_1.TabIndex = 51
        Me.lab_M2targetTmp5_1.Text = "目標溫度5"
        '
        'lab_M2targetTmp4_1
        '
        Me.lab_M2targetTmp4_1.AutoSize = True
        Me.lab_M2targetTmp4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp4_1.Location = New System.Drawing.Point(277, 98)
        Me.lab_M2targetTmp4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp4_1.Name = "lab_M2targetTmp4_1"
        Me.lab_M2targetTmp4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2targetTmp4_1.TabIndex = 50
        Me.lab_M2targetTmp4_1.Text = "目標溫度4"
        '
        'lab_M2targetTmp3_1
        '
        Me.lab_M2targetTmp3_1.AutoSize = True
        Me.lab_M2targetTmp3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp3_1.Location = New System.Drawing.Point(277, 72)
        Me.lab_M2targetTmp3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp3_1.Name = "lab_M2targetTmp3_1"
        Me.lab_M2targetTmp3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2targetTmp3_1.TabIndex = 49
        Me.lab_M2targetTmp3_1.Text = "目標溫度3"
        '
        'lab_M2targetTmp2_1
        '
        Me.lab_M2targetTmp2_1.AutoSize = True
        Me.lab_M2targetTmp2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp2_1.Location = New System.Drawing.Point(277, 48)
        Me.lab_M2targetTmp2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp2_1.Name = "lab_M2targetTmp2_1"
        Me.lab_M2targetTmp2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2targetTmp2_1.TabIndex = 48
        Me.lab_M2targetTmp2_1.Text = "目標溫度2"
        '
        'lab_M2targetTmp1_1
        '
        Me.lab_M2targetTmp1_1.AutoSize = True
        Me.lab_M2targetTmp1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2targetTmp1_1.Location = New System.Drawing.Point(277, 22)
        Me.lab_M2targetTmp1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2targetTmp1_1.Name = "lab_M2targetTmp1_1"
        Me.lab_M2targetTmp1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M2targetTmp1_1.TabIndex = 47
        Me.lab_M2targetTmp1_1.Text = "目標溫度1"
        '
        'txt_M2_selectRecipeResult
        '
        Me.txt_M2_selectRecipeResult.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_M2_selectRecipeResult.Font = New System.Drawing.Font("新細明體", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txt_M2_selectRecipeResult.Location = New System.Drawing.Point(292, 268)
        Me.txt_M2_selectRecipeResult.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_selectRecipeResult.Name = "txt_M2_selectRecipeResult"
        Me.txt_M2_selectRecipeResult.ReadOnly = True
        Me.txt_M2_selectRecipeResult.Size = New System.Drawing.Size(824, 36)
        Me.txt_M2_selectRecipeResult.TabIndex = 45
        '
        'txt_M2_工號
        '
        Me.txt_M2_工號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_工號.Location = New System.Drawing.Point(63, 76)
        Me.txt_M2_工號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_工號.Name = "txt_M2_工號"
        Me.txt_M2_工號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M2_工號.TabIndex = 33
        '
        'lab_M2_barcodeOPID
        '
        Me.lab_M2_barcodeOPID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_barcodeOPID.Location = New System.Drawing.Point(4, 78)
        Me.lab_M2_barcodeOPID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_barcodeOPID.Name = "lab_M2_barcodeOPID"
        Me.lab_M2_barcodeOPID.Size = New System.Drawing.Size(37, 30)
        Me.lab_M2_barcodeOPID.TabIndex = 38
        Me.lab_M2_barcodeOPID.Text = "工號ID"
        '
        'txt_M2_barcodeJobNo
        '
        Me.txt_M2_barcodeJobNo.Enabled = False
        Me.txt_M2_barcodeJobNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_barcodeJobNo.Location = New System.Drawing.Point(63, 103)
        Me.txt_M2_barcodeJobNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_barcodeJobNo.Name = "txt_M2_barcodeJobNo"
        Me.txt_M2_barcodeJobNo.Size = New System.Drawing.Size(205, 25)
        Me.txt_M2_barcodeJobNo.TabIndex = 34
        '
        'lab_M2_barcodeJobNo
        '
        Me.lab_M2_barcodeJobNo.AutoSize = True
        Me.lab_M2_barcodeJobNo.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_barcodeJobNo.Location = New System.Drawing.Point(4, 105)
        Me.lab_M2_barcodeJobNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_barcodeJobNo.Name = "lab_M2_barcodeJobNo"
        Me.lab_M2_barcodeJobNo.Size = New System.Drawing.Size(60, 19)
        Me.lab_M2_barcodeJobNo.TabIndex = 35
        Me.lab_M2_barcodeJobNo.Text = "JobNo."
        '
        'txt_M2_批號
        '
        Me.txt_M2_批號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_批號.Location = New System.Drawing.Point(63, 49)
        Me.txt_M2_批號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_批號.Name = "txt_M2_批號"
        Me.txt_M2_批號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M2_批號.TabIndex = 32
        '
        'txt_M2_料號
        '
        Me.txt_M2_料號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_料號.Location = New System.Drawing.Point(63, 22)
        Me.txt_M2_料號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_料號.Name = "txt_M2_料號"
        Me.txt_M2_料號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M2_料號.TabIndex = 31
        '
        'lab_M2_barcodeLotID
        '
        Me.lab_M2_barcodeLotID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_barcodeLotID.Location = New System.Drawing.Point(4, 51)
        Me.lab_M2_barcodeLotID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_barcodeLotID.Name = "lab_M2_barcodeLotID"
        Me.lab_M2_barcodeLotID.Size = New System.Drawing.Size(49, 32)
        Me.lab_M2_barcodeLotID.TabIndex = 28
        Me.lab_M2_barcodeLotID.Text = "批號Lot"
        '
        'lab_M2_barcodePartNo
        '
        Me.lab_M2_barcodePartNo.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_barcodePartNo.Location = New System.Drawing.Point(4, 24)
        Me.lab_M2_barcodePartNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_barcodePartNo.Name = "lab_M2_barcodePartNo"
        Me.lab_M2_barcodePartNo.Size = New System.Drawing.Size(49, 35)
        Me.lab_M2_barcodePartNo.TabIndex = 29
        Me.lab_M2_barcodePartNo.Text = "料號Part"
        '
        'btn_M2_checkOK
        '
        Me.btn_M2_checkOK.Location = New System.Drawing.Point(292, 191)
        Me.btn_M2_checkOK.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M2_checkOK.Name = "btn_M2_checkOK"
        Me.btn_M2_checkOK.Size = New System.Drawing.Size(109, 69)
        Me.btn_M2_checkOK.TabIndex = 19
        Me.btn_M2_checkOK.Text = "MES 過帳"
        Me.btn_M2_checkOK.UseVisualStyleBackColor = True
        '
        'btn_M2_EnforcingCheckout
        '
        Me.btn_M2_EnforcingCheckout.ForeColor = System.Drawing.Color.DarkRed
        Me.btn_M2_EnforcingCheckout.Location = New System.Drawing.Point(409, 191)
        Me.btn_M2_EnforcingCheckout.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M2_EnforcingCheckout.Name = "btn_M2_EnforcingCheckout"
        Me.btn_M2_EnforcingCheckout.Size = New System.Drawing.Size(109, 69)
        Me.btn_M2_EnforcingCheckout.TabIndex = 129
        Me.btn_M2_EnforcingCheckout.Text = "Enforcing Checkout"
        Me.btn_M2_EnforcingCheckout.UseVisualStyleBackColor = True
        Me.btn_M2_EnforcingCheckout.Visible = False
        '
        'gb_M2_Datamation
        '
        Me.gb_M2_Datamation.Controls.Add(Me.gv_M2_showEvent)
        Me.gb_M2_Datamation.Controls.Add(Me.gv_M2_showData)
        Me.gb_M2_Datamation.Controls.Add(Me.btn_M2_Disconnect)
        Me.gb_M2_Datamation.Controls.Add(Me.txt_M2_dataPath)
        Me.gb_M2_Datamation.Controls.Add(Me.btn_M2_selectPath)
        Me.gb_M2_Datamation.Controls.Add(Me.txt_M2_scanSec)
        Me.gb_M2_Datamation.Controls.Add(Me.lab_M2_scanSec)
        Me.gb_M2_Datamation.Controls.Add(Me.btn_M2_Connect)
        Me.gb_M2_Datamation.Controls.Add(Me.Combo_M2_StationNo)
        Me.gb_M2_Datamation.Controls.Add(Me.lab_M2_plcStationNo)
        Me.gb_M2_Datamation.Location = New System.Drawing.Point(8, 589)
        Me.gb_M2_Datamation.Margin = New System.Windows.Forms.Padding(4)
        Me.gb_M2_Datamation.Name = "gb_M2_Datamation"
        Me.gb_M2_Datamation.Padding = New System.Windows.Forms.Padding(4)
        Me.gb_M2_Datamation.Size = New System.Drawing.Size(1128, 274)
        Me.gb_M2_Datamation.TabIndex = 26
        Me.gb_M2_Datamation.TabStop = False
        Me.gb_M2_Datamation.Text = "Datamation"
        '
        'gv_M2_showEvent
        '
        Me.gv_M2_showEvent.AllowUserToAddRows = False
        Me.gv_M2_showEvent.AllowUserToDeleteRows = False
        Me.gv_M2_showEvent.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gv_M2_showEvent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.gv_M2_showEvent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gv_M2_showEvent.Location = New System.Drawing.Point(515, 26)
        Me.gv_M2_showEvent.Margin = New System.Windows.Forms.Padding(4)
        Me.gv_M2_showEvent.Name = "gv_M2_showEvent"
        Me.gv_M2_showEvent.ReadOnly = True
        Me.gv_M2_showEvent.RowHeadersWidth = 51
        Me.gv_M2_showEvent.RowTemplate.Height = 24
        Me.gv_M2_showEvent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gv_M2_showEvent.Size = New System.Drawing.Size(601, 151)
        Me.gv_M2_showEvent.TabIndex = 21
        '
        'gv_M2_showData
        '
        Me.gv_M2_showData.AllowUserToAddRows = False
        Me.gv_M2_showData.AllowUserToDeleteRows = False
        Me.gv_M2_showData.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gv_M2_showData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.gv_M2_showData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gv_M2_showData.Location = New System.Drawing.Point(7, 26)
        Me.gv_M2_showData.Margin = New System.Windows.Forms.Padding(4)
        Me.gv_M2_showData.Name = "gv_M2_showData"
        Me.gv_M2_showData.ReadOnly = True
        Me.gv_M2_showData.RowHeadersWidth = 51
        Me.gv_M2_showData.RowTemplate.Height = 24
        Me.gv_M2_showData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gv_M2_showData.Size = New System.Drawing.Size(500, 235)
        Me.gv_M2_showData.TabIndex = 19
        '
        'btn_M2_Disconnect
        '
        Me.btn_M2_Disconnect.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M2_Disconnect.Enabled = False
        Me.btn_M2_Disconnect.Location = New System.Drawing.Point(1007, 185)
        Me.btn_M2_Disconnect.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M2_Disconnect.Name = "btn_M2_Disconnect"
        Me.btn_M2_Disconnect.Size = New System.Drawing.Size(109, 75)
        Me.btn_M2_Disconnect.TabIndex = 13
        Me.btn_M2_Disconnect.Text = "Disconnect"
        Me.btn_M2_Disconnect.UseVisualStyleBackColor = True
        '
        'txt_M2_dataPath
        '
        Me.txt_M2_dataPath.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_M2_dataPath.Location = New System.Drawing.Point(525, 234)
        Me.txt_M2_dataPath.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_dataPath.Name = "txt_M2_dataPath"
        Me.txt_M2_dataPath.Size = New System.Drawing.Size(259, 25)
        Me.txt_M2_dataPath.TabIndex = 11
        '
        'btn_M2_selectPath
        '
        Me.btn_M2_selectPath.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M2_selectPath.Location = New System.Drawing.Point(793, 231)
        Me.btn_M2_selectPath.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M2_selectPath.Name = "btn_M2_selectPath"
        Me.btn_M2_selectPath.Size = New System.Drawing.Size(88, 29)
        Me.btn_M2_selectPath.TabIndex = 12
        Me.btn_M2_selectPath.Text = "選擇路徑"
        Me.btn_M2_selectPath.UseVisualStyleBackColor = True
        '
        'txt_M2_scanSec
        '
        Me.txt_M2_scanSec.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_M2_scanSec.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M2_scanSec.Location = New System.Drawing.Point(637, 196)
        Me.txt_M2_scanSec.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M2_scanSec.Name = "txt_M2_scanSec"
        Me.txt_M2_scanSec.Size = New System.Drawing.Size(37, 25)
        Me.txt_M2_scanSec.TabIndex = 14
        '
        'lab_M2_scanSec
        '
        Me.lab_M2_scanSec.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lab_M2_scanSec.AutoSize = True
        Me.lab_M2_scanSec.Font = New System.Drawing.Font("新細明體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_scanSec.Location = New System.Drawing.Point(521, 200)
        Me.lab_M2_scanSec.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_scanSec.Name = "lab_M2_scanSec"
        Me.lab_M2_scanSec.Size = New System.Drawing.Size(120, 17)
        Me.lab_M2_scanSec.TabIndex = 15
        Me.lab_M2_scanSec.Text = "寫入間隔(秒)："
        '
        'btn_M2_Connect
        '
        Me.btn_M2_Connect.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M2_Connect.Location = New System.Drawing.Point(889, 185)
        Me.btn_M2_Connect.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M2_Connect.Name = "btn_M2_Connect"
        Me.btn_M2_Connect.Size = New System.Drawing.Size(109, 75)
        Me.btn_M2_Connect.TabIndex = 16
        Me.btn_M2_Connect.Text = "Connect"
        Me.btn_M2_Connect.UseVisualStyleBackColor = True
        '
        'Combo_M2_StationNo
        '
        Me.Combo_M2_StationNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Combo_M2_StationNo.FormattingEnabled = True
        Me.Combo_M2_StationNo.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8"})
        Me.Combo_M2_StationNo.Location = New System.Drawing.Point(823, 196)
        Me.Combo_M2_StationNo.Margin = New System.Windows.Forms.Padding(4)
        Me.Combo_M2_StationNo.Name = "Combo_M2_StationNo"
        Me.Combo_M2_StationNo.Size = New System.Drawing.Size(57, 23)
        Me.Combo_M2_StationNo.TabIndex = 18
        '
        'lab_M2_plcStationNo
        '
        Me.lab_M2_plcStationNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lab_M2_plcStationNo.AutoSize = True
        Me.lab_M2_plcStationNo.Font = New System.Drawing.Font("新細明體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M2_plcStationNo.Location = New System.Drawing.Point(696, 200)
        Me.lab_M2_plcStationNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M2_plcStationNo.Name = "lab_M2_plcStationNo"
        Me.lab_M2_plcStationNo.Size = New System.Drawing.Size(131, 17)
        Me.lab_M2_plcStationNo.TabIndex = 17
        Me.lab_M2_plcStationNo.Text = "PLC Station No.："
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.gb_M3_Datamation)
        Me.TabPage3.Controls.Add(Me.gb_M3_Recipe)
        Me.TabPage3.Location = New System.Drawing.Point(4, 25)
        Me.TabPage3.Margin = New System.Windows.Forms.Padding(4)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(4)
        Me.TabPage3.Size = New System.Drawing.Size(1148, 945)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "TabPage3"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'gb_M3_Datamation
        '
        Me.gb_M3_Datamation.Controls.Add(Me.gv_M3_showEvent)
        Me.gb_M3_Datamation.Controls.Add(Me.gv_M3_showData)
        Me.gb_M3_Datamation.Controls.Add(Me.btn_M3_Disconnect)
        Me.gb_M3_Datamation.Controls.Add(Me.txt_M3_dataPath)
        Me.gb_M3_Datamation.Controls.Add(Me.btn_M3_selectPath)
        Me.gb_M3_Datamation.Controls.Add(Me.txt_M3_scanSec)
        Me.gb_M3_Datamation.Controls.Add(Me.lab_M3_scanSec)
        Me.gb_M3_Datamation.Controls.Add(Me.btn_M3_Connect)
        Me.gb_M3_Datamation.Controls.Add(Me.Combo_M3_StationNo)
        Me.gb_M3_Datamation.Controls.Add(Me.lab_M3_plcStationNo)
        Me.gb_M3_Datamation.Location = New System.Drawing.Point(8, 589)
        Me.gb_M3_Datamation.Margin = New System.Windows.Forms.Padding(4)
        Me.gb_M3_Datamation.Name = "gb_M3_Datamation"
        Me.gb_M3_Datamation.Padding = New System.Windows.Forms.Padding(4)
        Me.gb_M3_Datamation.Size = New System.Drawing.Size(1128, 274)
        Me.gb_M3_Datamation.TabIndex = 26
        Me.gb_M3_Datamation.TabStop = False
        Me.gb_M3_Datamation.Text = "Datamation"
        '
        'gv_M3_showEvent
        '
        Me.gv_M3_showEvent.AllowUserToAddRows = False
        Me.gv_M3_showEvent.AllowUserToDeleteRows = False
        Me.gv_M3_showEvent.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gv_M3_showEvent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.gv_M3_showEvent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gv_M3_showEvent.Location = New System.Drawing.Point(515, 26)
        Me.gv_M3_showEvent.Margin = New System.Windows.Forms.Padding(4)
        Me.gv_M3_showEvent.Name = "gv_M3_showEvent"
        Me.gv_M3_showEvent.ReadOnly = True
        Me.gv_M3_showEvent.RowHeadersWidth = 51
        Me.gv_M3_showEvent.RowTemplate.Height = 24
        Me.gv_M3_showEvent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gv_M3_showEvent.Size = New System.Drawing.Size(601, 151)
        Me.gv_M3_showEvent.TabIndex = 21
        '
        'gv_M3_showData
        '
        Me.gv_M3_showData.AllowUserToAddRows = False
        Me.gv_M3_showData.AllowUserToDeleteRows = False
        Me.gv_M3_showData.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gv_M3_showData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.gv_M3_showData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gv_M3_showData.Location = New System.Drawing.Point(7, 26)
        Me.gv_M3_showData.Margin = New System.Windows.Forms.Padding(4)
        Me.gv_M3_showData.Name = "gv_M3_showData"
        Me.gv_M3_showData.ReadOnly = True
        Me.gv_M3_showData.RowHeadersWidth = 51
        Me.gv_M3_showData.RowTemplate.Height = 24
        Me.gv_M3_showData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gv_M3_showData.Size = New System.Drawing.Size(500, 235)
        Me.gv_M3_showData.TabIndex = 19
        '
        'btn_M3_Disconnect
        '
        Me.btn_M3_Disconnect.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M3_Disconnect.Enabled = False
        Me.btn_M3_Disconnect.Location = New System.Drawing.Point(1007, 185)
        Me.btn_M3_Disconnect.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M3_Disconnect.Name = "btn_M3_Disconnect"
        Me.btn_M3_Disconnect.Size = New System.Drawing.Size(109, 75)
        Me.btn_M3_Disconnect.TabIndex = 13
        Me.btn_M3_Disconnect.Text = "Disconnect"
        Me.btn_M3_Disconnect.UseVisualStyleBackColor = True
        '
        'txt_M3_dataPath
        '
        Me.txt_M3_dataPath.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_M3_dataPath.Location = New System.Drawing.Point(525, 234)
        Me.txt_M3_dataPath.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_dataPath.Name = "txt_M3_dataPath"
        Me.txt_M3_dataPath.Size = New System.Drawing.Size(259, 25)
        Me.txt_M3_dataPath.TabIndex = 11
        '
        'btn_M3_selectPath
        '
        Me.btn_M3_selectPath.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M3_selectPath.Location = New System.Drawing.Point(793, 231)
        Me.btn_M3_selectPath.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M3_selectPath.Name = "btn_M3_selectPath"
        Me.btn_M3_selectPath.Size = New System.Drawing.Size(88, 29)
        Me.btn_M3_selectPath.TabIndex = 12
        Me.btn_M3_selectPath.Text = "選擇路徑"
        Me.btn_M3_selectPath.UseVisualStyleBackColor = True
        '
        'txt_M3_scanSec
        '
        Me.txt_M3_scanSec.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_M3_scanSec.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_scanSec.Location = New System.Drawing.Point(637, 196)
        Me.txt_M3_scanSec.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_scanSec.Name = "txt_M3_scanSec"
        Me.txt_M3_scanSec.Size = New System.Drawing.Size(37, 25)
        Me.txt_M3_scanSec.TabIndex = 14
        '
        'lab_M3_scanSec
        '
        Me.lab_M3_scanSec.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lab_M3_scanSec.AutoSize = True
        Me.lab_M3_scanSec.Font = New System.Drawing.Font("新細明體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_scanSec.Location = New System.Drawing.Point(521, 200)
        Me.lab_M3_scanSec.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_scanSec.Name = "lab_M3_scanSec"
        Me.lab_M3_scanSec.Size = New System.Drawing.Size(120, 17)
        Me.lab_M3_scanSec.TabIndex = 15
        Me.lab_M3_scanSec.Text = "寫入間隔(秒)："
        '
        'btn_M3_Connect
        '
        Me.btn_M3_Connect.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M3_Connect.Location = New System.Drawing.Point(889, 185)
        Me.btn_M3_Connect.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M3_Connect.Name = "btn_M3_Connect"
        Me.btn_M3_Connect.Size = New System.Drawing.Size(109, 75)
        Me.btn_M3_Connect.TabIndex = 16
        Me.btn_M3_Connect.Text = "Connect"
        Me.btn_M3_Connect.UseVisualStyleBackColor = True
        '
        'Combo_M3_StationNo
        '
        Me.Combo_M3_StationNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Combo_M3_StationNo.FormattingEnabled = True
        Me.Combo_M3_StationNo.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8"})
        Me.Combo_M3_StationNo.Location = New System.Drawing.Point(823, 196)
        Me.Combo_M3_StationNo.Margin = New System.Windows.Forms.Padding(4)
        Me.Combo_M3_StationNo.Name = "Combo_M3_StationNo"
        Me.Combo_M3_StationNo.Size = New System.Drawing.Size(57, 23)
        Me.Combo_M3_StationNo.TabIndex = 18
        '
        'lab_M3_plcStationNo
        '
        Me.lab_M3_plcStationNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lab_M3_plcStationNo.AutoSize = True
        Me.lab_M3_plcStationNo.Font = New System.Drawing.Font("新細明體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_plcStationNo.Location = New System.Drawing.Point(696, 200)
        Me.lab_M3_plcStationNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_plcStationNo.Name = "lab_M3_plcStationNo"
        Me.lab_M3_plcStationNo.Size = New System.Drawing.Size(131, 17)
        Me.lab_M3_plcStationNo.TabIndex = 17
        Me.lab_M3_plcStationNo.Text = "PLC Station No.："
        '
        'gb_M3_Recipe
        '
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_Door2DCode)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_Door2DCode)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_CarrierID)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_CarrierID)
        Me.gb_M3_Recipe.Controls.Add(Me.btn_M3_AddDataToProductionList)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_InputPiece)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_InputPiece)
        Me.gb_M3_Recipe.Controls.Add(Me.dv_M3_ProductionList)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_CheckInResult)
        Me.gb_M3_Recipe.Controls.Add(Me.btn_M3_Clean)
        Me.gb_M3_Recipe.Controls.Add(Me.Panel_M3_Auth)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_resultRecipeName)
        Me.gb_M3_Recipe.Controls.Add(Me.btn_M3_checkOK)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_lineID)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_lineID)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_procCode)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_procCode)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_machineNo)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_machineNo)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_nowTmpNowSection)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime6_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime5_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime4_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime3_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime2_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime1_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime6_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime5_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime4_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime3_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime2_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticAlarmTime1_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime6_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime5_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime4_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime3_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime2_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime1_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime6_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime5_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime4_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime3_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime2_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3thermostaticTime1_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime6_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime5_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime4_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime3_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime2_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime1_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime6_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime5_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime4_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime3_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime2_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingAlarmTime1_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime6_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime5_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime4_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime3_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime2_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime1_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime6_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime5_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime4_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime3_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime2_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3heatingTime1_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp6_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp5_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp4_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp3_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp2_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp1_2)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp6_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp5_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp4_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp3_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp2_1)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3targetTmp1_1)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_selectRecipeResult)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_工號)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_barcodeOPID)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_barcodeJobNo)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_barcodeJobNo)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_批號)
        Me.gb_M3_Recipe.Controls.Add(Me.txt_M3_料號)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_barcodeLotID)
        Me.gb_M3_Recipe.Controls.Add(Me.lab_M3_barcodePartNo)
        Me.gb_M3_Recipe.Controls.Add(Me.btn_M3_EnforcingCheckout)
        Me.gb_M3_Recipe.Location = New System.Drawing.Point(8, 4)
        Me.gb_M3_Recipe.Margin = New System.Windows.Forms.Padding(4)
        Me.gb_M3_Recipe.Name = "gb_M3_Recipe"
        Me.gb_M3_Recipe.Padding = New System.Windows.Forms.Padding(4)
        Me.gb_M3_Recipe.Size = New System.Drawing.Size(1128, 578)
        Me.gb_M3_Recipe.TabIndex = 25
        Me.gb_M3_Recipe.TabStop = False
        Me.gb_M3_Recipe.Text = "Recipe"
        '
        'txt_M3_Door2DCode
        '
        Me.txt_M3_Door2DCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_Door2DCode.Location = New System.Drawing.Point(101, 265)
        Me.txt_M3_Door2DCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_Door2DCode.Name = "txt_M3_Door2DCode"
        Me.txt_M3_Door2DCode.Size = New System.Drawing.Size(167, 25)
        Me.txt_M3_Door2DCode.TabIndex = 136
        '
        'lab_M3_Door2DCode
        '
        Me.lab_M3_Door2DCode.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_Door2DCode.Location = New System.Drawing.Point(2, 267)
        Me.lab_M3_Door2DCode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_Door2DCode.Name = "lab_M3_Door2DCode"
        Me.lab_M3_Door2DCode.Size = New System.Drawing.Size(89, 30)
        Me.lab_M3_Door2DCode.TabIndex = 137
        Me.lab_M3_Door2DCode.Text = "爐門條碼Door2D"
        '
        'lab_M3_CarrierID
        '
        Me.lab_M3_CarrierID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_CarrierID.Location = New System.Drawing.Point(4, 132)
        Me.lab_M3_CarrierID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_CarrierID.Name = "lab_M3_CarrierID"
        Me.lab_M3_CarrierID.Size = New System.Drawing.Size(49, 31)
        Me.lab_M3_CarrierID.TabIndex = 135
        Me.lab_M3_CarrierID.Text = "載具Carrier"
        '
        'txt_M3_CarrierID
        '
        Me.txt_M3_CarrierID.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_CarrierID.Location = New System.Drawing.Point(63, 130)
        Me.txt_M3_CarrierID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_CarrierID.Name = "txt_M3_CarrierID"
        Me.txt_M3_CarrierID.Size = New System.Drawing.Size(205, 25)
        Me.txt_M3_CarrierID.TabIndex = 134
        '
        'btn_M3_AddDataToProductionList
        '
        Me.btn_M3_AddDataToProductionList.Location = New System.Drawing.Point(116, 303)
        Me.btn_M3_AddDataToProductionList.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M3_AddDataToProductionList.Name = "btn_M3_AddDataToProductionList"
        Me.btn_M3_AddDataToProductionList.Size = New System.Drawing.Size(153, 50)
        Me.btn_M3_AddDataToProductionList.TabIndex = 133
        Me.btn_M3_AddDataToProductionList.Text = "加入生產列表       Add to Production list"
        Me.btn_M3_AddDataToProductionList.UseVisualStyleBackColor = True
        '
        'txt_M3_InputPiece
        '
        Me.txt_M3_InputPiece.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_InputPiece.Location = New System.Drawing.Point(101, 238)
        Me.txt_M3_InputPiece.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_InputPiece.Name = "txt_M3_InputPiece"
        Me.txt_M3_InputPiece.Size = New System.Drawing.Size(167, 25)
        Me.txt_M3_InputPiece.TabIndex = 131
        '
        'lab_M3_InputPiece
        '
        Me.lab_M3_InputPiece.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_InputPiece.Location = New System.Drawing.Point(4, 240)
        Me.lab_M3_InputPiece.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_InputPiece.Name = "lab_M3_InputPiece"
        Me.lab_M3_InputPiece.Size = New System.Drawing.Size(89, 30)
        Me.lab_M3_InputPiece.TabIndex = 130
        Me.lab_M3_InputPiece.Text = "放入數量InputUnits"
        '
        'dv_M3_ProductionList
        '
        Me.dv_M3_ProductionList.AllowUserToAddRows = False
        Me.dv_M3_ProductionList.AllowUserToDeleteRows = False
        Me.dv_M3_ProductionList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dv_M3_ProductionList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dv_M3_ProductionList.Location = New System.Drawing.Point(7, 390)
        Me.dv_M3_ProductionList.Margin = New System.Windows.Forms.Padding(4)
        Me.dv_M3_ProductionList.Name = "dv_M3_ProductionList"
        Me.dv_M3_ProductionList.ReadOnly = True
        Me.dv_M3_ProductionList.RowHeadersWidth = 51
        Me.dv_M3_ProductionList.RowTemplate.Height = 24
        Me.dv_M3_ProductionList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dv_M3_ProductionList.Size = New System.Drawing.Size(1108, 175)
        Me.dv_M3_ProductionList.TabIndex = 126
        '
        'lab_M3_CheckInResult
        '
        Me.lab_M3_CheckInResult.AutoSize = True
        Me.lab_M3_CheckInResult.Font = New System.Drawing.Font("微軟正黑體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_CheckInResult.ForeColor = System.Drawing.Color.Red
        Me.lab_M3_CheckInResult.Location = New System.Drawing.Point(8, 365)
        Me.lab_M3_CheckInResult.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_CheckInResult.Name = "lab_M3_CheckInResult"
        Me.lab_M3_CheckInResult.Size = New System.Drawing.Size(122, 22)
        Me.lab_M3_CheckInResult.TabIndex = 124
        Me.lab_M3_CheckInResult.Text = "CheckInResult"
        Me.lab_M3_CheckInResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btn_M3_Clean
        '
        Me.btn_M3_Clean.Location = New System.Drawing.Point(8, 303)
        Me.btn_M3_Clean.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M3_Clean.Name = "btn_M3_Clean"
        Me.btn_M3_Clean.Size = New System.Drawing.Size(100, 29)
        Me.btn_M3_Clean.TabIndex = 123
        Me.btn_M3_Clean.Text = "CleanText"
        Me.btn_M3_Clean.UseVisualStyleBackColor = True
        '
        'Panel_M3_Auth
        '
        Me.Panel_M3_Auth.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel_M3_Auth.Controls.Add(Me.lab_M3_PWD)
        Me.Panel_M3_Auth.Controls.Add(Me.lab_M3_UID)
        Me.Panel_M3_Auth.Controls.Add(Me.btn_M3_cmd_Auth)
        Me.Panel_M3_Auth.Controls.Add(Me.btn_M3_cmd_Cancel)
        Me.Panel_M3_Auth.Controls.Add(Me.txt_M3_PWD)
        Me.Panel_M3_Auth.Controls.Add(Me.txt_M3_UID)
        Me.Panel_M3_Auth.Controls.Add(Me.lab_M3_Acme)
        Me.Panel_M3_Auth.Location = New System.Drawing.Point(445, 191)
        Me.Panel_M3_Auth.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel_M3_Auth.Name = "Panel_M3_Auth"
        Me.Panel_M3_Auth.Size = New System.Drawing.Size(349, 178)
        Me.Panel_M3_Auth.TabIndex = 122
        Me.Panel_M3_Auth.Visible = False
        '
        'lab_M3_PWD
        '
        Me.lab_M3_PWD.AutoSize = True
        Me.lab_M3_PWD.Font = New System.Drawing.Font("新細明體", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_PWD.Location = New System.Drawing.Point(20, 86)
        Me.lab_M3_PWD.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_PWD.Name = "lab_M3_PWD"
        Me.lab_M3_PWD.Size = New System.Drawing.Size(98, 24)
        Me.lab_M3_PWD.TabIndex = 6
        Me.lab_M3_PWD.Text = "密碼 PW"
        '
        'lab_M3_UID
        '
        Me.lab_M3_UID.AutoSize = True
        Me.lab_M3_UID.Font = New System.Drawing.Font("新細明體", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_UID.Location = New System.Drawing.Point(20, 51)
        Me.lab_M3_UID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_UID.Name = "lab_M3_UID"
        Me.lab_M3_UID.Size = New System.Drawing.Size(88, 24)
        Me.lab_M3_UID.TabIndex = 5
        Me.lab_M3_UID.Text = "帳號 ID"
        '
        'btn_M3_cmd_Auth
        '
        Me.btn_M3_cmd_Auth.Font = New System.Drawing.Font("新細明體", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_M3_cmd_Auth.Location = New System.Drawing.Point(221, 120)
        Me.btn_M3_cmd_Auth.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M3_cmd_Auth.Name = "btn_M3_cmd_Auth"
        Me.btn_M3_cmd_Auth.Size = New System.Drawing.Size(97, 39)
        Me.btn_M3_cmd_Auth.TabIndex = 4
        Me.btn_M3_cmd_Auth.Text = "OK"
        Me.btn_M3_cmd_Auth.UseVisualStyleBackColor = True
        '
        'btn_M3_cmd_Cancel
        '
        Me.btn_M3_cmd_Cancel.Font = New System.Drawing.Font("新細明體", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_M3_cmd_Cancel.Location = New System.Drawing.Point(109, 121)
        Me.btn_M3_cmd_Cancel.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M3_cmd_Cancel.Name = "btn_M3_cmd_Cancel"
        Me.btn_M3_cmd_Cancel.Size = New System.Drawing.Size(97, 39)
        Me.btn_M3_cmd_Cancel.TabIndex = 3
        Me.btn_M3_cmd_Cancel.Text = "Cancel"
        Me.btn_M3_cmd_Cancel.UseVisualStyleBackColor = True
        '
        'txt_M3_PWD
        '
        Me.txt_M3_PWD.Location = New System.Drawing.Point(125, 82)
        Me.txt_M3_PWD.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_PWD.Name = "txt_M3_PWD"
        Me.txt_M3_PWD.Size = New System.Drawing.Size(192, 25)
        Me.txt_M3_PWD.TabIndex = 2
        Me.txt_M3_PWD.UseSystemPasswordChar = True
        '
        'txt_M3_UID
        '
        Me.txt_M3_UID.Location = New System.Drawing.Point(125, 48)
        Me.txt_M3_UID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_UID.Name = "txt_M3_UID"
        Me.txt_M3_UID.Size = New System.Drawing.Size(192, 25)
        Me.txt_M3_UID.TabIndex = 1
        '
        'lab_M3_Acme
        '
        Me.lab_M3_Acme.BackColor = System.Drawing.SystemColors.Highlight
        Me.lab_M3_Acme.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_Acme.ForeColor = System.Drawing.Color.White
        Me.lab_M3_Acme.Location = New System.Drawing.Point(-3, 0)
        Me.lab_M3_Acme.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_Acme.Name = "lab_M3_Acme"
        Me.lab_M3_Acme.Size = New System.Drawing.Size(351, 31)
        Me.lab_M3_Acme.TabIndex = 0
        Me.lab_M3_Acme.Text = "請輸入愉進 帳號/密碼"
        Me.lab_M3_Acme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lab_M3_resultRecipeName
        '
        Me.lab_M3_resultRecipeName.AutoSize = True
        Me.lab_M3_resultRecipeName.Font = New System.Drawing.Font("新細明體", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_resultRecipeName.Location = New System.Drawing.Point(580, 201)
        Me.lab_M3_resultRecipeName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_resultRecipeName.Name = "lab_M3_resultRecipeName"
        Me.lab_M3_resultRecipeName.Size = New System.Drawing.Size(206, 44)
        Me.lab_M3_resultRecipeName.TabIndex = 121
        Me.lab_M3_resultRecipeName.Text = "配方名稱:"
        '
        'btn_M3_checkOK
        '
        Me.btn_M3_checkOK.Location = New System.Drawing.Point(292, 191)
        Me.btn_M3_checkOK.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M3_checkOK.Name = "btn_M3_checkOK"
        Me.btn_M3_checkOK.Size = New System.Drawing.Size(109, 69)
        Me.btn_M3_checkOK.TabIndex = 120
        Me.btn_M3_checkOK.Text = "MES 過帳"
        Me.btn_M3_checkOK.UseVisualStyleBackColor = True
        '
        'txt_M3_lineID
        '
        Me.txt_M3_lineID.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_lineID.Location = New System.Drawing.Point(63, 211)
        Me.txt_M3_lineID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_lineID.Name = "txt_M3_lineID"
        Me.txt_M3_lineID.ReadOnly = True
        Me.txt_M3_lineID.Size = New System.Drawing.Size(205, 25)
        Me.txt_M3_lineID.TabIndex = 119
        '
        'lab_M3_lineID
        '
        Me.lab_M3_lineID.AutoSize = True
        Me.lab_M3_lineID.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_lineID.Location = New System.Drawing.Point(4, 213)
        Me.lab_M3_lineID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_lineID.Name = "lab_M3_lineID"
        Me.lab_M3_lineID.Size = New System.Drawing.Size(54, 17)
        Me.lab_M3_lineID.TabIndex = 118
        Me.lab_M3_lineID.Text = "LineID"
        '
        'txt_M3_procCode
        '
        Me.txt_M3_procCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_procCode.Location = New System.Drawing.Point(63, 184)
        Me.txt_M3_procCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_procCode.Name = "txt_M3_procCode"
        Me.txt_M3_procCode.ReadOnly = True
        Me.txt_M3_procCode.Size = New System.Drawing.Size(205, 25)
        Me.txt_M3_procCode.TabIndex = 117
        '
        'lab_M3_procCode
        '
        Me.lab_M3_procCode.AutoSize = True
        Me.lab_M3_procCode.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_procCode.Location = New System.Drawing.Point(4, 186)
        Me.lab_M3_procCode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_procCode.Name = "lab_M3_procCode"
        Me.lab_M3_procCode.Size = New System.Drawing.Size(42, 17)
        Me.lab_M3_procCode.TabIndex = 116
        Me.lab_M3_procCode.Text = "站別"
        '
        'txt_M3_machineNo
        '
        Me.txt_M3_machineNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_machineNo.Location = New System.Drawing.Point(101, 157)
        Me.txt_M3_machineNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_machineNo.Name = "txt_M3_machineNo"
        Me.txt_M3_machineNo.ReadOnly = True
        Me.txt_M3_machineNo.Size = New System.Drawing.Size(167, 25)
        Me.txt_M3_machineNo.TabIndex = 115
        '
        'lab_M3_machineNo
        '
        Me.lab_M3_machineNo.AutoSize = True
        Me.lab_M3_machineNo.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_machineNo.Location = New System.Drawing.Point(4, 159)
        Me.lab_M3_machineNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_machineNo.Name = "lab_M3_machineNo"
        Me.lab_M3_machineNo.Size = New System.Drawing.Size(76, 17)
        Me.lab_M3_machineNo.TabIndex = 114
        Me.lab_M3_machineNo.Text = "機台代碼"
        '
        'lab_M3_nowTmpNowSection
        '
        Me.lab_M3_nowTmpNowSection.AutoSize = True
        Me.lab_M3_nowTmpNowSection.Font = New System.Drawing.Font("新細明體", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_nowTmpNowSection.Location = New System.Drawing.Point(287, 332)
        Me.lab_M3_nowTmpNowSection.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_nowTmpNowSection.Name = "lab_M3_nowTmpNowSection"
        Me.lab_M3_nowTmpNowSection.Size = New System.Drawing.Size(445, 30)
        Me.lab_M3_nowTmpNowSection.TabIndex = 108
        Me.lab_M3_nowTmpNowSection.Text = "目前溫度:   目前段數:   使用段數:"
        '
        'lab_M3thermostaticAlarmTime6_2
        '
        Me.lab_M3thermostaticAlarmTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticAlarmTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime6_2.Location = New System.Drawing.Point(1065, 148)
        Me.lab_M3thermostaticAlarmTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime6_2.Name = "lab_M3thermostaticAlarmTime6_2"
        Me.lab_M3thermostaticAlarmTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticAlarmTime6_2.TabIndex = 106
        Me.lab_M3thermostaticAlarmTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticAlarmTime5_2
        '
        Me.lab_M3thermostaticAlarmTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticAlarmTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime5_2.Location = New System.Drawing.Point(1065, 122)
        Me.lab_M3thermostaticAlarmTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime5_2.Name = "lab_M3thermostaticAlarmTime5_2"
        Me.lab_M3thermostaticAlarmTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticAlarmTime5_2.TabIndex = 105
        Me.lab_M3thermostaticAlarmTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticAlarmTime4_2
        '
        Me.lab_M3thermostaticAlarmTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticAlarmTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime4_2.Location = New System.Drawing.Point(1065, 98)
        Me.lab_M3thermostaticAlarmTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime4_2.Name = "lab_M3thermostaticAlarmTime4_2"
        Me.lab_M3thermostaticAlarmTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticAlarmTime4_2.TabIndex = 104
        Me.lab_M3thermostaticAlarmTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticAlarmTime3_2
        '
        Me.lab_M3thermostaticAlarmTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticAlarmTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime3_2.Location = New System.Drawing.Point(1065, 72)
        Me.lab_M3thermostaticAlarmTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime3_2.Name = "lab_M3thermostaticAlarmTime3_2"
        Me.lab_M3thermostaticAlarmTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticAlarmTime3_2.TabIndex = 103
        Me.lab_M3thermostaticAlarmTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticAlarmTime2_2
        '
        Me.lab_M3thermostaticAlarmTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticAlarmTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime2_2.Location = New System.Drawing.Point(1065, 48)
        Me.lab_M3thermostaticAlarmTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime2_2.Name = "lab_M3thermostaticAlarmTime2_2"
        Me.lab_M3thermostaticAlarmTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticAlarmTime2_2.TabIndex = 102
        Me.lab_M3thermostaticAlarmTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticAlarmTime1_2
        '
        Me.lab_M3thermostaticAlarmTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticAlarmTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime1_2.Location = New System.Drawing.Point(1065, 22)
        Me.lab_M3thermostaticAlarmTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime1_2.Name = "lab_M3thermostaticAlarmTime1_2"
        Me.lab_M3thermostaticAlarmTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticAlarmTime1_2.TabIndex = 101
        Me.lab_M3thermostaticAlarmTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticAlarmTime6_1
        '
        Me.lab_M3thermostaticAlarmTime6_1.AutoSize = True
        Me.lab_M3thermostaticAlarmTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime6_1.Location = New System.Drawing.Point(931, 148)
        Me.lab_M3thermostaticAlarmTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime6_1.Name = "lab_M3thermostaticAlarmTime6_1"
        Me.lab_M3thermostaticAlarmTime6_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3thermostaticAlarmTime6_1.TabIndex = 100
        Me.lab_M3thermostaticAlarmTime6_1.Text = "恆溫警報時間6"
        '
        'lab_M3thermostaticAlarmTime5_1
        '
        Me.lab_M3thermostaticAlarmTime5_1.AutoSize = True
        Me.lab_M3thermostaticAlarmTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime5_1.Location = New System.Drawing.Point(931, 122)
        Me.lab_M3thermostaticAlarmTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime5_1.Name = "lab_M3thermostaticAlarmTime5_1"
        Me.lab_M3thermostaticAlarmTime5_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3thermostaticAlarmTime5_1.TabIndex = 99
        Me.lab_M3thermostaticAlarmTime5_1.Text = "恆溫警報時間5"
        '
        'lab_M3thermostaticAlarmTime4_1
        '
        Me.lab_M3thermostaticAlarmTime4_1.AutoSize = True
        Me.lab_M3thermostaticAlarmTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime4_1.Location = New System.Drawing.Point(931, 98)
        Me.lab_M3thermostaticAlarmTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime4_1.Name = "lab_M3thermostaticAlarmTime4_1"
        Me.lab_M3thermostaticAlarmTime4_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3thermostaticAlarmTime4_1.TabIndex = 98
        Me.lab_M3thermostaticAlarmTime4_1.Text = "恆溫警報時間4"
        '
        'lab_M3thermostaticAlarmTime3_1
        '
        Me.lab_M3thermostaticAlarmTime3_1.AutoSize = True
        Me.lab_M3thermostaticAlarmTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime3_1.Location = New System.Drawing.Point(931, 72)
        Me.lab_M3thermostaticAlarmTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime3_1.Name = "lab_M3thermostaticAlarmTime3_1"
        Me.lab_M3thermostaticAlarmTime3_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3thermostaticAlarmTime3_1.TabIndex = 97
        Me.lab_M3thermostaticAlarmTime3_1.Text = "恆溫警報時間3"
        '
        'lab_M3thermostaticAlarmTime2_1
        '
        Me.lab_M3thermostaticAlarmTime2_1.AutoSize = True
        Me.lab_M3thermostaticAlarmTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime2_1.Location = New System.Drawing.Point(931, 48)
        Me.lab_M3thermostaticAlarmTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime2_1.Name = "lab_M3thermostaticAlarmTime2_1"
        Me.lab_M3thermostaticAlarmTime2_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3thermostaticAlarmTime2_1.TabIndex = 96
        Me.lab_M3thermostaticAlarmTime2_1.Text = "恆溫警報時間2"
        '
        'lab_M3thermostaticAlarmTime1_1
        '
        Me.lab_M3thermostaticAlarmTime1_1.AutoSize = True
        Me.lab_M3thermostaticAlarmTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticAlarmTime1_1.Location = New System.Drawing.Point(931, 22)
        Me.lab_M3thermostaticAlarmTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticAlarmTime1_1.Name = "lab_M3thermostaticAlarmTime1_1"
        Me.lab_M3thermostaticAlarmTime1_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3thermostaticAlarmTime1_1.TabIndex = 95
        Me.lab_M3thermostaticAlarmTime1_1.Text = "恆溫警報時間1"
        '
        'lab_M3thermostaticTime6_2
        '
        Me.lab_M3thermostaticTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime6_2.Location = New System.Drawing.Point(872, 148)
        Me.lab_M3thermostaticTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime6_2.Name = "lab_M3thermostaticTime6_2"
        Me.lab_M3thermostaticTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticTime6_2.TabIndex = 94
        Me.lab_M3thermostaticTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticTime5_2
        '
        Me.lab_M3thermostaticTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime5_2.Location = New System.Drawing.Point(872, 122)
        Me.lab_M3thermostaticTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime5_2.Name = "lab_M3thermostaticTime5_2"
        Me.lab_M3thermostaticTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticTime5_2.TabIndex = 93
        Me.lab_M3thermostaticTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticTime4_2
        '
        Me.lab_M3thermostaticTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime4_2.Location = New System.Drawing.Point(872, 98)
        Me.lab_M3thermostaticTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime4_2.Name = "lab_M3thermostaticTime4_2"
        Me.lab_M3thermostaticTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticTime4_2.TabIndex = 92
        Me.lab_M3thermostaticTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticTime3_2
        '
        Me.lab_M3thermostaticTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime3_2.Location = New System.Drawing.Point(872, 72)
        Me.lab_M3thermostaticTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime3_2.Name = "lab_M3thermostaticTime3_2"
        Me.lab_M3thermostaticTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticTime3_2.TabIndex = 91
        Me.lab_M3thermostaticTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticTime2_2
        '
        Me.lab_M3thermostaticTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime2_2.Location = New System.Drawing.Point(872, 48)
        Me.lab_M3thermostaticTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime2_2.Name = "lab_M3thermostaticTime2_2"
        Me.lab_M3thermostaticTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticTime2_2.TabIndex = 90
        Me.lab_M3thermostaticTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticTime1_2
        '
        Me.lab_M3thermostaticTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3thermostaticTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime1_2.Location = New System.Drawing.Point(872, 22)
        Me.lab_M3thermostaticTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime1_2.Name = "lab_M3thermostaticTime1_2"
        Me.lab_M3thermostaticTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3thermostaticTime1_2.TabIndex = 89
        Me.lab_M3thermostaticTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3thermostaticTime6_1
        '
        Me.lab_M3thermostaticTime6_1.AutoSize = True
        Me.lab_M3thermostaticTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime6_1.Location = New System.Drawing.Point(777, 148)
        Me.lab_M3thermostaticTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime6_1.Name = "lab_M3thermostaticTime6_1"
        Me.lab_M3thermostaticTime6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3thermostaticTime6_1.TabIndex = 88
        Me.lab_M3thermostaticTime6_1.Text = "恆溫時間6"
        '
        'lab_M3thermostaticTime5_1
        '
        Me.lab_M3thermostaticTime5_1.AutoSize = True
        Me.lab_M3thermostaticTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime5_1.Location = New System.Drawing.Point(777, 122)
        Me.lab_M3thermostaticTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime5_1.Name = "lab_M3thermostaticTime5_1"
        Me.lab_M3thermostaticTime5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3thermostaticTime5_1.TabIndex = 87
        Me.lab_M3thermostaticTime5_1.Text = "恆溫時間5"
        '
        'lab_M3thermostaticTime4_1
        '
        Me.lab_M3thermostaticTime4_1.AutoSize = True
        Me.lab_M3thermostaticTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime4_1.Location = New System.Drawing.Point(777, 98)
        Me.lab_M3thermostaticTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime4_1.Name = "lab_M3thermostaticTime4_1"
        Me.lab_M3thermostaticTime4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3thermostaticTime4_1.TabIndex = 86
        Me.lab_M3thermostaticTime4_1.Text = "恆溫時間4"
        '
        'lab_M3thermostaticTime3_1
        '
        Me.lab_M3thermostaticTime3_1.AutoSize = True
        Me.lab_M3thermostaticTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime3_1.Location = New System.Drawing.Point(777, 72)
        Me.lab_M3thermostaticTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime3_1.Name = "lab_M3thermostaticTime3_1"
        Me.lab_M3thermostaticTime3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3thermostaticTime3_1.TabIndex = 85
        Me.lab_M3thermostaticTime3_1.Text = "恆溫時間3"
        '
        'lab_M3thermostaticTime2_1
        '
        Me.lab_M3thermostaticTime2_1.AutoSize = True
        Me.lab_M3thermostaticTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime2_1.Location = New System.Drawing.Point(777, 48)
        Me.lab_M3thermostaticTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime2_1.Name = "lab_M3thermostaticTime2_1"
        Me.lab_M3thermostaticTime2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3thermostaticTime2_1.TabIndex = 84
        Me.lab_M3thermostaticTime2_1.Text = "恆溫時間2"
        '
        'lab_M3thermostaticTime1_1
        '
        Me.lab_M3thermostaticTime1_1.AutoSize = True
        Me.lab_M3thermostaticTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3thermostaticTime1_1.Location = New System.Drawing.Point(777, 22)
        Me.lab_M3thermostaticTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3thermostaticTime1_1.Name = "lab_M3thermostaticTime1_1"
        Me.lab_M3thermostaticTime1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3thermostaticTime1_1.TabIndex = 83
        Me.lab_M3thermostaticTime1_1.Text = "恆溫時間1"
        '
        'lab_M3heatingAlarmTime6_2
        '
        Me.lab_M3heatingAlarmTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingAlarmTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime6_2.Location = New System.Drawing.Point(719, 148)
        Me.lab_M3heatingAlarmTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime6_2.Name = "lab_M3heatingAlarmTime6_2"
        Me.lab_M3heatingAlarmTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingAlarmTime6_2.TabIndex = 82
        Me.lab_M3heatingAlarmTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingAlarmTime5_2
        '
        Me.lab_M3heatingAlarmTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingAlarmTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime5_2.Location = New System.Drawing.Point(719, 122)
        Me.lab_M3heatingAlarmTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime5_2.Name = "lab_M3heatingAlarmTime5_2"
        Me.lab_M3heatingAlarmTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingAlarmTime5_2.TabIndex = 81
        Me.lab_M3heatingAlarmTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingAlarmTime4_2
        '
        Me.lab_M3heatingAlarmTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingAlarmTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime4_2.Location = New System.Drawing.Point(719, 98)
        Me.lab_M3heatingAlarmTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime4_2.Name = "lab_M3heatingAlarmTime4_2"
        Me.lab_M3heatingAlarmTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingAlarmTime4_2.TabIndex = 80
        Me.lab_M3heatingAlarmTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingAlarmTime3_2
        '
        Me.lab_M3heatingAlarmTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingAlarmTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime3_2.Location = New System.Drawing.Point(719, 72)
        Me.lab_M3heatingAlarmTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime3_2.Name = "lab_M3heatingAlarmTime3_2"
        Me.lab_M3heatingAlarmTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingAlarmTime3_2.TabIndex = 79
        Me.lab_M3heatingAlarmTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingAlarmTime2_2
        '
        Me.lab_M3heatingAlarmTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingAlarmTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime2_2.Location = New System.Drawing.Point(719, 48)
        Me.lab_M3heatingAlarmTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime2_2.Name = "lab_M3heatingAlarmTime2_2"
        Me.lab_M3heatingAlarmTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingAlarmTime2_2.TabIndex = 78
        Me.lab_M3heatingAlarmTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingAlarmTime1_2
        '
        Me.lab_M3heatingAlarmTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingAlarmTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime1_2.Location = New System.Drawing.Point(719, 22)
        Me.lab_M3heatingAlarmTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime1_2.Name = "lab_M3heatingAlarmTime1_2"
        Me.lab_M3heatingAlarmTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingAlarmTime1_2.TabIndex = 77
        Me.lab_M3heatingAlarmTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingAlarmTime6_1
        '
        Me.lab_M3heatingAlarmTime6_1.AutoSize = True
        Me.lab_M3heatingAlarmTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime6_1.Location = New System.Drawing.Point(584, 148)
        Me.lab_M3heatingAlarmTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime6_1.Name = "lab_M3heatingAlarmTime6_1"
        Me.lab_M3heatingAlarmTime6_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3heatingAlarmTime6_1.TabIndex = 76
        Me.lab_M3heatingAlarmTime6_1.Text = "昇溫警報時間6"
        '
        'lab_M3heatingAlarmTime5_1
        '
        Me.lab_M3heatingAlarmTime5_1.AutoSize = True
        Me.lab_M3heatingAlarmTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime5_1.Location = New System.Drawing.Point(584, 122)
        Me.lab_M3heatingAlarmTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime5_1.Name = "lab_M3heatingAlarmTime5_1"
        Me.lab_M3heatingAlarmTime5_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3heatingAlarmTime5_1.TabIndex = 75
        Me.lab_M3heatingAlarmTime5_1.Text = "昇溫警報時間5"
        '
        'lab_M3heatingAlarmTime4_1
        '
        Me.lab_M3heatingAlarmTime4_1.AutoSize = True
        Me.lab_M3heatingAlarmTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime4_1.Location = New System.Drawing.Point(584, 98)
        Me.lab_M3heatingAlarmTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime4_1.Name = "lab_M3heatingAlarmTime4_1"
        Me.lab_M3heatingAlarmTime4_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3heatingAlarmTime4_1.TabIndex = 74
        Me.lab_M3heatingAlarmTime4_1.Text = "昇溫警報時間4"
        '
        'lab_M3heatingAlarmTime3_1
        '
        Me.lab_M3heatingAlarmTime3_1.AutoSize = True
        Me.lab_M3heatingAlarmTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime3_1.Location = New System.Drawing.Point(584, 72)
        Me.lab_M3heatingAlarmTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime3_1.Name = "lab_M3heatingAlarmTime3_1"
        Me.lab_M3heatingAlarmTime3_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3heatingAlarmTime3_1.TabIndex = 73
        Me.lab_M3heatingAlarmTime3_1.Text = "昇溫警報時間3"
        '
        'lab_M3heatingAlarmTime2_1
        '
        Me.lab_M3heatingAlarmTime2_1.AutoSize = True
        Me.lab_M3heatingAlarmTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime2_1.Location = New System.Drawing.Point(584, 48)
        Me.lab_M3heatingAlarmTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime2_1.Name = "lab_M3heatingAlarmTime2_1"
        Me.lab_M3heatingAlarmTime2_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3heatingAlarmTime2_1.TabIndex = 72
        Me.lab_M3heatingAlarmTime2_1.Text = "昇溫警報時間2"
        '
        'lab_M3heatingAlarmTime1_1
        '
        Me.lab_M3heatingAlarmTime1_1.AutoSize = True
        Me.lab_M3heatingAlarmTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingAlarmTime1_1.Location = New System.Drawing.Point(584, 22)
        Me.lab_M3heatingAlarmTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingAlarmTime1_1.Name = "lab_M3heatingAlarmTime1_1"
        Me.lab_M3heatingAlarmTime1_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M3heatingAlarmTime1_1.TabIndex = 71
        Me.lab_M3heatingAlarmTime1_1.Text = "昇溫警報時間1"
        '
        'lab_M3heatingTime6_2
        '
        Me.lab_M3heatingTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime6_2.Location = New System.Drawing.Point(525, 148)
        Me.lab_M3heatingTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime6_2.Name = "lab_M3heatingTime6_2"
        Me.lab_M3heatingTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingTime6_2.TabIndex = 70
        Me.lab_M3heatingTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingTime5_2
        '
        Me.lab_M3heatingTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime5_2.Location = New System.Drawing.Point(525, 122)
        Me.lab_M3heatingTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime5_2.Name = "lab_M3heatingTime5_2"
        Me.lab_M3heatingTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingTime5_2.TabIndex = 69
        Me.lab_M3heatingTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingTime4_2
        '
        Me.lab_M3heatingTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime4_2.Location = New System.Drawing.Point(525, 98)
        Me.lab_M3heatingTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime4_2.Name = "lab_M3heatingTime4_2"
        Me.lab_M3heatingTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingTime4_2.TabIndex = 68
        Me.lab_M3heatingTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingTime3_2
        '
        Me.lab_M3heatingTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime3_2.Location = New System.Drawing.Point(525, 72)
        Me.lab_M3heatingTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime3_2.Name = "lab_M3heatingTime3_2"
        Me.lab_M3heatingTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingTime3_2.TabIndex = 67
        Me.lab_M3heatingTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingTime2_2
        '
        Me.lab_M3heatingTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime2_2.Location = New System.Drawing.Point(525, 48)
        Me.lab_M3heatingTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime2_2.Name = "lab_M3heatingTime2_2"
        Me.lab_M3heatingTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingTime2_2.TabIndex = 66
        Me.lab_M3heatingTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingTime1_2
        '
        Me.lab_M3heatingTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3heatingTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime1_2.Location = New System.Drawing.Point(525, 22)
        Me.lab_M3heatingTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime1_2.Name = "lab_M3heatingTime1_2"
        Me.lab_M3heatingTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3heatingTime1_2.TabIndex = 65
        Me.lab_M3heatingTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3heatingTime6_1
        '
        Me.lab_M3heatingTime6_1.AutoSize = True
        Me.lab_M3heatingTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime6_1.Location = New System.Drawing.Point(431, 148)
        Me.lab_M3heatingTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime6_1.Name = "lab_M3heatingTime6_1"
        Me.lab_M3heatingTime6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3heatingTime6_1.TabIndex = 64
        Me.lab_M3heatingTime6_1.Text = "昇溫時間6"
        '
        'lab_M3heatingTime5_1
        '
        Me.lab_M3heatingTime5_1.AutoSize = True
        Me.lab_M3heatingTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime5_1.Location = New System.Drawing.Point(431, 122)
        Me.lab_M3heatingTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime5_1.Name = "lab_M3heatingTime5_1"
        Me.lab_M3heatingTime5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3heatingTime5_1.TabIndex = 63
        Me.lab_M3heatingTime5_1.Text = "昇溫時間5"
        '
        'lab_M3heatingTime4_1
        '
        Me.lab_M3heatingTime4_1.AutoSize = True
        Me.lab_M3heatingTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime4_1.Location = New System.Drawing.Point(431, 98)
        Me.lab_M3heatingTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime4_1.Name = "lab_M3heatingTime4_1"
        Me.lab_M3heatingTime4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3heatingTime4_1.TabIndex = 62
        Me.lab_M3heatingTime4_1.Text = "昇溫時間4"
        '
        'lab_M3heatingTime3_1
        '
        Me.lab_M3heatingTime3_1.AutoSize = True
        Me.lab_M3heatingTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime3_1.Location = New System.Drawing.Point(431, 72)
        Me.lab_M3heatingTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime3_1.Name = "lab_M3heatingTime3_1"
        Me.lab_M3heatingTime3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3heatingTime3_1.TabIndex = 61
        Me.lab_M3heatingTime3_1.Text = "昇溫時間3"
        '
        'lab_M3heatingTime2_1
        '
        Me.lab_M3heatingTime2_1.AutoSize = True
        Me.lab_M3heatingTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime2_1.Location = New System.Drawing.Point(431, 48)
        Me.lab_M3heatingTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime2_1.Name = "lab_M3heatingTime2_1"
        Me.lab_M3heatingTime2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3heatingTime2_1.TabIndex = 60
        Me.lab_M3heatingTime2_1.Text = "昇溫時間2"
        '
        'lab_M3heatingTime1_1
        '
        Me.lab_M3heatingTime1_1.AutoSize = True
        Me.lab_M3heatingTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3heatingTime1_1.Location = New System.Drawing.Point(431, 22)
        Me.lab_M3heatingTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3heatingTime1_1.Name = "lab_M3heatingTime1_1"
        Me.lab_M3heatingTime1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3heatingTime1_1.TabIndex = 59
        Me.lab_M3heatingTime1_1.Text = "昇溫時間1"
        '
        'lab_M3targetTmp6_2
        '
        Me.lab_M3targetTmp6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3targetTmp6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp6_2.Location = New System.Drawing.Point(372, 148)
        Me.lab_M3targetTmp6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp6_2.Name = "lab_M3targetTmp6_2"
        Me.lab_M3targetTmp6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3targetTmp6_2.TabIndex = 58
        Me.lab_M3targetTmp6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3targetTmp5_2
        '
        Me.lab_M3targetTmp5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3targetTmp5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp5_2.Location = New System.Drawing.Point(372, 122)
        Me.lab_M3targetTmp5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp5_2.Name = "lab_M3targetTmp5_2"
        Me.lab_M3targetTmp5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3targetTmp5_2.TabIndex = 57
        Me.lab_M3targetTmp5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3targetTmp4_2
        '
        Me.lab_M3targetTmp4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3targetTmp4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp4_2.Location = New System.Drawing.Point(372, 98)
        Me.lab_M3targetTmp4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp4_2.Name = "lab_M3targetTmp4_2"
        Me.lab_M3targetTmp4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3targetTmp4_2.TabIndex = 56
        Me.lab_M3targetTmp4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3targetTmp3_2
        '
        Me.lab_M3targetTmp3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3targetTmp3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp3_2.Location = New System.Drawing.Point(372, 72)
        Me.lab_M3targetTmp3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp3_2.Name = "lab_M3targetTmp3_2"
        Me.lab_M3targetTmp3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3targetTmp3_2.TabIndex = 55
        Me.lab_M3targetTmp3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3targetTmp2_2
        '
        Me.lab_M3targetTmp2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3targetTmp2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp2_2.Location = New System.Drawing.Point(372, 48)
        Me.lab_M3targetTmp2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp2_2.Name = "lab_M3targetTmp2_2"
        Me.lab_M3targetTmp2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3targetTmp2_2.TabIndex = 54
        Me.lab_M3targetTmp2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3targetTmp1_2
        '
        Me.lab_M3targetTmp1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M3targetTmp1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp1_2.Location = New System.Drawing.Point(372, 22)
        Me.lab_M3targetTmp1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp1_2.Name = "lab_M3targetTmp1_2"
        Me.lab_M3targetTmp1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M3targetTmp1_2.TabIndex = 53
        Me.lab_M3targetTmp1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M3targetTmp6_1
        '
        Me.lab_M3targetTmp6_1.AutoSize = True
        Me.lab_M3targetTmp6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp6_1.Location = New System.Drawing.Point(277, 148)
        Me.lab_M3targetTmp6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp6_1.Name = "lab_M3targetTmp6_1"
        Me.lab_M3targetTmp6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3targetTmp6_1.TabIndex = 52
        Me.lab_M3targetTmp6_1.Text = "目標溫度6"
        '
        'lab_M3targetTmp5_1
        '
        Me.lab_M3targetTmp5_1.AutoSize = True
        Me.lab_M3targetTmp5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp5_1.Location = New System.Drawing.Point(277, 122)
        Me.lab_M3targetTmp5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp5_1.Name = "lab_M3targetTmp5_1"
        Me.lab_M3targetTmp5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3targetTmp5_1.TabIndex = 51
        Me.lab_M3targetTmp5_1.Text = "目標溫度5"
        '
        'lab_M3targetTmp4_1
        '
        Me.lab_M3targetTmp4_1.AutoSize = True
        Me.lab_M3targetTmp4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp4_1.Location = New System.Drawing.Point(277, 98)
        Me.lab_M3targetTmp4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp4_1.Name = "lab_M3targetTmp4_1"
        Me.lab_M3targetTmp4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3targetTmp4_1.TabIndex = 50
        Me.lab_M3targetTmp4_1.Text = "目標溫度4"
        '
        'lab_M3targetTmp3_1
        '
        Me.lab_M3targetTmp3_1.AutoSize = True
        Me.lab_M3targetTmp3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp3_1.Location = New System.Drawing.Point(277, 72)
        Me.lab_M3targetTmp3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp3_1.Name = "lab_M3targetTmp3_1"
        Me.lab_M3targetTmp3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3targetTmp3_1.TabIndex = 49
        Me.lab_M3targetTmp3_1.Text = "目標溫度3"
        '
        'lab_M3targetTmp2_1
        '
        Me.lab_M3targetTmp2_1.AutoSize = True
        Me.lab_M3targetTmp2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp2_1.Location = New System.Drawing.Point(277, 48)
        Me.lab_M3targetTmp2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp2_1.Name = "lab_M3targetTmp2_1"
        Me.lab_M3targetTmp2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3targetTmp2_1.TabIndex = 48
        Me.lab_M3targetTmp2_1.Text = "目標溫度2"
        '
        'lab_M3targetTmp1_1
        '
        Me.lab_M3targetTmp1_1.AutoSize = True
        Me.lab_M3targetTmp1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3targetTmp1_1.Location = New System.Drawing.Point(277, 22)
        Me.lab_M3targetTmp1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3targetTmp1_1.Name = "lab_M3targetTmp1_1"
        Me.lab_M3targetTmp1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M3targetTmp1_1.TabIndex = 47
        Me.lab_M3targetTmp1_1.Text = "目標溫度1"
        '
        'txt_M3_selectRecipeResult
        '
        Me.txt_M3_selectRecipeResult.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_M3_selectRecipeResult.Font = New System.Drawing.Font("新細明體", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txt_M3_selectRecipeResult.Location = New System.Drawing.Point(292, 268)
        Me.txt_M3_selectRecipeResult.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_selectRecipeResult.Name = "txt_M3_selectRecipeResult"
        Me.txt_M3_selectRecipeResult.ReadOnly = True
        Me.txt_M3_selectRecipeResult.Size = New System.Drawing.Size(824, 36)
        Me.txt_M3_selectRecipeResult.TabIndex = 45
        '
        'txt_M3_工號
        '
        Me.txt_M3_工號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_工號.Location = New System.Drawing.Point(63, 76)
        Me.txt_M3_工號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_工號.Name = "txt_M3_工號"
        Me.txt_M3_工號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M3_工號.TabIndex = 33
        '
        'lab_M3_barcodeOPID
        '
        Me.lab_M3_barcodeOPID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_barcodeOPID.Location = New System.Drawing.Point(4, 78)
        Me.lab_M3_barcodeOPID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_barcodeOPID.Name = "lab_M3_barcodeOPID"
        Me.lab_M3_barcodeOPID.Size = New System.Drawing.Size(37, 31)
        Me.lab_M3_barcodeOPID.TabIndex = 38
        Me.lab_M3_barcodeOPID.Text = "工號ID"
        '
        'txt_M3_barcodeJobNo
        '
        Me.txt_M3_barcodeJobNo.Enabled = False
        Me.txt_M3_barcodeJobNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_barcodeJobNo.Location = New System.Drawing.Point(63, 103)
        Me.txt_M3_barcodeJobNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_barcodeJobNo.Name = "txt_M3_barcodeJobNo"
        Me.txt_M3_barcodeJobNo.Size = New System.Drawing.Size(205, 25)
        Me.txt_M3_barcodeJobNo.TabIndex = 34
        '
        'lab_M3_barcodeJobNo
        '
        Me.lab_M3_barcodeJobNo.AutoSize = True
        Me.lab_M3_barcodeJobNo.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_barcodeJobNo.Location = New System.Drawing.Point(4, 105)
        Me.lab_M3_barcodeJobNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_barcodeJobNo.Name = "lab_M3_barcodeJobNo"
        Me.lab_M3_barcodeJobNo.Size = New System.Drawing.Size(60, 19)
        Me.lab_M3_barcodeJobNo.TabIndex = 35
        Me.lab_M3_barcodeJobNo.Text = "JobNo."
        '
        'txt_M3_批號
        '
        Me.txt_M3_批號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_批號.Location = New System.Drawing.Point(63, 49)
        Me.txt_M3_批號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_批號.Name = "txt_M3_批號"
        Me.txt_M3_批號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M3_批號.TabIndex = 32
        '
        'txt_M3_料號
        '
        Me.txt_M3_料號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M3_料號.Location = New System.Drawing.Point(63, 22)
        Me.txt_M3_料號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M3_料號.Name = "txt_M3_料號"
        Me.txt_M3_料號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M3_料號.TabIndex = 31
        '
        'lab_M3_barcodeLotID
        '
        Me.lab_M3_barcodeLotID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_barcodeLotID.Location = New System.Drawing.Point(4, 51)
        Me.lab_M3_barcodeLotID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_barcodeLotID.Name = "lab_M3_barcodeLotID"
        Me.lab_M3_barcodeLotID.Size = New System.Drawing.Size(49, 32)
        Me.lab_M3_barcodeLotID.TabIndex = 28
        Me.lab_M3_barcodeLotID.Text = "批號Lot"
        '
        'lab_M3_barcodePartNo
        '
        Me.lab_M3_barcodePartNo.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M3_barcodePartNo.Location = New System.Drawing.Point(4, 24)
        Me.lab_M3_barcodePartNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M3_barcodePartNo.Name = "lab_M3_barcodePartNo"
        Me.lab_M3_barcodePartNo.Size = New System.Drawing.Size(49, 35)
        Me.lab_M3_barcodePartNo.TabIndex = 29
        Me.lab_M3_barcodePartNo.Text = "料號Part"
        '
        'btn_M3_EnforcingCheckout
        '
        Me.btn_M3_EnforcingCheckout.ForeColor = System.Drawing.Color.DarkRed
        Me.btn_M3_EnforcingCheckout.Location = New System.Drawing.Point(409, 191)
        Me.btn_M3_EnforcingCheckout.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M3_EnforcingCheckout.Name = "btn_M3_EnforcingCheckout"
        Me.btn_M3_EnforcingCheckout.Size = New System.Drawing.Size(109, 69)
        Me.btn_M3_EnforcingCheckout.TabIndex = 132
        Me.btn_M3_EnforcingCheckout.Text = "Enforcing Checkout"
        Me.btn_M3_EnforcingCheckout.UseVisualStyleBackColor = True
        Me.btn_M3_EnforcingCheckout.Visible = False
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.gb_M4_Datamation)
        Me.TabPage4.Controls.Add(Me.gb_M4_Recipe)
        Me.TabPage4.Location = New System.Drawing.Point(4, 25)
        Me.TabPage4.Margin = New System.Windows.Forms.Padding(4)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(4)
        Me.TabPage4.Size = New System.Drawing.Size(1148, 945)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "TabPage4"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'gb_M4_Datamation
        '
        Me.gb_M4_Datamation.Controls.Add(Me.gv_M4_showEvent)
        Me.gb_M4_Datamation.Controls.Add(Me.gv_M4_showData)
        Me.gb_M4_Datamation.Controls.Add(Me.btn_M4_Disconnect)
        Me.gb_M4_Datamation.Controls.Add(Me.txt_M4_dataPath)
        Me.gb_M4_Datamation.Controls.Add(Me.btn_M4_selectPath)
        Me.gb_M4_Datamation.Controls.Add(Me.txt_M4_scanSec)
        Me.gb_M4_Datamation.Controls.Add(Me.lab_M4_scanSec)
        Me.gb_M4_Datamation.Controls.Add(Me.btn_M4_Connect)
        Me.gb_M4_Datamation.Controls.Add(Me.Combo_M4_StationNo)
        Me.gb_M4_Datamation.Controls.Add(Me.lab_M4_plcStationNo)
        Me.gb_M4_Datamation.Location = New System.Drawing.Point(8, 589)
        Me.gb_M4_Datamation.Margin = New System.Windows.Forms.Padding(4)
        Me.gb_M4_Datamation.Name = "gb_M4_Datamation"
        Me.gb_M4_Datamation.Padding = New System.Windows.Forms.Padding(4)
        Me.gb_M4_Datamation.Size = New System.Drawing.Size(1128, 274)
        Me.gb_M4_Datamation.TabIndex = 26
        Me.gb_M4_Datamation.TabStop = False
        Me.gb_M4_Datamation.Text = "Datamation"
        '
        'gv_M4_showEvent
        '
        Me.gv_M4_showEvent.AllowUserToAddRows = False
        Me.gv_M4_showEvent.AllowUserToDeleteRows = False
        Me.gv_M4_showEvent.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gv_M4_showEvent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.gv_M4_showEvent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gv_M4_showEvent.Location = New System.Drawing.Point(515, 26)
        Me.gv_M4_showEvent.Margin = New System.Windows.Forms.Padding(4)
        Me.gv_M4_showEvent.Name = "gv_M4_showEvent"
        Me.gv_M4_showEvent.ReadOnly = True
        Me.gv_M4_showEvent.RowHeadersWidth = 51
        Me.gv_M4_showEvent.RowTemplate.Height = 24
        Me.gv_M4_showEvent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gv_M4_showEvent.Size = New System.Drawing.Size(601, 151)
        Me.gv_M4_showEvent.TabIndex = 21
        '
        'gv_M4_showData
        '
        Me.gv_M4_showData.AllowUserToAddRows = False
        Me.gv_M4_showData.AllowUserToDeleteRows = False
        Me.gv_M4_showData.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gv_M4_showData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.gv_M4_showData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gv_M4_showData.Location = New System.Drawing.Point(7, 26)
        Me.gv_M4_showData.Margin = New System.Windows.Forms.Padding(4)
        Me.gv_M4_showData.Name = "gv_M4_showData"
        Me.gv_M4_showData.ReadOnly = True
        Me.gv_M4_showData.RowHeadersWidth = 51
        Me.gv_M4_showData.RowTemplate.Height = 24
        Me.gv_M4_showData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gv_M4_showData.Size = New System.Drawing.Size(500, 235)
        Me.gv_M4_showData.TabIndex = 19
        '
        'btn_M4_Disconnect
        '
        Me.btn_M4_Disconnect.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M4_Disconnect.Enabled = False
        Me.btn_M4_Disconnect.Location = New System.Drawing.Point(1007, 185)
        Me.btn_M4_Disconnect.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M4_Disconnect.Name = "btn_M4_Disconnect"
        Me.btn_M4_Disconnect.Size = New System.Drawing.Size(109, 75)
        Me.btn_M4_Disconnect.TabIndex = 13
        Me.btn_M4_Disconnect.Text = "Disconnect"
        Me.btn_M4_Disconnect.UseVisualStyleBackColor = True
        '
        'txt_M4_dataPath
        '
        Me.txt_M4_dataPath.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_M4_dataPath.Location = New System.Drawing.Point(525, 234)
        Me.txt_M4_dataPath.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_dataPath.Name = "txt_M4_dataPath"
        Me.txt_M4_dataPath.Size = New System.Drawing.Size(259, 25)
        Me.txt_M4_dataPath.TabIndex = 11
        '
        'btn_M4_selectPath
        '
        Me.btn_M4_selectPath.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M4_selectPath.Location = New System.Drawing.Point(793, 231)
        Me.btn_M4_selectPath.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M4_selectPath.Name = "btn_M4_selectPath"
        Me.btn_M4_selectPath.Size = New System.Drawing.Size(88, 29)
        Me.btn_M4_selectPath.TabIndex = 12
        Me.btn_M4_selectPath.Text = "選擇路徑"
        Me.btn_M4_selectPath.UseVisualStyleBackColor = True
        '
        'txt_M4_scanSec
        '
        Me.txt_M4_scanSec.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_M4_scanSec.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_scanSec.Location = New System.Drawing.Point(637, 196)
        Me.txt_M4_scanSec.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_scanSec.Name = "txt_M4_scanSec"
        Me.txt_M4_scanSec.Size = New System.Drawing.Size(37, 25)
        Me.txt_M4_scanSec.TabIndex = 14
        '
        'lab_M4_scanSec
        '
        Me.lab_M4_scanSec.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lab_M4_scanSec.AutoSize = True
        Me.lab_M4_scanSec.Font = New System.Drawing.Font("新細明體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_scanSec.Location = New System.Drawing.Point(521, 200)
        Me.lab_M4_scanSec.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_scanSec.Name = "lab_M4_scanSec"
        Me.lab_M4_scanSec.Size = New System.Drawing.Size(120, 17)
        Me.lab_M4_scanSec.TabIndex = 15
        Me.lab_M4_scanSec.Text = "寫入間隔(秒)："
        '
        'btn_M4_Connect
        '
        Me.btn_M4_Connect.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_M4_Connect.Location = New System.Drawing.Point(889, 185)
        Me.btn_M4_Connect.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M4_Connect.Name = "btn_M4_Connect"
        Me.btn_M4_Connect.Size = New System.Drawing.Size(109, 75)
        Me.btn_M4_Connect.TabIndex = 16
        Me.btn_M4_Connect.Text = "Connect"
        Me.btn_M4_Connect.UseVisualStyleBackColor = True
        '
        'Combo_M4_StationNo
        '
        Me.Combo_M4_StationNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Combo_M4_StationNo.FormattingEnabled = True
        Me.Combo_M4_StationNo.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8"})
        Me.Combo_M4_StationNo.Location = New System.Drawing.Point(823, 196)
        Me.Combo_M4_StationNo.Margin = New System.Windows.Forms.Padding(4)
        Me.Combo_M4_StationNo.Name = "Combo_M4_StationNo"
        Me.Combo_M4_StationNo.Size = New System.Drawing.Size(57, 23)
        Me.Combo_M4_StationNo.TabIndex = 18
        Me.Combo_M4_StationNo.Text = " "
        '
        'lab_M4_plcStationNo
        '
        Me.lab_M4_plcStationNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lab_M4_plcStationNo.AutoSize = True
        Me.lab_M4_plcStationNo.Font = New System.Drawing.Font("新細明體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_plcStationNo.Location = New System.Drawing.Point(696, 200)
        Me.lab_M4_plcStationNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_plcStationNo.Name = "lab_M4_plcStationNo"
        Me.lab_M4_plcStationNo.Size = New System.Drawing.Size(131, 17)
        Me.lab_M4_plcStationNo.TabIndex = 17
        Me.lab_M4_plcStationNo.Text = "PLC Station No.："
        '
        'gb_M4_Recipe
        '
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_Door2DCode)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_Door2DCode)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_CarrierID)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_CarrierID)
        Me.gb_M4_Recipe.Controls.Add(Me.btn_M4_AddDataToProductionList)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_InputPiece)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_InputPiece)
        Me.gb_M4_Recipe.Controls.Add(Me.dv_M4_ProductionList)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_CheckInResult)
        Me.gb_M4_Recipe.Controls.Add(Me.btn_M4_Clean)
        Me.gb_M4_Recipe.Controls.Add(Me.Panel_M4_Auth)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_resultRecipeName)
        Me.gb_M4_Recipe.Controls.Add(Me.btn_M4_checkOK)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_lineID)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_lineID)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_procCode)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_procCode)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_machineNo)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_machineNo)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_nowTmpNowSection)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime6_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime5_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime4_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime3_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime2_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime1_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime6_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime5_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime4_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime3_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime2_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticAlarmTime1_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime6_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime5_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime4_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime3_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime2_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime1_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime6_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime5_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime4_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime3_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime2_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4thermostaticTime1_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime6_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime5_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime4_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime3_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime2_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime1_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime6_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime5_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime4_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime3_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime2_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingAlarmTime1_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime6_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime5_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime4_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime3_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime2_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime1_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime6_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime5_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime4_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime3_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime2_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4heatingTime1_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp6_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp5_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp4_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp3_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp2_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp1_2)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp6_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp5_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp4_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp3_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp2_1)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4targetTmp1_1)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_selectRecipeResult)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_工號)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_barcodeOPID)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_barcodeJobNo)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_barcodeJobNo)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_批號)
        Me.gb_M4_Recipe.Controls.Add(Me.txt_M4_料號)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_barcodeLotID)
        Me.gb_M4_Recipe.Controls.Add(Me.lab_M4_barcodePartNo)
        Me.gb_M4_Recipe.Controls.Add(Me.btn_M4_EnforcingCheckout)
        Me.gb_M4_Recipe.Location = New System.Drawing.Point(8, 4)
        Me.gb_M4_Recipe.Margin = New System.Windows.Forms.Padding(4)
        Me.gb_M4_Recipe.Name = "gb_M4_Recipe"
        Me.gb_M4_Recipe.Padding = New System.Windows.Forms.Padding(4)
        Me.gb_M4_Recipe.Size = New System.Drawing.Size(1128, 578)
        Me.gb_M4_Recipe.TabIndex = 25
        Me.gb_M4_Recipe.TabStop = False
        Me.gb_M4_Recipe.Text = "Recipe"
        '
        'txt_M4_Door2DCode
        '
        Me.txt_M4_Door2DCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_Door2DCode.Location = New System.Drawing.Point(101, 265)
        Me.txt_M4_Door2DCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_Door2DCode.Name = "txt_M4_Door2DCode"
        Me.txt_M4_Door2DCode.Size = New System.Drawing.Size(167, 25)
        Me.txt_M4_Door2DCode.TabIndex = 138
        '
        'lab_M4_Door2DCode
        '
        Me.lab_M4_Door2DCode.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_Door2DCode.Location = New System.Drawing.Point(2, 267)
        Me.lab_M4_Door2DCode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_Door2DCode.Name = "lab_M4_Door2DCode"
        Me.lab_M4_Door2DCode.Size = New System.Drawing.Size(89, 30)
        Me.lab_M4_Door2DCode.TabIndex = 139
        Me.lab_M4_Door2DCode.Text = "爐門條碼Door2D"
        '
        'lab_M4_CarrierID
        '
        Me.lab_M4_CarrierID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_CarrierID.Location = New System.Drawing.Point(4, 132)
        Me.lab_M4_CarrierID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_CarrierID.Name = "lab_M4_CarrierID"
        Me.lab_M4_CarrierID.Size = New System.Drawing.Size(49, 31)
        Me.lab_M4_CarrierID.TabIndex = 137
        Me.lab_M4_CarrierID.Text = "載具Carrier"
        '
        'txt_M4_CarrierID
        '
        Me.txt_M4_CarrierID.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_CarrierID.Location = New System.Drawing.Point(63, 130)
        Me.txt_M4_CarrierID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_CarrierID.Name = "txt_M4_CarrierID"
        Me.txt_M4_CarrierID.Size = New System.Drawing.Size(205, 25)
        Me.txt_M4_CarrierID.TabIndex = 136
        '
        'btn_M4_AddDataToProductionList
        '
        Me.btn_M4_AddDataToProductionList.Location = New System.Drawing.Point(116, 303)
        Me.btn_M4_AddDataToProductionList.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M4_AddDataToProductionList.Name = "btn_M4_AddDataToProductionList"
        Me.btn_M4_AddDataToProductionList.Size = New System.Drawing.Size(153, 50)
        Me.btn_M4_AddDataToProductionList.TabIndex = 133
        Me.btn_M4_AddDataToProductionList.Text = "加入生產列表       Add to Production list"
        Me.btn_M4_AddDataToProductionList.UseVisualStyleBackColor = True
        '
        'txt_M4_InputPiece
        '
        Me.txt_M4_InputPiece.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_InputPiece.Location = New System.Drawing.Point(101, 238)
        Me.txt_M4_InputPiece.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_InputPiece.Name = "txt_M4_InputPiece"
        Me.txt_M4_InputPiece.Size = New System.Drawing.Size(167, 25)
        Me.txt_M4_InputPiece.TabIndex = 131
        '
        'lab_M4_InputPiece
        '
        Me.lab_M4_InputPiece.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_InputPiece.Location = New System.Drawing.Point(4, 240)
        Me.lab_M4_InputPiece.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_InputPiece.Name = "lab_M4_InputPiece"
        Me.lab_M4_InputPiece.Size = New System.Drawing.Size(89, 30)
        Me.lab_M4_InputPiece.TabIndex = 130
        Me.lab_M4_InputPiece.Text = "放入數量InputUnits"
        '
        'dv_M4_ProductionList
        '
        Me.dv_M4_ProductionList.AllowUserToAddRows = False
        Me.dv_M4_ProductionList.AllowUserToDeleteRows = False
        Me.dv_M4_ProductionList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dv_M4_ProductionList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dv_M4_ProductionList.Location = New System.Drawing.Point(7, 390)
        Me.dv_M4_ProductionList.Margin = New System.Windows.Forms.Padding(4)
        Me.dv_M4_ProductionList.Name = "dv_M4_ProductionList"
        Me.dv_M4_ProductionList.ReadOnly = True
        Me.dv_M4_ProductionList.RowHeadersWidth = 51
        Me.dv_M4_ProductionList.RowTemplate.Height = 24
        Me.dv_M4_ProductionList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dv_M4_ProductionList.Size = New System.Drawing.Size(1108, 175)
        Me.dv_M4_ProductionList.TabIndex = 126
        '
        'lab_M4_CheckInResult
        '
        Me.lab_M4_CheckInResult.AutoSize = True
        Me.lab_M4_CheckInResult.Font = New System.Drawing.Font("微軟正黑體", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_CheckInResult.ForeColor = System.Drawing.Color.Red
        Me.lab_M4_CheckInResult.Location = New System.Drawing.Point(8, 365)
        Me.lab_M4_CheckInResult.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_CheckInResult.Name = "lab_M4_CheckInResult"
        Me.lab_M4_CheckInResult.Size = New System.Drawing.Size(122, 22)
        Me.lab_M4_CheckInResult.TabIndex = 124
        Me.lab_M4_CheckInResult.Text = "CheckInResult"
        Me.lab_M4_CheckInResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btn_M4_Clean
        '
        Me.btn_M4_Clean.Location = New System.Drawing.Point(8, 303)
        Me.btn_M4_Clean.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M4_Clean.Name = "btn_M4_Clean"
        Me.btn_M4_Clean.Size = New System.Drawing.Size(100, 29)
        Me.btn_M4_Clean.TabIndex = 123
        Me.btn_M4_Clean.Text = "CleanText"
        Me.btn_M4_Clean.UseVisualStyleBackColor = True
        '
        'Panel_M4_Auth
        '
        Me.Panel_M4_Auth.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel_M4_Auth.Controls.Add(Me.lab_M4_PWD)
        Me.Panel_M4_Auth.Controls.Add(Me.lab_M4_UID)
        Me.Panel_M4_Auth.Controls.Add(Me.btn_M4_cmd_Auth)
        Me.Panel_M4_Auth.Controls.Add(Me.btn_M4_cmd_Cancel)
        Me.Panel_M4_Auth.Controls.Add(Me.txt_M4_PWD)
        Me.Panel_M4_Auth.Controls.Add(Me.txt_M4_UID)
        Me.Panel_M4_Auth.Controls.Add(Me.lab_M4_Acme)
        Me.Panel_M4_Auth.Location = New System.Drawing.Point(445, 191)
        Me.Panel_M4_Auth.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel_M4_Auth.Name = "Panel_M4_Auth"
        Me.Panel_M4_Auth.Size = New System.Drawing.Size(349, 178)
        Me.Panel_M4_Auth.TabIndex = 122
        Me.Panel_M4_Auth.Visible = False
        '
        'lab_M4_PWD
        '
        Me.lab_M4_PWD.AutoSize = True
        Me.lab_M4_PWD.Font = New System.Drawing.Font("新細明體", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_PWD.Location = New System.Drawing.Point(20, 86)
        Me.lab_M4_PWD.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_PWD.Name = "lab_M4_PWD"
        Me.lab_M4_PWD.Size = New System.Drawing.Size(98, 24)
        Me.lab_M4_PWD.TabIndex = 6
        Me.lab_M4_PWD.Text = "密碼 PW"
        '
        'lab_M4_UID
        '
        Me.lab_M4_UID.AutoSize = True
        Me.lab_M4_UID.Font = New System.Drawing.Font("新細明體", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_UID.Location = New System.Drawing.Point(20, 51)
        Me.lab_M4_UID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_UID.Name = "lab_M4_UID"
        Me.lab_M4_UID.Size = New System.Drawing.Size(88, 24)
        Me.lab_M4_UID.TabIndex = 5
        Me.lab_M4_UID.Text = "帳號 ID"
        '
        'btn_M4_cmd_Auth
        '
        Me.btn_M4_cmd_Auth.Font = New System.Drawing.Font("新細明體", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_M4_cmd_Auth.Location = New System.Drawing.Point(221, 120)
        Me.btn_M4_cmd_Auth.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M4_cmd_Auth.Name = "btn_M4_cmd_Auth"
        Me.btn_M4_cmd_Auth.Size = New System.Drawing.Size(97, 39)
        Me.btn_M4_cmd_Auth.TabIndex = 4
        Me.btn_M4_cmd_Auth.Text = "OK"
        Me.btn_M4_cmd_Auth.UseVisualStyleBackColor = True
        '
        'btn_M4_cmd_Cancel
        '
        Me.btn_M4_cmd_Cancel.Font = New System.Drawing.Font("新細明體", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btn_M4_cmd_Cancel.Location = New System.Drawing.Point(109, 121)
        Me.btn_M4_cmd_Cancel.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M4_cmd_Cancel.Name = "btn_M4_cmd_Cancel"
        Me.btn_M4_cmd_Cancel.Size = New System.Drawing.Size(97, 39)
        Me.btn_M4_cmd_Cancel.TabIndex = 3
        Me.btn_M4_cmd_Cancel.Text = "Cancel"
        Me.btn_M4_cmd_Cancel.UseVisualStyleBackColor = True
        '
        'txt_M4_PWD
        '
        Me.txt_M4_PWD.Location = New System.Drawing.Point(125, 82)
        Me.txt_M4_PWD.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_PWD.Name = "txt_M4_PWD"
        Me.txt_M4_PWD.Size = New System.Drawing.Size(192, 25)
        Me.txt_M4_PWD.TabIndex = 2
        Me.txt_M4_PWD.UseSystemPasswordChar = True
        '
        'txt_M4_UID
        '
        Me.txt_M4_UID.Location = New System.Drawing.Point(125, 48)
        Me.txt_M4_UID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_UID.Name = "txt_M4_UID"
        Me.txt_M4_UID.Size = New System.Drawing.Size(192, 25)
        Me.txt_M4_UID.TabIndex = 1
        '
        'lab_M4_Acme
        '
        Me.lab_M4_Acme.BackColor = System.Drawing.SystemColors.Highlight
        Me.lab_M4_Acme.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_Acme.ForeColor = System.Drawing.Color.White
        Me.lab_M4_Acme.Location = New System.Drawing.Point(-3, 0)
        Me.lab_M4_Acme.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_Acme.Name = "lab_M4_Acme"
        Me.lab_M4_Acme.Size = New System.Drawing.Size(351, 31)
        Me.lab_M4_Acme.TabIndex = 0
        Me.lab_M4_Acme.Text = "請輸入愉進 帳號/密碼"
        Me.lab_M4_Acme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lab_M4_resultRecipeName
        '
        Me.lab_M4_resultRecipeName.AutoSize = True
        Me.lab_M4_resultRecipeName.Font = New System.Drawing.Font("新細明體", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_resultRecipeName.Location = New System.Drawing.Point(580, 201)
        Me.lab_M4_resultRecipeName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_resultRecipeName.Name = "lab_M4_resultRecipeName"
        Me.lab_M4_resultRecipeName.Size = New System.Drawing.Size(206, 44)
        Me.lab_M4_resultRecipeName.TabIndex = 121
        Me.lab_M4_resultRecipeName.Text = "配方名稱:"
        '
        'btn_M4_checkOK
        '
        Me.btn_M4_checkOK.Location = New System.Drawing.Point(292, 191)
        Me.btn_M4_checkOK.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M4_checkOK.Name = "btn_M4_checkOK"
        Me.btn_M4_checkOK.Size = New System.Drawing.Size(109, 69)
        Me.btn_M4_checkOK.TabIndex = 120
        Me.btn_M4_checkOK.Text = "MES 過帳"
        Me.btn_M4_checkOK.UseVisualStyleBackColor = True
        '
        'txt_M4_lineID
        '
        Me.txt_M4_lineID.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_lineID.Location = New System.Drawing.Point(63, 211)
        Me.txt_M4_lineID.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_lineID.Name = "txt_M4_lineID"
        Me.txt_M4_lineID.ReadOnly = True
        Me.txt_M4_lineID.Size = New System.Drawing.Size(205, 25)
        Me.txt_M4_lineID.TabIndex = 119
        '
        'lab_M4_lineID
        '
        Me.lab_M4_lineID.AutoSize = True
        Me.lab_M4_lineID.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_lineID.Location = New System.Drawing.Point(4, 213)
        Me.lab_M4_lineID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_lineID.Name = "lab_M4_lineID"
        Me.lab_M4_lineID.Size = New System.Drawing.Size(54, 17)
        Me.lab_M4_lineID.TabIndex = 118
        Me.lab_M4_lineID.Text = "LineID"
        '
        'txt_M4_procCode
        '
        Me.txt_M4_procCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_procCode.Location = New System.Drawing.Point(63, 184)
        Me.txt_M4_procCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_procCode.Name = "txt_M4_procCode"
        Me.txt_M4_procCode.ReadOnly = True
        Me.txt_M4_procCode.Size = New System.Drawing.Size(205, 25)
        Me.txt_M4_procCode.TabIndex = 117
        '
        'lab_M4_procCode
        '
        Me.lab_M4_procCode.AutoSize = True
        Me.lab_M4_procCode.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_procCode.Location = New System.Drawing.Point(4, 186)
        Me.lab_M4_procCode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_procCode.Name = "lab_M4_procCode"
        Me.lab_M4_procCode.Size = New System.Drawing.Size(42, 17)
        Me.lab_M4_procCode.TabIndex = 116
        Me.lab_M4_procCode.Text = "站別"
        '
        'txt_M4_machineNo
        '
        Me.txt_M4_machineNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_machineNo.Location = New System.Drawing.Point(101, 157)
        Me.txt_M4_machineNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_machineNo.Name = "txt_M4_machineNo"
        Me.txt_M4_machineNo.ReadOnly = True
        Me.txt_M4_machineNo.Size = New System.Drawing.Size(167, 25)
        Me.txt_M4_machineNo.TabIndex = 115
        '
        'lab_M4_machineNo
        '
        Me.lab_M4_machineNo.AutoSize = True
        Me.lab_M4_machineNo.Font = New System.Drawing.Font("新細明體", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_machineNo.Location = New System.Drawing.Point(4, 159)
        Me.lab_M4_machineNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_machineNo.Name = "lab_M4_machineNo"
        Me.lab_M4_machineNo.Size = New System.Drawing.Size(76, 17)
        Me.lab_M4_machineNo.TabIndex = 114
        Me.lab_M4_machineNo.Text = "機台代碼"
        '
        'lab_M4_nowTmpNowSection
        '
        Me.lab_M4_nowTmpNowSection.AutoSize = True
        Me.lab_M4_nowTmpNowSection.Font = New System.Drawing.Font("新細明體", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_nowTmpNowSection.Location = New System.Drawing.Point(287, 332)
        Me.lab_M4_nowTmpNowSection.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_nowTmpNowSection.Name = "lab_M4_nowTmpNowSection"
        Me.lab_M4_nowTmpNowSection.Size = New System.Drawing.Size(445, 30)
        Me.lab_M4_nowTmpNowSection.TabIndex = 108
        Me.lab_M4_nowTmpNowSection.Text = "目前溫度:   目前段數:   使用段數:"
        '
        'lab_M4thermostaticAlarmTime6_2
        '
        Me.lab_M4thermostaticAlarmTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticAlarmTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime6_2.Location = New System.Drawing.Point(1065, 148)
        Me.lab_M4thermostaticAlarmTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime6_2.Name = "lab_M4thermostaticAlarmTime6_2"
        Me.lab_M4thermostaticAlarmTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticAlarmTime6_2.TabIndex = 106
        Me.lab_M4thermostaticAlarmTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticAlarmTime5_2
        '
        Me.lab_M4thermostaticAlarmTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticAlarmTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime5_2.Location = New System.Drawing.Point(1065, 122)
        Me.lab_M4thermostaticAlarmTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime5_2.Name = "lab_M4thermostaticAlarmTime5_2"
        Me.lab_M4thermostaticAlarmTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticAlarmTime5_2.TabIndex = 105
        Me.lab_M4thermostaticAlarmTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticAlarmTime4_2
        '
        Me.lab_M4thermostaticAlarmTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticAlarmTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime4_2.Location = New System.Drawing.Point(1065, 98)
        Me.lab_M4thermostaticAlarmTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime4_2.Name = "lab_M4thermostaticAlarmTime4_2"
        Me.lab_M4thermostaticAlarmTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticAlarmTime4_2.TabIndex = 104
        Me.lab_M4thermostaticAlarmTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticAlarmTime3_2
        '
        Me.lab_M4thermostaticAlarmTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticAlarmTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime3_2.Location = New System.Drawing.Point(1065, 72)
        Me.lab_M4thermostaticAlarmTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime3_2.Name = "lab_M4thermostaticAlarmTime3_2"
        Me.lab_M4thermostaticAlarmTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticAlarmTime3_2.TabIndex = 103
        Me.lab_M4thermostaticAlarmTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticAlarmTime2_2
        '
        Me.lab_M4thermostaticAlarmTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticAlarmTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime2_2.Location = New System.Drawing.Point(1065, 48)
        Me.lab_M4thermostaticAlarmTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime2_2.Name = "lab_M4thermostaticAlarmTime2_2"
        Me.lab_M4thermostaticAlarmTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticAlarmTime2_2.TabIndex = 102
        Me.lab_M4thermostaticAlarmTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticAlarmTime1_2
        '
        Me.lab_M4thermostaticAlarmTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticAlarmTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime1_2.Location = New System.Drawing.Point(1065, 22)
        Me.lab_M4thermostaticAlarmTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime1_2.Name = "lab_M4thermostaticAlarmTime1_2"
        Me.lab_M4thermostaticAlarmTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticAlarmTime1_2.TabIndex = 101
        Me.lab_M4thermostaticAlarmTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticAlarmTime6_1
        '
        Me.lab_M4thermostaticAlarmTime6_1.AutoSize = True
        Me.lab_M4thermostaticAlarmTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime6_1.Location = New System.Drawing.Point(931, 148)
        Me.lab_M4thermostaticAlarmTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime6_1.Name = "lab_M4thermostaticAlarmTime6_1"
        Me.lab_M4thermostaticAlarmTime6_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4thermostaticAlarmTime6_1.TabIndex = 100
        Me.lab_M4thermostaticAlarmTime6_1.Text = "恆溫警報時間6"
        '
        'lab_M4thermostaticAlarmTime5_1
        '
        Me.lab_M4thermostaticAlarmTime5_1.AutoSize = True
        Me.lab_M4thermostaticAlarmTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime5_1.Location = New System.Drawing.Point(931, 122)
        Me.lab_M4thermostaticAlarmTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime5_1.Name = "lab_M4thermostaticAlarmTime5_1"
        Me.lab_M4thermostaticAlarmTime5_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4thermostaticAlarmTime5_1.TabIndex = 99
        Me.lab_M4thermostaticAlarmTime5_1.Text = "恆溫警報時間5"
        '
        'lab_M4thermostaticAlarmTime4_1
        '
        Me.lab_M4thermostaticAlarmTime4_1.AutoSize = True
        Me.lab_M4thermostaticAlarmTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime4_1.Location = New System.Drawing.Point(931, 98)
        Me.lab_M4thermostaticAlarmTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime4_1.Name = "lab_M4thermostaticAlarmTime4_1"
        Me.lab_M4thermostaticAlarmTime4_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4thermostaticAlarmTime4_1.TabIndex = 98
        Me.lab_M4thermostaticAlarmTime4_1.Text = "恆溫警報時間4"
        '
        'lab_M4thermostaticAlarmTime3_1
        '
        Me.lab_M4thermostaticAlarmTime3_1.AutoSize = True
        Me.lab_M4thermostaticAlarmTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime3_1.Location = New System.Drawing.Point(931, 72)
        Me.lab_M4thermostaticAlarmTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime3_1.Name = "lab_M4thermostaticAlarmTime3_1"
        Me.lab_M4thermostaticAlarmTime3_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4thermostaticAlarmTime3_1.TabIndex = 97
        Me.lab_M4thermostaticAlarmTime3_1.Text = "恆溫警報時間3"
        '
        'lab_M4thermostaticAlarmTime2_1
        '
        Me.lab_M4thermostaticAlarmTime2_1.AutoSize = True
        Me.lab_M4thermostaticAlarmTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime2_1.Location = New System.Drawing.Point(931, 48)
        Me.lab_M4thermostaticAlarmTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime2_1.Name = "lab_M4thermostaticAlarmTime2_1"
        Me.lab_M4thermostaticAlarmTime2_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4thermostaticAlarmTime2_1.TabIndex = 96
        Me.lab_M4thermostaticAlarmTime2_1.Text = "恆溫警報時間2"
        '
        'lab_M4thermostaticAlarmTime1_1
        '
        Me.lab_M4thermostaticAlarmTime1_1.AutoSize = True
        Me.lab_M4thermostaticAlarmTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticAlarmTime1_1.Location = New System.Drawing.Point(931, 22)
        Me.lab_M4thermostaticAlarmTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticAlarmTime1_1.Name = "lab_M4thermostaticAlarmTime1_1"
        Me.lab_M4thermostaticAlarmTime1_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4thermostaticAlarmTime1_1.TabIndex = 95
        Me.lab_M4thermostaticAlarmTime1_1.Text = "恆溫警報時間1"
        '
        'lab_M4thermostaticTime6_2
        '
        Me.lab_M4thermostaticTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime6_2.Location = New System.Drawing.Point(872, 148)
        Me.lab_M4thermostaticTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime6_2.Name = "lab_M4thermostaticTime6_2"
        Me.lab_M4thermostaticTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticTime6_2.TabIndex = 94
        Me.lab_M4thermostaticTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticTime5_2
        '
        Me.lab_M4thermostaticTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime5_2.Location = New System.Drawing.Point(872, 122)
        Me.lab_M4thermostaticTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime5_2.Name = "lab_M4thermostaticTime5_2"
        Me.lab_M4thermostaticTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticTime5_2.TabIndex = 93
        Me.lab_M4thermostaticTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticTime4_2
        '
        Me.lab_M4thermostaticTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime4_2.Location = New System.Drawing.Point(872, 98)
        Me.lab_M4thermostaticTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime4_2.Name = "lab_M4thermostaticTime4_2"
        Me.lab_M4thermostaticTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticTime4_2.TabIndex = 92
        Me.lab_M4thermostaticTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticTime3_2
        '
        Me.lab_M4thermostaticTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime3_2.Location = New System.Drawing.Point(872, 72)
        Me.lab_M4thermostaticTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime3_2.Name = "lab_M4thermostaticTime3_2"
        Me.lab_M4thermostaticTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticTime3_2.TabIndex = 91
        Me.lab_M4thermostaticTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticTime2_2
        '
        Me.lab_M4thermostaticTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime2_2.Location = New System.Drawing.Point(872, 48)
        Me.lab_M4thermostaticTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime2_2.Name = "lab_M4thermostaticTime2_2"
        Me.lab_M4thermostaticTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticTime2_2.TabIndex = 90
        Me.lab_M4thermostaticTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticTime1_2
        '
        Me.lab_M4thermostaticTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4thermostaticTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime1_2.Location = New System.Drawing.Point(872, 22)
        Me.lab_M4thermostaticTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime1_2.Name = "lab_M4thermostaticTime1_2"
        Me.lab_M4thermostaticTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4thermostaticTime1_2.TabIndex = 89
        Me.lab_M4thermostaticTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4thermostaticTime6_1
        '
        Me.lab_M4thermostaticTime6_1.AutoSize = True
        Me.lab_M4thermostaticTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime6_1.Location = New System.Drawing.Point(777, 148)
        Me.lab_M4thermostaticTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime6_1.Name = "lab_M4thermostaticTime6_1"
        Me.lab_M4thermostaticTime6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4thermostaticTime6_1.TabIndex = 88
        Me.lab_M4thermostaticTime6_1.Text = "恆溫時間6"
        '
        'lab_M4thermostaticTime5_1
        '
        Me.lab_M4thermostaticTime5_1.AutoSize = True
        Me.lab_M4thermostaticTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime5_1.Location = New System.Drawing.Point(777, 122)
        Me.lab_M4thermostaticTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime5_1.Name = "lab_M4thermostaticTime5_1"
        Me.lab_M4thermostaticTime5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4thermostaticTime5_1.TabIndex = 87
        Me.lab_M4thermostaticTime5_1.Text = "恆溫時間5"
        '
        'lab_M4thermostaticTime4_1
        '
        Me.lab_M4thermostaticTime4_1.AutoSize = True
        Me.lab_M4thermostaticTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime4_1.Location = New System.Drawing.Point(777, 98)
        Me.lab_M4thermostaticTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime4_1.Name = "lab_M4thermostaticTime4_1"
        Me.lab_M4thermostaticTime4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4thermostaticTime4_1.TabIndex = 86
        Me.lab_M4thermostaticTime4_1.Text = "恆溫時間4"
        '
        'lab_M4thermostaticTime3_1
        '
        Me.lab_M4thermostaticTime3_1.AutoSize = True
        Me.lab_M4thermostaticTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime3_1.Location = New System.Drawing.Point(777, 72)
        Me.lab_M4thermostaticTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime3_1.Name = "lab_M4thermostaticTime3_1"
        Me.lab_M4thermostaticTime3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4thermostaticTime3_1.TabIndex = 85
        Me.lab_M4thermostaticTime3_1.Text = "恆溫時間3"
        '
        'lab_M4thermostaticTime2_1
        '
        Me.lab_M4thermostaticTime2_1.AutoSize = True
        Me.lab_M4thermostaticTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime2_1.Location = New System.Drawing.Point(777, 48)
        Me.lab_M4thermostaticTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime2_1.Name = "lab_M4thermostaticTime2_1"
        Me.lab_M4thermostaticTime2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4thermostaticTime2_1.TabIndex = 84
        Me.lab_M4thermostaticTime2_1.Text = "恆溫時間2"
        '
        'lab_M4thermostaticTime1_1
        '
        Me.lab_M4thermostaticTime1_1.AutoSize = True
        Me.lab_M4thermostaticTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4thermostaticTime1_1.Location = New System.Drawing.Point(777, 22)
        Me.lab_M4thermostaticTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4thermostaticTime1_1.Name = "lab_M4thermostaticTime1_1"
        Me.lab_M4thermostaticTime1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4thermostaticTime1_1.TabIndex = 83
        Me.lab_M4thermostaticTime1_1.Text = "恆溫時間1"
        '
        'lab_M4heatingAlarmTime6_2
        '
        Me.lab_M4heatingAlarmTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingAlarmTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime6_2.Location = New System.Drawing.Point(719, 148)
        Me.lab_M4heatingAlarmTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime6_2.Name = "lab_M4heatingAlarmTime6_2"
        Me.lab_M4heatingAlarmTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingAlarmTime6_2.TabIndex = 82
        Me.lab_M4heatingAlarmTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingAlarmTime5_2
        '
        Me.lab_M4heatingAlarmTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingAlarmTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime5_2.Location = New System.Drawing.Point(719, 122)
        Me.lab_M4heatingAlarmTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime5_2.Name = "lab_M4heatingAlarmTime5_2"
        Me.lab_M4heatingAlarmTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingAlarmTime5_2.TabIndex = 81
        Me.lab_M4heatingAlarmTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingAlarmTime4_2
        '
        Me.lab_M4heatingAlarmTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingAlarmTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime4_2.Location = New System.Drawing.Point(719, 98)
        Me.lab_M4heatingAlarmTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime4_2.Name = "lab_M4heatingAlarmTime4_2"
        Me.lab_M4heatingAlarmTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingAlarmTime4_2.TabIndex = 80
        Me.lab_M4heatingAlarmTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingAlarmTime3_2
        '
        Me.lab_M4heatingAlarmTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingAlarmTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime3_2.Location = New System.Drawing.Point(719, 72)
        Me.lab_M4heatingAlarmTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime3_2.Name = "lab_M4heatingAlarmTime3_2"
        Me.lab_M4heatingAlarmTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingAlarmTime3_2.TabIndex = 79
        Me.lab_M4heatingAlarmTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingAlarmTime2_2
        '
        Me.lab_M4heatingAlarmTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingAlarmTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime2_2.Location = New System.Drawing.Point(719, 48)
        Me.lab_M4heatingAlarmTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime2_2.Name = "lab_M4heatingAlarmTime2_2"
        Me.lab_M4heatingAlarmTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingAlarmTime2_2.TabIndex = 78
        Me.lab_M4heatingAlarmTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingAlarmTime1_2
        '
        Me.lab_M4heatingAlarmTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingAlarmTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime1_2.Location = New System.Drawing.Point(719, 22)
        Me.lab_M4heatingAlarmTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime1_2.Name = "lab_M4heatingAlarmTime1_2"
        Me.lab_M4heatingAlarmTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingAlarmTime1_2.TabIndex = 77
        Me.lab_M4heatingAlarmTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingAlarmTime6_1
        '
        Me.lab_M4heatingAlarmTime6_1.AutoSize = True
        Me.lab_M4heatingAlarmTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime6_1.Location = New System.Drawing.Point(584, 148)
        Me.lab_M4heatingAlarmTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime6_1.Name = "lab_M4heatingAlarmTime6_1"
        Me.lab_M4heatingAlarmTime6_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4heatingAlarmTime6_1.TabIndex = 76
        Me.lab_M4heatingAlarmTime6_1.Text = "昇溫警報時間6"
        '
        'lab_M4heatingAlarmTime5_1
        '
        Me.lab_M4heatingAlarmTime5_1.AutoSize = True
        Me.lab_M4heatingAlarmTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime5_1.Location = New System.Drawing.Point(584, 122)
        Me.lab_M4heatingAlarmTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime5_1.Name = "lab_M4heatingAlarmTime5_1"
        Me.lab_M4heatingAlarmTime5_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4heatingAlarmTime5_1.TabIndex = 75
        Me.lab_M4heatingAlarmTime5_1.Text = "昇溫警報時間5"
        '
        'lab_M4heatingAlarmTime4_1
        '
        Me.lab_M4heatingAlarmTime4_1.AutoSize = True
        Me.lab_M4heatingAlarmTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime4_1.Location = New System.Drawing.Point(584, 98)
        Me.lab_M4heatingAlarmTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime4_1.Name = "lab_M4heatingAlarmTime4_1"
        Me.lab_M4heatingAlarmTime4_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4heatingAlarmTime4_1.TabIndex = 74
        Me.lab_M4heatingAlarmTime4_1.Text = "昇溫警報時間4"
        '
        'lab_M4heatingAlarmTime3_1
        '
        Me.lab_M4heatingAlarmTime3_1.AutoSize = True
        Me.lab_M4heatingAlarmTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime3_1.Location = New System.Drawing.Point(584, 72)
        Me.lab_M4heatingAlarmTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime3_1.Name = "lab_M4heatingAlarmTime3_1"
        Me.lab_M4heatingAlarmTime3_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4heatingAlarmTime3_1.TabIndex = 73
        Me.lab_M4heatingAlarmTime3_1.Text = "昇溫警報時間3"
        '
        'lab_M4heatingAlarmTime2_1
        '
        Me.lab_M4heatingAlarmTime2_1.AutoSize = True
        Me.lab_M4heatingAlarmTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime2_1.Location = New System.Drawing.Point(584, 48)
        Me.lab_M4heatingAlarmTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime2_1.Name = "lab_M4heatingAlarmTime2_1"
        Me.lab_M4heatingAlarmTime2_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4heatingAlarmTime2_1.TabIndex = 72
        Me.lab_M4heatingAlarmTime2_1.Text = "昇溫警報時間2"
        '
        'lab_M4heatingAlarmTime1_1
        '
        Me.lab_M4heatingAlarmTime1_1.AutoSize = True
        Me.lab_M4heatingAlarmTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingAlarmTime1_1.Location = New System.Drawing.Point(584, 22)
        Me.lab_M4heatingAlarmTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingAlarmTime1_1.Name = "lab_M4heatingAlarmTime1_1"
        Me.lab_M4heatingAlarmTime1_1.Size = New System.Drawing.Size(132, 19)
        Me.lab_M4heatingAlarmTime1_1.TabIndex = 71
        Me.lab_M4heatingAlarmTime1_1.Text = "昇溫警報時間1"
        '
        'lab_M4heatingTime6_2
        '
        Me.lab_M4heatingTime6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingTime6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime6_2.Location = New System.Drawing.Point(525, 148)
        Me.lab_M4heatingTime6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime6_2.Name = "lab_M4heatingTime6_2"
        Me.lab_M4heatingTime6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingTime6_2.TabIndex = 70
        Me.lab_M4heatingTime6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingTime5_2
        '
        Me.lab_M4heatingTime5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingTime5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime5_2.Location = New System.Drawing.Point(525, 122)
        Me.lab_M4heatingTime5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime5_2.Name = "lab_M4heatingTime5_2"
        Me.lab_M4heatingTime5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingTime5_2.TabIndex = 69
        Me.lab_M4heatingTime5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingTime4_2
        '
        Me.lab_M4heatingTime4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingTime4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime4_2.Location = New System.Drawing.Point(525, 98)
        Me.lab_M4heatingTime4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime4_2.Name = "lab_M4heatingTime4_2"
        Me.lab_M4heatingTime4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingTime4_2.TabIndex = 68
        Me.lab_M4heatingTime4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingTime3_2
        '
        Me.lab_M4heatingTime3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingTime3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime3_2.Location = New System.Drawing.Point(525, 72)
        Me.lab_M4heatingTime3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime3_2.Name = "lab_M4heatingTime3_2"
        Me.lab_M4heatingTime3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingTime3_2.TabIndex = 67
        Me.lab_M4heatingTime3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingTime2_2
        '
        Me.lab_M4heatingTime2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingTime2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime2_2.Location = New System.Drawing.Point(525, 48)
        Me.lab_M4heatingTime2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime2_2.Name = "lab_M4heatingTime2_2"
        Me.lab_M4heatingTime2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingTime2_2.TabIndex = 66
        Me.lab_M4heatingTime2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingTime1_2
        '
        Me.lab_M4heatingTime1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4heatingTime1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime1_2.Location = New System.Drawing.Point(525, 22)
        Me.lab_M4heatingTime1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime1_2.Name = "lab_M4heatingTime1_2"
        Me.lab_M4heatingTime1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4heatingTime1_2.TabIndex = 65
        Me.lab_M4heatingTime1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4heatingTime6_1
        '
        Me.lab_M4heatingTime6_1.AutoSize = True
        Me.lab_M4heatingTime6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime6_1.Location = New System.Drawing.Point(431, 148)
        Me.lab_M4heatingTime6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime6_1.Name = "lab_M4heatingTime6_1"
        Me.lab_M4heatingTime6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4heatingTime6_1.TabIndex = 64
        Me.lab_M4heatingTime6_1.Text = "昇溫時間6"
        '
        'lab_M4heatingTime5_1
        '
        Me.lab_M4heatingTime5_1.AutoSize = True
        Me.lab_M4heatingTime5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime5_1.Location = New System.Drawing.Point(431, 122)
        Me.lab_M4heatingTime5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime5_1.Name = "lab_M4heatingTime5_1"
        Me.lab_M4heatingTime5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4heatingTime5_1.TabIndex = 63
        Me.lab_M4heatingTime5_1.Text = "昇溫時間5"
        '
        'lab_M4heatingTime4_1
        '
        Me.lab_M4heatingTime4_1.AutoSize = True
        Me.lab_M4heatingTime4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime4_1.Location = New System.Drawing.Point(431, 98)
        Me.lab_M4heatingTime4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime4_1.Name = "lab_M4heatingTime4_1"
        Me.lab_M4heatingTime4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4heatingTime4_1.TabIndex = 62
        Me.lab_M4heatingTime4_1.Text = "昇溫時間4"
        '
        'lab_M4heatingTime3_1
        '
        Me.lab_M4heatingTime3_1.AutoSize = True
        Me.lab_M4heatingTime3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime3_1.Location = New System.Drawing.Point(431, 72)
        Me.lab_M4heatingTime3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime3_1.Name = "lab_M4heatingTime3_1"
        Me.lab_M4heatingTime3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4heatingTime3_1.TabIndex = 61
        Me.lab_M4heatingTime3_1.Text = "昇溫時間3"
        '
        'lab_M4heatingTime2_1
        '
        Me.lab_M4heatingTime2_1.AutoSize = True
        Me.lab_M4heatingTime2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime2_1.Location = New System.Drawing.Point(431, 48)
        Me.lab_M4heatingTime2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime2_1.Name = "lab_M4heatingTime2_1"
        Me.lab_M4heatingTime2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4heatingTime2_1.TabIndex = 60
        Me.lab_M4heatingTime2_1.Text = "昇溫時間2"
        '
        'lab_M4heatingTime1_1
        '
        Me.lab_M4heatingTime1_1.AutoSize = True
        Me.lab_M4heatingTime1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4heatingTime1_1.Location = New System.Drawing.Point(431, 22)
        Me.lab_M4heatingTime1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4heatingTime1_1.Name = "lab_M4heatingTime1_1"
        Me.lab_M4heatingTime1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4heatingTime1_1.TabIndex = 59
        Me.lab_M4heatingTime1_1.Text = "昇溫時間1"
        '
        'lab_M4targetTmp6_2
        '
        Me.lab_M4targetTmp6_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4targetTmp6_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp6_2.Location = New System.Drawing.Point(372, 148)
        Me.lab_M4targetTmp6_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp6_2.Name = "lab_M4targetTmp6_2"
        Me.lab_M4targetTmp6_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4targetTmp6_2.TabIndex = 58
        Me.lab_M4targetTmp6_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4targetTmp5_2
        '
        Me.lab_M4targetTmp5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4targetTmp5_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp5_2.Location = New System.Drawing.Point(372, 122)
        Me.lab_M4targetTmp5_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp5_2.Name = "lab_M4targetTmp5_2"
        Me.lab_M4targetTmp5_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4targetTmp5_2.TabIndex = 57
        Me.lab_M4targetTmp5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4targetTmp4_2
        '
        Me.lab_M4targetTmp4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4targetTmp4_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp4_2.Location = New System.Drawing.Point(372, 98)
        Me.lab_M4targetTmp4_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp4_2.Name = "lab_M4targetTmp4_2"
        Me.lab_M4targetTmp4_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4targetTmp4_2.TabIndex = 56
        Me.lab_M4targetTmp4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4targetTmp3_2
        '
        Me.lab_M4targetTmp3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4targetTmp3_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp3_2.Location = New System.Drawing.Point(372, 72)
        Me.lab_M4targetTmp3_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp3_2.Name = "lab_M4targetTmp3_2"
        Me.lab_M4targetTmp3_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4targetTmp3_2.TabIndex = 55
        Me.lab_M4targetTmp3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4targetTmp2_2
        '
        Me.lab_M4targetTmp2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4targetTmp2_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp2_2.Location = New System.Drawing.Point(372, 48)
        Me.lab_M4targetTmp2_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp2_2.Name = "lab_M4targetTmp2_2"
        Me.lab_M4targetTmp2_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4targetTmp2_2.TabIndex = 54
        Me.lab_M4targetTmp2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4targetTmp1_2
        '
        Me.lab_M4targetTmp1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lab_M4targetTmp1_2.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp1_2.Location = New System.Drawing.Point(372, 22)
        Me.lab_M4targetTmp1_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp1_2.Name = "lab_M4targetTmp1_2"
        Me.lab_M4targetTmp1_2.Size = New System.Drawing.Size(50, 18)
        Me.lab_M4targetTmp1_2.TabIndex = 53
        Me.lab_M4targetTmp1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lab_M4targetTmp6_1
        '
        Me.lab_M4targetTmp6_1.AutoSize = True
        Me.lab_M4targetTmp6_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp6_1.Location = New System.Drawing.Point(277, 148)
        Me.lab_M4targetTmp6_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp6_1.Name = "lab_M4targetTmp6_1"
        Me.lab_M4targetTmp6_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4targetTmp6_1.TabIndex = 52
        Me.lab_M4targetTmp6_1.Text = "目標溫度6"
        '
        'lab_M4targetTmp5_1
        '
        Me.lab_M4targetTmp5_1.AutoSize = True
        Me.lab_M4targetTmp5_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp5_1.Location = New System.Drawing.Point(277, 122)
        Me.lab_M4targetTmp5_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp5_1.Name = "lab_M4targetTmp5_1"
        Me.lab_M4targetTmp5_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4targetTmp5_1.TabIndex = 51
        Me.lab_M4targetTmp5_1.Text = "目標溫度5"
        '
        'lab_M4targetTmp4_1
        '
        Me.lab_M4targetTmp4_1.AutoSize = True
        Me.lab_M4targetTmp4_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp4_1.Location = New System.Drawing.Point(277, 98)
        Me.lab_M4targetTmp4_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp4_1.Name = "lab_M4targetTmp4_1"
        Me.lab_M4targetTmp4_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4targetTmp4_1.TabIndex = 50
        Me.lab_M4targetTmp4_1.Text = "目標溫度4"
        '
        'lab_M4targetTmp3_1
        '
        Me.lab_M4targetTmp3_1.AutoSize = True
        Me.lab_M4targetTmp3_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp3_1.Location = New System.Drawing.Point(277, 72)
        Me.lab_M4targetTmp3_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp3_1.Name = "lab_M4targetTmp3_1"
        Me.lab_M4targetTmp3_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4targetTmp3_1.TabIndex = 49
        Me.lab_M4targetTmp3_1.Text = "目標溫度3"
        '
        'lab_M4targetTmp2_1
        '
        Me.lab_M4targetTmp2_1.AutoSize = True
        Me.lab_M4targetTmp2_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp2_1.Location = New System.Drawing.Point(277, 48)
        Me.lab_M4targetTmp2_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp2_1.Name = "lab_M4targetTmp2_1"
        Me.lab_M4targetTmp2_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4targetTmp2_1.TabIndex = 48
        Me.lab_M4targetTmp2_1.Text = "目標溫度2"
        '
        'lab_M4targetTmp1_1
        '
        Me.lab_M4targetTmp1_1.AutoSize = True
        Me.lab_M4targetTmp1_1.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4targetTmp1_1.Location = New System.Drawing.Point(277, 22)
        Me.lab_M4targetTmp1_1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4targetTmp1_1.Name = "lab_M4targetTmp1_1"
        Me.lab_M4targetTmp1_1.Size = New System.Drawing.Size(94, 19)
        Me.lab_M4targetTmp1_1.TabIndex = 47
        Me.lab_M4targetTmp1_1.Text = "目標溫度1"
        '
        'txt_M4_selectRecipeResult
        '
        Me.txt_M4_selectRecipeResult.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_M4_selectRecipeResult.Font = New System.Drawing.Font("新細明體", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txt_M4_selectRecipeResult.Location = New System.Drawing.Point(292, 268)
        Me.txt_M4_selectRecipeResult.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_selectRecipeResult.Name = "txt_M4_selectRecipeResult"
        Me.txt_M4_selectRecipeResult.ReadOnly = True
        Me.txt_M4_selectRecipeResult.Size = New System.Drawing.Size(824, 36)
        Me.txt_M4_selectRecipeResult.TabIndex = 45
        '
        'txt_M4_工號
        '
        Me.txt_M4_工號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_工號.Location = New System.Drawing.Point(63, 76)
        Me.txt_M4_工號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_工號.Name = "txt_M4_工號"
        Me.txt_M4_工號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M4_工號.TabIndex = 33
        '
        'lab_M4_barcodeOPID
        '
        Me.lab_M4_barcodeOPID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_barcodeOPID.Location = New System.Drawing.Point(4, 78)
        Me.lab_M4_barcodeOPID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_barcodeOPID.Name = "lab_M4_barcodeOPID"
        Me.lab_M4_barcodeOPID.Size = New System.Drawing.Size(39, 31)
        Me.lab_M4_barcodeOPID.TabIndex = 38
        Me.lab_M4_barcodeOPID.Text = "工號ID"
        '
        'txt_M4_barcodeJobNo
        '
        Me.txt_M4_barcodeJobNo.Enabled = False
        Me.txt_M4_barcodeJobNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_barcodeJobNo.Location = New System.Drawing.Point(63, 103)
        Me.txt_M4_barcodeJobNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_barcodeJobNo.Name = "txt_M4_barcodeJobNo"
        Me.txt_M4_barcodeJobNo.Size = New System.Drawing.Size(205, 25)
        Me.txt_M4_barcodeJobNo.TabIndex = 34
        '
        'lab_M4_barcodeJobNo
        '
        Me.lab_M4_barcodeJobNo.AutoSize = True
        Me.lab_M4_barcodeJobNo.Font = New System.Drawing.Font("新細明體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_barcodeJobNo.Location = New System.Drawing.Point(4, 105)
        Me.lab_M4_barcodeJobNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_barcodeJobNo.Name = "lab_M4_barcodeJobNo"
        Me.lab_M4_barcodeJobNo.Size = New System.Drawing.Size(60, 19)
        Me.lab_M4_barcodeJobNo.TabIndex = 35
        Me.lab_M4_barcodeJobNo.Text = "JobNo."
        '
        'txt_M4_批號
        '
        Me.txt_M4_批號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_批號.Location = New System.Drawing.Point(63, 49)
        Me.txt_M4_批號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_批號.Name = "txt_M4_批號"
        Me.txt_M4_批號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M4_批號.TabIndex = 32
        '
        'txt_M4_料號
        '
        Me.txt_M4_料號.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txt_M4_料號.Location = New System.Drawing.Point(63, 22)
        Me.txt_M4_料號.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_M4_料號.Name = "txt_M4_料號"
        Me.txt_M4_料號.Size = New System.Drawing.Size(205, 25)
        Me.txt_M4_料號.TabIndex = 31
        '
        'lab_M4_barcodeLotID
        '
        Me.lab_M4_barcodeLotID.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_barcodeLotID.Location = New System.Drawing.Point(4, 51)
        Me.lab_M4_barcodeLotID.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_barcodeLotID.Name = "lab_M4_barcodeLotID"
        Me.lab_M4_barcodeLotID.Size = New System.Drawing.Size(49, 32)
        Me.lab_M4_barcodeLotID.TabIndex = 28
        Me.lab_M4_barcodeLotID.Text = "批號Lot"
        '
        'lab_M4_barcodePartNo
        '
        Me.lab_M4_barcodePartNo.Font = New System.Drawing.Font("新細明體", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lab_M4_barcodePartNo.Location = New System.Drawing.Point(4, 24)
        Me.lab_M4_barcodePartNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lab_M4_barcodePartNo.Name = "lab_M4_barcodePartNo"
        Me.lab_M4_barcodePartNo.Size = New System.Drawing.Size(49, 35)
        Me.lab_M4_barcodePartNo.TabIndex = 29
        Me.lab_M4_barcodePartNo.Text = "料號Part"
        '
        'btn_M4_EnforcingCheckout
        '
        Me.btn_M4_EnforcingCheckout.ForeColor = System.Drawing.Color.DarkRed
        Me.btn_M4_EnforcingCheckout.Location = New System.Drawing.Point(409, 191)
        Me.btn_M4_EnforcingCheckout.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_M4_EnforcingCheckout.Name = "btn_M4_EnforcingCheckout"
        Me.btn_M4_EnforcingCheckout.Size = New System.Drawing.Size(109, 69)
        Me.btn_M4_EnforcingCheckout.TabIndex = 132
        Me.btn_M4_EnforcingCheckout.Text = "Enforcing Checkout"
        Me.btn_M4_EnforcingCheckout.UseVisualStyleBackColor = True
        Me.btn_M4_EnforcingCheckout.Visible = False
        '
        'timer_M2_Datamation
        '
        Me.timer_M2_Datamation.Interval = 1000
        '
        'timer_M2_Event
        '
        Me.timer_M2_Event.Interval = 1000
        '
        'timer_M3_Datamation
        '
        Me.timer_M3_Datamation.Interval = 1000
        '
        'timer_M3_Event
        '
        Me.timer_M3_Event.Interval = 1000
        '
        'timer_M4_Datamation
        '
        Me.timer_M4_Datamation.Interval = 1000
        '
        'timer_M4_Event
        '
        Me.timer_M4_Event.Interval = 1000
        '
        'btn_SqlQueryTest
        '
        Me.btn_SqlQueryTest.Location = New System.Drawing.Point(1228, 450)
        Me.btn_SqlQueryTest.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_SqlQueryTest.Name = "btn_SqlQueryTest"
        Me.btn_SqlQueryTest.Size = New System.Drawing.Size(100, 29)
        Me.btn_SqlQueryTest.TabIndex = 18
        Me.btn_SqlQueryTest.Text = "SQL"
        Me.btn_SqlQueryTest.UseVisualStyleBackColor = True
        Me.btn_SqlQueryTest.Visible = False
        '
        'btn_DetailSQL
        '
        Me.btn_DetailSQL.Location = New System.Drawing.Point(1228, 486)
        Me.btn_DetailSQL.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_DetailSQL.Name = "btn_DetailSQL"
        Me.btn_DetailSQL.Size = New System.Drawing.Size(100, 29)
        Me.btn_DetailSQL.TabIndex = 19
        Me.btn_DetailSQL.Text = "DetailSQL"
        Me.btn_DetailSQL.UseVisualStyleBackColor = True
        Me.btn_DetailSQL.Visible = False
        '
        'btn_RP_Test
        '
        Me.btn_RP_Test.Location = New System.Drawing.Point(1228, 522)
        Me.btn_RP_Test.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_RP_Test.Name = "btn_RP_Test"
        Me.btn_RP_Test.Size = New System.Drawing.Size(100, 29)
        Me.btn_RP_Test.TabIndex = 20
        Me.btn_RP_Test.Text = "Recipe"
        Me.btn_RP_Test.UseVisualStyleBackColor = True
        Me.btn_RP_Test.Visible = False
        '
        'btn_TestCheckin
        '
        Me.btn_TestCheckin.Location = New System.Drawing.Point(1228, 562)
        Me.btn_TestCheckin.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_TestCheckin.Name = "btn_TestCheckin"
        Me.btn_TestCheckin.Size = New System.Drawing.Size(100, 29)
        Me.btn_TestCheckin.TabIndex = 21
        Me.btn_TestCheckin.Text = "Checkin"
        Me.btn_TestCheckin.UseVisualStyleBackColor = True
        Me.btn_TestCheckin.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1344, 912)
        Me.Controls.Add(Me.btn_TestCheckin)
        Me.Controls.Add(Me.btn_RP_Test)
        Me.Controls.Add(Me.btn_DetailSQL)
        Me.Controls.Add(Me.btn_SqlQueryTest)
        Me.Controls.Add(Me.btn_Machine4)
        Me.Controls.Add(Me.btn_Machine2)
        Me.Controls.Add(Me.btn_Machine3)
        Me.Controls.Add(Me.btn_Machine1)
        Me.Controls.Add(Me.Tabcontrol1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.Text = "GP"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Tabcontrol1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.gb_M1_Datamation.ResumeLayout(False)
        Me.gb_M1_Datamation.PerformLayout()
        CType(Me.gv_M1_showEvent, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_M1_showData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gb_M1_Recipe.ResumeLayout(False)
        Me.gb_M1_Recipe.PerformLayout()
        CType(Me.dv_M1_ProductionList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel_M1_Auth.ResumeLayout(False)
        Me.Panel_M1_Auth.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.gb_M2_Recipe.ResumeLayout(False)
        Me.gb_M2_Recipe.PerformLayout()
        CType(Me.dv_M2_ProductionList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel_M2_Auth.ResumeLayout(False)
        Me.Panel_M2_Auth.PerformLayout()
        Me.gb_M2_Datamation.ResumeLayout(False)
        Me.gb_M2_Datamation.PerformLayout()
        CType(Me.gv_M2_showEvent, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_M2_showData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        Me.gb_M3_Datamation.ResumeLayout(False)
        Me.gb_M3_Datamation.PerformLayout()
        CType(Me.gv_M3_showEvent, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_M3_showData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gb_M3_Recipe.ResumeLayout(False)
        Me.gb_M3_Recipe.PerformLayout()
        CType(Me.dv_M3_ProductionList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel_M3_Auth.ResumeLayout(False)
        Me.Panel_M3_Auth.PerformLayout()
        Me.TabPage4.ResumeLayout(False)
        Me.gb_M4_Datamation.ResumeLayout(False)
        Me.gb_M4_Datamation.PerformLayout()
        CType(Me.gv_M4_showEvent, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_M4_showData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gb_M4_Recipe.ResumeLayout(False)
        Me.gb_M4_Recipe.PerformLayout()
        CType(Me.dv_M4_ProductionList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel_M4_Auth.ResumeLayout(False)
        Me.Panel_M4_Auth.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents timer_M1_Datamation As System.Windows.Forms.Timer
    Friend WithEvents timer_M1_Event As System.Windows.Forms.Timer
    Friend WithEvents btn_Machine4 As System.Windows.Forms.Button
    Friend WithEvents btn_Machine2 As System.Windows.Forms.Button
    Friend WithEvents btn_Machine3 As System.Windows.Forms.Button
    Friend WithEvents btn_Machine1 As System.Windows.Forms.Button
    Friend WithEvents Tabcontrol1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents gb_M1_Recipe As System.Windows.Forms.GroupBox
    Friend WithEvents gb_M1_Datamation As System.Windows.Forms.GroupBox
    Friend WithEvents gv_M1_showData As System.Windows.Forms.DataGridView
    Friend WithEvents btn_M1_Disconnect As System.Windows.Forms.Button
    Friend WithEvents txt_M1_dataPath As System.Windows.Forms.TextBox
    Friend WithEvents btn_M1_selectPath As System.Windows.Forms.Button
    Friend WithEvents txt_M1_scanSec As System.Windows.Forms.TextBox
    Friend WithEvents lab_M1_scanSec As System.Windows.Forms.Label
    Friend WithEvents btn_M1_Connect As System.Windows.Forms.Button
    Friend WithEvents Combo_M1_StationNo As System.Windows.Forms.ComboBox
    Friend WithEvents lab_M1_plcStationNo As System.Windows.Forms.Label
    Friend WithEvents txt_M1_工號 As System.Windows.Forms.TextBox
    Friend WithEvents lab_M1_barcodeOPID As System.Windows.Forms.Label
    Friend WithEvents txt_M1_barcodeJobNo As System.Windows.Forms.TextBox
    Friend WithEvents lab_M1_barcodeJobNo As System.Windows.Forms.Label
    Friend WithEvents txt_M1_批號 As System.Windows.Forms.TextBox
    Friend WithEvents txt_M1_料號 As System.Windows.Forms.TextBox
    Friend WithEvents lab_M1_barcodeLotID As System.Windows.Forms.Label
    Friend WithEvents lab_M1_barcodePartNo As System.Windows.Forms.Label
    Friend WithEvents gv_M1_showEvent As System.Windows.Forms.DataGridView
    Friend WithEvents gb_M2_Datamation As System.Windows.Forms.GroupBox
    Friend WithEvents gv_M2_showEvent As System.Windows.Forms.DataGridView
    Friend WithEvents gv_M2_showData As System.Windows.Forms.DataGridView
    Friend WithEvents btn_M2_Disconnect As System.Windows.Forms.Button
    Friend WithEvents txt_M2_dataPath As System.Windows.Forms.TextBox
    Friend WithEvents btn_M2_selectPath As System.Windows.Forms.Button
    Friend WithEvents txt_M2_scanSec As System.Windows.Forms.TextBox
    Friend WithEvents lab_M2_scanSec As System.Windows.Forms.Label
    Friend WithEvents btn_M2_Connect As System.Windows.Forms.Button
    Friend WithEvents Combo_M2_StationNo As System.Windows.Forms.ComboBox
    Friend WithEvents lab_M2_plcStationNo As System.Windows.Forms.Label
    Friend WithEvents timer_M2_Datamation As System.Windows.Forms.Timer
    Friend WithEvents timer_M2_Event As System.Windows.Forms.Timer
    Friend WithEvents timer_M3_Datamation As System.Windows.Forms.Timer
    Friend WithEvents timer_M3_Event As System.Windows.Forms.Timer
    Friend WithEvents timer_M4_Datamation As System.Windows.Forms.Timer
    Friend WithEvents timer_M4_Event As System.Windows.Forms.Timer
    Friend WithEvents lab_M1targetTmp6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingAlarmTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1heatingTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1targetTmp1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticAlarmTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M1thermostaticTime1_1 As System.Windows.Forms.Label
    Friend WithEvents txt_M1_selectRecipeResult As System.Windows.Forms.TextBox
    Friend WithEvents gb_M3_Datamation As System.Windows.Forms.GroupBox
    Friend WithEvents gv_M3_showEvent As System.Windows.Forms.DataGridView
    Friend WithEvents gv_M3_showData As System.Windows.Forms.DataGridView
    Friend WithEvents btn_M3_Disconnect As System.Windows.Forms.Button
    Friend WithEvents txt_M3_dataPath As System.Windows.Forms.TextBox
    Friend WithEvents btn_M3_selectPath As System.Windows.Forms.Button
    Friend WithEvents txt_M3_scanSec As System.Windows.Forms.TextBox
    Friend WithEvents lab_M3_scanSec As System.Windows.Forms.Label
    Friend WithEvents btn_M3_Connect As System.Windows.Forms.Button
    Friend WithEvents Combo_M3_StationNo As System.Windows.Forms.ComboBox
    Friend WithEvents lab_M3_plcStationNo As System.Windows.Forms.Label
    Friend WithEvents gb_M3_Recipe As System.Windows.Forms.GroupBox
    Friend WithEvents lab_M3thermostaticAlarmTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticAlarmTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3thermostaticTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingAlarmTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3heatingTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M3targetTmp1_1 As System.Windows.Forms.Label
    Friend WithEvents txt_M3_selectRecipeResult As System.Windows.Forms.TextBox
    Friend WithEvents txt_M3_工號 As System.Windows.Forms.TextBox
    Friend WithEvents lab_M3_barcodeOPID As System.Windows.Forms.Label
    Friend WithEvents txt_M3_barcodeJobNo As System.Windows.Forms.TextBox
    Friend WithEvents lab_M3_barcodeJobNo As System.Windows.Forms.Label
    Friend WithEvents txt_M3_批號 As System.Windows.Forms.TextBox
    Friend WithEvents txt_M3_料號 As System.Windows.Forms.TextBox
    Friend WithEvents lab_M3_barcodeLotID As System.Windows.Forms.Label
    Friend WithEvents lab_M3_barcodePartNo As System.Windows.Forms.Label
    Friend WithEvents gb_M4_Datamation As System.Windows.Forms.GroupBox
    Friend WithEvents gv_M4_showEvent As System.Windows.Forms.DataGridView
    Friend WithEvents gv_M4_showData As System.Windows.Forms.DataGridView
    Friend WithEvents btn_M4_Disconnect As System.Windows.Forms.Button
    Friend WithEvents txt_M4_dataPath As System.Windows.Forms.TextBox
    Friend WithEvents btn_M4_selectPath As System.Windows.Forms.Button
    Friend WithEvents txt_M4_scanSec As System.Windows.Forms.TextBox
    Friend WithEvents lab_M4_scanSec As System.Windows.Forms.Label
    Friend WithEvents btn_M4_Connect As System.Windows.Forms.Button
    Friend WithEvents Combo_M4_StationNo As System.Windows.Forms.ComboBox
    Friend WithEvents lab_M4_plcStationNo As System.Windows.Forms.Label
    Friend WithEvents gb_M4_Recipe As System.Windows.Forms.GroupBox
    Friend WithEvents lab_M4thermostaticAlarmTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticAlarmTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4thermostaticTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingAlarmTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4heatingTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M4targetTmp1_1 As System.Windows.Forms.Label
    Friend WithEvents txt_M4_selectRecipeResult As System.Windows.Forms.TextBox
    Friend WithEvents txt_M4_工號 As System.Windows.Forms.TextBox
    Friend WithEvents lab_M4_barcodeOPID As System.Windows.Forms.Label
    Friend WithEvents txt_M4_barcodeJobNo As System.Windows.Forms.TextBox
    Friend WithEvents lab_M4_barcodeJobNo As System.Windows.Forms.Label
    Friend WithEvents txt_M4_批號 As System.Windows.Forms.TextBox
    Friend WithEvents txt_M4_料號 As System.Windows.Forms.TextBox
    Friend WithEvents lab_M4_barcodeLotID As System.Windows.Forms.Label
    Friend WithEvents lab_M4_barcodePartNo As System.Windows.Forms.Label
    Friend WithEvents gb_M2_Recipe As System.Windows.Forms.GroupBox
    Friend WithEvents lab_M2thermostaticAlarmTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticAlarmTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2thermostaticTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingAlarmTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2heatingTime1_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp6_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp5_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp4_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp3_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp2_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp1_2 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp6_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp5_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp4_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp3_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp2_1 As System.Windows.Forms.Label
    Friend WithEvents lab_M2targetTmp1_1 As System.Windows.Forms.Label
    Friend WithEvents txt_M2_selectRecipeResult As System.Windows.Forms.TextBox
    Friend WithEvents txt_M2_工號 As System.Windows.Forms.TextBox
    Friend WithEvents lab_M2_barcodeOPID As System.Windows.Forms.Label
    Friend WithEvents txt_M2_barcodeJobNo As System.Windows.Forms.TextBox
    Friend WithEvents lab_M2_barcodeJobNo As System.Windows.Forms.Label
    Friend WithEvents txt_M2_批號 As System.Windows.Forms.TextBox
    Friend WithEvents txt_M2_料號 As System.Windows.Forms.TextBox
    Friend WithEvents lab_M2_barcodeLotID As System.Windows.Forms.Label
    Friend WithEvents lab_M2_barcodePartNo As System.Windows.Forms.Label
    Friend WithEvents btn_M2_checkOK As System.Windows.Forms.Button
    Friend WithEvents lab_M1_nowTmpNowSection As System.Windows.Forms.Label
    Friend WithEvents lab_M2_nowTmpNowSection As System.Windows.Forms.Label
    Friend WithEvents lab_M3_nowTmpNowSection As System.Windows.Forms.Label
    Friend WithEvents lab_M4_nowTmpNowSection As System.Windows.Forms.Label
    Friend WithEvents txt_M1_lineID As System.Windows.Forms.TextBox
    Friend WithEvents lab_M1_lineID As System.Windows.Forms.Label
    Friend WithEvents txt_M1_procCode As System.Windows.Forms.TextBox
    Friend WithEvents lab_M1_procCode As System.Windows.Forms.Label
    Friend WithEvents txt_M1_machineNo As System.Windows.Forms.TextBox
    Friend WithEvents lab_M1_machineNo As System.Windows.Forms.Label
    Friend WithEvents lab_M1_resultRecipeName As System.Windows.Forms.Label
    Friend WithEvents btn_M1_checkOK As System.Windows.Forms.Button
    Friend WithEvents txt_M2_lineID As System.Windows.Forms.TextBox
    Friend WithEvents lab_M2_lineID As System.Windows.Forms.Label
    Friend WithEvents txt_M2_procCode As System.Windows.Forms.TextBox
    Friend WithEvents lab_M2_procCode As System.Windows.Forms.Label
    Friend WithEvents txt_M2_machineNo As System.Windows.Forms.TextBox
    Friend WithEvents lab_M2_machineNo As System.Windows.Forms.Label
    Friend WithEvents txt_M3_lineID As System.Windows.Forms.TextBox
    Friend WithEvents lab_M3_lineID As System.Windows.Forms.Label
    Friend WithEvents txt_M3_procCode As System.Windows.Forms.TextBox
    Friend WithEvents lab_M3_procCode As System.Windows.Forms.Label
    Friend WithEvents txt_M3_machineNo As System.Windows.Forms.TextBox
    Friend WithEvents lab_M3_machineNo As System.Windows.Forms.Label
    Friend WithEvents txt_M4_lineID As System.Windows.Forms.TextBox
    Friend WithEvents lab_M4_lineID As System.Windows.Forms.Label
    Friend WithEvents txt_M4_procCode As System.Windows.Forms.TextBox
    Friend WithEvents lab_M4_procCode As System.Windows.Forms.Label
    Friend WithEvents txt_M4_machineNo As System.Windows.Forms.TextBox
    Friend WithEvents lab_M4_machineNo As System.Windows.Forms.Label
    Friend WithEvents btn_M3_checkOK As System.Windows.Forms.Button
    Friend WithEvents btn_M4_checkOK As System.Windows.Forms.Button
    Friend WithEvents lab_M2_resultRecipeName As System.Windows.Forms.Label
    Friend WithEvents lab_M3_resultRecipeName As System.Windows.Forms.Label
    Friend WithEvents lab_M4_resultRecipeName As System.Windows.Forms.Label
    Friend WithEvents Panel_M1_Auth As System.Windows.Forms.Panel
    Friend WithEvents lab_M1_PWD As System.Windows.Forms.Label
    Friend WithEvents lab_M1_UID As System.Windows.Forms.Label
    Friend WithEvents btn_M1_cmd_Auth As System.Windows.Forms.Button
    Friend WithEvents btn_M1_cmd_Cancel As System.Windows.Forms.Button
    Friend WithEvents txt_M1_PWD As System.Windows.Forms.TextBox
    Friend WithEvents txt_M1_UID As System.Windows.Forms.TextBox
    Friend WithEvents lab_M1_Acme As System.Windows.Forms.Label
    Friend WithEvents Panel_M2_Auth As System.Windows.Forms.Panel
    Friend WithEvents lab_M2_PWD As System.Windows.Forms.Label
    Friend WithEvents lab_M2_UID As System.Windows.Forms.Label
    Friend WithEvents btn_M2_cmd_Auth As System.Windows.Forms.Button
    Friend WithEvents btn_M2_cmd_Cancel As System.Windows.Forms.Button
    Friend WithEvents txt_M2_PWD As System.Windows.Forms.TextBox
    Friend WithEvents txt_M2_UID As System.Windows.Forms.TextBox
    Friend WithEvents lab_M2_Acme As System.Windows.Forms.Label
    Friend WithEvents Panel_M3_Auth As System.Windows.Forms.Panel
    Friend WithEvents lab_M3_PWD As System.Windows.Forms.Label
    Friend WithEvents lab_M3_UID As System.Windows.Forms.Label
    Friend WithEvents btn_M3_cmd_Auth As System.Windows.Forms.Button
    Friend WithEvents btn_M3_cmd_Cancel As System.Windows.Forms.Button
    Friend WithEvents txt_M3_PWD As System.Windows.Forms.TextBox
    Friend WithEvents txt_M3_UID As System.Windows.Forms.TextBox
    Friend WithEvents lab_M3_Acme As System.Windows.Forms.Label
    Friend WithEvents Panel_M4_Auth As System.Windows.Forms.Panel
    Friend WithEvents lab_M4_PWD As System.Windows.Forms.Label
    Friend WithEvents lab_M4_UID As System.Windows.Forms.Label
    Friend WithEvents btn_M4_cmd_Auth As System.Windows.Forms.Button
    Friend WithEvents btn_M4_cmd_Cancel As System.Windows.Forms.Button
    Friend WithEvents txt_M4_PWD As System.Windows.Forms.TextBox
    Friend WithEvents txt_M4_UID As System.Windows.Forms.TextBox
    Friend WithEvents lab_M4_Acme As System.Windows.Forms.Label
    Friend WithEvents btn_M1_Clean As System.Windows.Forms.Button
    Friend WithEvents btn_M2_Clean As System.Windows.Forms.Button
    Friend WithEvents btn_M3_Clean As System.Windows.Forms.Button
    Friend WithEvents btn_M4_Clean As System.Windows.Forms.Button
    Friend WithEvents lab_M1_CheckInResult As System.Windows.Forms.Label
    Friend WithEvents lab_M2_CheckInResult As System.Windows.Forms.Label
    Friend WithEvents lab_M3_CheckInResult As System.Windows.Forms.Label
    Friend WithEvents lab_M4_CheckInResult As System.Windows.Forms.Label
    Friend WithEvents dv_M1_ProductionList As System.Windows.Forms.DataGridView
    Friend WithEvents txt_M1_InputPiece As System.Windows.Forms.TextBox
    Friend WithEvents lab_M1_InputPiece As System.Windows.Forms.Label
    Friend WithEvents btn_M1_AddDataToProductionList As System.Windows.Forms.Button
    Friend WithEvents btn_M1_EnforcingCheckout As System.Windows.Forms.Button
    Friend WithEvents btn_M2_EnforcingCheckout As System.Windows.Forms.Button
    Friend WithEvents txt_M2_InputPiece As System.Windows.Forms.TextBox
    Friend WithEvents lab_M2_InputPiece As System.Windows.Forms.Label
    Friend WithEvents btn_M2_AddDataToProductionList As System.Windows.Forms.Button
    Friend WithEvents dv_M2_ProductionList As System.Windows.Forms.DataGridView
    Friend WithEvents dv_M3_ProductionList As System.Windows.Forms.DataGridView
    Friend WithEvents dv_M4_ProductionList As System.Windows.Forms.DataGridView
    Friend WithEvents btn_M3_AddDataToProductionList As System.Windows.Forms.Button
    Friend WithEvents txt_M3_InputPiece As System.Windows.Forms.TextBox
    Friend WithEvents lab_M3_InputPiece As System.Windows.Forms.Label
    Friend WithEvents btn_M3_EnforcingCheckout As System.Windows.Forms.Button
    Friend WithEvents btn_M4_AddDataToProductionList As System.Windows.Forms.Button
    Friend WithEvents txt_M4_InputPiece As System.Windows.Forms.TextBox
    Friend WithEvents lab_M4_InputPiece As System.Windows.Forms.Label
    Friend WithEvents btn_M4_EnforcingCheckout As System.Windows.Forms.Button
    Friend WithEvents btn_SqlQueryTest As Button
    Friend WithEvents btn_DetailSQL As Button
    Friend WithEvents btn_RP_Test As Button
    Friend WithEvents btn_TestCheckin As Button
    Friend WithEvents txt_M1_CarrierID As TextBox
    Friend WithEvents lab_M1_CarrierID As Label
    Friend WithEvents lab_M2_CarrierID As Label
    Friend WithEvents txt_M2_CarrierID As TextBox
    Friend WithEvents lab_M3_CarrierID As Label
    Friend WithEvents txt_M3_CarrierID As TextBox
    Friend WithEvents lab_M4_CarrierID As Label
    Friend WithEvents txt_M4_CarrierID As TextBox
    Friend WithEvents txt_M1_Door2DCode As TextBox
    Friend WithEvents lab_M1_Door2DCode As Label
    Friend WithEvents txt_M2_Door2DCode As TextBox
    Friend WithEvents lab_M2_Door2DCode As Label
    Friend WithEvents txt_M3_Door2DCode As TextBox
    Friend WithEvents lab_M3_Door2DCode As Label
    Friend WithEvents txt_M4_Door2DCode As TextBox
    Friend WithEvents lab_M4_Door2DCode As Label
    Friend WithEvents M1_TrigerWriteRecpie As CheckBox
End Class

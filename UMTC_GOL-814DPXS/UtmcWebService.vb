Imports System.Text.RegularExpressions
Imports log4net
Imports Microsoft.VisualBasic.Logging

Public Class UtmcWebService

    Private myTextLogger As ILog = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod.DeclaringType)
    Private dtLocal As DataTable
    Private dsDefaultConfig As DataSet

    Public Sub New()
        log4net.Config.XmlConfigurator.ConfigureAndWatch(New IO.FileInfo("log4net.config"))

        dtLocal = New DataTable
        dsDefaultConfig = New DataSet("DefaultConfig")
        dsDefaultConfig.ReadXml("DefaultConfig.xml")
        dtLocal = dsDefaultConfig.Tables("Local")
    End Sub

    ''' <summary>
    ''' "OP"=操作員 "Lot"=批號 "myMachineNo"=機台編號 "ProcName"=站別名稱 "pCurrPoc"=站點
    ''' </summary>
    ''' <param name="OP"></param>
    ''' <param name="Lot"></param>
    ''' <param name="myMachineNo"></param>
    ''' <param name="ProcName"></param>
    ''' <param name="pCurrPoc"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function webserviceCheckIn(ByVal OP As String, ByVal Part As String, ByVal Lot As String,
                               ByVal myMachineNo As String, ByVal myMachineName As String, ByVal Channel As String,
                               ByVal ProcName As String, ByVal pCurrPoc As String) As String

        Dim xml_WS_QuerySql As New ServiceReference4.Service1SoapClient ' ByVal dtInsertEPLAlertSpecLog As DataTable
        Dim xml_WS_Baking
        Dim rtn_read As DataSet
        Dim rtn_checkIN As DataSet
        Dim rtn_WIPinfo As DataSet
        Dim MachineNO As String
        Dim iLayer As Integer
        Dim tmpNO() As String
        Dim sLocal As String
        Dim gGUID As Guid
        Dim currProcess As String
        Dim rtn_checkInOK As String = Nothing
        Dim IsMachine As Boolean = False
        Dim WIPCurrPoc As String = Nothing
        MachineNO = myMachineNo

        If dtLocal.Rows(0).Item("C2B") = "1" Then
            xml_WS_Baking = New ServiceReference1_C2B.WS_BakingSoapClient
        Else
            xml_WS_Baking = New ServiceReference1.WS_BakingSoapClient
        End If

        Try
            rtn_WIPinfo = xml_WS_QuerySql.ARMS_WIPinfo((Lot.Substring(0, 14)).ToString, 0) '群策層別強制0 CInt(Lot.Remove(0, 14))
            If rtn_WIPinfo.Tables(0).Rows.Count = 0 Then
                Return "愉進Webservice:系統查無WIPinfo資料表, rtn_WIPinfo is nothing."
                Exit Function
            End If

            WIPCurrPoc = rtn_WIPinfo.Tables(0).Rows(0).Item(10)

            If CheckCurrProcess(pCurrPoc, WIPCurrPoc) <> 0 Then '比對站點, 這裡輸入字串相反 ex.愉進:"ABF01" Local:"'ABF01'"
                If rtn_WIPinfo.Tables(0).Rows(0).Item("status") = "MoveIn" Then '做AutoCheckIN
                    'rtn_read = xmlS.ARMS_CheckIn_Read("42379", "13CE7003-01-00", "")
                    rtn_read = xml_WS_QuerySql.ARMS_CheckIn_Read(OP, Lot, "")
                    If Not IsNothing(rtn_read) Then
                        myTextLogger.Info("ARMS_CheckIn_Read OK.")
                        TableToLogfile(rtn_read.Tables(0))

                        Dim ACM_MachineNo As String
                        Dim ACM_CanUseMachine As String = ""
                        Dim CheckCounter As Integer = 0
                        For i = 0 To rtn_read.Tables(0).Rows.Count - 1
                            ACM_MachineNo = rtn_read.Tables(0).Rows(i).Item("Equipment")
                            If CheckCurrProcess(ACM_MachineNo, MachineNO) = 0 Then
                                CheckCounter += 1
                                ACM_CanUseMachine &= rtn_read.Tables(0).Rows(i).Item("Equipment") & " "
                                If CheckCounter = rtn_read.Tables(0).Rows.Count Then
                                    Return "愉進系統查無此生產機台,請確認愉進;Please Check ACM_MES." & ACM_CanUseMachine
                                    Exit Function
                                End If
                            Else
                                Exit For
                            End If
                        Next

                        If rtn_read.Tables(0).Rows.Count > 0 Then
                            If rtn_read.Tables(0).Rows(0).Item("errormsg").ToString = "OK" Then

                                gGUID = rtn_read.Tables(0).Rows(0).Item(10)
                                tmpNO = rtn_read.Tables(0).Rows(0).Item(8).ToString().Split(";")
                                'MachineNO = tmpNO(0)
                                'MachineNO = myMachineNo
                                tmpNO = rtn_read.Tables(0).Rows(0).Item(7).ToString.Split(";")
                                sLocal = tmpNO(0)
                                iLayer = rtn_read.Tables(0).Rows(0).Item(1).ToString()
                                currProcess = rtn_read.Tables(0).Rows(0).Item(4).ToString()

                                myTextLogger.Info("DO ARMS_CheckIn.")
                                rtn_checkIN = xml_WS_QuerySql.ARMS_CheckIn(OP, (Lot.Substring(0, 14)).ToString, Now, "Process_Note", MachineNO, gGUID.ToString(), iLayer, currProcess, sLocal)
                                myTextLogger.Info("END ARMS_CheckIn.")
                                If Not IsNothing(rtn_checkIN) Then
                                    If rtn_checkIN.Tables(0).Rows.Count > 0 Then
                                        If rtn_checkIN.Tables(0).Rows(0).Item("errormsg").ToString <> "OK" _
                                            Or rtn_checkIN.Tables(0).Rows(0).Item("errormsg").ToString <> "ok" Then
                                            Return rtn_checkIN.Tables(0).Rows(0).Item("errormsg").ToString
                                            Exit Function
                                        End If
                                        myTextLogger.Info("rtn_checkIN GET.")
                                        TableToLogfile(rtn_checkIN.Tables(0))
                                        'MsgBox(rtn_checkIN.Tables(0).Rows(0).Item(8).ToString())
                                        rtn_checkInOK = rtn_checkIN.Tables(0).Rows(0).Item(8).ToString()
                                        'Return rtn_checkInOK
                                        Try
                                            xml_WS_Baking.InsertEPLAlertSpecLog(myMachineNo, myMachineName,
                                                                                          Channel, "E5",
                                                                                          Lot, Part, OP,
                                                                                          InsertEPLAlertSpecLogTable("-1",
                                                                                                                     "", "", "", "", ""), "E5(CheckIn 成功)")
                                        Catch ex As Exception
                                            rtn_checkInOK = Channel & " InsertEPLAlertSpecLog Error checkInOK1."
                                            myTextLogger.Info(ex.ToString)
                                        End Try
                                    Else
                                        Try
                                            xml_WS_Baking.InsertEPLAlertSpecLog(myMachineNo, myMachineName,
                                                                                          Channel, "E5",
                                                                                          Lot, Part, OP,
                                                                                          InsertEPLAlertSpecLogTable("-1",
                                                                                                                     "", "", "", "", ""), "E5(CheckIn 失敗)")
                                        Catch ex As Exception
                                            rtn_checkInOK = Channel & " InsertEPLAlertSpecLog Error checkInOK2."
                                        End Try
                                    End If
                                End If
                            Else
                                rtn_checkInOK = rtn_read.Tables(0).Rows(0).Item("errormsg").ToString
                            End If
                        End If
                    End If

                ElseIf rtn_WIPinfo.Tables(0).Rows(0).Item("status") = "CheckIn" Then '不用AutoCheckIN,可生產
                    Return "OK"
                    Exit Function
                ElseIf rtn_WIPinfo.Tables(0).Rows(0).Item("status") = "MoveOut" Then 'Show狀態不對,不可生產
                    Return "愉進Webservice:批號是MoveOut狀態"
                    Exit Function
                Else
                    Try
                        xml_WS_Baking.InsertEPLAlertSpecLog(myMachineNo, myMachineName,
                                                                      Channel, "E6",
                                                                      Lot, Part, OP,
                                                                      InsertEPLAlertSpecLogTable("-1",
                                                                                                 "", "", "", "", ""), rtn_WIPinfo.Tables(0).Rows(0).Item("status") & " E6(CheckIn 失敗)")
                    Catch ex As Exception
                        rtn_checkInOK = Channel & " InsertEPLAlertSpecLog Error checkInOK2."
                    End Try

                    Return "愉進Webservice:批號CheckIn Status Is Error"
                    Exit Function
                End If

            Else
                Try
                    xml_WS_Baking.InsertEPLAlertSpecLog(myMachineNo, myMachineName,
                                                                  Channel, "E2",
                                                                  Lot, Part, OP,
                                                                  InsertEPLAlertSpecLogTable("-1",
                                                                                             "", "", "", "", ""), "E2(站點不對)_CheckIn")
                Catch ex As Exception
                    rtn_checkInOK = Channel & " InsertEPLAlertSpecLog Error checkInOK3."
                    myTextLogger.Info(ex.ToString)
                End Try

                Return "愉進Webservice:批號站點錯誤,Error ProcName " & rtn_WIPinfo.Tables(0).Rows(0).Item(10)
                Exit Function
            End If

        Catch ex As Exception
            xml_WS_Baking.InsertEPLAlertSpecLog(myMachineNo, myMachineName,
                                                          Channel, "E6",
                                                          Lot, Part, OP,
                                                          InsertEPLAlertSpecLogTable("-1",
                                                                                     "", "", "", "", ""), ex.ToString & " E6(CheckIn 失敗)")


            rtn_checkInOK = "CheckIn Exception. " + ex.ToString
            myTextLogger.Info(ex.ToString)
        End Try

        Return rtn_checkInOK
    End Function

    Public Function webserviceCheckOut(ByVal OP As String, ByVal Part As String, ByVal Lot As String,
                               ByVal myMachineNo As String, ByVal myMachineName As String, ByVal Channel As String,
                               ByVal ProcName As String, ByVal pCurrPoc As String) As String

        Dim xml_WS_QuerySql As New ServiceReference4.Service1SoapClient ' ByVal dtInsertEPLAlertSpecLog As DataTable
        Dim xml_WS_Baking
        Dim rtn_read As DataSet
        Dim rtn_checkOUT As DataSet = Nothing
        Dim rtn_WIPinfo As DataSet
        Dim MachineNO As String
        Dim iLayer As Integer
        'Dim tmpNO() As String
        Dim Curr_Location As String
        Dim gGUID As Guid
        Dim currProcess As String
        Dim rtn_checkOutOK As String = Nothing
        Dim IsMachine As Boolean = False
        Dim WIPCurrPoc As String = Nothing
        'MachineNO = myMachineNo
        If dtLocal.Rows(0).Item("C2B") = "1" Then
            xml_WS_Baking = New ServiceReference1_C2B.WS_BakingSoapClient
        Else
            xml_WS_Baking = New ServiceReference1.WS_BakingSoapClient
        End If

        rtn_WIPinfo = xml_WS_QuerySql.ARMS_WIPinfo((Lot.Substring(0, 14)).ToString, 0) '群策層別強制0 CInt(Lot.Remove(0, 14))
        If rtn_WIPinfo.Tables(0).Rows.Count = 0 Then
            Return "愉進Webservice:CheckOut rtn_WIPinfo is nothing."
            Exit Function
        End If

        WIPCurrPoc = rtn_WIPinfo.Tables(0).Rows(0).Item(10)
        myTextLogger.Info("CheckOut WIPCurrPoc Get.")

        If CheckCurrProcess(pCurrPoc, WIPCurrPoc) <> 0 Then '比對站點
            If rtn_WIPinfo.Tables(0).Rows(0).Item("status") = "CheckIn" Then '做AutoCheckOUT
                'rtn_read = xmlS.ARMS_CheckIn_Read("42379", "13CE7003-01-00", "")
                rtn_read = xml_WS_QuerySql.ARMS_CheckOut_Read(OP, Lot, CInt(rtn_WIPinfo.Tables(0).Rows(0).Item("qnty"))) 'OP, Lot.Remove(0, 14), 48

                If Not IsNothing(rtn_read) Then
                    If rtn_read.Tables(0).Rows.Count > 0 Then
                        If rtn_read.Tables(0).Rows(0).Item(4).ToString = "OK" Then

                            myTextLogger.Info("ARMS_CheckOut_Read OK.")
                            TableToLogfile(rtn_read.Tables(0))

                            gGUID = System.Guid.NewGuid()
                            Curr_Location = rtn_WIPinfo.Tables(0).Rows(0).Item(11)
                            iLayer = 0 '群策層別強制0 CInt(Lot.Remove(0, 14))
                            MachineNO = rtn_WIPinfo.Tables(0).Rows(0).Item(9)
                            currProcess = rtn_WIPinfo.Tables(0).Rows(0).Item(10)
                            myTextLogger.Info("DO ARMS_CheckOut.")

                            'try test
                            Dim qnty As Integer
                            Try
                                qnty = CInt(rtn_WIPinfo.Tables(0).Rows(0).Item("qnty"))
                            Catch ex As Exception
                                myTextLogger.Info("qnty")
                                myTextLogger.Info(ex.ToString)
                            End Try

                            Try
                                rtn_checkOUT = xml_WS_QuerySql.ARMS_CheckOut(OP, Lot.Substring(0, 14),
                                                                    qnty, "0", 0, Now, 0, 0, "Process_Note",
                                                                     "", MachineNO, gGUID.ToString(),
                                                                     iLayer, currProcess, Curr_Location)
                            Catch ex As Exception
                                myTextLogger.Info("QuerySql.ARMS_CheckOut")
                                myTextLogger.Info(ex.ToString)
                            End Try

                            myTextLogger.Info("END ARMS_CheckOut")

                            If Not IsNothing(rtn_checkOUT) Then
                                If rtn_checkOUT.Tables(0).Rows.Count > 0 Then
                                    rtn_checkOutOK = "愉進Webservice AutoCheckOut " & rtn_checkOUT.Tables(0).Rows(0).Item(4).ToString()
                                    myTextLogger.Info("rtn_checkOutOK GET.")
                                    myTextLogger.Info(rtn_checkOUT.Tables(0).Rows(0).Item(4).ToString())
                                    TableToLogfile(rtn_checkOUT.Tables(0))

                                    Dim InsertEPLAlertSpecLogString As String = ""
                                    Try '2016/01/28 測試註解
                                        InsertEPLAlertSpecLogString = InsertEPLAlertSpecLogTable("-1", "", "", "", "", "")
                                        xml_WS_Baking.InsertEPLAlertSpecLog(myMachineNo, myMachineName,
                                                                                      Channel, "E5",
                                                                                      Lot, Part, OP,
                                                                                      InsertEPLAlertSpecLogString, "E5(Check Out 成功)_CheckOut")
                                    Catch ex As Exception
                                        'rtn_checkOutOK = Channel & " InsertEPLAlertSpecLog Error checkOut1."
                                    End Try
                                Else
                                    Dim InsertEPLAlertSpecLogString As String = ""
                                    Try '2016/01/28 測試註解
                                        InsertEPLAlertSpecLogString = InsertEPLAlertSpecLogTable("-1", "", "", "", "", "")
                                        xml_WS_Baking.InsertEPLAlertSpecLog(myMachineNo, myMachineName,
                                                                                      Channel, "E5",
                                                                                      Lot, Part, OP,
                                                                                      InsertEPLAlertSpecLogString, "E5(Check Out 失敗)_CheckOut")

                                        rtn_checkOutOK = "愉進Webservice:rtn_checkOUT.Tables(0) not found."
                                    Catch ex As Exception
                                        'rtn_checkOutOK = Channel & " InsertEPLAlertSpecLog Error checkOut1."
                                    End Try
                                End If
                            End If
                        Else
                            myTextLogger.Info("rtn_read.Tables(0).Rows(0).Item(4).ToString <> OK")
                            myTextLogger.Info("rtn_read.Tables(0).Rows(0).Item(4).ToString = " & rtn_read.Tables(0).Rows(0).Item(4).ToString)
                        End If
                    Else
                        myTextLogger.Info("rtn_read.Tables(0).Rows.Count = 0")
                        myTextLogger.Info("OP:" & OP & " Lot:" & Lot & " Qnty:" & CInt(rtn_WIPinfo.Tables(0).Rows(0).Item("qnty")))
                    End If
                Else
                    myTextLogger.Info("ARMS_CheckOut_Read Is Nothing.")
                    rtn_checkOutOK = "ARMS_CheckOut_Read Is Nothing."
                End If
            ElseIf rtn_WIPinfo.Tables(0).Rows(0).Item("status") = "CheckOut" Then
                Return "愉進Webservice:批號是CheckOut狀態,CheckOut Status CheckOut."
                Exit Function
            ElseIf rtn_WIPinfo.Tables(0).Rows(0).Item("status") = "MoveIn" Then
                Return "愉進Webservice:批號是MoveIn狀態,CheckOut Status MoveIn."
                Exit Function
            ElseIf rtn_WIPinfo.Tables(0).Rows(0).Item("status") = "MoveOut" Then
                Return "愉進Webservice:批號是MoveOut狀態,CheckOut Status MoveOut."
                Exit Function
            Else
                myTextLogger.Info("愉進Webservice:批號狀態不在四個正常狀態,無法判斷.")
                Return "愉進Webservice:批號狀態不在四個正常狀態,無法判斷."
                Exit Function
            End If
        Else
            rtn_checkOutOK = "愉進Webservice:批號已不在當站,CheckOut CurrPoc Difference. " & rtn_WIPinfo.Tables(0).Rows(0).Item(10).ToString

            Dim InsertEPLAlertSpecLogString As String = ""

            Try
                InsertEPLAlertSpecLogString = InsertEPLAlertSpecLogTable("-1", "", "", "", "", "")
            Catch ex As Exception
                rtn_checkOutOK = Channel & " InsertEPLAlertSpecLogString Error checkOut1."
            End Try

            Try '2016/01/28 測試註解
                xml_WS_Baking.InsertEPLAlertSpecLog(myMachineNo, myMachineName,
                                                              Channel, "E2",
                                                              Lot, Part, OP,
                                                              InsertEPLAlertSpecLogString, "E2(站點不對)_CheckOut")
            Catch ex As Exception
                rtn_checkOutOK = Channel & " InsertEPLAlertSpecLog Error checkOut1."
            End Try
        End If

        Return rtn_checkOutOK
    End Function

    Public Function CheckCurrProcess(ByVal TotalString As String, ByVal TargetString As String) As Integer
        Dim result As Integer = 0

        If TotalString.Length = 0 Then
            Return 0
            Exit Function
        ElseIf TargetString.Length = 0 Then
            Return 0
            Exit Function
        Else
            result = InStr(TotalString, TargetString)
            Return result
        End If
    End Function

    Private Function InsertEPLAlertSpecLogTable(ByVal RecipeName As String,
                                                ByVal ParameterName As String, ByVal CurrentValue As String,
                                                ByVal UCL As String, ByVal CL As String, ByVal LCL As String) As String

        Dim result As String = ""

        If RecipeName = "" Then
            RecipeName = "-1"
        End If

        result = RecipeName & "," & ParameterName & "," & CurrentValue & "," & Now.ToString("yyyy/MM/dd HH:mm:ss") & "," &
            UCL & "," & CL & "," & LCL & vbCrLf


        Return result
    End Function

    Private Sub TableToLogfile(ByVal dtRecipe As DataTable)
        For i = 0 To dtRecipe.Columns.Count - 1
            myTextLogger.Info(dtRecipe.Columns(i).ColumnName & ":" & dtRecipe.Rows(0).Item(i).ToString)
        Next
    End Sub

    'Public Function webserviceCheckCarrier(carrierID As String, tmpProducingTable As DataTable) As String
    '    '一次把txt裡面的送出去, 不拆逗號, 等IT回覆
    '    Dim xml_WS_QuerySql As New ServiceReference4.Service1SoapClient
    '    Dim rtn_read2 = String.Empty
    '    If tmpProducingTable.Rows.Count > 0 Then
    '        myTextLogger.Info($"webserviceCheckCarrier CarrierID:{carrierID}")
    '        If carrierID.StartsWith("RX") Or carrierID.StartsWith("DX") Then
    '            For i = 0 To tmpProducingTable.Rows.Count - 1
    '                If tmpProducingTable.Rows(i).Item("CarrierID").ToString.Contains(carrierID) Then
    '                    myTextLogger.Info($"CarrierID:{carrierID} == {tmpProducingTable.Rows(i).Item("CarrierID").ToString}")
    '                    rtn_read2 = xml_WS_QuerySql.ARMS_CheckCarrier(tmpProducingTable.Rows(i).Item("CheckinMachineNo"),
    '                                                         tmpProducingTable.Rows(i).Item("LotNo"),
    '                                                         carrierID,'tmpProducingTable.Rows(i).Item("CarrierID"),
    '                                                         tmpProducingTable.Rows(i).Item("InputPiece"))
    '                    If rtn_read2 <> "OK" Then
    '                        Exit For
    '                    End If
    '                End If
    '            Next
    '        End If
    '    End If

    '    Return rtn_read2
    'End Function

    Public Function webserviceCheckCarrier(carrierID As String, IsMatchStartWith As String, tmpProducingTable As DataTable) As String
        Dim xml_WS_QuerySql As New ServiceReference4.Service1SoapClient
        Dim rtn_read2 = String.Empty
        Dim Input As String = carrierID

        ' 去掉尾端逗號
        If Input.EndsWith(",") Then
            Input = Input.TrimEnd(","c)
        End If

        ' 以逗號分割字串
        Dim carriers() As String = Input.Split(","c)

        For Each carrier As String In carriers
            ' 檢查是否符合 RX|DX|R4X|C2A|RZ
            If Not Regex.IsMatch(carrier, IsMatchStartWith) Then '"^(RX|DX|R4X|C2A|RZ)"
                myTextLogger.Info($"Carrier 格式錯誤: {carrier}")
                Return $"Carrier 格式錯誤: {carrier}"
                Exit Function
            End If
        Next

        myTextLogger.Info($"webserviceCheckCarrier CarrierID:{carrierID}")
        If tmpProducingTable.Rows.Count = 0 Then
            myTextLogger.Info($"webserviceCheckCarrier tmpProducingTable is empty.")
            Return "生產列表沒有加入 tmpProducingTable is empty."
            Exit Function
        End If

        rtn_read2 = xml_WS_QuerySql.ARMS_CheckCarrier(tmpProducingTable.Rows(0).Item("CheckinMachineNo"),
                                                     tmpProducingTable.Rows(0).Item("LotNo"),
                                                     carrierID,
                                                     tmpProducingTable.Rows(0).Item("InputPiece"))

        Return rtn_read2
    End Function

End Class

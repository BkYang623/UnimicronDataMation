Public Class ReadDatabyPLC
    Private myPLCResultValue() As Short
    Private myPLCResultTable As DataTable
    Private myPLC_MITSUBISHI As PLC_MITSUBISHI
    Public Sub New(ByVal PLCStation As PLC_MITSUBISHI)
        myPLC_MITSUBISHI = PLCStation
    End Sub
    ReadOnly Property GetPLCResultValue As Short()
        Get
            Return myPLCResultValue
        End Get
    End Property

    ReadOnly Property 當前溫度 As Short
        Get
            當前溫度 = myPLCResultValue(8)
        End Get
    End Property
    Public Sub UpdateTable(ByVal csvTable As DataTable)

        Dim DeviceName() As String = GetDeviceNameFromCsvTable(csvTable)
        myPLC_MITSUBISHI.ReadDeviceRandom(DeviceName, myPLCResultValue)
        SetTableValueFromPLCValue(csvTable, myPLCResultValue)
        myPLCResultTable = csvTable

    End Sub

    Private Function GetDeviceNameFromCsvTable(ByVal csvTable As DataTable) As String()

        Dim DeviceName(csvTable.Rows.Count - 1) As String

        For i = 0 To csvTable.Rows.Count - 1
            DeviceName(i) = csvTable.Rows(i).Item("DeviceName")
        Next

        Return DeviceName

    End Function
    Private Sub SetTableValueFromPLCValue(ByVal csvTable As DataTable, ByVal PLCValue() As Short)

        For i = 0 To csvTable.Rows.Count - 1
            csvTable.Rows(i).Item("Value") = PLCValue(i)
        Next

    End Sub

    Public Function SearchDeviceValue(ByVal SearchName As String) As Short

        For i = 0 To myPLCResultTable.Rows.Count - 1
            If myPLCResultTable.Rows(i).Item("Content") = SearchName Then
                Return myPLCResultTable.Rows(i).Item("Value")
                Exit Function
            End If
        Next

    End Function

End Class

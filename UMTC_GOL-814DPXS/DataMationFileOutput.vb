Imports System.IO
Imports System.Text

Public Class DataMationFileOutput
    Private myOutputPath As String
    Private myLastRecord As DataTable
    Private myLastIndex As Integer

    Property OutputPath As String
        Get
            Return myOutputPath
        End Get
        Set(ByVal value As String)

            myOutputPath = value
            UpdateOutputPath()

        End Set
    End Property

    ReadOnly Property LastRecord As DataTable
        Get
            Return myLastRecord
        End Get
    End Property

    ReadOnly Property LastIndex As Integer
        Get
            Return myLastIndex
        End Get
    End Property

    Public Sub AppendToCsvFileTranspose(ByVal content As DataTable)
        Dim fileName As String
        Dim dateValue As String = content.Rows(1).Item("Value")
        ' 2015/06/02 -> 20150602
        dateValue = dateValue.Replace("/", "")
        Dim rowString As String

        rowString = content.Rows(0).Item("Value")
        For dataCount = 1 To content.Rows.Count - 1
            rowString += "," & content.Rows(dataCount).Item("Value")
        Next

        fileName = myOutputPath & "\" & dateValue & ".csv"
        CsvFileIO.WriteToCsv(fileName, rowString)

        myLastIndex += 1
    End Sub

    Public Sub AppendToCsvFileTranspose2(ByVal content As DataTable)
        ' 取日期欄位並去掉斜線
        Dim dateValue As String = content.Rows(1).Item("Value").ToString().Replace("/", "")

        ' 計算每一列的 Value × Rate
        Dim values = content.Rows.Cast(Of DataRow)() _
                  .Select(Function(row) Convert.ToInt32(row("Value")) * Convert.ToInt32(row("Rate")))

        ' 用逗號串接所有結果
        Dim rowString As String = String.Join(",", values)

        ' 輸出到 CSV
        Dim fileName As String = myOutputPath & "\" & dateValue & ".csv"
        CsvFileIO.WriteToCsv(fileName, rowString)

        myLastIndex += 1
    End Sub

#Region "Older"

    Public Shared Function GetFileNameByDate() As String
        Return DateTime.Now.ToString("yyyyMMdd") & ".csv"
    End Function

    Public Shared Function ReadCsvFile(ByVal fileName As String) As DataTable
        Dim dtIndexRecipeLib As New DataTable

        Try

            Dim srCSV As StreamReader = New StreamReader(fileName)
            Dim line As String = srCSV.ReadLine()

            CreateColumnByCsvHeaderString(line, dtIndexRecipeLib)

            line = srCSV.ReadLine
            '當跨日時, 新一天的CSV檔裡是只有表頭的, 所以line在讀取的時候會是Nothing造成錯誤
            While (line IsNot Nothing) And (line IsNot String.Empty)
                Dim row As DataRow
                row = dtIndexRecipeLib.NewRow()
                row.ItemArray = line.Split(",")
                dtIndexRecipeLib.Rows.Add(row)
                line = srCSV.ReadLine
            End While

            '這裡要釋放掉開啟的檔案, 否則在後面建檔檢查寫入的時候會出錯
            srCSV.Close()
            srCSV.Dispose()

        Catch ex As Exception
            Throw ex
        End Try

        Return dtIndexRecipeLib

    End Function

    Private Shared Sub CreateColumnByCsvHeaderString(ByVal header As String, ByRef destination As DataTable)
        Dim strAry As String() = header.Split(",")
        For Each s As String In strAry
            destination.Columns.Add(New DataColumn(s))
        Next
    End Sub

#End Region
    Public Function ReadFileLastLine(ByVal fileName As String) As String

        'Dim tempLine As String = System.IO.File.ReadLines(fileName).Last()

        Dim srCSV As StreamReader = New StreamReader(fileName)
        Dim line As String = Nothing
        Dim tempLine As String = Nothing
        Dim count As Integer = 0

        Do
            tempLine = line
            line = srCSV.ReadLine
            count += 1
        Loop While line IsNot Nothing And line IsNot String.Empty

        srCSV.Close()
        srCSV.Dispose()

        If count = 2 Then
            count = -1
            tempLine = count.ToString & ","
        End If
        Return tempLine

    End Function
    Private Sub UpdateOutputPath()

        Dim fileName As String = myOutputPath & "\" & DateTime.Now.ToString("yyyyMMdd") & ".csv"
        Dim lastLine As String
        Dim lastNumber As Integer
        '2015/07/24註解
        'Dim header As String = "Index,日期(Date),時間(Time),料號(Part No.),批號(Lot ID),Job No.,工號(OP ID),生產程式(Recipe No.),當前溫度,第1段_目標溫度,第2段_目標溫度,第3段_目標溫度,第4段_目標溫度,第5段_目標溫度,第6段_目標溫度,第1段_恆溫時間,第2段_恆溫時間,第3段_恆溫時間,第4段_恆溫時間,第5段_恆溫時間,第6段_恆溫時間,風速,程式開始時間,程式結束時間,第1段_昇溫時間,第2段_昇溫時間,第3段_昇溫時間,第4段_昇溫時間,第5段_昇溫時間,第6段_昇溫時間,降溫時間"

        If IO.File.Exists(fileName) Then
            lastLine = ReadFileLastLine(fileName)
            lastNumber = Convert.ToInt32(lastLine.Substring(0, (lastLine.IndexOf(","))))
            myLastIndex = lastNumber + 1
        Else
            'IO.File.AppendAllText(fileName, header & vbNewLine, Encoding.UTF8)
            myLastIndex = 0
        End If

    End Sub

    Public Sub CreateDataNewRecordFile(ByVal fileName As String, ByVal header As String)
        '2015/07/24註解
        'Dim header As String = "Index,日期(Date),時間(Time),料號(Part No.),批號(Lot ID),Job No.,工號(OP ID),生產程式(Recipe No.),當前溫度,第1段_目標溫度,第2段_目標溫度,第3段_目標溫度,第4段_目標溫度,第5段_目標溫度,第6段_目標溫度,第1段_恆溫時間,第2段_恆溫時間,第3段_恆溫時間,第4段_恆溫時間,第5段_恆溫時間,第6段_恆溫時間,風速,程式開始時間,程式結束時間,第1段_昇溫時間,第2段_昇溫時間,第3段_昇溫時間,第4段_昇溫時間,第5段_昇溫時間,第6段_昇溫時間,降溫時間"
        'IO.File.AppendAllText(myOutputPath & "\" & fileName, header & vbNewLine, Encoding.UTF8)

        'Using sw As StreamWriter = File.AppendText(myOutputPath & "\" & fileName)
        '    sw.WriteLine(header)
        '    sw.Dispose()
        'End Using

        Using fs As IO.FileStream = New IO.FileStream(myOutputPath & "\" & fileName, FileMode.Append)
            Using sw As StreamWriter = New StreamWriter(fs, Encoding.UTF8)
                sw.WriteLine(header)
                sw.Flush()
                sw.Dispose()
            End Using
            fs.Dispose()
        End Using
        myLastIndex = 1
    End Sub

    Public Sub CreateEventNewRecordFile(ByVal fileName As String)
        Dim header As String = "Index,日期(Date),時間(Time),料號(Part No.),批號(Lot ID),Job No. (or Quarter information),工號(OP ID),生產程式(Recipe No.),設備狀態(Status),錯誤代碼(Alarm code),代碼訊息(code comment)"
        IO.File.AppendAllText(myOutputPath & "\" & fileName, header & vbNewLine, Encoding.UTF8)
        myLastIndex = 0
    End Sub

End Class
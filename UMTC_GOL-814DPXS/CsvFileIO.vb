Imports System.IO
Imports System.Text

Public Class CsvFileIO

    Public Shared Sub WriteToCsv(ByVal fileName As String, ByVal header As String, csvRow As String)
        '判斷有無檔案, 沒檔案的時候建立新檔案並寫入標頭後關閉
        If IO.File.Exists(fileName) = False Then
            IO.File.AppendAllText(fileName, header & vbNewLine, Encoding.UTF8) '.UTF8
        End If
        '寫入資料
        IO.File.AppendAllText(fileName, csvRow & vbNewLine, Encoding.UTF8) '.UTF8

    End Sub

    Public Shared Sub WriteToCsv(ByVal fileName As String, csvRow As String)
        '寫入資料
        'IO.File.AppendAllText(fileName, csvRow & vbNewLine, Encoding.UTF8) '.UTF8

        'Using sw As StreamWriter = File.AppendText(fileName)
        '    sw.WriteLine(csvRow)
        '    sw.Flush()
        '    sw.Dispose()
        'End Using
        Using fs As IO.FileStream = New IO.FileStream(fileName, FileMode.Append)
            Using sw As StreamWriter = New StreamWriter(fs, Encoding.UTF8)
                sw.WriteLine(csvRow)
                sw.Flush()
                sw.Dispose()
            End Using
            fs.Dispose()
        End Using
    End Sub

End Class

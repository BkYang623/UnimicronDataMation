Imports WindowsApplication1
Imports System.IO
Imports System.Text
Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass()> Public Class AutoRecipeTest

    <TestMethod()> Public Sub IndexCsvToDataTableTest()
        Dim filePath As String = Environment.CurrentDirectory & "\CsvFileIOTest\testRead.csv"
        Dim header As String = "Index,Date,Time"
        Dim csvRow1 As String = "0,2015/05/26,11:39"
        Dim csvRow2 As String = "1,2016/05/27,11:49"

        Dim myAutoRecipe As New AutoRecipe
        Dim actual As DataTable = myAutoRecipe.IndexCsvToDataTable(filePath)
        Dim colNames() As String
        Dim row1() As String
        Dim row2() As String

        If File.Exists(filePath) Then

            Using fs As IO.FileStream = New IO.FileStream(filePath, FileMode.Open)

                Using sr As StreamReader = New StreamReader(fs, Encoding.UTF8)

                    colNames = ReadCsvRowToStringArray(sr)
                    ' colNames(0) = Index
                    ' colNames(1) = Date
                    ' colNames(2) = Time
                    row1 = ReadCsvRowToStringArray(sr)
                    ' row1(0) = 0
                    ' row1(1) = 2015/05/26
                    ' row1(2) = 11:39
                    row2 = ReadCsvRowToStringArray(sr)
                    sr.Dispose()

                End Using

            End Using

            For i = 0 To actual.Columns.Count - 1
                Assert.AreEqual(colNames(i), actual.Columns(i).ColumnName, "Column Name not equals.")
                Assert.AreEqual(row1(i), actual.Rows(0).Item(i), "Row1 data not equals")
                Assert.AreEqual(row2(i), actual.Rows(1).Item(i), "Row2 data not equals")
            Next

        End If

    End Sub

    Private Function ReadCsvRowToStringArray(ByRef reader As StreamReader) As String()
        Dim readString As String
        readString = reader.ReadLine()

        Return readString.Split(",")

    End Function

End Class

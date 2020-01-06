Imports System.Text
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports WindowsApplication1
Imports System.IO

<TestClass()> Public Class CsvFileIOTest

    <TestMethod()> Public Sub WriteCsvFirstCallTest()

        Dim filePath As String = Environment.CurrentDirectory & "\CsvFileIOTest\test.csv"
        Dim header As String = "Index,Date,Time"
        Dim csvRow1 As String = "0,2015/05/26,11:39"
        Dim csvRow2 As String = "1,2016/05/27,11:49"

        If File.Exists(filePath) Then
            File.Delete(filePath)
        End If

        CsvFileIO.WriteToCsv(filePath, header, csvRow1)

        If File.Exists(filePath) Then
            Dim srCSV As StreamReader = New StreamReader(filePath)
            Dim line As String = srCSV.ReadLine()
            Assert.AreEqual(header, line, "Header not equals.")
            line = srCSV.ReadLine
            Assert.AreEqual(csvRow1, line, "First row not equals.")
        Else
            Assert.Fail("File not exist.")
        End If

    End Sub

    Private Function CreateTestTable() As DataTable
        Dim myTestDataSet As New DataSet
        Dim result As DataTable = myTestDataSet.Tables("tb1")
        myTestDataSet.ReadXml("C:\Users\yaoming.chen\Documents\Visual Studio 2013\Projects\Unimicron\UnimicronDataMation\UMTC_GOL-814DPXS\bin\Release\M1\DataCsv.xml")
        result = myTestDataSet.Tables("tb1")
        result.Rows(0).Item("Value") = "100"
        result.Rows(1).Item("Value") = "2015/06/02"
        result.Rows(2).Item("Value") = "14:17:30"
        For i = 3 To result.Rows.Count - 1
            result.Rows(i).Item("Value") = "10" & i.ToString
        Next

        Return result

    End Function

End Class
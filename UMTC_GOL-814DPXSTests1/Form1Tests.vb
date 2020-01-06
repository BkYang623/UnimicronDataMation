Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports WindowsApplication1


Namespace WindowsApplication1.Tests

    <TestClass()> Public Class Form1Tests

        <TestMethod()> Public Sub M1Alarm2To10Test()
            'Dim form As New Form1
            'form.Show()
            'form.Hide()

            'Dim expect As Short() = {15, 0}
            'Dim resultM1Short2To10 As Short() = form.M1Alarm2To10()
            'Assert.AreEqual(expect, resultM1Short2To10)
        End Sub

        <TestMethod()> Public Sub CheckFileCsvExistsToIncreaseIndex()
            Dim myFileOutput As New DataMationFileOutput
            myFileOutput.OutputPath = "C:\Users\yaoming.chen\Desktop\Data"
            Dim dsDataTable As New DataSet
            dsDataTable.ReadXml("C:\Users\yaoming.chen\Documents\Visual Studio 2013\Projects\Unimicron\UnimicronDataMation\UMTC_GOL-814DPXS\bin\Release\M1\DataCsv.xml")
            dsDataTable.Tables(0).Rows(1).Item("Value") = "201506016"
            Dim FileName As String = dsDataTable.Tables(0).Rows(1).Item("Value") & ".Csv"
            Dim FileFullPath As String = myFileOutput.OutputPath & "\" & FileName
            Dim CsvHeaderLine As String = Nothing

            ''2015/07/24 bokai
            For i = 0 To dsDataTable.Tables(0).Rows.Count - 1
                CsvHeaderLine += dsDataTable.Tables(0).Rows(i).Item("Content").ToString + ","
            Next
            CsvHeaderLine = CsvHeaderLine.Remove(CsvHeaderLine.Length - 1, 1)
            ''

            If IO.File.Exists(FileFullPath) Then
                dsDataTable.Tables(0).Rows(0).Item("Value") = myFileOutput.LastIndex
            Else
                myFileOutput.CreateDataNewRecordFile(FileName, CsvHeaderLine)
            End If


            Assert.AreEqual("20", (dsDataTable.Tables(0).Rows(0).Item("Value")).ToString)





        End Sub

    End Class


End Namespace



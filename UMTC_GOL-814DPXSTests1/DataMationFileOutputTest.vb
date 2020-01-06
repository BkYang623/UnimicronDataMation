Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports System.IO
Imports WindowsApplication1

<TestClass()> Public Class DataMationFileOutputTest

    <TestMethod()> Sub ReadCsvFile_CheckRowCountTest()
        Dim fileName As String = Directory.GetCurrentDirectory & "\GetRowCountTest.csv"
        Assert.AreEqual(5, DataMationFileOutput.ReadCsvFile(fileName).Rows.Count)
    End Sub

    <TestMethod()> Sub ReadCsvFile_CheckHeaderTest()
        Dim fileName As String = Directory.GetCurrentDirectory & "\GetRowCountTest.csv"
        Dim retTable As DataTable = DataMationFileOutput.ReadCsvFile(fileName)
        Dim expect As String = "Index,日期(Date),時間(Time),料號(Part No.),批號(Lot ID),Job No.,工號(OP ID),生產程式(Recipe No.),當前溫度,第1段_目標溫度,第2段_目標溫度,第3段_目標溫度,第4段_目標溫度,第5段_目標溫度,第6段_目標溫度,第1段_恆溫時間,第2段_恆溫時間,第3段_恆溫時間,第4段_恆溫時間,第5段_恆溫時間,第6段_恆溫時間,風速,程式開始時間,程式結束時間,第1段_昇溫時間,第2段_昇溫時間,第3段_昇溫時間,第4段_昇溫時間,第5段_昇溫時間,第6段_昇溫時間,降溫時間"
        Dim colNames(retTable.Columns.Count - 1) As String

        For i = 0 To retTable.Columns.Count - 1
            colNames(i) = retTable.Columns(i).ColumnName
        Next

        Assert.AreEqual(expect, String.Join(",", colNames))

    End Sub

    <TestMethod()> Public Sub AppendToCsvFileTransepose_WithoutHeaderTest()
        Dim myFileOutput As New DataMationFileOutput
        Dim myTestTable As DataTable = CreateTestTable()
        Dim fileName As String = Directory.GetCurrentDirectory & "\DataMationFileOutputTest\Data\20150602.csv"

        myFileOutput.OutputPath = Directory.GetCurrentDirectory & "\DataMationFileOutputTest\Data"
        myFileOutput.AppendToCsvFileTranspose(myTestTable)

        Dim actual As String = ReadFileLastLine(fileName)
        Dim except As String = Nothing

        except = myTestTable.Rows(0).Item("Value")

        For i = 1 To myTestTable.Rows.Count - 1
            except += "," & myTestTable.Rows(i).Item("Value")
        Next

        Assert.AreEqual(except, actual)

    End Sub

    <TestMethod()>
    <ExpectedExceptionAttribute(GetType(FileNotFoundException), "找不到檔案")>
    Sub ReadCsvFile_IfFileNotExistTest()
        Dim fileName As String = Directory.GetCurrentDirectory & "\GetRowCountTest11.csv"
        Dim retTable As DataTable = DataMationFileOutput.ReadCsvFile(fileName)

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

    <TestMethod()> Public Sub OutputPath_Changed_FileExist()

        Dim myFileOutput As New DataMationFileOutput
        myFileOutput.OutputPath = Directory.GetCurrentDirectory & "\DataMationFileOutputTest\Data"
        Assert.AreEqual(100, myFileOutput.LastIndex)

    End Sub

    <TestMethod()> Public Sub OutputPath_Changed_FileNotExist()

        Dim myFileOutput As New DataMationFileOutput
        myFileOutput.OutputPath = Directory.GetCurrentDirectory & "\DataMationFileOutputTest\Data"
        Assert.AreEqual(-1, myFileOutput.LastIndex)

        Dim outputFileName As String = myFileOutput.OutputPath & "\" & Now.ToString("yyyyMMdd") & ".csv"

        If File.Exists(outputFileName) Then
            Dim retTable As DataTable = DataMationFileOutput.ReadCsvFile(outputFileName)
            Dim expect As String = "Index,日期(Date),時間(Time),料號(Part No.),批號(Lot ID),Job No.,工號(OP ID),生產程式(Recipe No.),當前溫度,第1段_目標溫度,第2段_目標溫度,第3段_目標溫度,第4段_目標溫度,第5段_目標溫度,第6段_目標溫度,第1段_恆溫時間,第2段_恆溫時間,第3段_恆溫時間,第4段_恆溫時間,第5段_恆溫時間,第6段_恆溫時間,風速,程式開始時間,程式結束時間,第1段_昇溫時間,第2段_昇溫時間,第3段_昇溫時間,第4段_昇溫時間,第5段_昇溫時間,第6段_昇溫時間,降溫時間"
            Dim colNames(retTable.Columns.Count - 1) As String

            For i = 0 To retTable.Columns.Count - 1
                colNames(i) = retTable.Columns(i).ColumnName
            Next

            Assert.AreEqual(expect, String.Join(",", colNames))
        Else
            Assert.Fail(outputFileName & " File not exist.")
        End If

    End Sub

    Private Function ReadFileLastLine(ByVal fileName As String) As String
        Dim srCSV As StreamReader = New StreamReader(fileName)
        Dim line As String = Nothing
        Dim tempLine As String = Nothing

        Do
            tempLine = line
            line = srCSV.ReadLine
        Loop While line IsNot Nothing And line IsNot String.Empty

        srCSV.Close()
        srCSV.Dispose()

        Return tempLine

    End Function

  
End Class

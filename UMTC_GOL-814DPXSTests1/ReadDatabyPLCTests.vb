Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports WindowsApplication1

Namespace WindowsApplication1.Tests
    <TestClass()> Public Class ReadDatabyPLCTests

        <TestMethod()> Public Sub UpdateTableTest()
            Dim PLCReader As New PLC_MITSUBISHI("1")
            PLCReader.Disconnect()
            PLCReader.Connect()
            Dim dsDataCsv As New DataSet
            dsDataCsv.ReadXml("C:\Users\yaoming.chen\Documents\Visual Studio 2013\Projects\Unimicron\UnimicronDataMation\UMTC_GOL-814DPXS\bin\Release\M1\DataCsv.xml")
            Dim ReadDataByplc As New ReadDatabyPLC(PLCReader)
            ReadDataByplc.UpdateTable(dsDataCsv.Tables(0))

            Assert.AreEqual("99", dsDataCsv.Tables(0).Rows(8).Item("Value"), "檔案不符")

        End Sub

        
    End Class


End Namespace



Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports WindowsApplication1

<TestClass> Public Class ConverterTest

    <TestMethod()> Public Sub ConvertBinaryToDecimalTest()
        Dim actural As Short = Converter.ConvertBinaryToDecimal("0000000000000011")
        Assert.AreEqual(Convert.ToInt16(3), actural)
    End Sub

End Class

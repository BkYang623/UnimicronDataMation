Public Class PLCException
    Inherits Exception

    Public Overrides Function ToString() As String
        Return "Communicate to PLC fail"
    End Function

End Class

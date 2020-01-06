Public Class MachineStatus
    Private myStatusValue As Integer
    Private myStatusCode As String
    Private myStatusName As String

    ReadOnly Property StatusValue As Integer
        Get
            Return myStatusValue
        End Get
    End Property

    ReadOnly Property StatusCode As String
        Get
            Return myStatusCode
        End Get
    End Property

    ReadOnly Property StatusName As String
        Get
            Return myStatusName
        End Get
    End Property

    Public Sub New(ByVal statusValue As Integer)
        myStatusValue = statusValue
        SetupProperties()
    End Sub

    Public Sub New(ByVal statusCode As String)

    End Sub

    Private Sub SetupProperties()
        Select Case myStatusValue
            Case 5
                myStatusCode = "G"
                myStatusName = "機台啟動"
            Case 7
                myStatusCode = "R"
                myStatusName = "機台異常"
            Case Else
                myStatusCode = "Y"
                myStatusName = "機台停止"
        End Select
    End Sub

    Public Overloads Function Equals(obj As MachineStatus) As Boolean
        Return Me.myStatusValue = obj.myStatusValue
    End Function

End Class

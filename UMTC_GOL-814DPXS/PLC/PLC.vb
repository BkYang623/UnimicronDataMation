Public MustInherit Class PLC
    Private myName As String

#Region "-- Properties"

    Property Name As String
        Set(value As String)
            myName = value
        End Set
        Get
            Return myName
        End Get
    End Property

#End Region


    Public Sub New()
        myName = "NewPLC"
    End Sub


    MustOverride Function GetDevice(ByVal deviceName As String, ByRef values As Short) As Integer
    MustOverride Function SetDevice(ByVal deviceName As String, ByVal values As Short) As Integer
    MustOverride Function ReadDeviceRandom(ByVal deviceNames() As String, ByRef values() As Short) As Integer
    MustOverride Function ReadDeviceBlock(ByVal deviceName As String, ByVal size As Integer, ByRef values() As Short) As Integer
    MustOverride Function WriteDeviceRandom(ByVal deviceNames() As String, ByRef values() As Short) As Integer
    MustOverride Function WriteDeviceBlock(ByVal deviceName As String, ByVal size As Integer, ByRef values() As Short) As Integer
    MustOverride Function Connect() As Integer
    MustOverride Function Disconnect() As Integer
    

End Class

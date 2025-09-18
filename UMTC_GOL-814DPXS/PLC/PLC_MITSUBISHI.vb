Partial Public NotInheritable Class PLC_MITSUBISHI
    Inherits PLC

    Enum DeviceType As Integer
        None = 0
        M = 1
        D = 2
        W = 3
    End Enum


    Private _CommOpen As Boolean = False
    Public WithEvents comActEasyIF As New ACTMULTILib.ActEasyIF


#Region "-- Properties"

    ReadOnly Property CommLineOpen As Boolean
        Get
            Return _CommOpen
        End Get
    End Property

    Public Property StationNumber As Integer

#End Region


    Public Sub New(ByVal StationNo As Integer)

        MyBase.New()
        Me.StationNumber = StationNo

    End Sub


#Region "-- Common PLC access method"


    ''' <summary>
    ''' Opens the communicaion line.
    ''' </summary>
    ''' <returns>Returned Value</returns>
    ''' <remarks>Normal termination:0, Abnormal:Other than 0</remarks>
    Public Overrides Function Connect() As Integer

        Dim ResultCode As Integer

        comActEasyIF.ActLogicalStationNumber = Me.StationNumber

        ResultCode = comActEasyIF.Open()

        If ResultCode = 0 Then
            _CommOpen = True
        Else
            _CommOpen = False
        End If

        Return ResultCode

    End Function


    ''' <summary>
    ''' Close the communication line.
    ''' </summary>
    ''' <returns>Returned Value</returns>
    ''' <remarks>Normal termination:0, Abnormal:Other than 0</remarks>
    Public Overrides Function Disconnect() As Integer

        Dim ResultCode As Integer = 1

        If _CommOpen = True Then

            ResultCode = comActEasyIF.Close

        End If

        Return ResultCode

    End Function


    Public Overrides Function SetDevice(ByVal deviceName As String, ByVal value As Short) As Integer

        Dim DeviceType As String = DeviceName.Substring(0, 1)
        Dim result As Integer = Convert.ToInt32("FF000001", 16)

        If DeviceType = "M" Then
            If value = 0 Or value = 1 Then
                result = comActEasyIF.SetDevice2(deviceName, value)
            Else
                ' Device "M" must set 0 or 1
                Throw New PLCException
            End If
        ElseIf DeviceType = "D" Then
            result = comActEasyIF.SetDevice2(deviceName, value)
        ElseIf DeviceType = "W" Then
            result = comActEasyIF.SetDevice2(deviceName, value)
        End If

        Return result

    End Function


    Public Overrides Function GetDevice(ByVal deviceName As String, ByRef value As Short) As Integer

        Dim ReadValue As Integer
        Dim ReturnCode As Integer

        ReturnCode = comActEasyIF.GetDevice2(DeviceName, ReadValue)
        Return ReadValue

    End Function


    ''' <summary>
    ''' Randomly reads 2-byte data from PLC.
    ''' </summary>
    ''' <param name="DeviceNames">Device names.</param>
    ''' <param name="ReadValue">Returned Value</param>
    ''' <returns>Result code</returns>
    ''' <remarks></remarks>
    Public Overrides Function ReadDeviceRandom(ByVal DeviceNames() As String, ByRef ReadValue() As Short) As Integer

        Dim InputDeviceName As String = Nothing
        Dim ReadSize As Integer = DeviceNames.Length
        ReDim ReadValue(ReadSize - 1)
        Dim ResultCode As Integer = Convert.ToInt32("FF000001", 16)

        For Each Device In DeviceNames
            InputDeviceName = String.Join(vbLf, DeviceNames)
        Next

        ResultCode = Me.comActEasyIF.ReadDeviceRandom2(InputDeviceName, ReadSize, ReadValue(0))

        If ResultCode <> 0 Then
            Throw New PLCException
        End If

        Return ResultCode

    End Function


    ''' <summary>
    ''' Read a block device from PLC, support D and M type.
    ''' </summary>
    ''' <param name="deviceName">Start device name.</param>
    ''' <param name="size">Device count</param>
    '''  <param name="ReadValues">Returned values</param>
    ''' <returns>Result code</returns>
    ''' <remarks></remarks>
    Public Overrides Function ReadDeviceBlock(ByVal deviceName As String, ByVal size As Integer, ByRef ReadValues() As Short) As Integer

        Dim deviceType As DeviceType = GetDeviceType(deviceName)
        Dim ResultCode As Integer = Convert.ToInt32("FF000001", 16)

        If deviceType = PLC_MITSUBISHI.DeviceType.M Then
            ResultCode = Me.ReadDeviceBlock16TypeM(deviceName, size, ReadValues)
        ElseIf deviceType = PLC_MITSUBISHI.DeviceType.D Then
            ResultCode = Me.ReadDeviceBlock16TypeD(deviceName, size, ReadValues)
        ElseIf deviceType = PLC_MITSUBISHI.DeviceType.W Then
            ResultCode = Me.ReadDeviceBlock16TypeD(deviceName, size, ReadValues)
        End If

        Return ResultCode

    End Function


    Public Overrides Function WriteDeviceRandom(ByVal deviceNames() As String, ByRef values() As Short) As Integer

        Dim deviceListStr As String = Nothing
        Dim size As Integer = deviceNames.Length
        Dim resultCode As Integer
        ReDim values(size - 1)

        For i = 0 To UBound(deviceNames)
            deviceListStr += deviceNames(i) & vbLf
        Next

        resultCode = Me.comActEasyIF.WriteDeviceRandom2(deviceListStr, size, values(0))
        Return resultCode

    End Function


    Public Overrides Function WriteDeviceBlock(ByVal deviceName As String, ByVal size As Integer, ByRef values() As Short) As Integer

        Dim deviceType As DeviceType
        Dim resultCode As Integer = Convert.ToInt32("FF000001", 16)

        deviceType = GetDeviceType(deviceName)
        If deviceType = PLC_MITSUBISHI.DeviceType.D Then
            resultCode = comActEasyIF.WriteDeviceBlock2(deviceName, size, values(0))
        ElseIf deviceType = PLC_MITSUBISHI.DeviceType.W Then
            resultCode = comActEasyIF.WriteDeviceBlock2(deviceName, size, values(0))
        End If

        Return resultCode

    End Function


#End Region


    Private Function GetDeviceType(ByVal deviceName As String) As DeviceType

        Dim typeStr As String = deviceName.Substring(0, 1)

        Select Case typeStr
            Case "M"
                Return DeviceType.M
            Case "D"
                Return DeviceType.D
            Case "W"
                Return DeviceType.W
            Case Else
                Return DeviceType.None
        End Select

    End Function


#Region "-- I/O"

   
    ''' <summary>
    ''' Read a block of M type device from PLC.
    ''' </summary>
    ''' <param name="deviceName">Start device name.</param>
    ''' <param name="size">Device size</param>
    ''' <param name="values">Read values.</param>
    ''' <returns>Returned code.</returns>
    ''' <remarks></remarks>
    Private Function ReadDeviceBlock16TypeM(ByVal deviceName As String, ByVal size As Integer, ByRef values() As Short) As Integer

        Dim startNo As Integer
        Dim endNo As Integer
        Dim blockStart As Integer
        Dim blockEnd As Integer
        Dim success As Boolean

        success = Integer.TryParse(deviceName.Substring(1), startNo)
        blockStart = Math.Floor(startNo / 16) * 16

        endNo = startNo + size
        blockEnd = Math.Floor(endNo / 16) * 16

        Dim blockCount As Integer
        blockCount = (blockEnd - blockStart) / 16 + 1

        Dim ReadValue(blockCount - 1) As Short
        Dim ResultCode As Integer
        ResultCode = comActEasyIF.ReadDeviceBlock2("M" & blockStart, blockCount, ReadValue(0))

        Try
            If ResultCode <> 0 Then
                '20140603修改
                _CommOpen = False
                Throw New PLCException
                Return ResultCode
            End If
        Catch ex As Exception

        End Try
        

        'Parser to Bit

        Dim tempOutput(blockCount * 16 - 1) As Short

        For i = 0 To UBound(ReadValue)

            For k = 0 To 15
                tempOutput(i * 16 + k) = ReadValue(i) And &H1
                ReadValue(i) = ReadValue(i) >> 1
            Next

        Next

        ReDim values(size - 1)
        Dim Index As Integer = startNo - blockStart

        For j = 0 To UBound(values)
            values(j) = tempOutput(j + Index)
        Next

        Return ResultCode

    End Function


    ''' <summary>
    ''' Read a block of D type device from PLC.
    ''' </summary>
    ''' <param name="StartDevice">Start device name.</param>
    ''' <param name="ResultValues">Read values.</param>
    ''' <returns>Returned code.</returns>
    ''' <remarks></remarks>
    Private Function ReadDeviceBlock16TypeD(ByVal StartDevice As String, ByVal size As Integer, ByRef ResultValues() As Short) As Integer

        Dim deviceType As String = StartDevice.Substring(0, 1)
        Dim ResultCode As Integer = Convert.ToInt32("FF000001", 16)
        ReDim ResultValues(size - 1)

        If deviceType = "D" Then
            ResultCode = comActEasyIF.ReadDeviceBlock2(StartDevice, size, ResultValues(0))
        ElseIf deviceType = "W" Then
            ResultCode = comActEasyIF.ReadDeviceBlock2(StartDevice, size, ResultValues(0))
        End If

        If ResultCode <> 0 Then
            Throw New PLCException
        End If

        Return ResultCode

    End Function


    ''' <summary>
    ''' Randomly writes 2-byte data to PLC.
    ''' </summary>
    ''' <param name="DeviceNames">Device names.</param>
    ''' <param name="WriteValues">Device Values to be written</param>
    ''' <returns>Result code</returns>
    ''' <remarks></remarks>
    Private Function WriteDeviceRandom16(ByVal DeviceNames() As String, ByVal WriteValues() As Short) As Integer

        Dim WriteSize As Integer = DeviceNames.Length
        Dim InputStr As String = Nothing
        Dim ResultCode As Integer

        For Each Device In DeviceNames

            InputStr += Device & vbLf

        Next

        ResultCode = Me.comActEasyIF.WriteDeviceRandom2(InputStr, DeviceNames.Length, WriteValues(0))

        If ResultCode <> 0 Then
            Throw New PLCException
        End If

        Return ResultCode

    End Function


#End Region


End Class

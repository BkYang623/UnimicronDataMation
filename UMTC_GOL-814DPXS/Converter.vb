Public Class Converter

    Public Shared Function ConvertBinaryToDecimal(ByVal binary As String) As Short
        'Short2to10(), 把2進位的字串陣列alarmResultValue1()轉成short的10進位整數
        Return Convert.ToInt16(binary, 2)
    End Function

    Public Shared Function ConvertShortArrayToString(ByVal mSize As Integer, ByVal shortArray As Short()) As String
        Dim result As String = Nothing

        For i = 0 To mSize - 1
            'alarmResultValue把resultValueAlarm()裡的0和1轉成一行字串
            If i <= shortArray.Count - 1 Then
                result &= shortArray(i).ToString
            Else
                result &= "0"
            End If
        Next

        Return result

    End Function

    Public Shared Function SplitTo16CharString(ByVal str As String) As String()
        Dim block As Integer = (M1Msize / 16)
        Dim result(block - 1) As String

        For i = 0 To (M1Msize / 16) - 1 'Msize, 以block為單位
            'Substring(起始位置, 取的個數), 把切好的block字串放進alarmResultValue1()
            result(i) = str.Substring((i * 16), 16)

        Next

        Return result

    End Function

End Class

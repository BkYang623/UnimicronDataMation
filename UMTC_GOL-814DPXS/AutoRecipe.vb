Imports System.IO

Public Class AutoRecipe

    Private dtRecipeLib As DataTable
    Private dtIndexRecipeLib As DataTable
    Public RequirementList As List(Of String)


    Public Sub LoadConfig(ByVal recipePath As String)
        csvToDataTable(recipePath)
        AddConditionToList(recipePath)
    End Sub


    Public Function SearchRecipe(ByVal input As XElement) As DataTable

        '<Select>
        '	<Condition Name="料號">1</Condition>
        '	<Condition Name="批號">1</Condition>
        '	<Condition Name="層別">1</Condition>
        '</Select>

        Dim result As New DataTable
        Dim tmpHead(input.Elements("Condition").Count - 1) As String

        'For index As Integer = 0 To SelectList.Count - 1
        '    'tmpHead(index) = SelectList(index)
        'Next

        Dim index As Integer = 0
        For Each child In input.Elements("Condition")
            tmpHead(index) = child.Attribute("Name").Value
            index += 1
        Next

        Dim Query = From p In dtRecipeLib.AsEnumerable
                Where (Array.TrueForAll(tmpHead, Function(a)
                                                     Dim temp As String = Nothing
                                                     'Select Case a
                                                     '    Case "料號"
                                                     '        temp = Val(1)
                                                     '    Case "批號"
                                                     '        temp = Val(1)
                                                     '    Case "層別"
                                                     '        temp = Val(1)
                                                     'End Select

                                                     Dim i As Integer = 0
                                                     For Each child In input.Elements("Condition")
                                                         If a = child.Attribute("Name") Then
                                                             temp = child.Value
                                                             Exit For
                                                         End If
                                                         i += 1
                                                     Next

                                                     'for test
                                                     For Each col As DataColumn In p.Table.Columns
                                                         Console.WriteLine(col.ColumnName)
                                                     Next

                                                     'If p.Field(Of String)("料號(Part No.)") = temp Then
                                                     If p.Field(Of String)(a) = temp Then
                                                         Return True
                                                     Else
                                                         Return False
                                                     End If
                                                 End Function))
                 Select New With {
            .RecipeID = p.Field(Of String)("RecipeID"),
            .預熱上限 = p.Field(Of String)("預熱上限"),
            .預熱下限 = p.Field(Of String)("預熱下限"),
            .降溫時間 = p.Field(Of String)("降溫時間"),
            .使用段數 = p.Field(Of String)("使用段數"),
            .目標溫度1 = p.Field(Of String)("目標溫度1"),
            .目標溫度2 = p.Field(Of String)("目標溫度2"),
            .目標溫度3 = p.Field(Of String)("目標溫度3"),
            .目標溫度4 = p.Field(Of String)("目標溫度4"),
            .目標溫度5 = p.Field(Of String)("目標溫度5"),
            .目標溫度6 = p.Field(Of String)("目標溫度6"),
            .昇溫時間1 = p.Field(Of String)("昇溫時間1"),
            .昇溫時間2 = p.Field(Of String)("昇溫時間2"),
            .昇溫時間3 = p.Field(Of String)("昇溫時間3"),
            .昇溫時間4 = p.Field(Of String)("昇溫時間4"),
            .昇溫時間5 = p.Field(Of String)("昇溫時間5"),
            .昇溫時間6 = p.Field(Of String)("昇溫時間6"),
            .昇溫警報時間1 = p.Field(Of String)("昇溫警報時間1"),
            .昇溫警報時間2 = p.Field(Of String)("昇溫警報時間2"),
            .昇溫警報時間3 = p.Field(Of String)("昇溫警報時間3"),
            .昇溫警報時間4 = p.Field(Of String)("昇溫警報時間4"),
            .昇溫警報時間5 = p.Field(Of String)("昇溫警報時間5"),
            .昇溫警報時間6 = p.Field(Of String)("昇溫警報時間6"),
            .恆溫時間1 = p.Field(Of String)("恆溫時間1"),
            .恆溫時間2 = p.Field(Of String)("恆溫時間2"),
            .恆溫時間3 = p.Field(Of String)("恆溫時間3"),
            .恆溫時間4 = p.Field(Of String)("恆溫時間4"),
            .恆溫時間5 = p.Field(Of String)("恆溫時間5"),
            .恆溫時間6 = p.Field(Of String)("恆溫時間6"),
            .恆溫警報時間1 = p.Field(Of String)("恆溫警報時間1"),
            .恆溫警報時間2 = p.Field(Of String)("恆溫警報時間2"),
            .恆溫警報時間3 = p.Field(Of String)("恆溫警報時間3"),
            .恆溫警報時間4 = p.Field(Of String)("恆溫警報時間4"),
            .恆溫警報時間5 = p.Field(Of String)("恆溫警報時間5"),
            .恆溫警報時間6 = p.Field(Of String)("恆溫警報時間6")
                }


        result.Columns.Add("RecipeID", GetType(String))
        result.Columns.Add("預熱上限", GetType(String))
        result.Columns.Add("預熱下限", GetType(String))
        result.Columns.Add("降溫時間", GetType(String))
        result.Columns.Add("使用段數", GetType(String))

        result.Columns.Add("目標溫度1", GetType(String))
        result.Columns.Add("目標溫度2", GetType(String))
        result.Columns.Add("目標溫度3", GetType(String))
        result.Columns.Add("目標溫度4", GetType(String))
        result.Columns.Add("目標溫度5", GetType(String))
        result.Columns.Add("目標溫度6", GetType(String))

        result.Columns.Add("昇溫時間1", GetType(String))
        result.Columns.Add("昇溫時間2", GetType(String))
        result.Columns.Add("昇溫時間3", GetType(String))
        result.Columns.Add("昇溫時間4", GetType(String))
        result.Columns.Add("昇溫時間5", GetType(String))
        result.Columns.Add("昇溫時間6", GetType(String))

        result.Columns.Add("昇溫警報時間1", GetType(String))
        result.Columns.Add("昇溫警報時間2", GetType(String))
        result.Columns.Add("昇溫警報時間3", GetType(String))
        result.Columns.Add("昇溫警報時間4", GetType(String))
        result.Columns.Add("昇溫警報時間5", GetType(String))
        result.Columns.Add("昇溫警報時間6", GetType(String))

        result.Columns.Add("恆溫時間1", GetType(String))
        result.Columns.Add("恆溫時間2", GetType(String))
        result.Columns.Add("恆溫時間3", GetType(String))
        result.Columns.Add("恆溫時間4", GetType(String))
        result.Columns.Add("恆溫時間5", GetType(String))
        result.Columns.Add("恆溫時間6", GetType(String))

        result.Columns.Add("恆溫警報時間1", GetType(String))
        result.Columns.Add("恆溫警報時間2", GetType(String))
        result.Columns.Add("恆溫警報時間3", GetType(String))
        result.Columns.Add("恆溫警報時間4", GetType(String))
        result.Columns.Add("恆溫警報時間5", GetType(String))
        result.Columns.Add("恆溫警報時間6", GetType(String))


        For Each recipe In Query
            Dim dr As DataRow = result.NewRow
            dr("RecipeID") = recipe.RecipeID
            dr("預熱上限") = recipe.預熱上限
            dr("預熱下限") = recipe.預熱下限
            dr("降溫時間") = recipe.降溫時間
            dr("使用段數") = recipe.使用段數

            dr("目標溫度1") = recipe.目標溫度1
            dr("目標溫度2") = recipe.目標溫度2
            dr("目標溫度3") = recipe.目標溫度3
            dr("目標溫度4") = recipe.目標溫度4
            dr("目標溫度5") = recipe.目標溫度5
            dr("目標溫度6") = recipe.目標溫度6

            dr("昇溫時間1") = recipe.昇溫時間1
            dr("昇溫時間2") = recipe.昇溫時間2
            dr("昇溫時間3") = recipe.昇溫時間3
            dr("昇溫時間4") = recipe.昇溫時間4
            dr("昇溫時間5") = recipe.昇溫時間5
            dr("昇溫時間6") = recipe.昇溫時間6

            dr("昇溫警報時間1") = recipe.昇溫警報時間1
            dr("昇溫警報時間2") = recipe.昇溫警報時間2
            dr("昇溫警報時間3") = recipe.昇溫警報時間3
            dr("昇溫警報時間4") = recipe.昇溫警報時間4
            dr("昇溫警報時間5") = recipe.昇溫警報時間5
            dr("昇溫警報時間6") = recipe.昇溫警報時間6

            dr("恆溫時間1") = recipe.恆溫時間1
            dr("恆溫時間2") = recipe.恆溫時間2
            dr("恆溫時間3") = recipe.恆溫時間3
            dr("恆溫時間4") = recipe.恆溫時間4
            dr("恆溫時間5") = recipe.恆溫時間5
            dr("恆溫時間6") = recipe.恆溫時間6

            dr("恆溫警報時間1") = recipe.恆溫警報時間1
            dr("恆溫警報時間2") = recipe.恆溫警報時間2
            dr("恆溫警報時間3") = recipe.恆溫警報時間3
            dr("恆溫警報時間4") = recipe.恆溫警報時間4
            dr("恆溫警報時間5") = recipe.恆溫警報時間5
            dr("恆溫警報時間6") = recipe.恆溫警報時間6

            result.Rows.Add(dr)
        Next

        Console.WriteLine(result.Rows.Count)

        Return result


        '    If listBox_Select.Items.Count = 0 Then
        '        MessageBox.Show("No select.")
        '    Else
        '        gv_showData.DataSource = Query.ToList()

        '    End If

        'End If

    End Function


    Private Sub csvToDataTable(ByVal recipePath As String)


        If recipePath = "" Then
            MsgBox("No path.")
        Else
            dtRecipeLib = New DataTable
            '"D:\BokaiFiles\專案\欣興\UMTC_GOL-814DPXS\RecipeSample.csv"
            Dim srCSV As StreamReader = New StreamReader(recipePath)

            Dim line As String = srCSV.ReadLine()
            Dim strAry As String() = line.Split(",")
            'Dim dtCSV As DataTable = New DataTable()
            Dim row As DataRow

            For Each s As String In strAry
                dtRecipeLib.Columns.Add(New DataColumn(s))
            Next

            line = srCSV.ReadLine
            Do
                row = dtRecipeLib.NewRow()
                row.ItemArray = line.Split(",")
                dtRecipeLib.Rows.Add(row)
                line = srCSV.ReadLine
            Loop While Not line = String.Empty
        End If

    End Sub

    Public Function IndexCsvToDataTable(ByVal indexPath As String)
        '給流水號用的Function
        If indexPath = "" Then
            MsgBox("No path.")
        Else
            dtIndexRecipeLib = New DataTable
            '"D:\BokaiFiles\專案\欣興\UMTC_GOL-814DPXS\RecipeSample.csv"
            Dim srCSV As StreamReader = New StreamReader(indexPath)

            Dim line As String = srCSV.ReadLine()
            Dim strAry As String() = line.Split(",")
            'Dim dtCSV As DataTable = New DataTable()
            Dim row As DataRow

            For Each s As String In strAry
                dtIndexRecipeLib.Columns.Add(New DataColumn(s))
            Next

            line = srCSV.ReadLine

            If line <> Nothing Then
                '當跨日時, 新一天的CSV檔裡是只有表頭的, 所以line在讀取的時候會是Nothing造成錯誤
                Do
                    row = dtIndexRecipeLib.NewRow()
                    row.ItemArray = line.Split(",")
                    dtIndexRecipeLib.Rows.Add(row)
                    line = srCSV.ReadLine
                Loop While Not line = String.Empty
            Else

            End If

            '這裡要釋放掉開啟的檔案, 否則在後面建檔檢查寫入的時候會出錯
            srCSV.Close()
            srCSV.Dispose()
        End If

        Return dtIndexRecipeLib

        ''temp


    End Function

    '將Recipe.csv標頭加到listBox_Requirement
    Private Sub AddConditionToList(ByVal recipePath As String)

        If recipePath = "" Then
            MsgBox("No path.")
        Else
            RequirementList = New List(Of String)
            Dim sr As StreamReader = New StreamReader(recipePath)
            Dim Ary As Array = Split(sr.ReadLine(), ",")
            Dim qe As Integer

            For qe = 0 To Ary.Length - 1
                If Ary(qe) = "RecipeID" Then
                    Exit For
                End If
                RequirementList.Add(Ary(qe))
            Next
        End If


    End Sub


End Class

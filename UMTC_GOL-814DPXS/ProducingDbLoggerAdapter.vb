Imports System.Data.OleDb

Public Class ProducingDbLoggerAdapter

    Private myConnectionSB_ProducingDb As New OleDbConnectionStringBuilder _
       With {.Provider = "Microsoft.Jet.OLEDB.4.0"}
    '.DataSource = My.Application.Info.DirectoryPath & "\123.mdb"}
    Private myConnection As OleDbConnection
    Private myAdapter As OleDbDataAdapter
    Private myProducingDbDataTable As New DataTable
    Private myProducingDbDataView As DataView

#Region "Property"
    Public Property DataSource As String
        Set(value As String)
            myConnectionSB_ProducingDb.DataSource = value
        End Set
        Get
            Return myConnectionSB_ProducingDb.DataSource
        End Get
    End Property

    ReadOnly Property ProducingDbDataView As DataView
        Get
            Return myProducingDbDataView
        End Get
    End Property
#End Region

    Public Function Initial() As Boolean
        myConnection = New OleDbConnection(myConnectionSB_ProducingDb.ConnectionString)

        Dim cmdStr As String = String.Format("SELECT * FROM ProducingTable " &
                                             "WHERE [Checkin] > {0} ", Now.AddDays(-2).ToString("#yyyy/MM/dd#"))

        myAdapter = New OleDbDataAdapter(cmdStr, myConnection)
        Try
            myConnection.Open()

            Dim builder As OleDbCommandBuilder = New OleDbCommandBuilder(myAdapter)
            builder.QuotePrefix = "["
            builder.QuoteSuffix = "]"

            If myConnection.State = ConnectionState.Open Then
                'MoveToHistoryTable() 'Testing
                'RemoveData() 'Testing
                'Fill(myProducingDbDataTable) 'inital not fill
                myConnection.Close()
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try

    End Function

    Public Function ConnectionOpen() As Boolean
        myConnection.Open()
        If myConnection.State = ConnectionState.Open Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ConnectionClose() As Boolean
        myConnection.Close()
        If myConnection.State = ConnectionState.Closed Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Sub Fill(ByVal FillDataTable As DataTable)

        Dim cmdStr As String = String.Format("SELECT * FROM ProducingTable " &
                                             "WHERE ([Checkin] > {0}) ", Now.AddDays(-2).ToString("#yyyy/MM/dd#"))

        myAdapter.SelectCommand = New OleDbCommand(cmdStr, myConnection)
        myProducingDbDataTable.Clear()
        FillDataTable.Clear()
        myAdapter.Fill(FillDataTable)
        FillDataTable.AcceptChanges()
        myProducingDbDataTable = FillDataTable
        myProducingDbDataView = myProducingDbDataTable.AsDataView
    End Sub

    Public Sub Update(ByVal myDataTable As DataTable)
        Try
            'Dim cmdStr As String = String.Format("SELECT * " & _
            '                                     "FROM ProducingTable")

            'myAdapter.SelectCommand = New OleDbCommand(cmdStr, myConnection)
            ''myDataTable.Clear()
            myAdapter.Update(myDataTable)
        Catch ex As System.Runtime.InteropServices.InvalidComObjectException

        End Try

    End Sub

    Public Sub Update(ByVal dr As DataRow())
        Try
            myAdapter.Update(dr)
        Catch ex As System.Runtime.InteropServices.InvalidComObjectException

        End Try
    End Sub

    Private Sub MoveToHistoryTable()
        Dim cmdStr As String = String.Format("INSERT INTO [HistoryTable] " & _
                                             "SELECT * FROM ProducingTable " & _
                                             "WHERE [Checkin] < {0} ", Now.AddDays(-2).ToString("#yyyy/MM/dd#"))

        myAdapter.InsertCommand = New OleDbCommand(cmdStr, myConnection)
        myAdapter.InsertCommand.ExecuteNonQuery()
    End Sub

    Private Sub RemoveData()
        Dim cmdStr As String = String.Format("DELETE FROM ProducingTable " & _
                                             "WHERE [Checkin] < {0} ", Now.AddDays(-2).ToString("#yyyy/MM/dd#"))

        myAdapter.DeleteCommand = New OleDbCommand(cmdStr, myConnection)
        myAdapter.DeleteCommand.ExecuteNonQuery()
    End Sub
End Class

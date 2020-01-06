Imports System.Data.OleDb

Public Class DetailsDbLoggerAdapter

    Private myConnectionSB_DetailsDb As New OleDbConnectionStringBuilder _
       With {.Provider = "Microsoft.Jet.OLEDB.4.0"}
    '.DataSource = My.Application.Info.DirectoryPath & "\123.mdb"}
    Private myConnection As OleDbConnection
    Private myAdapter As OleDbDataAdapter
    Private myDetailsDbDataTable As New DataTable
    Private myDetailsDbDataView As DataView

#Region "Property"
    Public Property DataSource As String
        Set(value As String)
            myConnectionSB_DetailsDb.DataSource = value
        End Set
        Get
            Return myConnectionSB_DetailsDb.DataSource
        End Get
    End Property

    ReadOnly Property DetailsDbDataView As DataView
        Get
            Return myDetailsDbDataView
        End Get
    End Property
#End Region

    Public Function Initial() As Boolean
        myConnection = New OleDbConnection(myConnectionSB_DetailsDb.ConnectionString)

        Dim cmdStr As String = String.Format("SELECT * FROM DetailTable " &
                                             "WHERE [StartTime] > {0} ", Now.AddDays(-1).ToString("#yyyy/MM/dd#"))

        myAdapter = New OleDbDataAdapter(cmdStr, myConnection)
        Try
            myConnection.Open()

            Dim builder As OleDbCommandBuilder = New OleDbCommandBuilder(myAdapter)
            builder.QuotePrefix = "["
            builder.QuoteSuffix = "]"

            If myConnection.State = ConnectionState.Open Then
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

        Dim cmdStr As String = String.Format("SELECT * FROM DetailTable " &
                                             "WHERE [StartTime] > {0} ", Now.AddDays(-1).ToString("#yyyy/MM/dd#"))

        myAdapter.SelectCommand = New OleDbCommand(cmdStr, myConnection)
        myDetailsDbDataTable.Clear()
        FillDataTable.Clear()
        myAdapter.Fill(FillDataTable)
        FillDataTable.AcceptChanges()
        myDetailsDbDataTable = FillDataTable
        myDetailsDbDataView = myDetailsDbDataTable.AsDataView
    End Sub

    Public Sub Update(ByVal dr As DataRow())
        Try
            myAdapter.Update(dr)
        Catch ex As System.Runtime.InteropServices.InvalidComObjectException

        End Try
    End Sub

End Class

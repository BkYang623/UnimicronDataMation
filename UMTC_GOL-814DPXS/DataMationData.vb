Public Class DataMationData
    Private myDataMationData As DataTable

    Property DataMationData As DataTable
        Set(value As DataTable)
            myDataMationData = value
        End Set
        Get
            Return myDataMationData
        End Get
    End Property

End Class

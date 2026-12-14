Public Class ConnectionInfo

    Public Property ServerName As String
    Public Property ErpDatabaseName As String
    Public Property AiKnowledgeBaseName As String
    Public Property SqlUsername As String
    Public Property SqlPassword As String

    Public Function GetErpConnectionString() As String
        Return $"Server={ServerName};Database={ErpDatabaseName};User Id={SqlUsername};Password={SqlPassword};TrustServerCertificate=True;"
    End Function

    Public Function GetAiConnectionString() As String
        Return $"Server={ServerName};Database={AiKnowledgeBaseName};User Id={SqlUsername};Password={SqlPassword};TrustServerCertificate=True;Connect Timeout=10;"
    End Function

End Class

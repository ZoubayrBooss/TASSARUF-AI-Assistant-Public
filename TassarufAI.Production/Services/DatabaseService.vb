Imports Microsoft.Data.SqlClient

Public Class DatabaseService

    Private ReadOnly _connectionString As String

    Public Sub New(connectionString As String)
        _connectionString = connectionString
    End Sub

    Public Function GetConnection() As SqlConnection
        Dim conn As New SqlConnection(_connectionString)
        conn.Open()
        Return conn
    End Function

    Public Function TestConnection() As Boolean
        Try
            Using conn As New SqlConnection(_connectionString)
                conn.Open()
                Return True
            End Using
        Catch
            Return False
        End Try
    End Function

End Class
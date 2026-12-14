Imports Microsoft.Data.SqlClient
Public Class DatabaseService

        Private ReadOnly _connectionInfo As ConnectionInfo

        Public Sub New(connectionInfo As ConnectionInfo)
            If connectionInfo Is Nothing Then
                Throw New ArgumentNullException(NameOf(connectionInfo))
            End If
            _connectionInfo = connectionInfo
        End Sub

        Public Function GetErpConnection() As SqlConnection
            Dim conn As New SqlConnection(_connectionInfo.GetErpConnectionString())
            conn.Open()
            Return conn
        End Function

        Public Function GetAiConnection() As SqlConnection
            Dim conn As New SqlConnection(_connectionInfo.GetAiConnectionString())
            conn.Open()
            Return conn
        End Function

        Public Function TestErpConnection() As Boolean
            Try
                Using conn As New SqlConnection(_connectionInfo.GetErpConnectionString())
                    conn.Open()
                    Return True
                End Using
            Catch
                Return False
            End Try
        End Function

        Public Function TestAiConnection() As Boolean
            Try
                Using conn As New SqlConnection(_connectionInfo.GetAiConnectionString())
                    conn.Open()
                    Return True
                End Using
            Catch
                Return False
            End Try
        End Function

End Class
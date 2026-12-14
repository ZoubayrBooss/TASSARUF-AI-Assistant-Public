Imports System.Security.Cryptography
Imports System.Text
Imports MiniTassaruf.Data
Imports MiniTassaruf.Core.Models
Imports Microsoft.Data.SqlClient
Namespace Services
    ''' <summary>
    ''' Handles user authentication against the Users table.
    ''' </summary>
    Public Class AuthenticationService

        Private ReadOnly _databaseService As DatabaseService

        Public Sub New(databaseService As DatabaseService)
            _databaseService = databaseService
        End Sub

        ''' <summary>
        ''' Validates username and password.
        ''' Returns UserInfo if successful, Nothing if failed.
        ''' </summary>
        Public Function Login(username As String, password As String) As UserInfo
            If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
                Return Nothing
            End If

            Dim passwordHash As String = ComputeHash(password)

            Try
                Using conn = _databaseService.GetErpConnection()
                    Using cmd = conn.CreateCommand()
                        cmd.CommandText = "SELECT Id, Username, FullName, IsActive FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash"
                        cmd.Parameters.AddWithValue("@Username", username.Trim())
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash)

                        Using reader = cmd.ExecuteReader()
                            If reader.Read() Then
                                Dim isActive As Boolean = Convert.ToBoolean(reader("IsActive"))

                                If Not isActive Then
                                    Return Nothing ' Account is disabled
                                End If

                                Return New UserInfo With {
                                    .Id = Convert.ToInt32(reader("Id")),
                                    .username = reader("Username").ToString(),
                                    .FullName = reader("FullName").ToString(),
                                    .isActive = isActive
                                }
                            End If
                        End Using
                    End Using
                End Using
            Catch
                ' Logging would go here in production
                Return Nothing
            End Try

            Return Nothing
        End Function

        ''' <summary>
        ''' Computes SHA256 hash of a string.
        ''' Matches the hash format used in the seed data.
        ''' </summary>
        Private Function ComputeHash(input As String) As String
            Using sha256 As SHA256 = SHA256.Create()
                Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(input))
                Dim builder As New StringBuilder()
                For Each b As Byte In bytes
                    builder.Append(b.ToString("x2"))
                Next
                Return builder.ToString()
            End Using
        End Function

    End Class
End Namespace
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports Newtonsoft.Json

Public Class ConfigService

    Private ReadOnly _configFileName As String = "TassarufAI.Production.config.json"

    ''' <summary>
    ''' Loads config from a specific folder (used by ConfigTool when browsing).
    ''' </summary>
    Public Function LoadFromFolder(folderPath As String) As AppConfig
        Dim filePath As String = Path.Combine(folderPath, _configFileName)
        If Not File.Exists(filePath) Then Return Nothing

        Try
            Dim json As String = File.ReadAllText(filePath)
            Dim config = JsonConvert.DeserializeObject(Of AppConfig)(json)
            If config IsNot Nothing Then
                config.SqlPassword = Decrypt(config.SqlPassword)
            End If
            Return config
        Catch
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' Saves config to a specific folder (used by ConfigTool).
    ''' </summary>
    Public Sub SaveToFolder(config As AppConfig, folderPath As String)
        If Not Directory.Exists(folderPath) Then
            Directory.CreateDirectory(folderPath)
        End If

        Dim encryptedConfig As New AppConfig With {
            .ServerName = config.ServerName,
            .DatabaseName = config.DatabaseName,
            .SqlUsername = config.SqlUsername,
            .SqlPassword = Encrypt(config.SqlPassword),
            .OllamaUrl = config.OllamaUrl,
            .ExecutablePath = config.ExecutablePath
        }

        Dim filePath As String = Path.Combine(folderPath, _configFileName)
        Dim json As String = JsonConvert.SerializeObject(encryptedConfig, Formatting.Indented)
        File.WriteAllText(filePath, json)
    End Sub

    ''' <summary>
    ''' Loads config from the exe's own folder (used by Production).
    ''' </summary>
    Public Function LoadFromAppFolder() As AppConfig
        Return LoadFromFolder(AppDomain.CurrentDomain.BaseDirectory)
    End Function

    Public Function TestConnection(config As AppConfig, ByRef errorMessage As String) As Boolean
        Try
            Dim connStr As String = $"Server={config.ServerName};Database={config.DatabaseName};" &
                                    $"User Id={config.SqlUsername};Password={config.SqlPassword};" &
                                    $"TrustServerCertificate=True;Connect Timeout=5;"
            Using conn As New Microsoft.Data.SqlClient.SqlConnection(connStr)
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Function TestOllama(url As String, ByRef errorMessage As String) As Boolean
        Try
            Using client As New Net.Http.HttpClient()
                client.Timeout = TimeSpan.FromSeconds(5)
                Dim response = client.GetAsync(url.TrimEnd("/"c) & "/api/tags").Result
                If response.IsSuccessStatusCode Then
                    Return True
                Else
                    errorMessage = "HTTP " & response.StatusCode.ToString()
                    Return False
                End If
            End Using
        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try
    End Function

    Private Function Encrypt(plainText As String) As String
        Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(plainText)
        Dim encryptedBytes As Byte() = ProtectedData.Protect(plainBytes, Nothing, DataProtectionScope.LocalMachine)
        Return Convert.ToBase64String(encryptedBytes)
    End Function

    Private Function Decrypt(encryptedText As String) As String
        Dim encryptedBytes As Byte() = Convert.FromBase64String(encryptedText)
        Dim plainBytes As Byte() = ProtectedData.Unprotect(encryptedBytes, Nothing, DataProtectionScope.LocalMachine)
        Return Encoding.UTF8.GetString(plainBytes)
    End Function

End Class
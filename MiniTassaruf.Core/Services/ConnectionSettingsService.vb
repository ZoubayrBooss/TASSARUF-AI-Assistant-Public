Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Xml.Linq
Imports MiniTassaruf.Data
Imports Microsoft.Data.SqlClient
Namespace Services
    ''' <summary>
    ''' Persists connection settings to an encrypted XML file.
    ''' Allows users to skip the connection config screen on subsequent launches.
    ''' </summary>
    Public Class ConnectionSettingsService

        Private ReadOnly _settingsFolder As String
        Private ReadOnly _settingsFile As String

        Public Sub New()
            ' Store in %AppData%\MiniTassaruf\
            _settingsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MiniTassaruf")
            _settingsFile = Path.Combine(_settingsFolder, "connection.config")
        End Sub

        ''' <summary>
        ''' Saves connection settings to an encrypted XML file.
        ''' </summary>
        Public Sub Save(connectionInfo As ConnectionInfo)
            EnsureFolderExists()

            Dim doc As New XDocument(
                New XElement("ConnectionSettings",
                    New XElement("ServerName", connectionInfo.ServerName),
                    New XElement("ErpDatabaseName", connectionInfo.ErpDatabaseName),
                    New XElement("AiKnowledgeBaseName", connectionInfo.AiKnowledgeBaseName),
                    New XElement("SqlUsername", connectionInfo.SqlUsername),
                    New XElement("SqlPassword", Encrypt(connectionInfo.SqlPassword))
                )
            )

            doc.Save(_settingsFile)
        End Sub

        ''' <summary>
        ''' Loads saved connection settings.
        ''' Returns Nothing if file doesn't exist.
        ''' </summary>
        Public Function Load() As ConnectionInfo
            If Not File.Exists(_settingsFile) Then
                Return Nothing
            End If

            Try
                Dim doc As XDocument = XDocument.Load(_settingsFile)
                Dim root As XElement = doc.Element("ConnectionSettings")

                Return New ConnectionInfo With {
                    .ServerName = root.Element("ServerName").Value,
                    .ErpDatabaseName = root.Element("ErpDatabaseName").Value,
                    .AiKnowledgeBaseName = root.Element("AiKnowledgeBaseName").Value,
                    .SqlUsername = root.Element("SqlUsername").Value,
                    .SqlPassword = Decrypt(root.Element("SqlPassword").Value)
                }
            Catch
                ' If file is corrupt or can't decrypt, return Nothing
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Deletes saved settings (used for "forget settings" scenario).
        ''' </summary>
        Public Sub Delete()
            If File.Exists(_settingsFile) Then
                File.Delete(_settingsFile)
            End If
        End Sub

        ''' <summary>
        ''' Checks if saved settings exist.
        ''' </summary>
        Public Function HasSavedSettings() As Boolean
            Return File.Exists(_settingsFile)
        End Function

        ' ---- Private helpers ----

        Private Sub EnsureFolderExists()
            If Not Directory.Exists(_settingsFolder) Then
                Directory.CreateDirectory(_settingsFolder)
            End If
        End Sub

        ''' <summary>
        ''' Encrypts a string using DPAPI (tied to current user account).
        ''' </summary>
        Private Function Encrypt(plainText As String) As String
            Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(plainText)
            Dim encryptedBytes As Byte() = ProtectedData.Protect(plainBytes, Nothing, DataProtectionScope.CurrentUser)
            Return Convert.ToBase64String(encryptedBytes)
        End Function

        ''' <summary>
        ''' Decrypts a DPAPI-encrypted string.
        ''' </summary>
        Private Function Decrypt(encryptedText As String) As String
            Dim encryptedBytes As Byte() = Convert.FromBase64String(encryptedText)
            Dim plainBytes As Byte() = ProtectedData.Unprotect(encryptedBytes, Nothing, DataProtectionScope.CurrentUser)
            Return Encoding.UTF8.GetString(plainBytes)
        End Function

    End Class
End Namespace
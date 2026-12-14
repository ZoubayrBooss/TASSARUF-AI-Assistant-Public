Imports System.IO
Imports System.Windows
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Data
Imports Newtonsoft.Json

Class App
    Inherits Application

    Public Shared Property IsDarkTheme As Boolean = False

    Public Shared Sub ToggleTheme()
        If IsDarkTheme Then
            ChangeTheme("Light")
        Else
            ChangeTheme("Dark")
        End If
    End Sub

    Public Shared Sub ChangeTheme(themeName As String)
        Try
            Dim themePath As String = "Themes/" & themeName & ".xaml"
            Dim dict As New ResourceDictionary()
            dict.Source = New Uri(themePath, UriKind.Relative)

            Application.Current.Resources.MergedDictionaries.Clear()
            Application.Current.Resources.MergedDictionaries.Add(dict)

            IsDarkTheme = (themeName = "Dark")
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("ChangeTheme error: " & ex.Message)
        End Try
    End Sub

    Protected Overrides Sub OnStartup(e As StartupEventArgs)
        MyBase.OnStartup(e)

        If e.Args.Length > 0 Then
            Dim tempFile As String = e.Args(0)
            If File.Exists(tempFile) Then
                Try
                    Dim json As String = File.ReadAllText(tempFile)
                    Dim info = JsonConvert.DeserializeObject(Of AiSessionInfo)(json)

                    SessionContext.Instance = New SessionContext With {
                        .ConnectionInfo = New ConnectionInfo With {
                            .ServerName = info.ServerName,
                            .ErpDatabaseName = info.ErpDatabase,
                            .AiKnowledgeBaseName = info.AiDatabase,
                            .SqlUsername = info.SqlUsername,
                            .SqlPassword = info.SqlPassword
                        },
                        .CurrentUser = New UserInfo With {.FullName = info.UserName}
                    }
                    File.Delete(tempFile)
                Catch
                End Try
            End If
        End If

        ChangeTheme("Light")

        Dim mainWindow As New MainWindow()
        mainWindow.Show()
    End Sub

    Private Class AiSessionInfo
        Public Property ServerName As String
        Public Property ErpDatabase As String
        Public Property AiDatabase As String
        Public Property SqlUsername As String
        Public Property SqlPassword As String
        Public Property UserName As String
    End Class

End Class
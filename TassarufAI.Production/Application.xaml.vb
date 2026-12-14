Imports System.IO
Imports System.Windows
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

            System.Windows.Application.Current.Resources.MergedDictionaries.Clear()
            System.Windows.Application.Current.Resources.MergedDictionaries.Add(dict)

            IsDarkTheme = (themeName = "Dark")
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("ChangeTheme error: " & ex.Message)
        End Try
    End Sub

    Protected Overrides Sub OnStartup(e As StartupEventArgs)
        MyBase.OnStartup(e)

        ' Load config
        Dim configService As New ConfigService()
        AppSettings.Config = configService.LoadFromAppFolder()

        If AppSettings.Config Is Nothing Then
            MessageBox.Show("Configuration not found. Please run TassarufAI.ConfigTool first.",
                                "Configuration Missing", MessageBoxButton.OK, MessageBoxImage.Error)
            Shutdown()
            Return
        End If

        ' Load default theme
        ChangeTheme("Light")

        ' Show main window
        Dim mainWindow As New MainWindow()
        mainWindow.Show()
    End Sub
End Class
Imports System.Windows.Forms
Imports MiniTassaruf.Core.Services
Imports MiniTassaruf.Data
Imports MiniTassaruf.Core.Models
Imports Microsoft.Data.SqlClient
Module Program

    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim settingsService As New ConnectionSettingsService()
        Dim connectionInfo As ConnectionInfo = Nothing

        ' ---- Step 1: Connection Config ----
        If settingsService.HasSavedSettings() Then
            Dim saved As ConnectionInfo = settingsService.Load()
            If saved IsNot Nothing Then
                Dim dbService As New DatabaseService(saved)
                If dbService.TestErpConnection() Then
                    connectionInfo = saved
                End If
            End If
        End If

        If connectionInfo Is Nothing Then
            Using configForm As New ConnectionConfigForm()
                If configForm.ShowDialog() <> DialogResult.OK Then
                    Return ' Exit
                End If
                connectionInfo = configForm.ConnectionInfo
            End Using
        End If

        ' ---- Step 2: Login ----
        Dim dbService2 As New DatabaseService(connectionInfo)
        Dim session As SessionContext = Nothing

        Using loginForm As New LoginForm(dbService2, connectionInfo)
            If loginForm.ShowDialog() <> DialogResult.OK Then
                Return ' Exit
            End If
            session = loginForm.SessionContext
        End Using

        ' ---- Step 3: Launch Main Form (NOT as dialog) ----
        Application.Run(New MainDashboard(session))
    End Sub

End Module
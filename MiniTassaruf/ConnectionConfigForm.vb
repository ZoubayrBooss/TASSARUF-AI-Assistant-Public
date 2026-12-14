Imports System.Drawing
Imports System.Windows.Forms
Imports MiniTassaruf.Core.Services
Imports MiniTassaruf.Data

Public Class ConnectionConfigForm
    Inherits Form

    Private WithEvents txtServerName As TextBox
    Private WithEvents txtErpDatabase As TextBox
    Private WithEvents txtAiDatabase As TextBox
    Private WithEvents txtSqlUsername As TextBox
    Private WithEvents txtSqlPassword As TextBox
    Private WithEvents chkRemember As CheckBox
    Private WithEvents btnTestConnection As Button
    Private WithEvents btnSave As Button
    Private WithEvents btnCancel As Button

    Private ReadOnly _settingsService As ConnectionSettingsService
    Public Property ConnectionInfo As ConnectionInfo

    Public Sub New()
        InitializeForm()
        _settingsService = New ConnectionSettingsService()
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Database Connection Setup"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ClientSize = New Size(440, 310)
        Me.Font = New Font("Segoe UI", 9)

        Dim y As Integer = 20
        Dim labelWidth As Integer = 130
        Dim fieldWidth As Integer = 250
        Dim fieldX As Integer = 160
        Dim spacing As Integer = 30

        AddLabel("Server Name:", 20, y, labelWidth)
        txtServerName = AddTextBox(fieldX, y + 5, fieldWidth, ".\SQLEXPRESS")
        y += spacing

        AddLabel("ERP Database:", 20, y, labelWidth)
        txtErpDatabase = AddTextBox(fieldX, y + 5, fieldWidth, "MiniTassarufDB")
        y += spacing

        AddLabel("AI Knowledge Base:", 20, y, labelWidth)
        txtAiDatabase = AddTextBox(fieldX, y + 5, fieldWidth, "TASSARUF_AI_KB_TIJARI")
        y += spacing

        AddLabel("SQL Username:", 20, y, labelWidth)
        txtSqlUsername = AddTextBox(fieldX, y + 5, fieldWidth, "tassaruf")
        y += spacing

        AddLabel("SQL Password:", 20, y, labelWidth)
        txtSqlPassword = AddTextBox(fieldX, y + 5, fieldWidth, "")
        txtSqlPassword.PasswordChar = "*"c
        y += spacing + 10

        Dim sep As New Label()
        sep.BorderStyle = BorderStyle.Fixed3D
        sep.SetBounds(20, y, 380, 2)
        Me.Controls.Add(sep)
        y += 20

        chkRemember = New CheckBox()
        chkRemember.Text = "&Remember these settings"
        chkRemember.SetBounds(20, y, 200, 24)
        Me.Controls.Add(chkRemember)
        y += 40

        Dim btnY As Integer = y
        Dim btnWidth As Integer = 110

        btnTestConnection = New Button()
        btnTestConnection.Text = "&Test Connection"
        btnTestConnection.SetBounds(20, btnY, btnWidth, 28)
        Me.Controls.Add(btnTestConnection)

        btnSave = New Button()
        btnSave.Text = "&Save && Login"
        btnSave.SetBounds(145, btnY, btnWidth, 28)
        Me.Controls.Add(btnSave)

        btnCancel = New Button()
        btnCancel.Text = "&Cancel"
        btnCancel.SetBounds(270, btnY, btnWidth, 28)
        btnCancel.DialogResult = DialogResult.Cancel
        Me.Controls.Add(btnCancel)

        Me.AcceptButton = btnSave
        Me.CancelButton = btnCancel
    End Sub

    Private Sub AddLabel(text As String, x As Integer, y As Integer, width As Integer)
        Dim lbl As New Label()
        lbl.Text = text
        lbl.SetBounds(x, y, width, 30)
        lbl.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lbl)
    End Sub

    Private Function AddTextBox(x As Integer, y As Integer, width As Integer, defaultText As String) As TextBox
        Dim tb As New TextBox()
        tb.SetBounds(x, y, width, 24)
        tb.Text = defaultText
        tb.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(tb)
        Return tb
    End Function

    Private Sub ConnectionConfigForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim saved As ConnectionInfo = _settingsService.Load()

        If saved IsNot Nothing Then
            txtServerName.Text = saved.ServerName
            txtErpDatabase.Text = saved.ErpDatabaseName
            txtAiDatabase.Text = saved.AiKnowledgeBaseName
            txtSqlUsername.Text = saved.SqlUsername
            txtSqlPassword.Text = saved.SqlPassword
            chkRemember.Checked = True
        End If
    End Sub

    Private Sub btnTestConnection_Click(sender As Object, e As EventArgs) Handles btnTestConnection.Click
        Dim info As ConnectionInfo = BuildConnectionInfo()
        If info Is Nothing Then Return

        Try
            Dim conn As New Microsoft.Data.SqlClient.SqlConnection(info.GetErpConnectionString())
            conn.Open()
            conn.Close()
            MessageBox.Show("Connection successful!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.GetType().FullName & Environment.NewLine & ex.Message,
                        "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim info As ConnectionInfo = BuildConnectionInfo()
        If info Is Nothing Then Return

        Dim dbService As New DatabaseService(info)

        If Not dbService.TestErpConnection() Then
            MessageBox.Show("Cannot connect to the ERP database. Please verify your settings.",
                            "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If chkRemember.Checked Then
            _settingsService.Save(info)
        Else
            _settingsService.Delete()
        End If

        ConnectionInfo = info
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Function BuildConnectionInfo() As ConnectionInfo
        If String.IsNullOrWhiteSpace(txtServerName.Text) Then
            MessageBox.Show("Server name is required.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtServerName.Focus()
            Return Nothing
        End If

        If String.IsNullOrWhiteSpace(txtErpDatabase.Text) Then
            MessageBox.Show("ERP database name is required.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtErpDatabase.Focus()
            Return Nothing
        End If

        If String.IsNullOrWhiteSpace(txtSqlUsername.Text) Then
            MessageBox.Show("SQL username is required.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSqlUsername.Focus()
            Return Nothing
        End If

        Return New ConnectionInfo With {
            .ServerName = txtServerName.Text.Trim(),
            .ErpDatabaseName = txtErpDatabase.Text.Trim(),
            .AiKnowledgeBaseName = txtAiDatabase.Text.Trim(),
            .SqlUsername = txtSqlUsername.Text.Trim(),
            .SqlPassword = txtSqlPassword.Text
        }
    End Function

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'ConnectionConfigForm
        '
        Me.ClientSize = New System.Drawing.Size(282, 253)
        Me.Name = "ConnectionConfigForm"
        Me.ResumeLayout(False)

    End Sub

    Private Sub ConnectionConfigForm_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
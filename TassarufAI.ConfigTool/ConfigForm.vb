Imports System.Drawing
Imports System.Windows.Forms

Public Class ConfigForm

    Private WithEvents txtServer As TextBox
    Private WithEvents txtDatabase As TextBox
    Private WithEvents txtUsername As TextBox
    Private WithEvents txtPassword As TextBox
    Private WithEvents txtOllama As TextBox
    Private WithEvents txtExePath As TextBox
    Private WithEvents btnBrowse As Button
    Private WithEvents btnTestSql As Button
    Private WithEvents btnTestOllama As Button
    Private WithEvents btnSave As Button
    Private WithEvents btnCancel As Button
    Private WithEvents txtTargetFolder As TextBox
    Private lblStatus As Label

    Private ReadOnly _configService As New ConfigService()

    Public Sub New()
        InitializeForm()
        LoadExistingConfig()
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Tassaruf AI — Configuration"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ClientSize = New Size(560, 460)
        Me.Font = New Font("Segoe UI", 9)

        Dim y As Integer = 20
        Dim labelWidth As Integer = 130
        Dim fieldWidth As Integer = 380
        Dim fieldX As Integer = 150
        Dim spacing As Integer = 34

        AddLabel("Server Name:", 20, y, labelWidth)
        txtServer = AddTextBox(fieldX, y, fieldWidth, ".\SQLEXPRESS")
        y += spacing

        AddLabel("Database:", 20, y, labelWidth)
        txtDatabase = AddTextBox(fieldX, y, fieldWidth, "TASSARUF_AI_KB_TIJARI")
        y += spacing

        AddLabel("SQL Username:", 20, y, labelWidth)
        txtUsername = AddTextBox(fieldX, y, fieldWidth, "")
        y += spacing

        AddLabel("SQL Password:", 20, y, labelWidth)
        txtPassword = AddTextBox(fieldX, y, fieldWidth, "")
        txtPassword.PasswordChar = "*"c
        y += spacing

        AddLabel("Ollama URL:", 20, y, labelWidth)
        txtOllama = AddTextBox(fieldX, y, fieldWidth, "http://localhost:11434")
        y += spacing

        AddLabel("AI Executable:", 20, y, labelWidth)
        txtExePath = AddTextBox(fieldX, y, fieldWidth - 90, "")
        btnBrowse = New Button()
        btnBrowse.Text = "Browse..."
        btnBrowse.SetBounds(fieldX + fieldWidth - 80, y - 1, 80, 25)
        Me.Controls.Add(btnBrowse)
        y += spacing + 10

        ' Target folder for production exe
        AddLabel("AI Folder:", 20, y, labelWidth)
        txtTargetFolder = AddTextBox(fieldX, y, fieldWidth - 90, "")
        Dim btnBrowseFolder As New Button()
        btnBrowseFolder.Text = "Browse..."
        btnBrowseFolder.SetBounds(fieldX + fieldWidth - 80, y - 1, 80, 25)
        AddHandler btnBrowseFolder.Click, AddressOf btnBrowseFolder_Click
        Me.Controls.Add(btnBrowseFolder)
        y += spacing



        ' Test buttons
        btnTestSql = New Button()
        btnTestSql.Text = "Test SQL"
        btnTestSql.SetBounds(fieldX, y, 100, 30)
        Me.Controls.Add(btnTestSql)

        btnTestOllama = New Button()
        btnTestOllama.Text = "Test Ollama"
        btnTestOllama.SetBounds(fieldX + 110, y, 100, 30)
        Me.Controls.Add(btnTestOllama)
        y += 50

        ' Status label
        lblStatus = New Label()
        lblStatus.SetBounds(20, y, fieldWidth + fieldX - 20, 40)
        lblStatus.ForeColor = Color.Gray
        lblStatus.Text = "Ready."
        Me.Controls.Add(lblStatus)
        y += 45

        ' Save/Cancel buttons
        btnSave = New Button()
        btnSave.Text = "&Save Configuration"
        btnSave.SetBounds(fieldX + 100, y, 140, 30)
        Me.Controls.Add(btnSave)

        btnCancel = New Button()
        btnCancel.Text = "&Cancel"
        btnCancel.SetBounds(fieldX + 250, y, 80, 30)
        Me.Controls.Add(btnCancel)

        Me.AcceptButton = btnSave
        Me.CancelButton = btnCancel
    End Sub
    Private Sub btnBrowseFolder_Click(sender As Object, e As EventArgs)
        Using dlg As New FolderBrowserDialog()
            dlg.Description = "Select the folder containing TassarufAI.Production.exe"
            If dlg.ShowDialog() = DialogResult.OK Then
                txtTargetFolder.Text = dlg.SelectedPath
            End If
        End Using
    End Sub
    Private Sub AddLabel(text As String, x As Integer, y As Integer, width As Integer)
        Dim lbl As New Label()
        lbl.Text = text
        lbl.SetBounds(x, y + 3, width, 22)
        lbl.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lbl)
    End Sub

    Private Function AddTextBox(x As Integer, y As Integer, width As Integer, defaultText As String) As TextBox
        Dim tb As New TextBox()
        tb.SetBounds(x, y, width, 25)
        tb.Text = defaultText
        Me.Controls.Add(tb)
        Return tb
    End Function

    Private Sub LoadExistingConfig()

    End Sub

    Private Function BuildConfigFromForm() As AppConfig
        Return New AppConfig With {
            .ServerName = txtServer.Text.Trim(),
            .DatabaseName = txtDatabase.Text.Trim(),
            .SqlUsername = txtUsername.Text.Trim(),
            .SqlPassword = txtPassword.Text,
            .OllamaUrl = txtOllama.Text.Trim(),
            .ExecutablePath = txtExePath.Text.Trim()
        }
    End Function

    Private Function ValidateForm() As Boolean
        If String.IsNullOrWhiteSpace(txtServer.Text) Then
            MessageBox.Show("Server name is required.", "Validation")
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtDatabase.Text) Then
            MessageBox.Show("Database name is required.", "Validation")
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("SQL username is required.", "Validation")
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtOllama.Text) Then
            MessageBox.Show("Ollama URL is required.", "Validation")
            Return False
        End If
        Return True
    End Function

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using dlg As New OpenFileDialog()
            dlg.Filter = "Executable files (*.exe)|*.exe|All files (*.*)|*.*"
            dlg.Title = "Select TassarufAI.exe"
            If dlg.ShowDialog() = DialogResult.OK Then
                txtExePath.Text = dlg.FileName
            End If
        End Using
    End Sub

    Private Sub btnTestSql_Click(sender As Object, e As EventArgs) Handles btnTestSql.Click
        If Not ValidateForm() Then Return

        Dim config = BuildConfigFromForm()
        Dim errorMsg As String = ""
        lblStatus.Text = "Testing SQL connection..."
        lblStatus.ForeColor = Color.Gray
        Application.DoEvents()

        If _configService.TestConnection(config, errorMsg) Then
            lblStatus.Text = "✓ SQL connection successful."
            lblStatus.ForeColor = Color.Green
        Else
            lblStatus.Text = "✗ SQL failed: " & errorMsg
            lblStatus.ForeColor = Color.Red
        End If
    End Sub

    Private Sub btnTestOllama_Click(sender As Object, e As EventArgs) Handles btnTestOllama.Click
        If String.IsNullOrWhiteSpace(txtOllama.Text) Then
            MessageBox.Show("Please enter Ollama URL.", "Validation")
            Return
        End If

        Dim errorMsg As String = ""
        lblStatus.Text = "Testing Ollama..."
        lblStatus.ForeColor = Color.Gray
        Application.DoEvents()

        If _configService.TestOllama(txtOllama.Text.Trim(), errorMsg) Then
            lblStatus.Text = "✓ Ollama reachable."
            lblStatus.ForeColor = Color.Green
        Else
            lblStatus.Text = "✗ Ollama failed: " & errorMsg
            lblStatus.ForeColor = Color.Red
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateForm() Then Return

        If String.IsNullOrWhiteSpace(txtTargetFolder.Text) Then
            MessageBox.Show("Please select the folder where TassarufAI.Production.exe is located.", "Validation")
            Return
        End If

        If Not IO.File.Exists(IO.Path.Combine(txtTargetFolder.Text, "TassarufAI.Production.exe")) Then
            MessageBox.Show("TassarufAI.Production.exe not found in the selected folder.", "Validation")
            Return
        End If

        Try
            Dim config = BuildConfigFromForm()
            _configService.SaveToFolder(config, txtTargetFolder.Text)

            MessageBox.Show("Configuration saved to:" & Environment.NewLine &
                        IO.Path.Combine(txtTargetFolder.Text, "TassarufAI.Production.config.json"),
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error saving configuration: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
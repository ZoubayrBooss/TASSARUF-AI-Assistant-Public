Imports System
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports Newtonsoft.Json
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Data
' Simple DTO to pass session info to the AI app

Public Class MainDashboard
    Inherits Form

    Private WithEvents menuStrip As MenuStrip
    Private WithEvents statusStrip As StatusStrip
    Private statusUser As ToolStripStatusLabel
    Private statusDb As ToolStripStatusLabel
    Private statusConnection As ToolStripStatusLabel

    Private ReadOnly _session As SessionContext
    Private ReadOnly _mainPanel As Panel

    Public Sub New(session As SessionContext)
        _session = session
        _mainPanel = New Panel()
        InitializeForm()
        UpdateStatusBar()
    End Sub

    Private Class AiSessionInfo
        Public Property ServerName As String
        Public Property ErpDatabase As String
        Public Property AiDatabase As String
        Public Property SqlUsername As String
        Public Property SqlPassword As String
        Public Property UserName As String
    End Class

    Private Sub InitializeForm()
        Me.Text = "MiniTassaruf - ERP"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.WindowState = FormWindowState.Maximized
        Me.Font = New Font("Segoe UI", 9)
        Me.IsMdiContainer = True

        ' ========== MENU STRIP ==========
        menuStrip = New MenuStrip()

        ' --- File Menu ---
        Dim fileMenu As New ToolStripMenuItem("&File")
        fileMenu.DropDownItems.Add("&Logout", Nothing, AddressOf Logout_Click)
        fileMenu.DropDownItems.Add("-") ' Separator
        fileMenu.DropDownItems.Add("E&xit", Nothing, AddressOf Exit_Click)

        ' --- Master Data Menu ---
        Dim masterMenu As New ToolStripMenuItem("&Master Data")
        masterMenu.DropDownItems.Add("&Customers", Nothing, AddressOf Customers_Click)
        masterMenu.DropDownItems.Add("&Suppliers", Nothing, AddressOf Suppliers_Click)
        masterMenu.DropDownItems.Add("&Products", Nothing, AddressOf Products_Click)

        ' --- Transactions Menu ---
        Dim transMenu As New ToolStripMenuItem("&Transactions")
        transMenu.DropDownItems.Add("&Invoices", Nothing, AddressOf Invoices_Click)

        ' --- Reports Menu ---
        Dim reportsMenu As New ToolStripMenuItem("&Reports")
        reportsMenu.DropDownItems.Add("&Simple Reports", Nothing, AddressOf Reports_Click)

        ' --- Settings Menu ---
        Dim settingsMenu As New ToolStripMenuItem("&Settings")
        settingsMenu.DropDownItems.Add("&Configuration", Nothing, AddressOf Settings_Click)

        ' --- Help Menu ---
        Dim helpMenu As New ToolStripMenuItem("&Help")
        helpMenu.DropDownItems.Add("&About", Nothing, AddressOf About_Click)

        ' --- AI Menu ---
        Dim aiMenu As New ToolStripMenuItem("&AI Assistant")
        aiMenu.DropDownItems.Add("&Open Assistant", Nothing, AddressOf AIAssistant_Click)

        menuStrip.Items.Add(aiMenu)
        menuStrip.Items.Add(fileMenu)
        menuStrip.Items.Add(masterMenu)
        menuStrip.Items.Add(transMenu)
        menuStrip.Items.Add(reportsMenu)
        menuStrip.Items.Add(settingsMenu)
        menuStrip.Items.Add(helpMenu)

        Me.MainMenuStrip = menuStrip
        Me.Controls.Add(menuStrip)

        ' ========== MAIN PANEL ==========
        _mainPanel.Dock = DockStyle.Fill
        _mainPanel.BackColor = Color.WhiteSmoke
        Me.Controls.Add(_mainPanel)

        ' ========== STATUS STRIP ==========
        statusStrip = New StatusStrip()

        statusUser = New ToolStripStatusLabel("User: --")
        statusUser.Padding = New Padding(10, 0, 20, 0)

        statusDb = New ToolStripStatusLabel("DB: --")
        statusDb.Padding = New Padding(0, 0, 20, 0)

        statusConnection = New ToolStripStatusLabel("● Disconnected")
        statusConnection.Padding = New Padding(0, 0, 10, 0)

        statusStrip.Items.Add(statusUser)
        statusStrip.Items.Add(statusDb)
        statusStrip.Items.Add(statusConnection)

        Me.Controls.Add(statusStrip)
    End Sub

    Private Sub UpdateStatusBar()
        statusUser.Text = $"User: {_session.CurrentUser.FullName}"
        statusDb.Text = $"DB: {_session.ConnectionInfo.ErpDatabaseName}"

        ' Test connection and show status
        Try
            Dim dbService As New DatabaseService(_session.ConnectionInfo)
            If dbService.TestErpConnection() Then
                statusConnection.Text = "● Connected"
                statusConnection.ForeColor = Color.Green
            Else
                statusConnection.Text = "● Disconnected"
                statusConnection.ForeColor = Color.Red
            End If
        Catch
            statusConnection.Text = "● Disconnected"
            statusConnection.ForeColor = Color.Red
        End Try
    End Sub

    ' ========== MENU CLICK HANDLERS ==========
    Private Sub AIAssistant_Click(sender As Object, e As EventArgs)
        Try
            ' Create session info
            Dim sessionInfo As New AiSessionInfo With {
            .ServerName = _session.ConnectionInfo.ServerName,
            .ErpDatabase = _session.ConnectionInfo.ErpDatabaseName,
            .AiDatabase = _session.ConnectionInfo.AiKnowledgeBaseName,
            .SqlUsername = _session.ConnectionInfo.SqlUsername,
            .SqlPassword = _session.ConnectionInfo.SqlPassword,
            .UserName = _session.CurrentUser.FullName
        }

            ' Write to a temp file
            Dim tempPath As String = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "tassaruf_ai_session.json")
            Dim json As String = Newtonsoft.Json.JsonConvert.SerializeObject(sessionInfo)
            System.IO.File.WriteAllText(tempPath, json)

            ' Locate the AI app (see FindAiExePath for the search order)
            Dim aiExePath As String = FindAiExePath()

            If aiExePath Is Nothing Then
                MessageBox.Show("AI application not found. Build the TassarufAI project, or set the " &
                                "TASSARUF_AI_EXE environment variable to the full path of TassarufAI.exe.", "Error")
                Return
            End If

            ' Launch with the temp file as argument
            Dim startInfo As New ProcessStartInfo()
            startInfo.FileName = aiExePath
            startInfo.Arguments = """" & tempPath & """"
            startInfo.UseShellExecute = True
            System.Diagnostics.Process.Start(startInfo)

        Catch ex As Exception
            MessageBox.Show("Error launching AI Assistant: " & ex.Message, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Finds TassarufAI.exe. Search order:
    '''   1. TASSARUF_AI_EXE environment variable (full path)
    '''   2. Next to this application (deployed side by side)
    '''   3. The sibling TassarufAI project's build output (development layout)
    ''' Returns Nothing if it can't be found.
    ''' </summary>
    Private Function FindAiExePath() As String
        Dim candidates As New List(Of String)()

        Dim fromEnv As String = Environment.GetEnvironmentVariable("TASSARUF_AI_EXE")
        If Not String.IsNullOrWhiteSpace(fromEnv) Then candidates.Add(fromEnv)

        Dim baseDir As String = AppDomain.CurrentDomain.BaseDirectory
        candidates.Add(System.IO.Path.Combine(baseDir, "TassarufAI.exe"))

        ' Development layout: <root>\MiniTassaruf\bin\<cfg>\  ->  <root>\TassarufAI\bin\<cfg>\net10.0-windows\
        For Each cfg In New String() {"Debug", "Release"}
            candidates.Add(System.IO.Path.GetFullPath(System.IO.Path.Combine(
                baseDir, "..", "..", "..", "TassarufAI", "bin", cfg, "net10.0-windows", "TassarufAI.exe")))
        Next

        For Each candidate In candidates
            If System.IO.File.Exists(candidate) Then Return candidate
        Next

        Return Nothing
    End Function

    Private Sub Logout_Click(sender As Object, e As EventArgs)
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to logout?",
                                                  "Logout", MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    Private Sub Exit_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub Customers_Click(sender As Object, e As EventArgs)
        Dim dbService As New DatabaseService(_session.ConnectionInfo)
        Dim customersForm As New CustomersForm(dbService)
        customersForm.ShowDialog()
    End Sub

    Private Sub Suppliers_Click(sender As Object, e As EventArgs)
        Dim dbService As New DatabaseService(_session.ConnectionInfo)
        Dim suppliersForm As New SuppliersForm(dbService)
        suppliersForm.ShowDialog()
    End Sub

    Private Sub Products_Click(sender As Object, e As EventArgs)
        Dim dbService As New DatabaseService(_session.ConnectionInfo)
        Dim productsForm As New ProductsForm(dbService)
        productsForm.ShowDialog()
    End Sub

    Private Sub Invoices_Click(sender As Object, e As EventArgs)
        Dim dbService As New DatabaseService(_session.ConnectionInfo)
        Dim invoicesForm As New InvoicesForm(dbService, _session)
        invoicesForm.ShowDialog()
    End Sub

    Private Sub Reports_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Reports will be added soon.", "Coming Soon",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Settings_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Settings will be added soon.", "Coming Soon",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub About_Click(sender As Object, e As EventArgs)
        MessageBox.Show("MiniTassaruf v1.0" & Environment.NewLine &
                        "Prototype ERP for TASSARUF AI integration.",
                        "About", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'MainDashboard
        '
        Me.ClientSize = New System.Drawing.Size(282, 253)
        Me.Name = "MainDashboard"
        Me.ResumeLayout(False)

    End Sub

    Private Sub MainDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
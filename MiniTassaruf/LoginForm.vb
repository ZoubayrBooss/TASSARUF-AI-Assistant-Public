Imports System.Drawing
Imports System.Windows.Forms
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Core.Services
Imports MiniTassaruf.Data

Public Class LoginForm
    Inherits Form

    Private WithEvents txtUsername As TextBox
    Private WithEvents txtPassword As TextBox
    Private WithEvents btnLogin As Button
    Private WithEvents btnBack As Button

    Private ReadOnly _authService As AuthenticationService
    Public Property SessionContext As SessionContext

    Public Sub New(databaseService As DatabaseService, connectionInfo As ConnectionInfo)
        _authService = New AuthenticationService(databaseService)

        ' Initialize session with connection info (user not yet authenticated)
        SessionContext = New SessionContext With {
            .ConnectionInfo = connectionInfo
        }

        InitializeForm()
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Login - MiniTassaruf"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ClientSize = New Size(340, 220)
        Me.Font = New Font("Segoe UI", 9)

        ' ---- Title ----
        Dim lblTitle As New Label()
        lblTitle.Text = "Please enter your credentials"
        lblTitle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblTitle.SetBounds(30, 20, 280, 28)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        Me.Controls.Add(lblTitle)

        ' ---- Username ----
        Dim lblUser As New Label()
        lblUser.Text = "Username:"
        lblUser.SetBounds(30, 65, 80, 22)
        lblUser.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lblUser)

        txtUsername = New TextBox()
        txtUsername.SetBounds(115, 65, 190, 24)
        Me.Controls.Add(txtUsername)

        ' ---- Password ----
        Dim lblPass As New Label()
        lblPass.Text = "Password:"
        lblPass.SetBounds(30, 100, 80, 22)
        lblPass.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lblPass)

        txtPassword = New TextBox()
        txtPassword.SetBounds(115, 100, 190, 24)
        txtPassword.PasswordChar = "*"c
        Me.Controls.Add(txtPassword)

        ' ---- Buttons ----
        btnLogin = New Button()
        btnLogin.Text = "&Login"
        btnLogin.SetBounds(60, 145, 100, 30)
        Me.Controls.Add(btnLogin)

        btnBack = New Button()
        btnBack.Text = "&Back"
        btnBack.SetBounds(180, 145, 100, 30)
        Me.Controls.Add(btnBack)

        Me.AcceptButton = btnLogin
        Me.CancelButton = btnBack
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUsername.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("Please enter your username.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please enter your password.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return
        End If

        Dim user As UserInfo = _authService.Login(txtUsername.Text.Trim(), txtPassword.Text)

        If user IsNot Nothing Then
            SessionContext.CurrentUser = user
            Me.DialogResult = DialogResult.OK
            SessionContext.Instance = SessionContext
            Me.Close()
        Else
            MessageBox.Show("Invalid username or password.", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.SelectAll()
            txtPassword.Focus()
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'LoginForm
        '
        Me.ClientSize = New System.Drawing.Size(282, 253)
        Me.Name = "LoginForm"
        Me.ResumeLayout(False)

    End Sub
End Class
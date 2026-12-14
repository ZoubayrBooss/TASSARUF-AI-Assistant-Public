Imports System.Drawing
Imports System.Windows.Forms
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Core.Services
Imports MiniTassaruf.Data

Public Class CustomersForm
    Inherits Form

    ' ---- Controls ----
    Private WithEvents dgvCustomers As DataGridView
    Private WithEvents txtCode As TextBox
    Private WithEvents txtName As TextBox
    Private WithEvents txtPhone As TextBox
    Private WithEvents txtEmail As TextBox
    Private WithEvents txtAddress As TextBox
    Private WithEvents chkActive As CheckBox
    Private WithEvents btnNew As Button
    Private WithEvents btnSave As Button
    Private WithEvents btnDelete As Button
    Private WithEvents btnCancel As Button

    ' ---- State ----
    Private _service As CustomerService
    Private _isNewRecord As Boolean = False
    Private _currentCustomer As Customer = Nothing

    Public Sub New(dbService As DatabaseService)
        _service = New CustomerService(dbService)
        InitializeForm()
        LoadCustomers()
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Customers"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.ClientSize = New Size(850, 550)
        Me.Font = New Font("Segoe UI", 9)

        ' ---- DataGridView ----
        dgvCustomers = New DataGridView()
        dgvCustomers.SetBounds(10, 10, 500, 530)
        dgvCustomers.ReadOnly = True
        dgvCustomers.AllowUserToAddRows = False
        dgvCustomers.AllowUserToDeleteRows = False
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCustomers.MultiSelect = False
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        dgvCustomers.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        Me.Controls.Add(dgvCustomers)

        ' ---- Detail Panel ----
        Dim panelLeft As Integer = 530
        Dim fieldWidth As Integer = 300
        Dim y As Integer = 10
        Dim spacing As Integer = 32

        AddLabelField("Code:", panelLeft, y)
        txtCode = AddTextBox(panelLeft + 80, y, 220)
        y += spacing

        AddLabelField("Name:", panelLeft, y)
        txtName = AddTextBox(panelLeft + 80, y, 220)
        y += spacing

        AddLabelField("Phone:", panelLeft, y)
        txtPhone = AddTextBox(panelLeft + 80, y, 220)
        y += spacing

        AddLabelField("Email:", panelLeft, y)
        txtEmail = AddTextBox(panelLeft + 80, y, 220)
        y += spacing

        AddLabelField("Address:", panelLeft, y)
        txtAddress = AddTextBox(panelLeft + 80, y, 220)
        y += spacing

        chkActive = New CheckBox()
        chkActive.Text = "Active"
        chkActive.SetBounds(panelLeft + 80, y + 2, 100, 24)
        chkActive.Checked = True
        Me.Controls.Add(chkActive)
        y += spacing + 10

        ' ---- Buttons ----
        Dim btnWidth As Integer = 80
        Dim btnY As Integer = y

        btnNew = New Button()
        btnNew.Text = "&New"
        btnNew.SetBounds(panelLeft + 80, btnY, btnWidth, 28)
        Me.Controls.Add(btnNew)

        btnSave = New Button()
        btnSave.Text = "&Save"
        btnSave.SetBounds(panelLeft + 170, btnY, btnWidth, 28)
        Me.Controls.Add(btnSave)

        btnDelete = New Button()
        btnDelete.Text = "&Delete"
        btnDelete.SetBounds(panelLeft + 260, btnY, btnWidth, 28)
        Me.Controls.Add(btnDelete)

        btnCancel = New Button()
        btnCancel.Text = "&Cancel"
        btnCancel.SetBounds(panelLeft + 350, btnY, btnWidth, 28)
        Me.Controls.Add(btnCancel)

        ClearFields()
    End Sub

    Private Sub AddLabelField(text As String, x As Integer, y As Integer)
        Dim lbl As New Label()
        lbl.Text = text
        lbl.SetBounds(x, y, 75, 22)
        lbl.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lbl)
    End Sub

    Private Function AddTextBox(x As Integer, y As Integer, width As Integer) As TextBox
        Dim tb As New TextBox()
        tb.SetBounds(x, y, width, 24)
        Me.Controls.Add(tb)
        Return tb
    End Function

    ' =============================================
    '  DATA GRID SELECTION
    ' =============================================
    Private Sub dgvCustomers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvCustomers.SelectionChanged
        If dgvCustomers.SelectedRows.Count = 0 Then Return

        Dim row As DataGridViewRow = dgvCustomers.SelectedRows(0)
        Dim id As Integer = Convert.ToInt32(row.Cells("Id").Value)

        _currentCustomer = _service.GetById(id)
        If _currentCustomer IsNot Nothing Then
            PopulateFields(_currentCustomer)
            _isNewRecord = False
        End If
    End Sub

    ' =============================================
    '  BUTTON HANDLERS
    ' =============================================
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        _isNewRecord = True
        _currentCustomer = Nothing
        ClearFields()
        chkActive.Checked = True
        txtCode.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateFields() Then Return

        Dim customer As Customer = ReadFields()

        Try
            If _isNewRecord Then
                Dim newId As Integer = _service.Insert(customer)
                customer.Id = newId
                _currentCustomer = customer
                _isNewRecord = False
            Else
                customer.Id = _currentCustomer.Id
                _service.Update(customer)
                _currentCustomer = customer
            End If

            LoadCustomers()
            SelectRowById(customer.Id)
            MessageBox.Show("Customer saved successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error saving customer: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _currentCustomer Is Nothing Then
            MessageBox.Show("Please select a customer to delete.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show(
            $"Are you sure you want to delete customer '{_currentCustomer.Name}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                _service.Delete(_currentCustomer.Id)
                LoadCustomers()
                ClearFields()
                _currentCustomer = Nothing
                MessageBox.Show("Customer deleted.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error deleting customer: " & ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If _currentCustomer IsNot Nothing Then
            PopulateFields(_currentCustomer)
            _isNewRecord = False
        Else
            ClearFields()
        End If
    End Sub

    ' =============================================
    '  DATA HELPERS
    ' =============================================
    Private Sub LoadCustomers()
        Dim customers = _service.GetAll()

        dgvCustomers.DataSource = Nothing
        dgvCustomers.Columns.Clear()

        dgvCustomers.DataSource = customers

        ' Configure columns
        dgvCustomers.Columns("Id").Visible = False
        dgvCustomers.Columns("CreatedAt").Visible = False

        dgvCustomers.Columns("Code").HeaderText = "Code"
        dgvCustomers.Columns("Code").Width = 80
        dgvCustomers.Columns("Name").HeaderText = "Name"
        dgvCustomers.Columns("Name").Width = 150
        dgvCustomers.Columns("Phone").HeaderText = "Phone"
        dgvCustomers.Columns("Phone").Width = 100
        dgvCustomers.Columns("Email").HeaderText = "Email"
        dgvCustomers.Columns("Email").Width = 100
        dgvCustomers.Columns("Address").HeaderText = "Address"
        dgvCustomers.Columns("Address").Width = 100
        dgvCustomers.Columns("IsActive").HeaderText = "Active"
        dgvCustomers.Columns("IsActive").Width = 50
    End Sub

    Private Sub SelectRowById(id As Integer)
        For Each row As DataGridViewRow In dgvCustomers.Rows
            If Convert.ToInt32(row.Cells("Id").Value) = id Then
                row.Selected = True
                dgvCustomers.FirstDisplayedScrollingRowIndex = row.Index
                Exit For
            End If
        Next
    End Sub

    Private Sub PopulateFields(customer As Customer)
        txtCode.Text = customer.Code
        txtName.Text = customer.Name
        txtPhone.Text = If(customer.Phone, "")
        txtEmail.Text = If(customer.Email, "")
        txtAddress.Text = If(customer.Address, "")
        chkActive.Checked = customer.IsActive
    End Sub

    Private Sub ClearFields()
        txtCode.Clear()
        txtName.Clear()
        txtPhone.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
        chkActive.Checked = True
    End Sub

    Private Function ReadFields() As Customer
        Return New Customer With {
            .Code = txtCode.Text.Trim(),
            .Name = txtName.Text.Trim(),
            .Phone = txtPhone.Text.Trim(),
            .Email = txtEmail.Text.Trim(),
            .Address = txtAddress.Text.Trim(),
            .IsActive = chkActive.Checked
        }
    End Function

    Private Function ValidateFields() As Boolean
        If String.IsNullOrWhiteSpace(txtCode.Text) Then
            MessageBox.Show("Code is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCode.Focus()
            Return False
        End If

        ' Check code uniqueness
        Dim excludeId As Integer? = If(_isNewRecord, Nothing, _currentCustomer?.Id)
        If _service.CodeExists(txtCode.Text.Trim(), excludeId) Then
            MessageBox.Show("This code already exists. Please use a different code.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCode.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtName.Focus()
            Return False
        End If

        Return True
    End Function

End Class
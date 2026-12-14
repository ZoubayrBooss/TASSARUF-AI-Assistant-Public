Imports System.Drawing
Imports System.Windows.Forms
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Core.Services
Imports MiniTassaruf.Data

Public Class SuppliersForm
    Inherits Form

    Private WithEvents dgvSuppliers As DataGridView
    Private WithEvents txtCode As TextBox
    Private WithEvents txtName As TextBox
    Private WithEvents txtContactPerson As TextBox
    Private WithEvents txtPhone As TextBox
    Private WithEvents txtEmail As TextBox
    Private WithEvents txtAddress As TextBox
    Private WithEvents chkActive As CheckBox
    Private WithEvents btnNew As Button
    Private WithEvents btnSave As Button
    Private WithEvents btnDelete As Button
    Private WithEvents btnCancel As Button

    Private _service As SupplierService
    Private _isNewRecord As Boolean = False
    Private _currentSupplier As Supplier = Nothing

    Public Sub New(dbService As DatabaseService)
        _service = New SupplierService(dbService)
        InitializeForm()
        LoadSuppliers()
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Suppliers"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.ClientSize = New Size(850, 550)
        Me.Font = New Font("Segoe UI", 9)

        dgvSuppliers = New DataGridView()
        dgvSuppliers.SetBounds(10, 10, 500, 530)
        dgvSuppliers.ReadOnly = True
        dgvSuppliers.AllowUserToAddRows = False
        dgvSuppliers.AllowUserToDeleteRows = False
        dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSuppliers.MultiSelect = False
        dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        dgvSuppliers.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        Me.Controls.Add(dgvSuppliers)

        Dim panelLeft As Integer = 530
        Dim y As Integer = 10
        Dim spacing As Integer = 32

        AddLabelField("Code:", panelLeft, y)
        txtCode = AddTextBox(panelLeft + 110, y, 200)
        y += spacing

        AddLabelField("Name:", panelLeft, y)
        txtName = AddTextBox(panelLeft + 110, y, 200)
        y += spacing

        AddLabelField("Contact:", panelLeft, y)
        txtContactPerson = AddTextBox(panelLeft + 110, y, 200)
        y += spacing

        AddLabelField("Phone:", panelLeft, y)
        txtPhone = AddTextBox(panelLeft + 110, y, 200)
        y += spacing

        AddLabelField("Email:", panelLeft, y)
        txtEmail = AddTextBox(panelLeft + 110, y, 200)
        y += spacing

        AddLabelField("Address:", panelLeft, y)
        txtAddress = AddTextBox(panelLeft + 110, y, 200)
        y += spacing

        chkActive = New CheckBox()
        chkActive.Text = "Active"
        chkActive.SetBounds(panelLeft + 110, y + 2, 100, 24)
        chkActive.Checked = True
        Me.Controls.Add(chkActive)
        y += spacing + 10

        Dim btnWidth As Integer = 80

        btnNew = New Button()
        btnNew.Text = "&New"
        btnNew.SetBounds(panelLeft + 110, y, btnWidth, 28)
        Me.Controls.Add(btnNew)

        btnSave = New Button()
        btnSave.Text = "&Save"
        btnSave.SetBounds(panelLeft + 200, y, btnWidth, 28)
        Me.Controls.Add(btnSave)

        btnDelete = New Button()
        btnDelete.Text = "&Delete"
        btnDelete.SetBounds(panelLeft + 290, y, btnWidth, 28)
        Me.Controls.Add(btnDelete)

        btnCancel = New Button()
        btnCancel.Text = "&Cancel"
        btnCancel.SetBounds(panelLeft + 380, y, btnWidth, 28)
        Me.Controls.Add(btnCancel)

        ClearFields()
    End Sub

    Private Sub AddLabelField(text As String, x As Integer, y As Integer)
        Dim lbl As New Label()
        lbl.Text = text
        lbl.SetBounds(x, y, 100, 22)
        lbl.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lbl)
    End Sub

    Private Function AddTextBox(x As Integer, y As Integer, width As Integer) As TextBox
        Dim tb As New TextBox()
        tb.SetBounds(x, y, width, 24)
        Me.Controls.Add(tb)
        Return tb
    End Function

    Private Sub dgvSuppliers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvSuppliers.SelectionChanged
        If dgvSuppliers.SelectedRows.Count = 0 Then Return
        Dim row As DataGridViewRow = dgvSuppliers.SelectedRows(0)
        Dim id As Integer = Convert.ToInt32(row.Cells("Id").Value)
        _currentSupplier = _service.GetById(id)
        If _currentSupplier IsNot Nothing Then
            PopulateFields(_currentSupplier)
            _isNewRecord = False
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        _isNewRecord = True
        _currentSupplier = Nothing
        ClearFields()
        chkActive.Checked = True
        txtCode.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateFields() Then Return
        Dim supplier As Supplier = ReadFields()

        Try
            If _isNewRecord Then
                Dim newId As Integer = _service.Insert(supplier)
                supplier.Id = newId
                _currentSupplier = supplier
                _isNewRecord = False
            Else
                If _currentSupplier Is Nothing Then
                    MessageBox.Show("No supplier selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
                supplier.Id = _currentSupplier.Id
                _service.Update(supplier)
                _currentSupplier = supplier
            End If

            LoadSuppliers()
            SelectRowById(supplier.Id)
            MessageBox.Show("Supplier saved successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error saving supplier: " & ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _currentSupplier Is Nothing Then
            MessageBox.Show("Please select a supplier to delete.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show(
            $"Are you sure you want to delete supplier '{_currentSupplier.Name}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                _service.Delete(_currentSupplier.Id)
                LoadSuppliers()
                ClearFields()
                _currentSupplier = Nothing
                MessageBox.Show("Supplier deleted.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error deleting supplier: " & ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If _currentSupplier IsNot Nothing Then
            PopulateFields(_currentSupplier)
            _isNewRecord = False
        Else
            ClearFields()
        End If
    End Sub

    Private Sub LoadSuppliers()
        Dim suppliers = _service.GetAll()
        dgvSuppliers.DataSource = Nothing
        dgvSuppliers.Columns.Clear()
        dgvSuppliers.DataSource = suppliers

        dgvSuppliers.Columns("Id").Visible = False
        dgvSuppliers.Columns("CreatedAt").Visible = False

        dgvSuppliers.Columns("Code").HeaderText = "Code"
        dgvSuppliers.Columns("Code").Width = 80
        dgvSuppliers.Columns("Name").HeaderText = "Name"
        dgvSuppliers.Columns("Name").Width = 150
        dgvSuppliers.Columns("ContactPerson").HeaderText = "Contact"
        dgvSuppliers.Columns("ContactPerson").Width = 100
        dgvSuppliers.Columns("Phone").HeaderText = "Phone"
        dgvSuppliers.Columns("Phone").Width = 100
        dgvSuppliers.Columns("Email").HeaderText = "Email"
        dgvSuppliers.Columns("Email").Width = 100
        dgvSuppliers.Columns("Address").HeaderText = "Address"
        dgvSuppliers.Columns("Address").Width = 100
        dgvSuppliers.Columns("IsActive").HeaderText = "Active"
        dgvSuppliers.Columns("IsActive").Width = 50
    End Sub

    Private Sub SelectRowById(id As Integer)
        For Each row As DataGridViewRow In dgvSuppliers.Rows
            If Convert.ToInt32(row.Cells("Id").Value) = id Then
                row.Selected = True
                dgvSuppliers.FirstDisplayedScrollingRowIndex = row.Index
                Exit For
            End If
        Next
    End Sub

    Private Sub PopulateFields(supplier As Supplier)
        txtCode.Text = supplier.Code
        txtName.Text = supplier.Name
        txtContactPerson.Text = If(supplier.ContactPerson, "")
        txtPhone.Text = If(supplier.Phone, "")
        txtEmail.Text = If(supplier.Email, "")
        txtAddress.Text = If(supplier.Address, "")
        chkActive.Checked = supplier.IsActive
    End Sub

    Private Sub ClearFields()
        txtCode.Clear()
        txtName.Clear()
        txtContactPerson.Clear()
        txtPhone.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
        chkActive.Checked = True
    End Sub

    Private Function ReadFields() As Supplier
        Return New Supplier With {
            .Code = txtCode.Text.Trim(),
            .Name = txtName.Text.Trim(),
            .ContactPerson = txtContactPerson.Text.Trim(),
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

        Dim excludeId As Integer? = If(_isNewRecord, Nothing, _currentSupplier?.Id)
        If _service.CodeExists(txtCode.Text.Trim(), excludeId) Then
            MessageBox.Show("This code already exists.", "Validation",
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
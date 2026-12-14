Imports System.Drawing
Imports System.Windows.Forms
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Core.Services
Imports MiniTassaruf.Data

Public Class ProductsForm
    Inherits Form

    Private WithEvents dgvProducts As DataGridView
    Private WithEvents txtCode As TextBox
    Private WithEvents txtName As TextBox
    Private WithEvents txtDescription As TextBox
    Private WithEvents cmbCategory As ComboBox
    Private WithEvents txtUnitPrice As TextBox
    Private WithEvents txtStockQuantity As TextBox
    Private WithEvents chkActive As CheckBox
    Private WithEvents btnNew As Button
    Private WithEvents btnSave As Button
    Private WithEvents btnDelete As Button
    Private WithEvents btnCancel As Button

    Private _service As ProductService
    Private _categories As List(Of Category)
    Private _isNewRecord As Boolean = False
    Private _currentProduct As Product = Nothing

    Public Sub New(dbService As DatabaseService)
        _service = New ProductService(dbService)
        InitializeForm()
        LoadCategories()
        LoadProducts()
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Products"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.ClientSize = New Size(900, 550)
        Me.Font = New Font("Segoe UI", 9)

        dgvProducts = New DataGridView()
        dgvProducts.SetBounds(10, 10, 550, 530)
        dgvProducts.ReadOnly = True
        dgvProducts.AllowUserToAddRows = False
        dgvProducts.AllowUserToDeleteRows = False
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvProducts.MultiSelect = False
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        dgvProducts.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        Me.Controls.Add(dgvProducts)

        Dim panelLeft As Integer = 580
        Dim y As Integer = 10
        Dim spacing As Integer = 32

        AddLabelField("Code:", panelLeft, y)
        txtCode = AddTextBox(panelLeft + 100, y, 200)
        y += spacing

        AddLabelField("Name:", panelLeft, y)
        txtName = AddTextBox(panelLeft + 100, y, 200)
        y += spacing

        AddLabelField("Description:", panelLeft, y)
        txtDescription = AddTextBox(panelLeft + 100, y, 200)
        y += spacing

        AddLabelField("Category:", panelLeft, y)
        cmbCategory = New ComboBox()
        cmbCategory.SetBounds(panelLeft + 100, y, 200, 24)
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList
        Me.Controls.Add(cmbCategory)
        y += spacing

        AddLabelField("Unit Price:", panelLeft, y)
        txtUnitPrice = AddTextBox(panelLeft + 100, y, 200)
        txtUnitPrice.Text = "0.00"
        y += spacing

        AddLabelField("Stock Qty:", panelLeft, y)
        txtStockQuantity = AddTextBox(panelLeft + 100, y, 200)
        txtStockQuantity.Text = "0"
        y += spacing

        chkActive = New CheckBox()
        chkActive.Text = "Active"
        chkActive.SetBounds(panelLeft + 100, y + 2, 100, 24)
        chkActive.Checked = True
        Me.Controls.Add(chkActive)
        y += spacing + 10

        Dim btnWidth As Integer = 80

        btnNew = New Button()
        btnNew.Text = "&New"
        btnNew.SetBounds(panelLeft + 100, y, btnWidth, 28)
        Me.Controls.Add(btnNew)

        btnSave = New Button()
        btnSave.Text = "&Save"
        btnSave.SetBounds(panelLeft + 190, y, btnWidth, 28)
        Me.Controls.Add(btnSave)

        btnDelete = New Button()
        btnDelete.Text = "&Delete"
        btnDelete.SetBounds(panelLeft + 280, y, btnWidth, 28)
        Me.Controls.Add(btnDelete)

        btnCancel = New Button()
        btnCancel.Text = "&Cancel"
        btnCancel.SetBounds(panelLeft + 370, y, btnWidth, 28)
        Me.Controls.Add(btnCancel)

        ClearFields()
    End Sub

    Private Sub AddLabelField(text As String, x As Integer, y As Integer)
        Dim lbl As New Label()
        lbl.Text = text
        lbl.SetBounds(x, y, 90, 22)
        lbl.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lbl)
    End Sub

    Private Function AddTextBox(x As Integer, y As Integer, width As Integer) As TextBox
        Dim tb As New TextBox()
        tb.SetBounds(x, y, width, 24)
        Me.Controls.Add(tb)
        Return tb
    End Function

    Private Sub LoadCategories()
        _categories = _service.GetCategories()
        cmbCategory.DataSource = Nothing
        cmbCategory.DataSource = _categories
        cmbCategory.DisplayMember = "Name"
        cmbCategory.ValueMember = "Id"
    End Sub

    Private Sub dgvProducts_SelectionChanged(sender As Object, e As EventArgs) Handles dgvProducts.SelectionChanged
        If dgvProducts.SelectedRows.Count = 0 Then Return
        Dim row As DataGridViewRow = dgvProducts.SelectedRows(0)
        Dim id As Integer = Convert.ToInt32(row.Cells("Id").Value)
        _currentProduct = _service.GetById(id)
        If _currentProduct IsNot Nothing Then
            PopulateFields(_currentProduct)
            _isNewRecord = False
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        _isNewRecord = True
        _currentProduct = Nothing
        ClearFields()
        chkActive.Checked = True
        txtCode.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateFields() Then Return
        Dim product As Product = ReadFields()

        Try
            If _isNewRecord Then
                Dim newId As Integer = _service.Insert(product)
                product.Id = newId
                _currentProduct = product
                _isNewRecord = False
            Else
                If _currentProduct Is Nothing Then
                    MessageBox.Show("No product selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
                product.Id = _currentProduct.Id
                _service.Update(product)
                _currentProduct = product
            End If

            LoadProducts()
            SelectRowById(product.Id)
            MessageBox.Show("Product saved successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error saving product: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _currentProduct Is Nothing Then
            MessageBox.Show("Please select a product to delete.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show(
            $"Are you sure you want to delete product '{_currentProduct.Name}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                _service.Delete(_currentProduct.Id)
                LoadProducts()
                ClearFields()
                _currentProduct = Nothing
                MessageBox.Show("Product deleted.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error deleting product: " & ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If _currentProduct IsNot Nothing Then
            PopulateFields(_currentProduct)
            _isNewRecord = False
        Else
            ClearFields()
        End If
    End Sub

    Private Sub LoadProducts()
        Dim products = _service.GetAll()
        dgvProducts.DataSource = Nothing
        dgvProducts.Columns.Clear()
        dgvProducts.DataSource = products

        dgvProducts.Columns("Id").Visible = False
        dgvProducts.Columns("CategoryId").Visible = False
        dgvProducts.Columns("Description").Visible = False
        dgvProducts.Columns("CreatedAt").Visible = False

        dgvProducts.Columns("Code").HeaderText = "Code"
        dgvProducts.Columns("Code").Width = 80
        dgvProducts.Columns("Name").HeaderText = "Name"
        dgvProducts.Columns("Name").Width = 150
        dgvProducts.Columns("CategoryName").HeaderText = "Category"
        dgvProducts.Columns("CategoryName").Width = 100
        dgvProducts.Columns("UnitPrice").HeaderText = "Price"
        dgvProducts.Columns("UnitPrice").Width = 80
        dgvProducts.Columns("UnitPrice").DefaultCellStyle.Format = "N2"
        dgvProducts.Columns("StockQuantity").HeaderText = "Stock"
        dgvProducts.Columns("StockQuantity").Width = 70
        dgvProducts.Columns("StockQuantity").DefaultCellStyle.Format = "N2"
        dgvProducts.Columns("IsActive").HeaderText = "Active"
        dgvProducts.Columns("IsActive").Width = 50
    End Sub

    Private Sub SelectRowById(id As Integer)
        For Each row As DataGridViewRow In dgvProducts.Rows
            If Convert.ToInt32(row.Cells("Id").Value) = id Then
                row.Selected = True
                dgvProducts.FirstDisplayedScrollingRowIndex = row.Index
                Exit For
            End If
        Next
    End Sub

    Private Sub PopulateFields(product As Product)
        txtCode.Text = product.Code
        txtName.Text = product.Name
        txtDescription.Text = If(product.Description, "")
        cmbCategory.SelectedValue = If(product.CategoryId, 0)
        txtUnitPrice.Text = product.UnitPrice.ToString("N2")
        txtStockQuantity.Text = product.StockQuantity.ToString("N2")
        chkActive.Checked = product.IsActive
    End Sub

    Private Sub ClearFields()
        txtCode.Clear()
        txtName.Clear()
        txtDescription.Clear()
        If cmbCategory.Items.Count > 0 Then cmbCategory.SelectedIndex = 0
        txtUnitPrice.Text = "0.00"
        txtStockQuantity.Text = "0"
        chkActive.Checked = True
    End Sub

    Private Function ReadFields() As Product
        Dim catId As Integer? = Nothing
        If cmbCategory.SelectedValue IsNot Nothing AndAlso TypeOf cmbCategory.SelectedValue Is Integer Then
            catId = CInt(cmbCategory.SelectedValue)
        End If

        Dim price As Decimal = 0
        Decimal.TryParse(txtUnitPrice.Text, price)

        Dim qty As Decimal = 0
        Decimal.TryParse(txtStockQuantity.Text, qty)

        Return New Product With {
            .Code = txtCode.Text.Trim(),
            .Name = txtName.Text.Trim(),
            .Description = txtDescription.Text.Trim(),
            .CategoryId = catId,
            .UnitPrice = price,
            .StockQuantity = qty,
            .IsActive = chkActive.Checked
        }
    End Function

    Private Function ValidateFields() As Boolean
        If String.IsNullOrWhiteSpace(txtCode.Text) Then
            MessageBox.Show("Code is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCode.Focus()
            Return False
        End If

        Dim excludeId As Integer? = If(_isNewRecord, Nothing, _currentProduct?.Id)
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

        Dim price As Decimal = 0
        If Not Decimal.TryParse(txtUnitPrice.Text, price) OrElse price < 0 Then
            MessageBox.Show("Please enter a valid unit price.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUnitPrice.Focus()
            Return False
        End If

        Dim qty As Decimal = 0
        If Not Decimal.TryParse(txtStockQuantity.Text, qty) Then
            MessageBox.Show("Please enter a valid stock quantity.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStockQuantity.Focus()
            Return False
        End If

        Return True
    End Function

End Class
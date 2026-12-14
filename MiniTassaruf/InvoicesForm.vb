Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Core.Services
Imports MiniTassaruf.Data

Public Class InvoicesForm
    Inherits Form

    ' ---- Header Controls ----
    Private WithEvents dgvInvoices As DataGridView
    Private WithEvents rbSale As RadioButton
    Private WithEvents rbPurchase As RadioButton
    Private WithEvents cmbCustomerSupplier As ComboBox
    Private WithEvents dtpInvoiceDate As DateTimePicker
    Private WithEvents txtInvoiceNumber As TextBox
    Private WithEvents txtNotes As TextBox
    Private lblTotal As Label

    ' ---- Lines Controls ----
    Private WithEvents dgvLines As DataGridView
    Private WithEvents btnAddLine As Button
    Private WithEvents btnRemoveLine As Button

    ' ---- Action Buttons ----
    Private WithEvents btnNew As Button
    Private WithEvents btnSave As Button
    Private WithEvents btnDelete As Button
    Private WithEvents btnCancel As Button

    ' ---- Services ----
    Private _invoiceService As InvoiceService
    Private _productService As ProductService
    Private _customerService As CustomerService
    Private _supplierService As SupplierService
    Private _session As SessionContext

    ' ---- State ----
    Private _isNewRecord As Boolean = False
    Private _currentInvoice As Invoice = Nothing
    Private _products As List(Of Product)
    Private _customers As List(Of Customer)
    Private _suppliers As List(Of Supplier)

    Public Sub New(dbService As DatabaseService, session As SessionContext)
        _invoiceService = New InvoiceService(dbService)
        _productService = New ProductService(dbService)
        _customerService = New CustomerService(dbService)
        _supplierService = New SupplierService(dbService)
        _session = session
        InitializeForm()
        LoadData()
        LoadInvoices()
        ClearForm()   ' <-- Move it here, after InitializeForm
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Invoices"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.ClientSize = New Size(1000, 650)
        Me.Font = New Font("Segoe UI", 9)

        dgvInvoices = New DataGridView()
        dgvInvoices.SetBounds(10, 10, 400, 630)
        dgvInvoices.ReadOnly = True
        dgvInvoices.AllowUserToAddRows = False
        dgvInvoices.AllowUserToDeleteRows = False
        dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvInvoices.MultiSelect = False
        dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        dgvInvoices.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        Me.Controls.Add(dgvInvoices)

        Dim panelLeft As Integer = 430
        Dim y As Integer = 10
        Dim spacing As Integer = 28

        AddLabel("Type:", panelLeft, y)
        rbSale = New RadioButton()
        rbSale.Text = "Sale"
        rbSale.SetBounds(panelLeft + 80, y, 60, 22)
        rbSale.Checked = True
        Me.Controls.Add(rbSale)

        rbPurchase = New RadioButton()
        rbPurchase.Text = "Purchase"
        rbPurchase.SetBounds(panelLeft + 145, y, 80, 22)
        Me.Controls.Add(rbPurchase)
        y += spacing

        AddLabel("Invoice #:", panelLeft, y)
        txtInvoiceNumber = AddTextBox(panelLeft + 80, y, 180)
        txtInvoiceNumber.ReadOnly = True
        txtInvoiceNumber.BackColor = Color.WhiteSmoke
        y += spacing

        AddLabel("Date:", panelLeft, y)
        dtpInvoiceDate = New DateTimePicker()
        dtpInvoiceDate.SetBounds(panelLeft + 80, y, 180, 24)
        dtpInvoiceDate.Format = DateTimePickerFormat.Short
        Me.Controls.Add(dtpInvoiceDate)
        y += spacing

        AddLabel("Client:", panelLeft, y)
        cmbCustomerSupplier = New ComboBox()
        cmbCustomerSupplier.SetBounds(panelLeft + 80, y, 250, 24)
        cmbCustomerSupplier.DropDownStyle = ComboBoxStyle.DropDownList
        Me.Controls.Add(cmbCustomerSupplier)
        y += spacing

        AddLabel("Notes:", panelLeft, y)
        txtNotes = AddTextBox(panelLeft + 80, y, 400)
        y += spacing + 10

        dgvLines = New DataGridView()
        dgvLines.SetBounds(panelLeft, y, 550, 200)
        dgvLines.AllowUserToAddRows = False
        dgvLines.AllowUserToDeleteRows = False
        dgvLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        dgvLines.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        Me.Controls.Add(dgvLines)
        y += 210

        btnAddLine = New Button()
        btnAddLine.Text = "+ Line"
        btnAddLine.SetBounds(panelLeft, y, 80, 28)
        Me.Controls.Add(btnAddLine)

        btnRemoveLine = New Button()
        btnRemoveLine.Text = "- Line"
        btnRemoveLine.SetBounds(panelLeft + 90, y, 80, 28)
        Me.Controls.Add(btnRemoveLine)
        y += 35

        lblTotal = New Label()
        lblTotal.Text = "Total: 0.00"
        lblTotal.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblTotal.SetBounds(panelLeft + 350, y - 35, 200, 28)
        lblTotal.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lblTotal)
        y += 40

        btnNew = New Button()
        btnNew.Text = "&New"
        btnNew.SetBounds(panelLeft, y, 80, 30)
        Me.Controls.Add(btnNew)

        btnSave = New Button()
        btnSave.Text = "&Save"
        btnSave.SetBounds(panelLeft + 90, y, 80, 30)
        Me.Controls.Add(btnSave)

        btnDelete = New Button()
        btnDelete.Text = "&Delete"
        btnDelete.SetBounds(panelLeft + 180, y, 80, 30)
        Me.Controls.Add(btnDelete)

        btnCancel = New Button()
        btnCancel.Text = "&Cancel"
        btnCancel.SetBounds(panelLeft + 270, y, 80, 30)
        Me.Controls.Add(btnCancel)

    End Sub



    Private Sub AddLabel(text As String, x As Integer, y As Integer)
        Dim lbl As New Label()
        lbl.Text = text
        lbl.SetBounds(x, y, 70, 22)
        lbl.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lbl)
    End Sub

    Private Function AddTextBox(x As Integer, y As Integer, width As Integer) As TextBox
        Dim tb As New TextBox()
        tb.SetBounds(x, y, width, 24)
        Me.Controls.Add(tb)
        Return tb
    End Function

    Private Sub LoadData()
        _products = _productService.GetAll()
        _customers = _customerService.GetAll()
        _suppliers = _supplierService.GetAll()
    End Sub

    Private Sub LoadInvoices()
        Dim invoices = _invoiceService.GetAll()
        dgvInvoices.DataSource = Nothing
        dgvInvoices.Columns.Clear()
        dgvInvoices.DataSource = invoices

        ' Hide columns safely
        HideColumnIfExists("Id")
        HideColumnIfExists("CustomerId")
        HideColumnIfExists("SupplierId")
        HideColumnIfExists("Notes")
        HideColumnIfExists("CreatedBy")
        HideColumnIfExists("CreatedAt")
        HideColumnIfExists("Lines")

        ' Set headers and widths
        SetColumn("InvoiceNumber", "Invoice #", 100)
        SetColumn("InvoiceDate", "Date", 85)
        SetColumn("InvoiceType", "Type", 65)
        SetColumn("TotalAmount", "Total", 90)

        If dgvInvoices.Columns("TotalAmount") IsNot Nothing Then
            dgvInvoices.Columns("TotalAmount").DefaultCellStyle.Format = "N2"
        End If
    End Sub

    Private Sub HideColumnIfExists(name As String)
        If dgvInvoices.Columns.Contains(name) Then
            dgvInvoices.Columns(name).Visible = False
        End If
    End Sub

    Private Sub SetColumn(name As String, header As String, width As Integer)
        If dgvInvoices.Columns.Contains(name) Then
            dgvInvoices.Columns(name).HeaderText = header
            dgvInvoices.Columns(name).Width = width
        End If
    End Sub

    Private Sub UpdateClientDropdown()
        If rbSale.Checked Then
            cmbCustomerSupplier.DataSource = _customers
        Else
            cmbCustomerSupplier.DataSource = _suppliers
        End If
        cmbCustomerSupplier.DisplayMember = "Name"
        cmbCustomerSupplier.ValueMember = "Id"
    End Sub

    Private Sub InvoiceTypeChanged() Handles rbSale.CheckedChanged, rbPurchase.CheckedChanged
        If cmbCustomerSupplier Is Nothing Then Return   ' <-- Add this line
        UpdateClientDropdown()
        If _isNewRecord Then
            Dim invType As String = If(rbSale.Checked, "Sale", "Purchase")
            txtInvoiceNumber.Text = _invoiceService.GetNextInvoiceNumber(invType)
        End If
    End Sub

    Private Sub dgvInvoices_SelectionChanged(sender As Object, e As EventArgs) Handles dgvInvoices.SelectionChanged
        If dgvInvoices.SelectedRows.Count = 0 Then Return
        Dim row As DataGridViewRow = dgvInvoices.SelectedRows(0)
        Dim id As Integer = Convert.ToInt32(row.Cells("Id").Value)
        _currentInvoice = _invoiceService.GetById(id)
        If _currentInvoice IsNot Nothing Then
            PopulateForm(_currentInvoice)
            _isNewRecord = False
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        _isNewRecord = True
        _currentInvoice = Nothing
        ClearForm()
        Dim invType As String = If(rbSale.Checked, "Sale", "Purchase")
        txtInvoiceNumber.Text = _invoiceService.GetNextInvoiceNumber(invType)
        dtpInvoiceDate.Value = DateTime.Now
        UpdateClientDropdown()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If dgvLines.Rows.Count = 0 Then
            MessageBox.Show("Please add at least one line.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim invoice As Invoice = ReadForm()

        Try
            If _isNewRecord Then
                Dim newId As Integer = _invoiceService.Insert(invoice)
                invoice.Id = newId
                _currentInvoice = invoice
                _isNewRecord = False
            Else
                invoice.Id = _currentInvoice.Id
                invoice.InvoiceNumber = _currentInvoice.InvoiceNumber
                _invoiceService.Update(invoice)
                _currentInvoice = invoice
            End If

            LoadInvoices()
            MessageBox.Show("Invoice saved successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error saving invoice: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _currentInvoice Is Nothing Then
            MessageBox.Show("Please select an invoice.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show(
            $"Delete invoice {_currentInvoice.InvoiceNumber}?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                _invoiceService.Delete(_currentInvoice.Id)
                LoadInvoices()
                ClearForm()
                _currentInvoice = Nothing
                MessageBox.Show("Invoice deleted.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error deleting invoice: " & ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If _currentInvoice IsNot Nothing Then
            _currentInvoice = _invoiceService.GetById(_currentInvoice.Id)
            PopulateForm(_currentInvoice)
            _isNewRecord = False
        Else
            ClearForm()
        End If
    End Sub

    Private Sub btnAddLine_Click(sender As Object, e As EventArgs) Handles btnAddLine.Click
        Using lineForm As New InvoiceLineForm(_products)
            If lineForm.ShowDialog() = DialogResult.OK Then
                Dim rowIndex As Integer = dgvLines.Rows.Add()
                Dim row As DataGridViewRow = dgvLines.Rows(rowIndex)
                row.Cells("ProductId").Value = lineForm.Product.Id
                row.Cells("ProductCode").Value = lineForm.Product.Code
                row.Cells("ProductName").Value = lineForm.Product.Name
                row.Cells("Quantity").Value = lineForm.Quantity
                row.Cells("UnitPrice").Value = lineForm.UnitPrice
                row.Cells("LineTotal").Value = lineForm.Quantity * lineForm.UnitPrice
                UpdateTotal()
            End If
        End Using
    End Sub

    Private Sub btnRemoveLine_Click(sender As Object, e As EventArgs) Handles btnRemoveLine.Click
        If dgvLines.SelectedRows.Count > 0 Then
            dgvLines.Rows.Remove(dgvLines.SelectedRows(0))
            UpdateTotal()
        End If
    End Sub

    Private Sub PopulateForm(invoice As Invoice)
        rbSale.Checked = (invoice.InvoiceType = "Sale")
        rbPurchase.Checked = (invoice.InvoiceType = "Purchase")
        txtInvoiceNumber.Text = invoice.InvoiceNumber
        dtpInvoiceDate.Value = invoice.InvoiceDate
        txtNotes.Text = If(invoice.Notes, "")
        UpdateClientDropdown()
        If invoice.CustomerId.HasValue Then cmbCustomerSupplier.SelectedValue = invoice.CustomerId.Value
        If invoice.SupplierId.HasValue Then cmbCustomerSupplier.SelectedValue = invoice.SupplierId.Value

        SetupLinesGrid()
        For Each line As InvoiceLine In invoice.Lines
            Dim rowIndex As Integer = dgvLines.Rows.Add()
            Dim row As DataGridViewRow = dgvLines.Rows(rowIndex)
            row.Cells("ProductId").Value = line.ProductId
            row.Cells("ProductCode").Value = line.ProductCode
            row.Cells("ProductName").Value = line.ProductName
            row.Cells("Quantity").Value = line.Quantity
            row.Cells("UnitPrice").Value = line.UnitPrice
            row.Cells("LineTotal").Value = line.LineTotal
        Next
        UpdateTotal()
    End Sub

    Private Sub SetupLinesGrid()
        dgvLines.Columns.Clear()
        dgvLines.Columns.Add("ProductId", "ProductId")
        dgvLines.Columns("ProductId").Visible = False
        dgvLines.Columns.Add("ProductCode", "Code")
        dgvLines.Columns("ProductCode").Width = 80
        dgvLines.Columns("ProductCode").ReadOnly = True
        dgvLines.Columns.Add("ProductName", "Product")
        dgvLines.Columns("ProductName").Width = 180
        dgvLines.Columns("ProductName").ReadOnly = True
        dgvLines.Columns.Add("Quantity", "Qty")
        dgvLines.Columns("Quantity").Width = 70
        dgvLines.Columns("Quantity").ReadOnly = True
        dgvLines.Columns("Quantity").DefaultCellStyle.Format = "N2"
        dgvLines.Columns.Add("UnitPrice", "Price")
        dgvLines.Columns("UnitPrice").Width = 90
        dgvLines.Columns("UnitPrice").ReadOnly = True
        dgvLines.Columns("UnitPrice").DefaultCellStyle.Format = "N2"
        dgvLines.Columns.Add("LineTotal", "Total")
        dgvLines.Columns("LineTotal").Width = 100
        dgvLines.Columns("LineTotal").ReadOnly = True
        dgvLines.Columns("LineTotal").DefaultCellStyle.Format = "N2"
    End Sub

    Private Sub ClearForm()
        SetupLinesGrid()
        txtInvoiceNumber.Clear()
        txtNotes.Clear()
        dtpInvoiceDate.Value = DateTime.Now
        lblTotal.Text = "Total: 0.00"
        rbSale.Checked = True
        UpdateClientDropdown()
    End Sub

    Private Function ReadForm() As Invoice
        Dim invoice As New Invoice()
        invoice.InvoiceNumber = txtInvoiceNumber.Text
        invoice.InvoiceDate = dtpInvoiceDate.Value
        invoice.InvoiceType = If(rbSale.Checked, "Sale", "Purchase")
        invoice.Notes = txtNotes.Text.Trim()
        invoice.CreatedBy = _session.CurrentUser.Id

        If rbSale.Checked AndAlso cmbCustomerSupplier.SelectedValue IsNot Nothing Then
            invoice.CustomerId = CInt(cmbCustomerSupplier.SelectedValue)
        ElseIf rbPurchase.Checked AndAlso cmbCustomerSupplier.SelectedValue IsNot Nothing Then
            invoice.SupplierId = CInt(cmbCustomerSupplier.SelectedValue)
        End If

        For Each row As DataGridViewRow In dgvLines.Rows
            If Not row.IsNewRow Then
                invoice.Lines.Add(New InvoiceLine With {
                    .ProductId = Convert.ToInt32(row.Cells("ProductId").Value),
                    .Quantity = Convert.ToDecimal(row.Cells("Quantity").Value),
                    .UnitPrice = Convert.ToDecimal(row.Cells("UnitPrice").Value)
                })
            End If
        Next

        invoice.TotalAmount = invoice.Lines.Sum(Function(l) l.Quantity * l.UnitPrice)
        Return invoice
    End Function

    Private Sub UpdateTotal()
        Dim total As Decimal = 0
        For Each row As DataGridViewRow In dgvLines.Rows
            If Not row.IsNewRow Then
                total += Convert.ToDecimal(row.Cells("LineTotal").Value)
            End If
        Next
        lblTotal.Text = "Total: " & total.ToString("N2")
    End Sub

End Class
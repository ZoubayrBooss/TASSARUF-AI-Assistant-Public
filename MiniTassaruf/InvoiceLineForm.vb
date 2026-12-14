Imports System.Drawing
Imports System.Windows.Forms
Imports MiniTassaruf.Core.Models

Public Class InvoiceLineForm
    Inherits Form

    Private WithEvents cmbProduct As ComboBox
    Private WithEvents txtQuantity As TextBox
    Private WithEvents txtUnitPrice As TextBox
    Private WithEvents btnOK As Button
    Private WithEvents btnCancel As Button

    Public Property Product As Product
    Public Property Quantity As Decimal
    Public Property UnitPrice As Decimal

    Private _products As List(Of Product)

    Public Sub New(products As List(Of Product))
        _products = products
        InitializeForm()
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Add Line"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ClientSize = New Size(420, 180)
        Me.Font = New Font("Segoe UI", 9)

        Dim y As Integer = 15
        Dim labelWidth As Integer = 80

        ' Product
        Dim lblProd As New Label()
        lblProd.Text = "Product:"
        lblProd.SetBounds(15, y + 3, labelWidth, 22)
        lblProd.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lblProd)

        cmbProduct = New ComboBox()
        cmbProduct.SetBounds(100, y, 300, 24)
        cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProduct.DataSource = _products
        cmbProduct.DisplayMember = "Name"
        cmbProduct.ValueMember = "Id"
        Me.Controls.Add(cmbProduct)
        y += 35

        ' Quantity
        Dim lblQty As New Label()
        lblQty.Text = "Quantity:"
        lblQty.SetBounds(15, y + 3, labelWidth, 22)
        lblQty.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lblQty)

        txtQuantity = New TextBox()
        txtQuantity.SetBounds(100, y, 100, 24)
        txtQuantity.Text = "1"
        Me.Controls.Add(txtQuantity)
        y += 35

        ' Unit Price
        Dim lblPrice As New Label()
        lblPrice.Text = "Unit Price:"
        lblPrice.SetBounds(15, y + 3, labelWidth, 22)
        lblPrice.TextAlign = ContentAlignment.MiddleRight
        Me.Controls.Add(lblPrice)

        txtUnitPrice = New TextBox()
        txtUnitPrice.SetBounds(100, y, 100, 24)
        txtUnitPrice.Text = "0.00"
        Me.Controls.Add(txtUnitPrice)
        y += 45

        ' Buttons
        btnOK = New Button()
        btnOK.Text = "OK"
        btnOK.SetBounds(240, y, 80, 28)
        Me.Controls.Add(btnOK)

        btnCancel = New Button()
        btnCancel.Text = "Cancel"
        btnCancel.SetBounds(325, y, 80, 28)
        Me.Controls.Add(btnCancel)

        Me.AcceptButton = btnOK
        Me.CancelButton = btnCancel
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        If cmbProduct.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a product.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim qty As Decimal = 0
        If Not Decimal.TryParse(txtQuantity.Text, qty) OrElse qty <= 0 Then
            MessageBox.Show("Please enter a valid quantity.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtQuantity.Focus()
            Return
        End If

        Dim price As Decimal = 0
        If Not Decimal.TryParse(txtUnitPrice.Text, price) OrElse price < 0 Then
            MessageBox.Show("Please enter a valid unit price.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUnitPrice.Focus()
            Return
        End If

        Product = DirectCast(cmbProduct.SelectedItem, Product)
        Quantity = qty
        UnitPrice = price

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
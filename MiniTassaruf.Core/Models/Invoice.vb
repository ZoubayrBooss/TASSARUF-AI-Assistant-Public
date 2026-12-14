Imports System.Collections.Generic

Namespace Models

    Public Class Invoice

        Public Property Id As Integer
        Public Property InvoiceNumber As String
        Public Property InvoiceDate As DateTime
        Public Property CustomerId As Integer?
        Public Property SupplierId As Integer?
        Public Property InvoiceType As String
        Public Property TotalAmount As Decimal
        Public Property Notes As String
        Public Property CreatedBy As Integer
        Public Property CreatedAt As DateTime
        Public Property Lines As List(Of InvoiceLine)

        Public Sub New()
            Lines = New List(Of InvoiceLine)()
        End Sub

    End Class

End Namespace
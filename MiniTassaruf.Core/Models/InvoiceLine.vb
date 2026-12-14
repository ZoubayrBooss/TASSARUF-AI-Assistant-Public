Namespace Models

    Public Class InvoiceLine

        Public Property Id As Integer
        Public Property InvoiceId As Integer
        Public Property LineNumber As Integer
        Public Property ProductId As Integer
        Public Property ProductCode As String
        Public Property ProductName As String
        Public Property Quantity As Decimal
        Public Property UnitPrice As Decimal
        Public Property LineTotal As Decimal

    End Class

End Namespace
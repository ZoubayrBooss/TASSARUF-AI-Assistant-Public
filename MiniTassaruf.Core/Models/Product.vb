Namespace Models

    Public Class Product

        Public Property Id As Integer
        Public Property Code As String
        Public Property Name As String
        Public Property Description As String
        Public Property CategoryId As Integer?
        Public Property CategoryName As String
        Public Property UnitPrice As Decimal
        Public Property StockQuantity As Decimal
        Public Property IsActive As Boolean
        Public Property CreatedAt As DateTime

    End Class

End Namespace
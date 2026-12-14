Namespace AI
    Public Class KBIntent

        Public Property IntentID As Integer
        Public Property Title As String
        Public Property CanonicalAnswer As String
        Public Property Navigation As String
        Public Property CommonMistakes As String
        Public Property Keywords As List(Of String)
        Public Property RelatedTerms As List(Of String)

        Public Sub New()
            Keywords = New List(Of String)()
            RelatedTerms = New List(Of String)()
        End Sub

    End Class
End Namespace
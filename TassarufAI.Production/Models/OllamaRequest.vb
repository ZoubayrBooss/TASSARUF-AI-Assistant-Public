Public Class OllamaRequest
    Public Property model As String
    Public Property prompt As String
    Public Property stream As Boolean = True
    Public Property keep_alive As Integer = 300
    Public Property [stop] As String() = New String() {"User:", "Utilisateur:", "Question:", "Réponse:"}
End Class
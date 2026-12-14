Namespace Models
    ''' <summary>
    ''' Represents a logged-in user.
    ''' Exposed to the AI assistant for context.
    ''' </summary>
    Public Class UserInfo

        Public Property Id As Integer
        Public Property Username As String
        Public Property FullName As String
        Public Property IsActive As Boolean

    End Class
End Namespace
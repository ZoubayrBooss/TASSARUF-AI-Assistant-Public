Imports System.Runtime.Remoting.Contexts
Imports MiniTassaruf.Data
Imports MiniTassaruf.Core.AI
Namespace Models
    Public Class SessionContext
        Public Property Knowledge As New KnowledgeCache()
        ''' <summary>
        ''' Database connection details for this session.
        ''' </summary>
        Public Property ConnectionInfo As ConnectionInfo

        ''' <summary>
        ''' The currently logged-in user.
        ''' Nothing if not yet authenticated.
        ''' </summary>
        Public Property CurrentUser As UserInfo
        'Public Property UI As New UIContext

        'Public Property AI As New AIContext
        Public ReadOnly Property IsAuthenticated As Boolean
            Get
                Return CurrentUser IsNot Nothing
            End Get
        End Property
        ''' <summary>
        ''' Shared instance for cross-project access (set during login).
        ''' </summary>
        Public Shared Property Instance As SessionContext
    End Class
End Namespace

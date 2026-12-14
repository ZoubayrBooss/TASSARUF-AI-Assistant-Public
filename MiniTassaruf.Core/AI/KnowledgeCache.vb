Imports System.Collections.Generic

Namespace AI

    Public Class KnowledgeCache

        Public Property Intents As Dictionary(Of Integer, KBIntent)
        Public Property Questions As List(Of KBQuestion)
        Public Property Loaded As Boolean

        Public Sub New()
            Intents = New Dictionary(Of Integer, KBIntent)()
            Questions = New List(Of KBQuestion)()
            Loaded = False
        End Sub

    End Class

End Namespace
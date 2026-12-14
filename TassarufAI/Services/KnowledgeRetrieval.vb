Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports MiniTassaruf.Core.AI
Namespace Services

    Public Class KnowledgeRetrieval

        Private ReadOnly _cache As KnowledgeCache

        Public Sub New(cache As KnowledgeCache)
            If cache Is Nothing Then
                Throw New ArgumentNullException(NameOf(cache))
            End If
            _cache = cache
        End Sub

        Public Function FindSimilar(queryEmbedding As Single(), topN As Integer) As List(Of MatchResult)
            Dim results As New List(Of MatchResult)()

            If queryEmbedding Is Nothing OrElse queryEmbedding.Length = 0 Then
                Return results
            End If

            For Each question In _cache.Questions
                If question.Embedding IsNot Nothing AndAlso question.Embedding.Length > 0 Then
                    Dim score As Double = CosineSimilarity(queryEmbedding, question.Embedding)
                    results.Add(New MatchResult(question, score))
                End If
            Next

            Return results.OrderByDescending(Function(r) r.Score).Take(topN).ToList()
        End Function

        Public Function FindBestIntents(queryEmbedding As Single(), topN As Integer) As List(Of IntentMatchResult)
            Dim matches As List(Of MatchResult) = FindSimilar(queryEmbedding, topN * 3)

            Dim intentScores As New Dictionary(Of Integer, IntentMatchResult)()

            For Each match In matches
                Dim intentId As Integer = match.Question.IntentID

                If _cache.Intents.ContainsKey(intentId) Then
                    If Not intentScores.ContainsKey(intentId) OrElse
                       match.Score > intentScores(intentId).Score Then
                        intentScores(intentId) = New IntentMatchResult(
                            _cache.Intents(intentId),
                            match.Score,
                            match.Question
                        )
                    End If
                End If
            Next

            Return intentScores.Values.OrderByDescending(Function(r) r.Score).Take(topN).ToList()
        End Function

        Public Shared Function CosineSimilarity(a As Single(), b As Single()) As Double
            If a.Length <> b.Length Then
                Throw New ArgumentException("Vectors must have the same length.")
            End If

            Dim dotProduct As Double = 0
            Dim normA As Double = 0
            Dim normB As Double = 0

            For i As Integer = 0 To a.Length - 1
                dotProduct += a(i) * b(i)
                normA += a(i) * a(i)
                normB += b(i) * b(i)
            Next

            If normA = 0 OrElse normB = 0 Then
                Return 0
            End If

            Return dotProduct / (Math.Sqrt(normA) * Math.Sqrt(normB))
        End Function

    End Class

    Public Class MatchResult
        Public Property Question As KBQuestion
        Public Property Score As Double

        Public Sub New(question As KBQuestion, score As Double)
            Me.Question = question
            Me.Score = score
        End Sub
    End Class

    Public Class IntentMatchResult
        Public Property Intent As KBIntent
        Public Property Score As Double
        Public Property BestQuestion As KBQuestion

        Public Sub New(intent As KBIntent, score As Double, bestQuestion As KBQuestion)
            Me.Intent = intent
            Me.Score = score
            Me.BestQuestion = bestQuestion
        End Sub

        Public ReadOnly Property IsConfident As Boolean
            Get
                Return Score >= 0.6
            End Get
        End Property

        Public ReadOnly Property IsUncertain As Boolean
            Get
                Return Score < 0.6 AndAlso Score >= 0.35
            End Get
        End Property
    End Class

End Namespace
Imports System.Text.Json
Imports Microsoft.Data.SqlClient
Imports MiniTassaruf.Core.AI
Imports MiniTassaruf.Data
Public Class KnowledgeBase

    Private ReadOnly _database As DatabaseService

    Public ReadOnly Property Intents As New Dictionary(Of Integer, KBIntent)

    Public ReadOnly Property Questions As New List(Of KBQuestion)

    Public Sub New(database As DatabaseService)

        _database = database

    End Sub

    Public Async Function LoadAsync() As Task
        Await LoadIntents()
        Await LoadQuestions()
        Await LoadKeywords()
        Await LoadRelatedTerms()
    End Function
    Private Async Function LoadIntents() As Task

        Intents.Clear()

        Using cn = _database.GetAiConnection()

            Dim sql As String = "SELECT IntentID, Title, CanonicalAnswer, Navigation, CommonMistakes FROM Intents"

            Dim cmd As New SqlCommand(sql, cn)

            Using rd = Await cmd.ExecuteReaderAsync()

                While Await rd.ReadAsync()

                    Dim intent As New KBIntent With {
    .IntentID = rd.GetInt32(0),
    .Title = rd.GetString(1),
    .CanonicalAnswer = rd.GetString(2),
    .Navigation = If(rd.IsDBNull(3), "", rd.GetString(3)),
    .CommonMistakes = If(rd.IsDBNull(4), "", rd.GetString(4))
}

                    Intents(intent.IntentID) = intent

                End While

            End Using

        End Using

    End Function



    Private Async Function LoadQuestions() As Task

        Questions.Clear()

        Using cn = _database.GetAiConnection()
            Dim sql As String = "SELECT QuestionID, IntentID, QuestionText, Embedding FROM Questions"
            Dim cmd As New SqlCommand(sql, cn)

            Using rd = Await cmd.ExecuteReaderAsync()

                While Await rd.ReadAsync()

                    Dim q As New KBQuestion With {
                    .QuestionID = rd.GetInt32(0),
                    .IntentID = rd.GetInt32(1),
                    .Question = rd.GetString(2)
                }

                    ' Parse embedding from JSON if present
                    If Not rd.IsDBNull(3) Then
                        Dim embeddingJson As String = rd.GetString(3)
                        If Not String.IsNullOrWhiteSpace(embeddingJson) Then
                            Try
                                q.Embedding = JsonSerializer.Deserialize(Of Single())(embeddingJson)
                            Catch
                                ' Skip if embedding is malformed
                                q.Embedding = Nothing
                            End Try
                        End If
                    End If

                    Questions.Add(q)

                End While

                ' Link questions to their intents
                For Each q In Questions
                    If Intents.ContainsKey(q.IntentID) Then
                        q.Intent = Intents(q.IntentID)
                    End If
                Next

            End Using
        End Using

    End Function

    Private Async Function LoadKeywords() As Task
        Using cn = _database.GetAiConnection()
            Dim sql As String = "SELECT IntentID, Keyword FROM Keywords ORDER BY IntentID"
            Dim cmd As New SqlCommand(sql, cn)

            Using rd = Await cmd.ExecuteReaderAsync()
                While Await rd.ReadAsync()
                    Dim intentId As Integer = rd.GetInt32(0)
                    Dim keyword As String = rd.GetString(1)

                    If Intents.ContainsKey(intentId) Then
                        Intents(intentId).Keywords.Add(keyword)
                    End If
                End While
            End Using
        End Using
    End Function

    Private Async Function LoadRelatedTerms() As Task
        Using cn = _database.GetAiConnection()
            Dim sql As String = "SELECT IntentID, Term FROM RelatedTerms ORDER BY IntentID"
            Dim cmd As New SqlCommand(sql, cn)

            Using rd = Await cmd.ExecuteReaderAsync()
                While Await rd.ReadAsync()
                    Dim intentId As Integer = rd.GetInt32(0)
                    Dim term As String = rd.GetString(1)

                    If Intents.ContainsKey(intentId) Then
                        Intents(intentId).RelatedTerms.Add(term)
                    End If
                End While
            End Using
        End Using
    End Function

End Class
Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Collections.Generic
Public Class AIService
    Private _modelName As String
    Private ReadOnly _ollama As OllamaClient
    Private _erp As ERPConnector

    Public Sub New()
        _ollama = New OllamaClient()
        _modelName = "llama-tassaruf"
    End Sub

    Public Sub SetERP(connector As ERPConnector)
        _erp = connector
    End Sub

    Public Sub SetModel(model As String)
        _modelName = model
    End Sub

    Public Async Function AskAsync(
    question As String,
    onToken As Action(Of String)
) As Task

        Dim maxRetries As Integer = 2
        Dim retryCount As Integer = 0

        While retryCount <= maxRetries
            If retryCount > 0 Then
                onToken(vbCrLf & "--- 🔄 Nouvelle tentative... ---" & vbCrLf)
                Await Task.Delay(500)
            End If

            Dim wasRepeated As Boolean = Await GenerateOnce(question, onToken)

            If Not wasRepeated Then
                Return ' Success — no repetition
            End If

            retryCount += 1
        End While

        onToken(vbCrLf & "--- ⚠️ Je n'arrive pas à générer une réponse sans répétition. Veuillez reformuler votre question. ---")
    End Function

    Private Async Function GenerateOnce(
        question As String,
        onToken As Action(Of String)
    ) As Task(Of Boolean)

        Dim body As New OllamaRequest With {
            .model = _modelName,
            .prompt = question,
            .stream = True
        }

        Dim response = Await _ollama.GenerateAsync(body)
        Dim stream = Await response.Content.ReadAsStreamAsync()

        Dim recentTokens As New Queue(Of String)()
        Dim fullResponse As New Text.StringBuilder()
        Dim repeatCount As Integer = 0
        Const MAX_RECENT As Integer = 30
        Const REPEAT_THRESHOLD As Integer = 5
        Dim repeated As Boolean = False

        Using reader As New IO.StreamReader(stream)
            While True
                Dim line = Await reader.ReadLineAsync()
                If line Is Nothing Then Exit While
                If String.IsNullOrWhiteSpace(line) Then Continue While

                Dim chunk = JsonSerializer.Deserialize(Of OllamaResponse)(line)
                If chunk IsNot Nothing AndAlso chunk.response IsNot Nothing Then
                    Dim text As String = chunk.response
                    fullResponse.Append(text)

                    recentTokens.Enqueue(text)
                    If recentTokens.Count > MAX_RECENT Then recentTokens.Dequeue()

                    If recentTokens.Count >= 10 Then
                        Dim allTokens As String() = recentTokens.ToArray()
                        Dim last5 As String = String.Join("", allTokens, allTokens.Length - 5, 5)
                        Dim prev5 As String = String.Join("", allTokens, allTokens.Length - 10, 5)

                        If last5 = prev5 AndAlso last5.Length > 2 Then
                            repeatCount += 1
                            If repeatCount >= REPEAT_THRESHOLD Then
                                repeated = True
                                Exit While
                            End If
                        Else
                            repeatCount = 0
                        End If
                    End If

                    If repeatCount < REPEAT_THRESHOLD Then
                        onToken(text)
                    End If
                End If
            End While
        End Using

        Return repeated
    End Function

End Class
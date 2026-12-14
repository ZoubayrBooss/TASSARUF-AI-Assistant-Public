Imports System.Net.Http
Imports System.Text
Imports System.Text.Json

Public Class EmbeddingService

    Private ReadOnly _client As New HttpClient()

    Private Const MODEL As String = "bge-m3-small"

    Public Async Function EmbedAsync(text As String) As Task(Of Single())

        Dim body = New With {
            .model = MODEL,
            .input = text,
            .keep_alive = 300
        }

        Dim json = JsonSerializer.Serialize(body)

        Dim content As New StringContent(
            json,
            Encoding.UTF8,
            "application/json")

        Dim response =
            Await _client.PostAsync(
                "http://localhost:11434/api/embed",
                content)

        response.EnsureSuccessStatusCode()

        Dim responseText =
            Await response.Content.ReadAsStringAsync()

        Dim result =
            JsonSerializer.Deserialize(Of EmbedResponse)(responseText)

        Return result.embeddings(0)

    End Function

End Class
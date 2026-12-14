Imports System.Net.Http
Imports System.Text
Imports System.Text.Json

Public Class OllamaClient

    Private ReadOnly _client As HttpClient

    Public Sub New()
        _client = New HttpClient()
    End Sub

    Public Async Function GenerateAsync(request As OllamaRequest) As Task(Of HttpResponseMessage)

        Dim json = JsonSerializer.Serialize(request)

        Dim content As New StringContent(
            json,
            Encoding.UTF8,
            "application/json")

        Dim httpRequest As New HttpRequestMessage(
            HttpMethod.Post,
            "http://localhost:11434/api/generate")

        httpRequest.Content = content

        Return Await _client.SendAsync(
            httpRequest,
            HttpCompletionOption.ResponseHeadersRead)

    End Function
End Class
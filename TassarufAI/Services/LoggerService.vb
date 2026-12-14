Imports System.IO
Imports System.Windows
Imports Newtonsoft.Json
Namespace Services

    ''' <summary>
    ''' Logs AI interactions to daily JSON-lines files for debugging.
    ''' </summary>
    Public Class LoggerService

        Private ReadOnly _logFolder As String

        Public Sub New()
            _logFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "TassarufAI", "logs")

            If Not Directory.Exists(_logFolder) Then
                Directory.CreateDirectory(_logFolder)
            End If
        End Sub

        ''' <summary>
        ''' Logs a complete AI interaction.
        ''' </summary>
        Public Sub LogInteraction(entry As LogEntry)
            Try
                Dim fileName As String = "ai-" & DateTime.Now.ToString("yyyy-MM-dd") & ".log"
                Dim filePath As String = Path.Combine(_logFolder, fileName)

                Dim json As String = JsonConvert.SerializeObject(entry)
                File.AppendAllText(filePath, json & Environment.NewLine)
            Catch ex As Exception
                MessageBox.Show("Logging failed: " & ex.Message, "Logger Error")
            End Try
        End Sub

    End Class

    ''' <summary>
    ''' One log entry representing a single AI interaction.
    ''' </summary>
    Public Class LogEntry
        Public Property Timestamp As String
        Public Property UserName As String
        Public Property Language As String
        Public Property UserQuestion As String
        Public Property ClarifiedQuestion As String
        Public Property RetrievedIntentTitle As String
        Public Property RetrievalScore As Double
        Public Property ModelAnswer As String
        Public Property EmbedMs As Long
        Public Property RetrieveMs As Long
        Public Property QwenTTFTMs As Long
        Public Property TotalMs As Long
        Public Property HadError As Boolean
        Public Property ErrorMessage As String

    End Class

End Namespace
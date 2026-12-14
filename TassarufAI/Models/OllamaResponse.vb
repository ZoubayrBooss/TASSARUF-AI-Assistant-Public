Public Class OllamaResponse
    Public Property model As String
    Public Property response As String
    Public Property done As Boolean
    Public Property done_reason As String
    Public Property total_duration As Long
    Public Property prompt_eval_duration As Long
    Public Property eval_duration As Long
End Class
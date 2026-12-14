Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports TassarufAI
Imports MiniTassaruf.Core.AI
Namespace Services

    Public Class PromptBuilder

        Private _language As String = "fr"

        ''' <summary>
        ''' Sets the response language. "fr" or "ar".
        ''' </summary>
        Public Sub SetLanguage(language As String)
            _language = language
        End Sub

        Public Function Build(userQuestion As String,
                      matches As List(Of IntentMatchResult),
                      erpContext As String) As String

            Dim sb As New StringBuilder()
            Dim isArabic As Boolean = (_language = "ar")

            ' ============ SECTION 1: SYSTEM RULES (ENGLISH, ALWAYS FIRST) ============
            sb.AppendLine("You are Qwen, created by Alibaba Cloud. You are TASSARUF AI, assistant for the ERP TASSARUF TIJARI.")
            sb.AppendLine()
            sb.AppendLine("CRITICAL RULES:")
            sb.AppendLine("- Use ONLY the information provided in the 'KNOWLEDGE BASE' section below.")
            sb.AppendLine("- Reformat that information using your own words without changing the meaning.")
            sb.AppendLine("- Do NOT add any information not present in the KNOWLEDGE BASE.")
            sb.AppendLine("- If the KNOWLEDGE BASE is empty, say: 'Information not found in knowledge base.'")
            sb.AppendLine("- Do NOT invent procedures, menus, or features.")
            sb.AppendLine("- Do NOT repeat the same information multiple times.")
            sb.AppendLine("- Be concise and professional.")

            If isArabic Then
                sb.AppendLine("- Answer ONLY in Arabic. Never use French, English, or Chinese.")
            Else
                sb.AppendLine("- Answer ONLY in French. Never use Arabic, English, or Chinese.")
            End If
            sb.AppendLine()

            ' ============ SECTION 2: USER CONTEXT ============
            If Not String.IsNullOrWhiteSpace(erpContext) Then
                sb.AppendLine("## USER CONTEXT")
                sb.AppendLine(erpContext)
                sb.AppendLine()
            End If

            ' ============ SECTION 3: KNOWLEDGE BASE ============
            sb.AppendLine("## KNOWLEDGE BASE")
            sb.AppendLine()

            For Each match In matches
                Dim intent = match.Intent
                sb.AppendLine($"### Topic: {intent.Title}")

                ' The answer content stays in French/Arabic — that's what the model reformulates
                If isArabic Then
                    sb.AppendLine($"Approved Answer (Arabic): {intent.CanonicalAnswer}")
                Else
                    sb.AppendLine($"Approved Answer (French): {intent.CanonicalAnswer}")
                End If

                ' Navigation in original language
                If Not String.IsNullOrWhiteSpace(intent.Navigation) Then
                    sb.AppendLine($"Navigation: {intent.Navigation}")
                End If

                ' Common mistakes in original language
                If Not String.IsNullOrWhiteSpace(intent.CommonMistakes) Then
                    sb.AppendLine($"Common Mistakes: {intent.CommonMistakes}")
                End If

                ' Keywords
                If intent.Keywords IsNot Nothing AndAlso intent.Keywords.Count > 0 Then
                    sb.AppendLine($"Keywords: {String.Join(", ", intent.Keywords)}")
                End If

                ' Related terms
                If intent.RelatedTerms IsNot Nothing AndAlso intent.RelatedTerms.Count > 0 Then
                    sb.AppendLine($"Related Terms: {String.Join(", ", intent.RelatedTerms)}")
                End If

                sb.AppendLine()
            Next

            ' ============ SECTION 4: LOW CONFIDENCE (ENGLISH) ============
            Dim bestScore As Double = If(matches.Count > 0, matches(0).Score, 0)
            If bestScore < 0.6 Then
                sb.AppendLine("## LOW CONFIDENCE WARNING")
                sb.AppendLine("The match confidence is low. Acknowledge this and suggest the user rephrase their question.")
                If matches.Count > 1 Then
                    sb.AppendLine("Possible alternative questions:")
                    For Each match In matches.Take(3)
                        sb.AppendLine($"- {match.BestQuestion.Question}")
                    Next
                End If
                sb.AppendLine()
            End If

            ' ============ SECTION 5: USER QUESTION ============
            sb.AppendLine("## USER QUESTION")
            sb.AppendLine(userQuestion)
            sb.AppendLine()

            ' ============ SECTION 6: FINAL INSTRUCTION ============
            If isArabic Then
                sb.AppendLine("Now answer the USER QUESTION in Arabic using only the KNOWLEDGE BASE above.")
            Else
                sb.AppendLine("Now answer the USER QUESTION in French using only the KNOWLEDGE BASE above.")
            End If

            Return sb.ToString()
        End Function

        Public Function BuildWarmUpPrompt() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("You are TASSARUF AI, assistant for the ERP TASSARUF TIJARI.")
            sb.AppendLine("You answer in French by default.")
            sb.AppendLine("Confirm you are ready by saying exactly: 'Bonjour, je suis TASSARUF AI. Comment puis-je vous aider ?'")
            Return sb.ToString()
        End Function

    End Class

End Namespace
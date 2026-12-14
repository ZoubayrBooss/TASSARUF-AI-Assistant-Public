Imports System.Collections.Concurrent
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media
Imports System.Windows.Media.Animation
Imports System.Windows.Threading


Public Class AssistantPanel
        Inherits UserControl

        Private ReadOnly _typingPauseTimer As New DispatcherTimer()
        Private ReadOnly _typingQueue As New ConcurrentQueue(Of Char)
        Private ReadOnly _ai As New AIService()
        Private ReadOnly _typingTimer As New DispatcherTimer()
        Private ReadOnly _logger As New LoggerService()

        Private ReadOnly _thinkingMessages As String() = {
    "🤔 Thinking",
    "📖 Reading the documentation",
    "🔍 Looking for the best answer",
    "🧠 Connecting the information",
    "💡 Preparing my answer"
}

        Private _thinkingMessageIndex As Integer = 0
        Private _dotCount As Integer = 0
        Private ReadOnly _thinkingTimer As New DispatcherTimer()
        Private _thinkingIndex As Integer = 0
        Private _currentAITextBlock As TextBlock
        Private _thinkingBase As String = "Thinking"

        Private _cursorVisible As Boolean = True

        Private _streamStarted As Boolean = False
        Private _isSending As Boolean = False

        ' ---- AI Pipeline Services ----
        Private _knowledgeBase As KnowledgeBase
        Private _retrieval As KnowledgeRetrieval
        Private _promptBuilder As PromptBuilder
        Private _knowledgeLoaded As Boolean = False
        Public Sub New()
            InitializeComponent()

            _typingTimer.Interval = TimeSpan.FromMilliseconds(5)
            AddHandler _typingTimer.Tick, AddressOf TypingTimer_Tick
            ' Set initial theme toggle button state
            UpdateThemeButtonState()
            AddHandler Me.Loaded, AddressOf AssistantPanel_Loaded
        End Sub

        Private Sub FrenchButton_Click(sender As Object, e As RoutedEventArgs)
            Localization.Instance.SetLanguage(Localization.AppLanguage.French)
            If _promptBuilder IsNot Nothing Then
                _promptBuilder.SetLanguage("fr")
            End If
            UpdateSendIcon()
        End Sub
        Private Sub ArabicButton_Click(sender As Object, e As RoutedEventArgs)
            Localization.Instance.SetLanguage(Localization.AppLanguage.Arabic)
            If _promptBuilder IsNot Nothing Then
                _promptBuilder.SetLanguage("ar")
            End If
            UpdateSendIcon()
        End Sub

        ''' <summary>
        ''' Runs when the panel loads: loads knowledge base, warms up Qwen, displays greeting.
        ''' </summary>
        ''' <summary>
        ''' Runs when the panel loads: loads knowledge base, warms up Qwen, displays greeting.
        ''' </summary>
        Private Async Sub AssistantPanel_Loaded(sender As Object, e As RoutedEventArgs)
            If _knowledgeLoaded Then Return
            _knowledgeLoaded = True
            Try
                AppendMessage("Chargement de la base de connaissances...", isUser:=False)

                Dim config As AppConfig = AppSettings.Config
                Dim connStr As String = $"Server={config.ServerName};Database={config.DatabaseName};" &
                        $"User Id={config.SqlUsername};Password={config.SqlPassword};" &
                        $"TrustServerCertificate=True;Connect Timeout=10;"

                Dim dbService As New DatabaseService(connStr)
                _knowledgeBase = New KnowledgeBase(dbService)
                Await _knowledgeBase.LoadAsync()

                Dim cache As New KnowledgeCache()
                cache.Intents = _knowledgeBase.Intents
                cache.Questions = _knowledgeBase.Questions
                cache.Loaded = True
                _retrieval = New KnowledgeRetrieval(cache)
                _promptBuilder = New PromptBuilder()
                ' Remove the "loading" message
                If ChatMessages.Items.Count > 0 Then
                    ChatMessages.Items.RemoveAt(ChatMessages.Items.Count - 1)
                End If

                ' Step 3: Warm up both models
                Dim warmUpPrompt As String = _promptBuilder.BuildWarmUpPrompt()

                ' Warm up embedding model
                Dim embeddingService As New EmbeddingService()
                Await embeddingService.EmbedAsync("test")

                ' Warm up Qwen
                Await _ai.AskAsync(warmUpPrompt, Sub(token As String)
                                                 End Sub)

                ' Step 4: Display greeting
                AppendMessage("Bonjour, je suis TASSARUF AI. Comment puis-je vous aider ?", isUser:=False)

            Catch ex As Exception
                ' Write to log file
                Dim logPath As String = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "tassaruf_ai_startup_log.txt")
                System.IO.File.AppendAllText(logPath, DateTime.Now.ToString() & " - AssistantPanel ERROR: " & ex.ToString() & Environment.NewLine)

                Dispatcher.Invoke(Sub()
                                      AppendMessage("⚠️ Erreur lors de l'initialisation : " & ex.Message, isUser:=False)
                                  End Sub)
            End Try
        End Sub

        ' ===================== Theme switching =====================

        Private Sub ThemeToggleButton_Click(sender As Object, e As RoutedEventArgs)
            Dim button = TryCast(sender, Button)
            If button IsNot Nothing Then
                ' Toggle theme using the App's shared method
                App.ToggleTheme()

                ' Update button appearance based on new state
                UpdateThemeButtonState()

                ' Update all chat messages to reflect new theme
                UpdateChatMessagesTheme()
            End If
        End Sub

        Private Sub UpdateThemeButtonState()
            If ThemeToggleButton IsNot Nothing Then
                If App.IsDarkTheme Then
                    ThemeToggleButton.Content = "☀️"
                    ThemeToggleButton.ToolTip = "Switch to Light Mode"
                Else
                    ThemeToggleButton.Content = "🌙"
                    ThemeToggleButton.ToolTip = "Switch to Dark Mode"
                End If
            End If
        End Sub

        ' ===================== Update chat messages when theme changes =====================
        Private Sub UpdateSendIcon()
            Try
                ' Try to find the TextBlock in the template
                Dim template = SendButton.Template
                If template IsNot Nothing Then
                    Dim iconText = TryCast(template.FindName("SendIconText", SendButton), TextBlock)
                    If iconText IsNot Nothing Then
                        If Localization.Instance.CurrentLanguage = Localization.AppLanguage.Arabic Then
                            iconText.Text = "←"
                        Else
                            iconText.Text = "➤"
                        End If
                    End If
                End If
            Catch ex As Exception
                ' Fallback method
                If Localization.Instance.CurrentLanguage = Localization.AppLanguage.Arabic Then
                    SendButton.Content = "←"
                Else
                    SendButton.Content = "➤"
                End If
            End Try
        End Sub

        Private Sub UpdateChatMessagesTheme()
            Try
                ' Get theme-aware colors
                Dim userBg = TryCast(Application.Current.Resources("PrimaryBlue"), SolidColorBrush)
                Dim aiBg = TryCast(Application.Current.Resources("ChatBubbleAIBackground"), SolidColorBrush)
                Dim userText = TryCast(Application.Current.Resources("ChatBubbleUserText"), SolidColorBrush)
                Dim aiText = TryCast(Application.Current.Resources("ChatBubbleAIText"), SolidColorBrush)

                ' Fallback colors if resources not found
                If userBg Is Nothing Then userBg = New SolidColorBrush(Colors.Blue)
                If aiBg Is Nothing Then aiBg = New SolidColorBrush(Colors.WhiteSmoke)
                If userText Is Nothing Then userText = New SolidColorBrush(Colors.White)
                If aiText Is Nothing Then aiText = New SolidColorBrush(Colors.Black)

                ' Loop through all chat messages
                For Each item As Object In ChatMessages.Items
                    Dim border = TryCast(item, Border)
                    If border IsNot Nothing Then
                        ' Check if this is a user message by checking if the background is PrimaryBlue
                        Dim isUserMessage = False
                        Dim currentBg = TryCast(border.Background, SolidColorBrush)

                        If currentBg IsNot Nothing AndAlso userBg IsNot Nothing Then
                            ' Compare colors
                            If currentBg.Color = userBg.Color Then
                                isUserMessage = True
                            End If
                        End If

                        ' Update the background
                        If isUserMessage Then
                            border.Background = userBg
                        Else
                            border.Background = aiBg
                        End If

                        ' Update the text color
                        Dim textBlock = TryCast(border.Child, TextBlock)
                        If textBlock IsNot Nothing Then
                            If isUserMessage Then
                                textBlock.Foreground = userText
                            Else
                                textBlock.Foreground = aiText
                            End If
                        End If
                    End If
                Next
            Catch ex As Exception
                ' Silently handle any errors
                System.Diagnostics.Debug.WriteLine("Error updating chat messages: " & ex.Message)
            End Try
        End Sub
        Private Sub AppendMessage(text As String, isUser As Boolean)
            Try
                ' Get theme-aware colors from Application resources
                Dim userBg = TryCast(Application.Current.Resources("PrimaryBlue"), SolidColorBrush)
                Dim aiBg = TryCast(Application.Current.Resources("ChatBubbleAIBackground"), SolidColorBrush)
                Dim userText = TryCast(Application.Current.Resources("ChatBubbleUserText"), SolidColorBrush)
                Dim aiText = TryCast(Application.Current.Resources("ChatBubbleAIText"), SolidColorBrush)

                ' Fallback colors if resources not found
                If userBg Is Nothing Then userBg = New SolidColorBrush(Colors.Blue)
                If aiBg Is Nothing Then aiBg = New SolidColorBrush(Colors.WhiteSmoke)
                If userText Is Nothing Then userText = New SolidColorBrush(Colors.White)
                If aiText Is Nothing Then aiText = New SolidColorBrush(Colors.Black)

                Dim bubble As New Border With {
                .Background = If(isUser, userBg, aiBg),
                .CornerRadius = New CornerRadius(12),
                .Padding = New Thickness(12, 8, 12, 8),
                .Margin = New Thickness(0, 4, 0, 4),
                .HorizontalAlignment = If(isUser, HorizontalAlignment.Right, HorizontalAlignment.Left),
                .MaxWidth = 500
            }

                Dim tb As New TextBlock With {
                .Text = text,
                .TextWrapping = TextWrapping.Wrap,
                .Foreground = If(isUser, userText, aiText)
            }

                bubble.Child = tb
                ChatMessages.Items.Add(bubble)
                ChatScroll.ScrollToEnd()

            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("Error appending message: " & ex.Message)
            End Try
        End Sub
        ' ===================== Mascot reactions =====================

        Private Sub InputBox_TextChanged(sender As Object, e As TextChangedEventArgs)
            PlaceholderText.Visibility = If(InputBox.Text.Length = 0, Visibility.Visible, Visibility.Collapsed)

            _typingPauseTimer.Stop()
            If InputBox.Text.Length > 0 Then
                _typingPauseTimer.Start()
            End If
        End Sub
        Private Sub InputBox_KeyDown(sender As Object, e As KeyEventArgs)
            If e.Key = Key.Enter Then
                e.Handled = True
                SendMessage()
            End If
        End Sub

        Private Sub SendButton_Click(sender As Object, e As RoutedEventArgs)
            SendMessage()
        End Sub

        Private Sub SuggestionCard_Click(sender As Object, e As MouseButtonEventArgs)
            Dim border = TryCast(sender, Border)
            If border IsNot Nothing Then
                Dim index = CInt(border.Tag)
                InputBox.Text = Localization.Instance.GetSuggestion(index)
                SendMessage()
            End If
        End Sub


        ' ===================== Sending / AI response =====================
        Private Sub TypingTimer_Tick(sender As Object, e As EventArgs)

            If _currentAITextBlock Is Nothing Then Return

            Dim ch As Char

            If _typingQueue.TryDequeue(ch) Then

                _currentAITextBlock.Text =
            _currentAITextBlock.Text.TrimEnd("▋"c)

                _currentAITextBlock.Text &= ch

            End If

            _cursorVisible = Not _cursorVisible

            _currentAITextBlock.Text =
        _currentAITextBlock.Text.TrimEnd("▋"c)

            If _cursorVisible Then

                _currentAITextBlock.Text &= "▋"

            End If

        End Sub
        Private Sub Pulse(tb As TextBlock)

            Dim anim As New DoubleAnimation()

            anim.From = 0.4
            anim.To = 1.0
            anim.Duration = TimeSpan.FromMilliseconds(50)

            tb.BeginAnimation(TextBlock.OpacityProperty, anim)

        End Sub

        Private Async Sub SendMessage()

            Dim question = InputBox.Text.Trim()
            If question.Length = 0 Then Return
            If _isSending Then Return
            _isSending = True

            Dim swTotal As New Stopwatch()
            swTotal.Start()

            Dim swEmbed As New Stopwatch()
            Dim swRetrieve As New Stopwatch()
            Dim swQwen As New Stopwatch()
            Dim aiAnswer As String = ""
            Dim retrievedTitle As String = ""
            Dim retrievedScore As Double = 0
            Dim logError As String = ""

            _typingPauseTimer.Stop()
            AppendMessage(question, isUser:=True)
            InputBox.Text = String.Empty

            Dim result = AppendEmptyAIMessage()
            Dim bubble = result.Item1
            Dim aiTextBlock = result.Item2

            aiTextBlock.Text = _thinkingMessages(0)
            _thinkingIndex = 0
            _thinkingTimer.Stop()
            _thinkingTimer.Interval = TimeSpan.FromSeconds(1)
            RemoveHandler _thinkingTimer.Tick, AddressOf ThinkingTimer_Tick
            AddHandler _thinkingTimer.Tick, AddressOf ThinkingTimer_Tick
            _thinkingTimer.Tag = aiTextBlock
            _thinkingTimer.Start()

            Dim firstToken As Boolean = True

            Try
                Dim finalPrompt As String = question

                If _knowledgeLoaded AndAlso _retrieval IsNot Nothing AndAlso _promptBuilder IsNot Nothing Then
                    ' Embed
                    swEmbed.Start()
                    Dim embeddingService As New EmbeddingService()
                    Dim questionEmbedding As Single() = Await embeddingService.EmbedAsync(question)
                    swEmbed.Stop()

                    ' Retrieve
                    swRetrieve.Start()
                    Dim matches As List(Of IntentMatchResult) = _retrieval.FindBestIntents(questionEmbedding, 1)
                    swRetrieve.Stop()

                    If matches.Count > 0 Then
                        retrievedTitle = matches(0).Intent.Title
                        retrievedScore = matches(0).Score
                    End If

                    finalPrompt = _promptBuilder.Build(question, matches, "Utilisateur : Utilisateur TASSARUF")
                End If

                ' Qwen
                swQwen.Start()
                Await _ai.AskAsync(finalPrompt,
            Sub(token)
                Dispatcher.Invoke(Sub()
                                      If firstToken Then
                                          firstToken = False
                                          swQwen.Stop()
                                          _thinkingTimer.Stop()
                                          _streamStarted = True
                                          aiTextBlock.Text = ""
                                          _currentAITextBlock = aiTextBlock
                                          Pulse(aiTextBlock)
                                          _typingTimer.Start()
                                      End If
                                      For Each c In token
                                          _typingQueue.Enqueue(c)
                                      Next
                                      ChatScroll.ScrollToEnd()
                                  End Sub)
            End Sub)
                swQwen.Stop()

            Catch ex As Exception
                _thinkingTimer.Stop()
                aiTextBlock.Text = "❌ " & ex.Message
                logError = ex.Message
            End Try

            While Not _typingQueue.IsEmpty
                Await Task.Delay(10)
            End While

            _typingTimer.Stop()
            bubble.BeginAnimation(Border.OpacityProperty, Nothing)
            bubble.Opacity = 1
            _currentAITextBlock.Text = _currentAITextBlock.Text.TrimEnd("▋"c)

            ' Strip markdown
            If _currentAITextBlock IsNot Nothing Then
                Dim finalText As String = _currentAITextBlock.Text
                finalText = System.Text.RegularExpressions.Regex.Replace(finalText, "\*{1,2}([^*]+)\*{1,2}", "$1")
                finalText = System.Text.RegularExpressions.Regex.Replace(finalText, "#{1,3}\s?", "")
                _currentAITextBlock.Text = finalText
                aiAnswer = finalText
            End If

            swTotal.Stop()

            ' ---- Log the interaction ----
            Dim userNameLog As String = "Utilisateur TASSARUF"

            _logger.LogInteraction(New LogEntry With {
        .Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
        .UserName = userNameLog,
        .Language = If(Localization.Instance.CurrentLanguage = Localization.AppLanguage.Arabic, "ar", "fr"),
        .UserQuestion = question,
        .ClarifiedQuestion = "",
        .RetrievedIntentTitle = retrievedTitle,
        .RetrievalScore = retrievedScore,
        .ModelAnswer = aiAnswer,
        .EmbedMs = swEmbed.ElapsedMilliseconds,
        .RetrieveMs = swRetrieve.ElapsedMilliseconds,
        .QwenTTFTMs = swQwen.ElapsedMilliseconds,
        .TotalMs = swTotal.ElapsedMilliseconds,
        .HadError = (logError <> ""),
        .ErrorMessage = logError
    })

            _isSending = False
        End Sub

        Private Async Sub ThinkingTimer_Tick(sender As Object, e As EventArgs)

            Dim tb = TryCast(_thinkingTimer.Tag, TextBlock)

            If tb Is Nothing Then Return

            _dotCount = (_dotCount + 1) Mod 4

            tb.Text = _thinkingMessages(_thinkingMessageIndex) &
              New String("."c, _dotCount)

            If _dotCount = 0 Then

                Await FadeText(tb)

                _thinkingMessageIndex =
            (_thinkingMessageIndex + 1) Mod _thinkingMessages.Length

            End If

        End Sub

        Private Async Function FadeText(tb As TextBlock) As Task

            Dim fadeOut As New DoubleAnimation With {
        .To = 0.35,
        .Duration = TimeSpan.FromMilliseconds(250)
    }

            tb.BeginAnimation(TextBlock.OpacityProperty, fadeOut)

            Await Task.Delay(100)

            Dim fadeIn As New DoubleAnimation With {
        .To = 1,
        .Duration = TimeSpan.FromMilliseconds(250)
    }

            tb.BeginAnimation(TextBlock.OpacityProperty, fadeIn)

        End Function


        Private Function AppendEmptyAIMessage() As (Border, TextBlock)

            Dim aiBg = CType(Application.Current.Resources("ChatBubbleAIBackground"), SolidColorBrush)
            Dim aiText = CType(Application.Current.Resources("ChatBubbleAIText"), SolidColorBrush)

            Dim bubble As New Border With {
            .Background = aiBg,
            .CornerRadius = New CornerRadius(12),
            .Padding = New Thickness(12, 8, 12, 8),
            .Margin = New Thickness(0, 4, 0, 4),
            .HorizontalAlignment = HorizontalAlignment.Left,
            .MaxWidth = 500
        }
            Dim breathing As New DoubleAnimation()

            breathing.From = 0.85
            breathing.To = 1

            breathing.Duration = TimeSpan.FromSeconds(1.6)

            breathing.AutoReverse = True
            breathing.RepeatBehavior = RepeatBehavior.Forever

            bubble.BeginAnimation(Border.OpacityProperty, breathing)
            Dim tb As New TextBlock With {
            .Text = "",
            .TextWrapping = TextWrapping.Wrap,
            .Foreground = aiText
        }

            bubble.Child = tb

            ChatMessages.Items.Add(bubble)

            ChatScroll.ScrollToEnd()

            Return (bubble, tb)

        End Function
    End Class

Imports System.ComponentModel
Imports System.Windows

''' <summary>
''' Central place for all UI text. Everything in AssistantPanel.xaml binds to this,
''' so switching language updates the whole UI (and flips layout direction for Arabic).
''' </summary>
Public Class Localization
    Implements INotifyPropertyChanged

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged
    Public Event LanguageChanged()

    Private Shared ReadOnly _instance As New Localization()
    Public Shared ReadOnly Property Instance As Localization
        Get
            Return _instance
        End Get
    End Property

    Public Enum AppLanguage
        French
        Arabic
    End Enum

    Private _language As AppLanguage = AppLanguage.French
    Private _direction As FlowDirection = FlowDirection.LeftToRight

    Public Sub SetLanguage(lang As AppLanguage)
        _language = lang
        _direction = If(lang = AppLanguage.Arabic, FlowDirection.RightToLeft, FlowDirection.LeftToRight)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(Nothing)) ' Nothing = "refresh every bound property"
        RaiseEvent LanguageChanged()
    End Sub

    Public ReadOnly Property Direction As FlowDirection
        Get
            Return _direction
        End Get
    End Property

    Public ReadOnly Property CurrentLanguage As AppLanguage
        Get
            Return _language
        End Get
    End Property

    ' ===== UI strings =====

    Public ReadOnly Property Greeting As String
        Get
            Return If(_language = AppLanguage.Arabic, "مرحباً! أنا مساعد TASSARUF الذكي.", "Bonjour ! Je suis votre assistant TASSARUF IA.")
        End Get
    End Property

    Public ReadOnly Property HowCanIHelp As String
        Get
            Return If(_language = AppLanguage.Arabic, "كيف يمكنني مساعدتك اليوم؟", "Comment puis-je vous aider aujourd'hui ?")
        End Get
    End Property

    Public ReadOnly Property SubGreeting As String
        Get
            Return If(_language = AppLanguage.Arabic, "يمكنني مساعدتك بالمعلومات والشروحات والأسئلة العامة.", "Je peux vous aider avec des informations, des explications et des questions générales.")
        End Get
    End Property

    Public ReadOnly Property TryAsking As String
        Get
            Return If(_language = AppLanguage.Arabic, "جرّب أن تسألني مثلاً:", "Essayez par exemple de me demander :")
        End Get
    End Property

    Public ReadOnly Property Suggestion1 As String
        Get
            Return If(_language = AppLanguage.Arabic, "ما هو نظام TASSARUF ERP؟", "À quoi sert TASSARUF ERP ?")
        End Get
    End Property
    Public ReadOnly Property Suggestion2 As String
        Get
            Return If(_language = AppLanguage.Arabic, "اشرح عملية التحقق من الفواتير.", "Expliquez le processus de validation des factures.")
        End Get
    End Property
    Public ReadOnly Property Suggestion3 As String
        Get
            Return If(_language = AppLanguage.Arabic, "كيف أدير العملاء في النظام؟", "Comment gérer les clients dans le système ?")
        End Get
    End Property
    Public ReadOnly Property Suggestion4 As String
        Get
            Return If(_language = AppLanguage.Arabic, "ما هي أدوار وصلاحيات المستخدمين؟", "Quels sont les rôles et permissions des utilisateurs ?")
        End Get
    End Property

    Public ReadOnly Property InputPlaceholder As String
        Get
            Return If(_language = AppLanguage.Arabic, "اكتب سؤالك هنا...", "Tapez votre question ici...")
        End Get
    End Property

    Public ReadOnly Property Disclaimer As String
        Get
            Return If(_language = AppLanguage.Arabic, "قد يرتكب مساعد تصرف الذكي أخطاء. تحقق من المعلومات المهمة.", "L'assistant TASSARUF IA peut faire des erreurs. Vérifiez les informations importantes.")
        End Get
    End Property

    Public ReadOnly Property OnlineLabel As String
        Get
            Return If(_language = AppLanguage.Arabic, "متصل", "En ligne")
        End Get
    End Property

    Public Function GetSuggestion(index As Integer) As String
        Select Case index
            Case 1 : Return Suggestion1
            Case 2 : Return Suggestion2
            Case 3 : Return Suggestion3
            Case 4 : Return Suggestion4
            Case Else : Return String.Empty
        End Select
    End Function

End Class
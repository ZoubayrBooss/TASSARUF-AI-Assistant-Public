Imports MiniTassaruf.Core
Imports MiniTassaruf.Core.Models

Public Class ERPConnector

    Private ReadOnly _session As SessionContext

    Public Sub New(session As SessionContext)

        _session = session

    End Sub

    Public Function GetContext() As ERPContext

        Return New ERPContext With {
            .CurrentUser = _session.CurrentUser.FullName,
            .DatabaseName = _session.ConnectionInfo.ErpDatabaseName,
            .ServerName = _session.ConnectionInfo.ServerName
        }

    End Function

End Class
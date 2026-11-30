Imports System.Web.UI

''' <summary>Halaman dasar untuk halaman yang butuh login (web.config sudah menolak anonim).</summary>
Public Class BasePage
    Inherits Page

    Protected ReadOnly Property IsAdmin As Boolean
        Get
            Dim u = AuthService.CurrentUser()
            Return u IsNot Nothing AndAlso u.IsAdmin
        End Get
    End Property

    ' Perlindungan CSRF untuk postback WebForms: ViewState diikat ke user
    Protected Overrides Sub OnInit(e As EventArgs)
        If Context.User.Identity.IsAuthenticated Then ViewStateUserKey = Context.User.Identity.Name
        MyBase.OnInit(e)
    End Sub

End Class

Imports System.Web.Security

Partial Class MasterPage
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim u = AuthService.CurrentUser()
        If u IsNot Nothing Then lblUser.Text = Server.HtmlEncode(u.NamaLengkap & " (" & u.Role & ")") & " "
    End Sub

    Protected Sub btnLogout_Click(sender As Object, e As EventArgs)
        FormsAuthentication.SignOut()
        Response.Redirect("~/Login.aspx")
    End Sub

End Class

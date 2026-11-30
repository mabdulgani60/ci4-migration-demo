Imports System.Web.Security

Partial Class Login
    Inherits System.Web.UI.Page

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs)
        If txtUsername.Text.Trim() = "" OrElse txtPassword.Text = "" Then
            ShowError("Username dan password wajib diisi.")
            Return
        End If

        Try
            Dim user = AuthService.Login(txtUsername.Text, txtPassword.Text)
            If user Is Nothing Then
                ShowError("Username atau password salah.")
                Return
            End If
            AuthService.SignIn(user)

            ' Hanya terima returnUrl lokal (cegah open redirect)
            Dim returnUrl = Request.QueryString("ReturnUrl")
            If Not String.IsNullOrEmpty(returnUrl) AndAlso Url_IsLocal(returnUrl) Then
                Response.Redirect(returnUrl)
            Else
                Response.Redirect("~/Produk.aspx")
            End If
        Catch ex As Threading.ThreadAbortException
            Throw
        Catch ex As Exception
            ShowError("Tidak dapat terhubung ke database: " & ex.Message)
        End Try
    End Sub

    Private Function Url_IsLocal(url As String) As Boolean
        Return url.StartsWith("/") AndAlso Not url.StartsWith("//") AndAlso Not url.StartsWith("/\")
    End Function

    Private Sub ShowError(msg As String)
        lblError.Text = Server.HtmlEncode(msg)
        lblError.Visible = True
    End Sub

End Class

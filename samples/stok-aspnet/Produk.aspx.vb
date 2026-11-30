Imports System.Web.Script.Serialization

''' <summary>Padanan VB desktop: MainForm. Padanan CI4: Controllers/Produk.php (index, delete)</summary>
Partial Class ProdukList
    Inherits BasePage

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Session("flash") IsNot Nothing Then
                ShowMsg(CStr(Session("flash")), False)
                Session.Remove("flash")
            End If
            BindGrid()
        End If
    End Sub

    Protected Sub btnCari_Click(sender As Object, e As EventArgs)
        BindGrid()
    End Sub

    Protected Sub gv_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName <> "hapus" Then Return
        ' Hak akses dicek di server (di VB desktop hanya menonaktifkan tombol)
        If Not IsAdmin Then
            ShowMsg("Hanya admin yang boleh menghapus.", True)
            Return
        End If
        Try
            ProdukRepository.Delete(CInt(e.CommandArgument))
            ShowMsg("Produk dihapus.", False)
        Catch ex As Exception
            ShowMsg("Gagal menghapus: " & ex.Message, True)
        End Try
        BindGrid()
    End Sub

    Private Sub BindGrid()
        Try
            gv.DataSource = ProdukRepository.Search(txtCari.Text)
            gv.DataBind()
        Catch ex As Exception
            ShowMsg("Gagal memuat data: " & ex.Message, True)
        End Try
    End Sub

    ''' <summary>String JavaScript yang aman untuk confirm(). Encoding atribut HTML dilakukan oleh kontrol.</summary>
    Protected Function ConfirmText(nama As Object) As String
        Return New JavaScriptSerializer().Serialize("Hapus produk " & CStr(nama) & "?")
    End Function

    Private Sub ShowMsg(msg As String, isError As Boolean)
        lblMsg.Text = Server.HtmlEncode(msg)
        lblMsg.CssClass = If(isError, "alert err", "alert ok")
        lblMsg.Visible = True
    End Sub

End Class

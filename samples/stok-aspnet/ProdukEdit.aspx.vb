Imports System.Globalization

''' <summary>Padanan VB desktop: ProdukForm. Padanan CI4: Produk::create/store/edit/update</summary>
Partial Class ProdukEdit
    Inherits BasePage

    Private _produk As Produk

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim id As Integer
        If Not String.IsNullOrEmpty(Request.QueryString("id")) Then
            If Not Integer.TryParse(Request.QueryString("id"), id) Then Response.Redirect("~/Produk.aspx")
            _produk = ProdukRepository.Find(id)
            If _produk Is Nothing Then Response.Redirect("~/Produk.aspx")
        End If

        litJudul.Text = If(_produk Is Nothing, "Tambah Produk", "Ubah Produk")
        If Not IsPostBack AndAlso _produk IsNot Nothing Then
            txtKode.Text = _produk.Kode
            txtNama.Text = _produk.Nama
            txtKategori.Text = _produk.Kategori
            txtHarga.Text = _produk.Harga.ToString("0", CultureInfo.InvariantCulture)
            txtStok.Text = _produk.Stok.ToString(CultureInfo.InvariantCulture)
        End If
    End Sub

    Protected Sub btnSimpan_Click(sender As Object, e As EventArgs)
        Dim harga As Decimal, stok As Integer
        If Not Decimal.TryParse(txtHarga.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, harga) Then
            ShowError("Harga harus berupa angka.")
            Return
        End If
        If Not Integer.TryParse(txtStok.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, stok) Then
            ShowError("Stok harus berupa bilangan bulat.")
            Return
        End If

        Dim p As New Produk With {
            .Id = If(_produk Is Nothing, 0, _produk.Id),
            .Kode = txtKode.Text,
            .Nama = txtNama.Text,
            .Kategori = txtKategori.Text,
            .Harga = harga,
            .Stok = stok
        }
        Dim err = p.Validate()
        If err IsNot Nothing Then
            ShowError(err)
            Return
        End If

        Try
            If _produk Is Nothing Then
                ProdukRepository.Insert(p)
                Session("flash") = "Produk ditambahkan."
            Else
                ProdukRepository.Update(p)
                Session("flash") = "Produk diperbarui."
            End If
            Response.Redirect("~/Produk.aspx")
        Catch ex As Threading.ThreadAbortException
            Throw
        Catch ex As Exception
            If ProdukRepository.IsDuplicate(ex) Then
                ShowError("Kode '" & p.Kode.Trim() & "' sudah dipakai produk lain.")
            Else
                ShowError("Gagal menyimpan: " & ex.Message)
            End If
        End Try
    End Sub

    Private Sub ShowError(msg As String)
        lblError.Text = Server.HtmlEncode(msg)
        lblError.Visible = True
    End Sub

End Class

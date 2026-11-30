Imports StokVB.Models
Imports StokVB.Services

Namespace Forms

    ''' <summary>Dialog tambah/ubah produk. Padanan CI4: view produk/form.php + Produk::store()/update()</summary>
    Friend Class ProdukForm
        Inherits Form

        Private ReadOnly _produk As Produk
        Private ReadOnly _isNew As Boolean

        Private ReadOnly txtKode As New TextBox() With {.Dock = DockStyle.Fill, .MaxLength = 20}
        Private ReadOnly txtNama As New TextBox() With {.Dock = DockStyle.Fill, .MaxLength = 100}
        Private ReadOnly txtKategori As New TextBox() With {.Dock = DockStyle.Fill, .MaxLength = 50}
        Private ReadOnly numHarga As New NumericUpDown() With {
            .Dock = DockStyle.Fill, .Maximum = 999999999999D, .DecimalPlaces = 0, .ThousandsSeparator = True}
        Private ReadOnly numStok As New NumericUpDown() With {
            .Dock = DockStyle.Fill, .Maximum = 2000000000D, .ThousandsSeparator = True}
        Private ReadOnly btnSimpan As New Button() With {.Text = "Simpan", .AutoSize = True}
        Private ReadOnly btnBatal As New Button() With {.Text = "Batal", .AutoSize = True, .DialogResult = DialogResult.Cancel}

        ''' <param name="produk">Nothing = tambah baru; objek = ubah.</param>
        Public Sub New(produk As Produk)
            _isNew = produk Is Nothing
            _produk = If(produk, New Produk())

            Text = If(_isNew, "Tambah Produk", "Ubah Produk")
            AutoScaleMode = AutoScaleMode.Dpi
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            ClientSize = New Size(380, 250)
            AcceptButton = btnSimpan
            CancelButton = btnBatal

            Dim grid As New TableLayoutPanel() With {
                .Dock = DockStyle.Fill, .Padding = New Padding(16), .ColumnCount = 2, .RowCount = 6}
            grid.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            Dim labels = {"Kode", "Nama", "Kategori", "Harga", "Stok"}
            Dim inputs As Control() = {txtKode, txtNama, txtKategori, numHarga, numStok}
            For i = 0 To labels.Length - 1
                grid.Controls.Add(New Label() With {.Text = labels(i), .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, i)
                grid.Controls.Add(inputs(i), 1, i)
            Next

            Dim buttons As New FlowLayoutPanel() With {
                .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .AutoSize = True}
            buttons.Controls.Add(btnBatal)
            buttons.Controls.Add(btnSimpan)
            grid.Controls.Add(buttons, 1, 5)
            Controls.Add(grid)

            txtKode.Text = _produk.Kode
            txtNama.Text = _produk.Nama
            txtKategori.Text = _produk.Kategori
            numHarga.Value = _produk.Harga
            numStok.Value = _produk.Stok

            AddHandler btnSimpan.Click, AddressOf OnSimpanClick
        End Sub

        Private Sub OnSimpanClick(sender As Object, e As EventArgs)
            _produk.Kode = txtKode.Text
            _produk.Nama = txtNama.Text
            _produk.Kategori = txtKategori.Text
            _produk.Harga = numHarga.Value
            _produk.Stok = CInt(numStok.Value)

            Dim err = _produk.Validate()
            If err IsNot Nothing Then
                MessageBox.Show(err, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                If _isNew Then
                    ProdukRepository.Insert(_produk)
                Else
                    ProdukRepository.Update(_produk)
                End If
                DialogResult = DialogResult.OK
            Catch ex As Exception
                If ProdukRepository.IsDuplicate(ex) Then
                    MessageBox.Show("Kode '" & _produk.Kode.Trim() & "' sudah dipakai produk lain.",
                                    "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtKode.Focus()
                Else
                    MessageBox.Show("Gagal menyimpan:" & vbCrLf & ex.Message,
                                    "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Try
        End Sub

    End Class

End Namespace

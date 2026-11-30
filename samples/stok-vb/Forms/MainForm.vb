Imports StokVB.Models
Imports StokVB.Services

Namespace Forms

    ''' <summary>Daftar produk + aksi CRUD. Padanan CI4: Controllers/Produk.php + view produk/index.php</summary>
    Friend Class MainForm
        Inherits Form

        Private ReadOnly txtCari As New TextBox() With {.Width = 220, .PlaceholderText = "Cari kode / nama / kategori"}
        Private ReadOnly btnTambah As New Button() With {.Text = "Tambah", .AutoSize = True}
        Private ReadOnly btnUbah As New Button() With {.Text = "Ubah", .AutoSize = True}
        Private ReadOnly btnHapus As New Button() With {.Text = "Hapus", .AutoSize = True}
        Private ReadOnly btnKeluar As New Button() With {.Text = "Keluar", .AutoSize = True}
        Private ReadOnly grid As New DataGridView() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoGenerateColumns = False,
            .RowHeadersVisible = False,
            .BackgroundColor = SystemColors.Window
        }
        Private ReadOnly lblStatus As New ToolStripStatusLabel()

        Public Sub New()
            Text = "StokVB - Data Produk"
            AutoScaleMode = AutoScaleMode.Dpi
            StartPosition = FormStartPosition.CenterScreen
            ClientSize = New Size(760, 460)
            MinimumSize = New Size(640, 360)

            BuildColumns()

            Dim bar As New FlowLayoutPanel() With {
                .Dock = DockStyle.Top, .AutoSize = True, .Padding = New Padding(8), .WrapContents = False}
            bar.Controls.AddRange({btnTambah, btnUbah, btnHapus, txtCari, btnKeluar})
            txtCari.Margin = New Padding(16, 4, 3, 3)

            Dim status As New StatusStrip()
            status.Items.Add(lblStatus)

            ' Urutan Add menentukan docking: Fill dulu, lalu Top/Bottom
            Controls.Add(grid)
            Controls.Add(bar)
            Controls.Add(status)

            Dim u = Session.CurrentUser
            lblStatus.Text = $"Login: {u.NamaLengkap} ({u.Role})"
            ' Hak akses: hanya admin boleh menghapus. Padanan CI4: filter role / cek di controller.
            btnHapus.Enabled = u.IsAdmin

            AddHandler btnTambah.Click, Sub() TambahProduk()
            AddHandler btnUbah.Click, Sub() UbahProduk()
            AddHandler btnHapus.Click, Sub() HapusProduk()
            AddHandler btnKeluar.Click, Sub() Close()
            AddHandler grid.CellDoubleClick, Sub(s, e) If e.RowIndex >= 0 Then UbahProduk()
            AddHandler txtCari.TextChanged, Sub() LoadData()
            AddHandler Shown, Sub() LoadData()
        End Sub

        Private Sub BuildColumns()
            grid.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Kode", .HeaderText = "Kode", .Width = 90})
            grid.Columns.Add(New DataGridViewTextBoxColumn() With {
                .DataPropertyName = "Nama", .HeaderText = "Nama", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill})
            grid.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Kategori", .HeaderText = "Kategori", .Width = 110})
            Dim harga As New DataGridViewTextBoxColumn() With {.DataPropertyName = "Harga", .HeaderText = "Harga", .Width = 110}
            harga.DefaultCellStyle.Format = "N0"
            harga.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            grid.Columns.Add(harga)
            Dim stok As New DataGridViewTextBoxColumn() With {.DataPropertyName = "Stok", .HeaderText = "Stok", .Width = 70}
            stok.DefaultCellStyle.Format = "N0"
            stok.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            grid.Columns.Add(stok)
        End Sub

        Private Sub LoadData()
            Try
                Dim selectedId = SelectedProduk()?.Id
                grid.DataSource = ProdukRepository.Search(txtCari.Text)
                If selectedId.HasValue Then
                    For Each row As DataGridViewRow In grid.Rows
                        If DirectCast(row.DataBoundItem, Produk).Id = selectedId.Value Then
                            row.Selected = True
                            Exit For
                        End If
                    Next
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data:" & vbCrLf & ex.Message,
                                "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function SelectedProduk() As Produk
            If grid.CurrentRow Is Nothing Then Return Nothing
            Return TryCast(grid.CurrentRow.DataBoundItem, Produk)
        End Function

        Private Sub TambahProduk()
            Using f As New ProdukForm(Nothing)
                If f.ShowDialog(Me) = DialogResult.OK Then LoadData()
            End Using
        End Sub

        Private Sub UbahProduk()
            Dim p = SelectedProduk()
            If p Is Nothing Then
                MessageBox.Show("Pilih produk yang akan diubah.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Using f As New ProdukForm(p)
                If f.ShowDialog(Me) = DialogResult.OK Then LoadData()
            End Using
        End Sub

        Private Sub HapusProduk()
            If Not Session.CurrentUser.IsAdmin Then Return
            Dim p = SelectedProduk()
            If p Is Nothing Then
                MessageBox.Show("Pilih produk yang akan dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show($"Hapus produk '{p.Nama}'?", "Konfirmasi",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
            Try
                ProdukRepository.Delete(p.Id)
                LoadData()
            Catch ex As Exception
                MessageBox.Show("Gagal menghapus:" & vbCrLf & ex.Message,
                                "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

    End Class

End Namespace

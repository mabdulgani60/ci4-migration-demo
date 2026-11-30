Namespace Models

    ''' <summary>Padanan CI4: app/Entities/Produk.php</summary>
    Friend Class Produk
        Public Property Id As Integer
        Public Property Kode As String = ""
        Public Property Nama As String = ""
        Public Property Kategori As String = ""
        Public Property Harga As Decimal
        Public Property Stok As Integer

        ''' <summary>Aturan validasi. Padanan CI4: $validationRules di ProdukModel.</summary>
        Public Function Validate() As String
            If Kode.Trim() = "" Then Return "Kode wajib diisi."
            If Kode.Trim().Length > 20 Then Return "Kode maksimal 20 karakter."
            If Nama.Trim() = "" Then Return "Nama wajib diisi."
            If Harga < 0 Then Return "Harga tidak boleh negatif."
            If Stok < 0 Then Return "Stok tidak boleh negatif."
            Return Nothing
        End Function
    End Class

End Namespace

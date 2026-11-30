''' <summary>Padanan VB desktop: Models/User.vb. Padanan CI4: app/Entities/User.php</summary>
Public Class AppUser
    Public Property Id As Integer
    Public Property Username As String = ""
    Public Property PasswordHash As String = ""
    Public Property NamaLengkap As String = ""
    Public Property Role As String = "staff"
    Public Property Aktif As Boolean = True

    Public ReadOnly Property IsAdmin As Boolean
        Get
            Return Role = "admin"
        End Get
    End Property
End Class

''' <summary>Padanan VB desktop: Models/Produk.vb. Padanan CI4: app/Entities/Produk.php</summary>
Public Class Produk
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

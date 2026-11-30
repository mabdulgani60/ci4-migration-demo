Imports System.Collections.Generic
Imports MySql.Data.MySqlClient

''' <summary>Padanan VB desktop: ProdukRepository. Padanan CI4: app/Models/ProdukModel.php</summary>
Public Module ProdukRepository

    Private Const SelectCols As String = "id, kode, nama, kategori, harga, stok"

    Private Function Map(rd As MySqlDataReader) As Produk
        Return New Produk With {
            .Id = rd.GetInt32("id"),
            .Kode = rd.GetString("kode"),
            .Nama = rd.GetString("nama"),
            .Kategori = rd.GetString("kategori"),
            .Harga = rd.GetDecimal("harga"),
            .Stok = rd.GetInt32("stok")
        }
    End Function

    ''' <summary>READ (daftar). keyword kosong = semua.</summary>
    Public Function Search(keyword As String) As List(Of Produk)
        Dim list As New List(Of Produk)
        Using conn = Db.Open()
            Using cmd As New MySqlCommand(
                "SELECT " & SelectCols & " FROM produk WHERE kode LIKE @k OR nama LIKE @k OR kategori LIKE @k ORDER BY kode", conn)
                cmd.Parameters.AddWithValue("@k", "%" & keyword.Trim() & "%")
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        list.Add(Map(rd))
                    End While
                End Using
            End Using
        End Using
        Return list
    End Function

    ''' <summary>READ (satu baris). Nothing bila tidak ada.</summary>
    Public Function Find(id As Integer) As Produk
        Using conn = Db.Open()
            Using cmd As New MySqlCommand("SELECT " & SelectCols & " FROM produk WHERE id=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                Using rd = cmd.ExecuteReader()
                    Return If(rd.Read(), Map(rd), Nothing)
                End Using
            End Using
        End Using
    End Function

    ''' <summary>CREATE</summary>
    Public Sub Insert(p As Produk)
        Using conn = Db.Open()
            Using cmd As New MySqlCommand(
                "INSERT INTO produk (kode, nama, kategori, harga, stok) VALUES (@kode, @nama, @kategori, @harga, @stok)", conn)
                Bind(cmd, p)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ''' <summary>UPDATE</summary>
    Public Sub Update(p As Produk)
        Using conn = Db.Open()
            Using cmd As New MySqlCommand(
                "UPDATE produk SET kode=@kode, nama=@nama, kategori=@kategori, harga=@harga, stok=@stok, updated_at=NOW() WHERE id=@id", conn)
                Bind(cmd, p)
                cmd.Parameters.AddWithValue("@id", p.Id)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ''' <summary>DELETE</summary>
    Public Sub Delete(id As Integer)
        Using conn = Db.Open()
            Using cmd As New MySqlCommand("DELETE FROM produk WHERE id=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub Bind(cmd As MySqlCommand, p As Produk)
        cmd.Parameters.AddWithValue("@kode", p.Kode.Trim())
        cmd.Parameters.AddWithValue("@nama", p.Nama.Trim())
        cmd.Parameters.AddWithValue("@kategori", p.Kategori.Trim())
        cmd.Parameters.AddWithValue("@harga", p.Harga)
        cmd.Parameters.AddWithValue("@stok", p.Stok)
    End Sub

    ''' <summary>True bila error MySQL adalah duplikat unique key (kode sudah dipakai).</summary>
    Public Function IsDuplicate(ex As Exception) As Boolean
        Dim mex = TryCast(ex, MySqlException)
        Return mex IsNot Nothing AndAlso mex.Number = 1062
    End Function

End Module

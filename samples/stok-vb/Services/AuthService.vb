Imports MySqlConnector
Imports StokVB.Data
Imports StokVB.Models

Namespace Services

    ''' <summary>Padanan CI4: Controllers/Auth.php (login) + Models/UserModel.php</summary>
    Friend Module AuthService

        ''' <summary>Mengembalikan User bila kredensial benar, Nothing bila salah/nonaktif.</summary>
        Friend Function Login(username As String, password As String) As User
            Using conn = Db.Open()
                Using cmd As New MySqlCommand(
                    "SELECT id, username, password_hash, nama_lengkap, role, aktif FROM users WHERE username = @u LIMIT 1", conn)
                    cmd.Parameters.AddWithValue("@u", username.Trim())
                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then Return Nothing
                        Dim u As New User With {
                            .Id = rd.GetInt32("id"),
                            .Username = rd.GetString("username"),
                            .PasswordHash = rd.GetString("password_hash"),
                            .NamaLengkap = rd.GetString("nama_lengkap"),
                            .Role = rd.GetString("role"),
                            .Aktif = rd.GetBoolean("aktif")
                        }
                        If Not u.Aktif Then Return Nothing
                        ' Verify juga membaca hash $2y$ buatan PHP password_hash()
                        If Not BCrypt.Net.BCrypt.Verify(password, u.PasswordHash) Then Return Nothing
                        Return u
                    End Using
                End Using
            End Using
        End Function

    End Module

End Namespace

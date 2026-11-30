Imports System.Web
Imports System.Web.Security
Imports MySql.Data.MySqlClient

''' <summary>Login + akses user aktif. Padanan VB desktop: AuthService + Session. Padanan CI4: Controllers/Auth.php</summary>
Public Module AuthService

    ''' <summary>Mengembalikan AppUser bila kredensial benar, Nothing bila salah/nonaktif.</summary>
    Public Function Login(username As String, password As String) As AppUser
        Using conn = Db.Open()
            Using cmd As New MySqlCommand(
                "SELECT id, username, password_hash, nama_lengkap, role, aktif FROM users WHERE username = @u LIMIT 1", conn)
                cmd.Parameters.AddWithValue("@u", username.Trim())
                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return Nothing
                    Dim u As New AppUser With {
                        .Id = rd.GetInt32("id"),
                        .Username = rd.GetString("username"),
                        .PasswordHash = rd.GetString("password_hash"),
                        .NamaLengkap = rd.GetString("nama_lengkap"),
                        .Role = rd.GetString("role"),
                        .Aktif = Convert.ToInt32(rd("aktif")) <> 0
                    }
                    If Not u.Aktif Then Return Nothing
                    ' Verify juga membaca hash $2y$ buatan PHP password_hash()
                    If Not BCrypt.Net.BCrypt.Verify(password, u.PasswordHash) Then Return Nothing
                    Return u
                End Using
            End Using
        End Using
    End Function

    ''' <summary>Pasang cookie Forms Authentication; role dan nama disimpan di tiket (terenkripsi).</summary>
    Public Sub SignIn(user As AppUser)
        Dim ticket As New FormsAuthenticationTicket(
            1, user.Username, DateTime.Now, DateTime.Now.AddMinutes(120), False, user.Role & "|" & user.NamaLengkap)
        Dim cookie As New HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket)) With {
            .HttpOnly = True
        }
        HttpContext.Current.Response.Cookies.Add(cookie)
    End Sub

    ''' <summary>User yang sedang login (dari tiket), Nothing bila belum login.</summary>
    Public Function CurrentUser() As AppUser
        Dim ctx = HttpContext.Current
        If ctx Is Nothing OrElse Not ctx.User.Identity.IsAuthenticated Then Return Nothing
        Dim fi = TryCast(ctx.User.Identity, FormsIdentity)
        If fi Is Nothing Then Return Nothing
        Dim parts = fi.Ticket.UserData.Split(New Char() {"|"c}, 2)
        Return New AppUser With {
            .Username = fi.Name,
            .Role = parts(0),
            .NamaLengkap = If(parts.Length > 1, parts(1), fi.Name)
        }
    End Function

End Module

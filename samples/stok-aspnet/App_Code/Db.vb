Imports System.Configuration
Imports MySql.Data.MySqlClient

''' <summary>Pabrik koneksi. Padanan VB desktop: Data/Db.vb. Padanan CI4: app/Config/Database.php + .env</summary>
Public Module Db

    Private ReadOnly Property ConnStr As String
        Get
            Dim fromEnv = Environment.GetEnvironmentVariable("STOKASP_CONN")
            If Not String.IsNullOrEmpty(fromEnv) Then Return fromEnv
            Return ConfigurationManager.ConnectionStrings("Stok").ConnectionString
        End Get
    End Property

    Public Function Open() As MySqlConnection
        Dim conn As New MySqlConnection(ConnStr)
        conn.Open()
        Return conn
    End Function

End Module

Imports System.IO
Imports System.Text.Json
Imports MySqlConnector

Namespace Data

    ''' <summary>Pabrik koneksi. Padanan CI4: app/Config/Database.php + .env</summary>
    Friend Module Db

        Private _connStr As String

        Private ReadOnly Property ConnStr As String
            Get
                If _connStr Is Nothing Then
                    ' Env var STOKVB_CONN menang atas appsettings.json (padanan .env di CI4)
                    _connStr = Environment.GetEnvironmentVariable("STOKVB_CONN")
                    If String.IsNullOrEmpty(_connStr) Then
                        Dim path = IO.Path.Combine(AppContext.BaseDirectory, "appsettings.json")
                        Using doc = JsonDocument.Parse(File.ReadAllText(path))
                            _connStr = doc.RootElement.GetProperty("ConnectionString").GetString()
                        End Using
                    End If
                End If
                Return _connStr
            End Get
        End Property

        Friend Function Open() As MySqlConnection
            Dim conn As New MySqlConnection(ConnStr)
            conn.Open()
            Return conn
        End Function

    End Module

End Namespace

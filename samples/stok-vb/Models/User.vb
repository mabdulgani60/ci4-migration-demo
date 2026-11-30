Namespace Models

    ''' <summary>Padanan CI4: app/Entities/User.php</summary>
    Friend Class User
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

End Namespace

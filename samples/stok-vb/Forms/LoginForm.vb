Imports StokVB.Services

Namespace Forms

    ''' <summary>Padanan CI4: view auth/login.php + Auth::attemptLogin()</summary>
    Friend Class LoginForm
        Inherits Form

        Private ReadOnly txtUser As New TextBox() With {.Dock = DockStyle.Fill}
        Private ReadOnly txtPass As New TextBox() With {.Dock = DockStyle.Fill, .UseSystemPasswordChar = True}
        Private ReadOnly lblError As New Label() With {.Dock = DockStyle.Fill, .ForeColor = Color.Firebrick, .AutoSize = True}
        Private ReadOnly btnLogin As New Button() With {.Text = "Masuk", .AutoSize = True}
        Private ReadOnly btnCancel As New Button() With {.Text = "Batal", .AutoSize = True, .DialogResult = DialogResult.Cancel}

        Public Sub New()
            Text = "StokVB - Login"
            AutoScaleMode = AutoScaleMode.Dpi
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            StartPosition = FormStartPosition.CenterScreen
            ClientSize = New Size(340, 170)
            AcceptButton = btnLogin
            CancelButton = btnCancel

            Dim grid As New TableLayoutPanel() With {
                .Dock = DockStyle.Fill, .Padding = New Padding(16), .ColumnCount = 2, .RowCount = 4}
            grid.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            grid.Controls.Add(New Label() With {.Text = "Username", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 0)
            grid.Controls.Add(txtUser, 1, 0)
            grid.Controls.Add(New Label() With {.Text = "Password", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 1)
            grid.Controls.Add(txtPass, 1, 1)
            grid.Controls.Add(lblError, 1, 2)

            Dim buttons As New FlowLayoutPanel() With {
                .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .AutoSize = True}
            buttons.Controls.Add(btnCancel)
            buttons.Controls.Add(btnLogin)
            grid.Controls.Add(buttons, 1, 3)
            Controls.Add(grid)

            AddHandler btnLogin.Click, AddressOf OnLoginClick
        End Sub

        Private Sub OnLoginClick(sender As Object, e As EventArgs)
            lblError.Text = ""
            If txtUser.Text.Trim() = "" OrElse txtPass.Text = "" Then
                lblError.Text = "Username dan password wajib diisi."
                Return
            End If

            Try
                Dim user = AuthService.Login(txtUser.Text, txtPass.Text)
                If user Is Nothing Then
                    lblError.Text = "Username atau password salah."
                    txtPass.Clear()
                    txtPass.Focus()
                    Return
                End If
                Session.CurrentUser = user
                DialogResult = DialogResult.OK
            Catch ex As Exception
                MessageBox.Show("Tidak dapat terhubung ke database:" & vbCrLf & ex.Message,
                                "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

    End Class

End Namespace

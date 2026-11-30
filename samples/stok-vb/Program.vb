Imports StokVB.Forms

Friend Module Program

    <STAThread()>
    Friend Sub Main(args As String())
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        ' Alur: Login -> MainForm. Padanan CI4: filter 'auth' sebelum controller.
        Using login As New LoginForm()
            If login.ShowDialog() <> DialogResult.OK Then Return
        End Using
        Application.Run(New MainForm())
    End Sub

End Module

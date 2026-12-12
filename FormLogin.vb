Public Class FormLogin

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GayaTombol(btnLogin, WarnaUtama)
        GayaTombolGaris(btnKeluar)

        ' Siapkan database saat aplikasi pertama kali dibuka
        Try
            Cursor = Cursors.WaitCursor
            SiapkanDatabase()
        Catch ex As Exception
            MessageBox.Show("Gagal menyiapkan database:" & vbCrLf & ex.Message,
                            "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Close()
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim user As String = txtUsername.Text.Trim()
        Dim pass As String = txtPassword.Text

        ' Validasi input kosong
        If user = "" Or pass = "" Then
            MessageBox.Show("Username dan password wajib diisi.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return
        End If

        ' Cari pengguna di database
        Dim hasil As DataTable = AmbilTabel(
            "SELECT IdPengguna, Username, Password, Peran FROM Pengguna WHERE Username = @user",
            Param("@user", user))

        ' Password dibandingkan dengan huruf besar/kecil yang persis sama
        If hasil.Rows.Count = 0 OrElse CStr(hasil.Rows(0)("Password")) <> pass Then
            MessageBox.Show("Username atau password salah.", "Login Gagal",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
            Return
        End If

        ' Simpan data sesi lalu buka menu utama
        Dim baris As DataRow = hasil.Rows(0)
        Sesi.IdPengguna = CInt(baris("IdPengguna"))
        Sesi.Username = CStr(baris("Username"))
        Sesi.Peran = CStr(baris("Peran"))

        txtPassword.Clear()
        Hide()
        Dim menuUtama As New FormUtama()
        menuUtama.FormLoginAsal = Me
        menuUtama.Show()
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Close()
    End Sub

    Private Sub chkTampil_CheckedChanged(sender As Object, e As EventArgs) Handles chkTampil.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkTampil.Checked
    End Sub

    ''' <summary>Dipanggil FormUtama saat logout agar form login tampil kembali.</summary>
    Public Sub TampilkanLagi()
        txtUsername.Clear()
        txtPassword.Clear()
        chkTampil.Checked = False
        Show()
        txtUsername.Focus()
    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged

    End Sub
End Class

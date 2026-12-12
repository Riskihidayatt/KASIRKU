Public Class FormUtama

    ''' <summary>Form login yang membuka form ini, ditampilkan lagi saat logout.</summary>
    Public FormLoginAsal As FormLogin

    Private sedangLogout As Boolean = False

    Private Sub FormUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSelamat.Text = "Selamat datang, " & Sesi.Username & "!"
        lblPeran.Text = "Peran: " & Sesi.Peran
        lblStatusUser.Text = "Login sebagai: " & Sesi.Username & " (" & Sesi.Peran & ")"

        ' Hak akses: Data Menu dan Riwayat hanya untuk Admin
        Dim admin As Boolean = IsAdmin()
        mnuDataMenu.Visible = admin
        mnuRiwayat.Visible = admin
        btnDataMenu.Visible = admin
        btnRiwayat.Visible = admin

        TerapkanTema()
        TampilkanJam()
        MuatRingkasan()
    End Sub

    ''' <summary>Kartu ringkasan putih dengan garis warna di kiri, tombol menu datar.</summary>
    Private Sub TerapkanTema()
        Dim kartu() As Panel = {pnlPendapatan, pnlJumlah, pnlTerlaris}
        Dim warna() As Color = {WarnaUtama, WarnaBiru, WarnaHijau}
        For i As Integer = 0 To kartu.Length - 1
            kartu(i).BackColor = Color.White
            kartu(i).Controls.Add(New Panel With {.Dock = DockStyle.Left, .Width = 6, .BackColor = warna(i)})
        Next

        GayaTombol(btnTransaksi, WarnaUtama)
        GayaTombolGaris(btnDataMenu)
        GayaTombolGaris(btnRiwayat)
        btnTransaksi.Text = "Transaksi Baru" & vbCrLf & "Buat pesanan dan bayar"
        btnDataMenu.Text = "Data Menu" & vbCrLf & "Kelola menu dan harga"
        btnRiwayat.Text = "Riwayat Transaksi" & vbCrLf & "Laporan pendapatan"
    End Sub

    ''' <summary>Mengisi kartu ringkasan: pendapatan, jumlah transaksi, dan menu terlaris hari ini.</summary>
    Private Sub MuatRingkasan()
        Try
            Const filterHariIni As String = " WHERE CAST(t.Tanggal AS DATE) = CAST(GETDATE() AS DATE)"

            Dim pendapatan As Decimal = CDec(AmbilNilai("SELECT ISNULL(SUM(t.Total), 0) FROM Transaksi t" & filterHariIni))
            Dim jumlah As Integer = CInt(AmbilNilai("SELECT COUNT(*) FROM Transaksi t" & filterHariIni))

            Dim terlaris As DataTable = AmbilTabel(
                "SELECT TOP 1 m.NamaMenu, SUM(d.Qty) AS TotalQty " &
                "FROM DetailTransaksi d " &
                "JOIN Transaksi t ON d.IdTransaksi = t.IdTransaksi " &
                "JOIN Menu m ON d.IdMenu = m.IdMenu" & filterHariIni &
                " GROUP BY m.NamaMenu ORDER BY TotalQty DESC")

            lblPendapatan.Text = Rupiah(pendapatan)
            lblJumlah.Text = jumlah.ToString() & " transaksi"

            If terlaris.Rows.Count > 0 Then
                lblTerlaris.Text = CStr(terlaris.Rows(0)("NamaMenu")) & vbCrLf &
                                   "(" & terlaris.Rows(0)("TotalQty").ToString() & " porsi)"
            Else
                lblTerlaris.Text = "Belum ada penjualan"
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat ringkasan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>Membuka form lain sebagai dialog, lalu memperbarui ringkasan setelah ditutup.</summary>
    Private Sub BukaForm(form As Form)
        Using form
            form.ShowDialog(Me)
        End Using
        MuatRingkasan()
    End Sub

    Private Sub BukaTransaksi(sender As Object, e As EventArgs) Handles btnTransaksi.Click, mnuTransaksi.Click
        BukaForm(New FormTransaksi())
    End Sub

    Private Sub BukaDataMenu(sender As Object, e As EventArgs) Handles btnDataMenu.Click, mnuDataMenu.Click
        BukaForm(New FormDataMenu())
    End Sub

    Private Sub BukaRiwayat(sender As Object, e As EventArgs) Handles btnRiwayat.Click, mnuRiwayat.Click
        BukaForm(New FormRiwayat())
    End Sub

    Private Sub mnuLogout_Click(sender As Object, e As EventArgs) Handles mnuLogout.Click
        If MessageBox.Show("Yakin ingin logout?", "Logout",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            sedangLogout = True
            Close()
        End If
    End Sub

    Private Sub FormUtama_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Tombol X: tanya dulu sebelum keluar aplikasi
        If Not sedangLogout AndAlso e.CloseReason = CloseReason.UserClosing Then
            If MessageBox.Show("Keluar dari aplikasi?", "Keluar",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub FormUtama_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        tmrJam.Stop()
        If sedangLogout Then
            Sesi.Logout()
            FormLoginAsal.TampilkanLagi()
        Else
            FormLoginAsal.Close() ' menutup form login = menutup aplikasi
        End If
    End Sub

    Private Sub tmrJam_Tick(sender As Object, e As EventArgs) Handles tmrJam.Tick
        TampilkanJam()
    End Sub

    Private Sub TampilkanJam()
        lblStatusJam.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  HH:mm:ss", New Globalization.CultureInfo("id-ID"))
    End Sub

End Class

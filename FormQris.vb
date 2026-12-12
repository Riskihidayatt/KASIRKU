''' <summary>
''' Menampilkan kode QRIS dan menunggu pembayaran.
''' Mode Midtrans: QR dibuat oleh Midtrans Sandbox, status dicek otomatis tiap 3 detik.
''' Mode Simulasi: QR dibuat lokal, pembayaran disimulasikan dengan tombol.
''' Hasil: DialogResult.OK jika pembayaran berhasil.
''' </summary>
Public Class FormQris

    ' Diisi oleh FormTransaksi sebelum ShowDialog
    Public Jumlah As Decimal

    ' Nomor order yang dikirim ke Midtrans, disimpan sebagai referensi pembayaran
    Public OrderId As String = ""

    Private urlGambarQr As String = ""
    Private sedangCek As Boolean = False
    Private sudahLunas As Boolean = False

    Private Async Sub FormQris_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GayaTombol(btnAksi, WarnaHijau)
        GayaTombolGaris(btnBatal)

        lblTotal.Text = Rupiah(Jumlah)
        OrderId = "KSR-" & DateTime.Now.ToString("yyyyMMddHHmmss")
        lblOrder.Text = "Order ID: " & OrderId

        If Midtrans.Aktif() Then
            ' ---------- Mode Midtrans Sandbox ----------
            lblMode.Text = "Mode: Midtrans Sandbox"
            btnAksi.Text = "Cek Status"
            btnAksi.Enabled = False
            Try
                Dim hasil As Midtrans.HasilQris = Await Midtrans.BuatQrisAsync(OrderId, Jumlah)
                If IsDisposed Then Return
                picQr.Image = hasil.Gambar
                urlGambarQr = hasil.QrUrl
                lnkSimulator.Visible = (urlGambarQr <> "")
                lblStatus.Text = "Menunggu pembayaran..."
                btnAksi.Enabled = True
                tmrCek.Start()
            Catch ex As Exception
                If IsDisposed Then Return
                lblStatus.Text = "Gagal terhubung ke Midtrans"
                lblStatus.ForeColor = Color.Firebrick
                MessageBox.Show("Gagal membuat QRIS:" & vbCrLf & ex.Message & vbCrLf & vbCrLf &
                                "Periksa koneksi internet dan Server Key Midtrans.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            ' ---------- Mode Simulasi ----------
            lblMode.Text = "Mode: Simulasi (Server Key Midtrans belum diisi)"
            picQr.Image = Midtrans.BuatGambarQr("KASIRKU-SIMULASI|" & OrderId & "|" & CLng(Jumlah))
            lblStatus.Text = "Menunggu pembayaran..."
            btnAksi.Text = "Simulasikan Bayar Berhasil"
        End If
    End Sub

    Private Async Sub tmrCek_Tick(sender As Object, e As EventArgs) Handles tmrCek.Tick
        Await CekStatusAsync(False)
    End Sub

    ''' <summary>Menanyakan status pembayaran ke Midtrans.</summary>
    Private Async Function CekStatusAsync(tampilkanPesan As Boolean) As Task
        If sedangCek OrElse sudahLunas Then Return
        sedangCek = True
        Try
            Dim status As String = Await Midtrans.CekStatusAsync(OrderId)
            If IsDisposed Then Return

            Select Case status
                Case "settlement", "capture"
                    Await PembayaranBerhasilAsync()
                Case "expire", "cancel", "deny"
                    tmrCek.Stop()
                    lblStatus.Text = "Pembayaran gagal (" & status & "). Silakan ulangi."
                    lblStatus.ForeColor = Color.Firebrick
                    btnAksi.Enabled = False
                Case Else
                    lblStatus.Text = "Menunggu pembayaran...  (dicek " & DateTime.Now.ToString("HH:mm:ss") & ")"
                    If tampilkanPesan Then
                        MessageBox.Show("Pembayaran belum diterima.", "Info",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
            End Select
        Catch ex As Exception
            If Not IsDisposed Then lblStatus.Text = "Gagal cek status, mencoba lagi..."
        Finally
            sedangCek = False
        End Try
    End Function

    Private Async Function PembayaranBerhasilAsync() As Task
        sudahLunas = True
        tmrCek.Stop()
        lblStatus.Text = "✓ Pembayaran berhasil!"
        lblStatus.ForeColor = Color.SeaGreen
        btnAksi.Enabled = False
        btnBatal.Enabled = False
        Await Task.Delay(1200)   ' beri jeda agar kasir sempat melihat status berhasil
        DialogResult = DialogResult.OK
    End Function

    Private Async Sub btnAksi_Click(sender As Object, e As EventArgs) Handles btnAksi.Click
        If Midtrans.Aktif() Then
            Await CekStatusAsync(True)
        Else
            Await PembayaranBerhasilAsync()
        End If
    End Sub

    ''' <summary>Membuka simulator Midtrans dan menyalin URL gambar QR untuk ditempel di sana.</summary>
    Private Sub lnkSimulator_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSimulator.LinkClicked
        Clipboard.SetText(urlGambarQr)
        Process.Start(New ProcessStartInfo(Midtrans.UrlSimulator) With {.UseShellExecute = True})
        MessageBox.Show("URL gambar QR sudah disalin." & vbCrLf &
                        "Tempel (Ctrl+V) di kolom QR Code Image URL pada simulator, lalu klik Scan QR dan Pay.",
                        "Simulator Midtrans", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub FormQris_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        tmrCek.Stop()
        ' Batalkan transaksi QRIS di Midtrans jika kasir menutup sebelum dibayar
        If Not sudahLunas AndAlso Midtrans.Aktif() AndAlso picQr.Image IsNot Nothing Then
            Dim abaikan As Task = Midtrans.BatalkanAsync(OrderId)
        End If
    End Sub

End Class

Public Class FormRiwayat

    Private Sub FormRiwayat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GayaGrid(dgvTransaksi)
        GayaGrid(dgvDetail)
        GayaTombol(btnTampilkan, WarnaBiru)
        GayaTombolGaris(btnHariIni)

        ' Default: transaksi bulan ini
        dtpDari.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
        dtpSampai.Value = Date.Today
        MuatTransaksi()
    End Sub

    ''' <summary>Menampilkan transaksi dalam rentang tanggal dan menghitung total pendapatan.</summary>
    Private Sub MuatTransaksi()
        If dtpDari.Value.Date > dtpSampai.Value.Date Then
            MessageBox.Show("Tanggal 'Dari' tidak boleh setelah tanggal 'Sampai'.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim tabel As DataTable = AmbilTabel(
                "SELECT t.IdTransaksi AS [No], t.Tanggal, p.Username AS Kasir, " &
                "       t.MetodeBayar AS Metode, t.Total, t.Bayar, t.Kembalian " &
                "FROM Transaksi t JOIN Pengguna p ON t.IdPengguna = p.IdPengguna " &
                "WHERE t.Tanggal >= @dari AND t.Tanggal < @sampai " &
                "ORDER BY t.Tanggal DESC",
                Param("@dari", dtpDari.Value.Date),
                Param("@sampai", dtpSampai.Value.Date.AddDays(1)))

            dgvTransaksi.DataSource = tabel
            dgvTransaksi.Columns("No").DefaultCellStyle.Format = "00000"
            dgvTransaksi.Columns("No").FillWeight = 60
            dgvTransaksi.Columns("Tanggal").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
            dgvTransaksi.Columns("Tanggal").FillWeight = 140
            For Each kolom As String In {"Total", "Bayar", "Kembalian"}
                dgvTransaksi.Columns(kolom).DefaultCellStyle.Format = "N0"
                dgvTransaksi.Columns(kolom).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            Next

            ' Hitung total pendapatan dengan perulangan
            Dim pendapatan As Decimal = 0
            For Each baris As DataRow In tabel.Rows
                pendapatan += CDec(baris("Total"))
            Next

            lblJumlahTrx.Text = "Jumlah transaksi: " & tabel.Rows.Count
            lblPendapatan.Text = "Total Pendapatan: " & Rupiah(pendapatan)

            If tabel.Rows.Count = 0 Then
                dgvDetail.DataSource = Nothing
                lblDetail.Text = "Detail Transaksi"
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat riwayat: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>Menampilkan item-item dari transaksi yang dipilih.</summary>
    Private Sub MuatDetail(idTransaksi As Integer)
        Dim tabel As DataTable = AmbilTabel(
            "SELECT m.NamaMenu AS Menu, d.Harga, d.Qty, d.Subtotal " &
            "FROM DetailTransaksi d JOIN Menu m ON d.IdMenu = m.IdMenu " &
            "WHERE d.IdTransaksi = @id",
            Param("@id", idTransaksi))

        dgvDetail.DataSource = tabel
        dgvDetail.Columns("Menu").FillWeight = 200
        dgvDetail.Columns("Qty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        For Each kolom As String In {"Harga", "Subtotal"}
            dgvDetail.Columns(kolom).DefaultCellStyle.Format = "N0"
            dgvDetail.Columns(kolom).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Next

        lblDetail.Text = "Detail Transaksi No. " & idTransaksi.ToString("00000")
    End Sub

    Private Sub dgvTransaksi_SelectionChanged(sender As Object, e As EventArgs) Handles dgvTransaksi.SelectionChanged
        If dgvTransaksi.CurrentRow Is Nothing Then Return
        Dim nilai As Object = dgvTransaksi.CurrentRow.Cells("No").Value
        If nilai Is Nothing OrElse IsDBNull(nilai) Then Return
        MuatDetail(CInt(nilai))
    End Sub

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        MuatTransaksi()
    End Sub

    Private Sub btnHariIni_Click(sender As Object, e As EventArgs) Handles btnHariIni.Click
        dtpDari.Value = Date.Today
        dtpSampai.Value = Date.Today
        MuatTransaksi()
    End Sub

End Class

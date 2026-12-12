Imports Microsoft.Data.SqlClient

Public Class FormTransaksi

    ''' <summary>Data satu menu yang ditampilkan sebagai kartu.</summary>
    Private Class ItemMenu
        Public IdMenu As Integer
        Public Nama As String
        Public Kategori As String
        Public Harga As Decimal
    End Class

    ' Total belanja saat ini, dihitung ulang setiap isi keranjang berubah
    Private total As Decimal = 0

    ' Semua kartu menu (untuk pencarian dan filter kategori)
    Private ReadOnly daftarKartu As New List(Of Panel)
    Private kategoriAktif As String = ""

    ' Isi struk (baris teks) yang akan dicetak
    Private ReadOnly strukBaris As New List(Of String)
    Private Const LebarStruk As Integer = 34

    ' ===================== AWAL =====================

    Private Sub FormTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblInfo.Text = "Kasir: " & Sesi.Username & "   |   " & DateTime.Now.ToString("dd/MM/yyyy")
        btnBayar.Text = "BAYAR  (F12)"

        ' Terapkan tema
        GayaGrid(dgvKeranjang)
        GayaTombol(btnBayar, WarnaHijau)
        For Each tombol As Button In {btnKurang, btnTambahQty, btnHapusItem, btnBatal, btnUangPas, btn50rb, btn100rb}
            GayaTombolGaris(tombol)
        Next
        For Each pilihan As RadioButton In {rbTunai, rbQris}
            pilihan.FlatStyle = FlatStyle.Flat
            pilihan.FlatAppearance.BorderColor = WarnaGaris
            pilihan.FlatAppearance.CheckedBackColor = WarnaUtama
            pilihan.Cursor = Cursors.Hand
        Next
        If Not Midtrans.Aktif() Then rbQris.Text = "QRIS (Simulasi)"
        PerbaruiPilihanBayar()

        MuatMenu()
        PilihKategori(btnKatSemua)
        HitungTotal()
        ActiveControl = txtCariMenu
    End Sub

    ''' <summary>Mengambil menu aktif dari database lalu membuat kartu untuk setiap menu.</summary>
    Private Sub MuatMenu()
        Dim tabelMenu As DataTable = AmbilTabel(
            "SELECT IdMenu, NamaMenu, Kategori, Harga FROM Menu WHERE Aktif = 1 ORDER BY Kategori, NamaMenu")

        flpMenu.SuspendLayout()
        flpMenu.Controls.Clear()
        daftarKartu.Clear()
        For Each baris As DataRow In tabelMenu.Rows
            Dim item As New ItemMenu With {
                .IdMenu = CInt(baris("IdMenu")),
                .Nama = CStr(baris("NamaMenu")),
                .Kategori = CStr(baris("Kategori")),
                .Harga = CDec(baris("Harga"))
            }
            Dim kartu As Panel = BuatKartu(item)
            daftarKartu.Add(kartu)
            flpMenu.Controls.Add(kartu)
        Next
        flpMenu.ResumeLayout()

        If tabelMenu.Rows.Count = 0 Then
            MessageBox.Show("Belum ada data menu. Tambahkan menu terlebih dahulu di Data Menu.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Function WarnaKategori(kategori As String) As Color
        Select Case kategori
            Case "Makanan" : Return WarnaUtama
            Case "Minuman" : Return WarnaBiru
            Case Else : Return WarnaOranye
        End Select
    End Function

    ''' <summary>Membuat satu kartu menu (Panel berisi nama, kategori, dan harga).</summary>
    Private Function BuatKartu(item As ItemMenu) As Panel
        Dim kartu As New Panel With {
            .Size = New Size(152, 96), .Margin = New Padding(6),
            .BackColor = Color.White, .Cursor = Cursors.Hand, .Tag = item}
        Dim garisWarna As New Panel With {
            .Dock = DockStyle.Left, .Width = 5, .BackColor = WarnaKategori(item.Kategori), .Tag = item}
        Dim lblNama As New Label With {
            .Text = item.Nama, .Font = New Font("Segoe UI", 10.0!, FontStyle.Bold), .ForeColor = WarnaGelap,
            .Location = New Point(14, 8), .Size = New Size(132, 42), .Tag = item}
        Dim lblKategori As New Label With {
            .Text = item.Kategori, .Font = New Font("Segoe UI", 8.5!), .ForeColor = WarnaAbu,
            .Location = New Point(14, 50), .AutoSize = True, .Tag = item}
        Dim lblHarga As New Label With {
            .Text = Rupiah(item.Harga), .Font = New Font("Segoe UI", 10.5!, FontStyle.Bold), .ForeColor = WarnaUtama,
            .Location = New Point(14, 68), .AutoSize = True, .Tag = item}

        kartu.Controls.AddRange(New Control() {garisWarna, lblNama, lblKategori, lblHarga})

        ' Klik di bagian mana pun dari kartu = tambah ke pesanan
        For Each bagian As Control In New Control() {kartu, garisWarna, lblNama, lblKategori, lblHarga}
            AddHandler bagian.Click, AddressOf Kartu_Click
            AddHandler bagian.MouseEnter, AddressOf Kartu_MouseEnter
            AddHandler bagian.MouseLeave, AddressOf Kartu_MouseLeave
        Next
        Return kartu
    End Function

    Private Function KartuDari(sender As Object) As Panel
        Dim kontrol As Control = CType(sender, Control)
        If kontrol.Parent Is flpMenu Then Return CType(kontrol, Panel)
        Return CType(kontrol.Parent, Panel)
    End Function

    Private Sub Kartu_Click(sender As Object, e As EventArgs)
        Dim item As ItemMenu = CType(CType(sender, Control).Tag, ItemMenu)
        TambahKeKeranjang(item.IdMenu, item.Nama, item.Harga, 1)
    End Sub

    Private Sub Kartu_MouseEnter(sender As Object, e As EventArgs)
        KartuDari(sender).BackColor = WarnaUtamaMuda
    End Sub

    Private Sub Kartu_MouseLeave(sender As Object, e As EventArgs)
        Dim kartu As Panel = KartuDari(sender)
        ' Abaikan jika mouse hanya pindah ke label di dalam kartu yang sama
        If Not kartu.ClientRectangle.Contains(kartu.PointToClient(Cursor.Position)) Then
            kartu.BackColor = Color.White
        End If
    End Sub

    ' ===================== PENCARIAN & KATEGORI =====================

    Private Sub Kategori_Click(sender As Object, e As EventArgs) Handles btnKatSemua.Click, btnKatMakanan.Click, btnKatMinuman.Click, btnKatSnack.Click
        PilihKategori(CType(sender, Button))
    End Sub

    Private Sub PilihKategori(tombol As Button)
        kategoriAktif = CStr(tombol.Tag)
        For Each t As Button In {btnKatSemua, btnKatMakanan, btnKatMinuman, btnKatSnack}
            If t Is tombol Then GayaTombol(t, WarnaGelap) Else GayaTombolGaris(t)
        Next
        TerapkanFilter()
    End Sub

    Private Sub txtCariMenu_TextChanged(sender As Object, e As EventArgs) Handles txtCariMenu.TextChanged
        TerapkanFilter()
    End Sub

    ''' <summary>Menampilkan kartu yang cocok dengan kata kunci DAN kategori yang dipilih.</summary>
    Private Sub TerapkanFilter()
        Dim kata As String = txtCariMenu.Text.Trim().ToLower()
        Dim jumlahTampil As Integer = 0

        flpMenu.SuspendLayout()
        For Each kartu As Panel In daftarKartu
            Dim item As ItemMenu = CType(kartu.Tag, ItemMenu)
            Dim cocokKategori As Boolean = (kategoriAktif = "" OrElse item.Kategori = kategoriAktif)
            Dim cocokCari As Boolean = (kata = "" OrElse item.Nama.ToLower().Contains(kata))
            kartu.Visible = cocokKategori AndAlso cocokCari
            If kartu.Visible Then jumlahTampil += 1
        Next
        flpMenu.ResumeLayout()

        lblMenuKosong.Visible = (jumlahTampil = 0)
    End Sub

    ''' <summary>Enter di kotak cari = tambahkan menu pertama hasil pencarian. Esc = hapus pencarian.</summary>
    Private Sub txtCariMenu_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCariMenu.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Dim pertama As Panel = daftarKartu.FirstOrDefault(Function(k) k.Visible)
            If pertama IsNot Nothing Then
                Dim item As ItemMenu = CType(pertama.Tag, ItemMenu)
                TambahKeKeranjang(item.IdMenu, item.Nama, item.Harga, 1)
                txtCariMenu.SelectAll()
            End If
        ElseIf e.KeyCode = Keys.Escape Then
            e.SuppressKeyPress = True
            txtCariMenu.Clear()
        End If
    End Sub

    Private Sub FormTransaksi_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.F Then
            txtCariMenu.Focus()
            txtCariMenu.SelectAll()
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.F12 Then
            btnBayar.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub

    ' ===================== KERANJANG =====================

    ''' <summary>Menambah (atau mengurangi jika qty negatif) jumlah menu di keranjang.</summary>
    Private Sub TambahKeKeranjang(idMenu As Integer, nama As String, harga As Decimal, qty As Integer)
        For Each baris As DataGridViewRow In dgvKeranjang.Rows
            If CInt(baris.Cells("colIdMenu").Value) = idMenu Then
                Dim qtyBaru As Integer = CInt(baris.Cells("colQty").Value) + qty
                If qtyBaru <= 0 Then
                    dgvKeranjang.Rows.Remove(baris)
                Else
                    baris.Cells("colQty").Value = qtyBaru
                    baris.Cells("colSubtotal").Value = harga * qtyBaru
                    PilihBaris(baris)
                End If
                HitungTotal()
                Return
            End If
        Next

        If qty > 0 Then
            Dim indeks As Integer = dgvKeranjang.Rows.Add(idMenu, nama, harga, qty, harga * qty)
            PilihBaris(dgvKeranjang.Rows(indeks))
        End If
        HitungTotal()
    End Sub

    Private Sub PilihBaris(baris As DataGridViewRow)
        dgvKeranjang.ClearSelection()
        dgvKeranjang.CurrentCell = baris.Cells("colNama")
        baris.Selected = True
    End Sub

    Private Sub UbahQtyTerpilih(perubahan As Integer)
        If dgvKeranjang.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih item di daftar pesanan terlebih dahulu.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim baris As DataGridViewRow = dgvKeranjang.CurrentRow
        TambahKeKeranjang(CInt(baris.Cells("colIdMenu").Value), CStr(baris.Cells("colNama").Value),
                          CDec(baris.Cells("colHarga").Value), perubahan)
    End Sub

    Private Sub btnTambahQty_Click(sender As Object, e As EventArgs) Handles btnTambahQty.Click
        UbahQtyTerpilih(1)
    End Sub

    Private Sub btnKurang_Click(sender As Object, e As EventArgs) Handles btnKurang.Click
        UbahQtyTerpilih(-1)
    End Sub

    Private Sub btnHapusItem_Click(sender As Object, e As EventArgs) Handles btnHapusItem.Click
        If dgvKeranjang.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih item di daftar pesanan yang ingin dihapus.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        dgvKeranjang.Rows.Remove(dgvKeranjang.CurrentRow)
        HitungTotal()
    End Sub

    ''' <summary>Menjumlahkan semua subtotal dan jumlah item di keranjang.</summary>
    Private Sub HitungTotal()
        total = 0
        Dim jumlahItem As Integer = 0
        For Each baris As DataGridViewRow In dgvKeranjang.Rows
            total += CDec(baris.Cells("colSubtotal").Value)
            jumlahItem += CInt(baris.Cells("colQty").Value)
        Next
        lblTotal.Text = Rupiah(total)
        lblJumlahItem.Text = jumlahItem & " item"
        HitungKembalian()
    End Sub

    ' ===================== PEMBAYARAN =====================

    Private Sub MetodeBayar_CheckedChanged(sender As Object, e As EventArgs) Handles rbTunai.CheckedChanged, rbQris.CheckedChanged
        PerbaruiPilihanBayar()
    End Sub

    Private Sub PerbaruiPilihanBayar()
        For Each pilihan As RadioButton In {rbTunai, rbQris}
            pilihan.ForeColor = If(pilihan.Checked, Color.White, WarnaGelap)
            pilihan.BackColor = If(pilihan.Checked, WarnaUtama, Color.White)
        Next
        pnlTunai.Visible = rbTunai.Checked
        lblQrisInfo.Visible = rbQris.Checked
    End Sub

    ''' <summary>Menghitung kembalian setiap kali uang bayar atau total berubah.</summary>
    Private Sub HitungKembalian()
        Dim bayar As Decimal
        If txtBayar.Text.Trim() = "" OrElse Not BacaAngka(txtBayar.Text, bayar) Then
            lblKembali.Text = "Rp 0"
            lblKembali.ForeColor = WarnaGelap
        ElseIf bayar < total Then
            lblKembali.Text = "Kurang " & Rupiah(total - bayar)
            lblKembali.ForeColor = Color.Firebrick
        Else
            lblKembali.Text = Rupiah(bayar - total)
            lblKembali.ForeColor = Color.SeaGreen
        End If
    End Sub

    Private Sub txtBayar_TextChanged(sender As Object, e As EventArgs) Handles txtBayar.TextChanged
        HitungKembalian()
    End Sub

    Private Sub txtBayar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBayar.KeyPress
        If e.KeyChar = ChrW(13) Then
            e.Handled = True
            btnBayar.PerformClick()
            Return
        End If
        HanyaAngka(e)
    End Sub

    Private Sub btnUangPas_Click(sender As Object, e As EventArgs) Handles btnUangPas.Click
        txtBayar.Text = total.ToString("0")
    End Sub

    Private Sub UangCepat_Click(sender As Object, e As EventArgs) Handles btn50rb.Click, btn100rb.Click
        txtBayar.Text = CStr(CType(sender, Button).Tag)
    End Sub

    Private Sub btnBayar_Click(sender As Object, e As EventArgs) Handles btnBayar.Click
        If dgvKeranjang.Rows.Count = 0 Then
            MessageBox.Show("Pesanan masih kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim metode As String
        Dim bayar As Decimal
        Dim kembali As Decimal
        Dim referensi As String = Nothing

        If rbQris.Checked Then
            ' Pembayaran QRIS lewat payment gateway Midtrans
            Using formQr As New FormQris()
                formQr.Jumlah = total
                If formQr.ShowDialog(Me) <> DialogResult.OK Then Return
                referensi = formQr.OrderId
            End Using
            metode = "QRIS"
            bayar = total
            kembali = 0
        Else
            ' Pembayaran tunai
            If Not BacaAngka(txtBayar.Text, bayar) Then
                MessageBox.Show("Masukkan jumlah uang bayar.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtBayar.Focus()
                Return
            End If
            If bayar < total Then
                MessageBox.Show("Uang bayar kurang " & Rupiah(total - bayar) & ".", "Peringatan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtBayar.Focus()
                Return
            End If
            metode = "Tunai"
            kembali = bayar - total
        End If

        ' Simpan ke database
        Dim idTransaksi As Integer
        Try
            idTransaksi = SimpanTransaksi(bayar, kembali, metode, referensi)
        Catch ex As Exception
            MessageBox.Show("Transaksi gagal disimpan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        BuatStruk(idTransaksi, bayar, kembali, metode, referensi)

        Dim pesan As String = "Transaksi berhasil disimpan!" & vbCrLf & vbCrLf &
                              "Metode    : " & metode & vbCrLf &
                              "Total     : " & Rupiah(total) & vbCrLf
        If metode = "Tunai" Then
            pesan &= "Bayar     : " & Rupiah(bayar) & vbCrLf &
                     "Kembalian : " & Rupiah(kembali) & vbCrLf
        End If
        pesan &= vbCrLf & "Tampilkan struk?"

        If MessageBox.Show(pesan, "Transaksi Berhasil", MessageBoxButtons.YesNo,
                           MessageBoxIcon.Information) = DialogResult.Yes Then
            TampilkanStruk()
        End If

        KosongkanTransaksi()
    End Sub

    ''' <summary>
    ''' Menyimpan transaksi dan detailnya dalam satu SqlTransaction:
    ''' jika ada yang gagal, semua dibatalkan (rollback) supaya data tidak setengah tersimpan.
    ''' </summary>
    Private Function SimpanTransaksi(bayar As Decimal, kembali As Decimal, metode As String, referensi As String) As Integer
        Using conn As New SqlConnection(ConnString)
            conn.Open()
            Using trx As SqlTransaction = conn.BeginTransaction()
                Try
                    Dim idTransaksi As Integer
                    Using cmd As New SqlCommand(
                        "INSERT INTO Transaksi (Tanggal, IdPengguna, Total, Bayar, Kembalian, MetodeBayar, RefPembayaran) " &
                        "OUTPUT INSERTED.IdTransaksi " &
                        "VALUES (GETDATE(), @pengguna, @total, @bayar, @kembali, @metode, @ref)", conn, trx)
                        cmd.Parameters.AddWithValue("@pengguna", Sesi.IdPengguna)
                        cmd.Parameters.AddWithValue("@total", total)
                        cmd.Parameters.AddWithValue("@bayar", bayar)
                        cmd.Parameters.AddWithValue("@kembali", kembali)
                        cmd.Parameters.AddWithValue("@metode", metode)
                        cmd.Parameters.AddWithValue("@ref", If(CObj(referensi), DBNull.Value))
                        idTransaksi = CInt(cmd.ExecuteScalar())
                    End Using

                    For Each baris As DataGridViewRow In dgvKeranjang.Rows
                        Using cmd As New SqlCommand(
                            "INSERT INTO DetailTransaksi (IdTransaksi, IdMenu, Harga, Qty, Subtotal) " &
                            "VALUES (@trx, @menu, @harga, @qty, @subtotal)", conn, trx)
                            cmd.Parameters.AddWithValue("@trx", idTransaksi)
                            cmd.Parameters.AddWithValue("@menu", baris.Cells("colIdMenu").Value)
                            cmd.Parameters.AddWithValue("@harga", baris.Cells("colHarga").Value)
                            cmd.Parameters.AddWithValue("@qty", baris.Cells("colQty").Value)
                            cmd.Parameters.AddWithValue("@subtotal", baris.Cells("colSubtotal").Value)
                            cmd.ExecuteNonQuery()
                        End Using
                    Next

                    trx.Commit()
                    Return idTransaksi
                Catch
                    trx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        If dgvKeranjang.Rows.Count = 0 Then Return
        If MessageBox.Show("Kosongkan pesanan?", "Konfirmasi", MessageBoxButtons.YesNo,
                           MessageBoxIcon.Question) = DialogResult.Yes Then
            KosongkanTransaksi()
        End If
    End Sub

    Private Sub KosongkanTransaksi()
        dgvKeranjang.Rows.Clear()
        txtBayar.Clear()
        txtCariMenu.Clear()
        rbTunai.Checked = True
        HitungTotal()
        txtCariMenu.Focus()
    End Sub

    Private Sub FormTransaksi_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If dgvKeranjang.Rows.Count > 0 AndAlso e.CloseReason = CloseReason.UserClosing Then
            If MessageBox.Show("Pesanan belum dibayar. Tetap tutup?", "Konfirmasi",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

    ' ===================== STRUK =====================

    ''' <summary>Menyusun isi struk dari keranjang saat ini.</summary>
    Private Sub BuatStruk(idTransaksi As Integer, bayar As Decimal, kembali As Decimal, metode As String, referensi As String)
        Dim garis As New String("-"c, LebarStruk)
        strukBaris.Clear()
        strukBaris.Add(TengahStruk("KASIRKU RESTORAN"))
        strukBaris.Add(TengahStruk("Jl. Contoh No. 1"))
        strukBaris.Add(garis)
        strukBaris.Add("No.   : " & idTransaksi.ToString("00000"))
        strukBaris.Add("Waktu : " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
        strukBaris.Add("Kasir : " & Sesi.Username)
        strukBaris.Add(garis)

        For Each baris As DataGridViewRow In dgvKeranjang.Rows
            Dim harga As Decimal = CDec(baris.Cells("colHarga").Value)
            Dim qty As Integer = CInt(baris.Cells("colQty").Value)
            Dim subtotal As Decimal = CDec(baris.Cells("colSubtotal").Value)
            strukBaris.Add(CStr(baris.Cells("colNama").Value))
            strukBaris.Add(KiriKanan("  " & qty & " x " & Angka(harga), Angka(subtotal)))
        Next

        strukBaris.Add(garis)
        strukBaris.Add(KiriKanan("TOTAL", Angka(total)))
        If metode = "QRIS" Then
            strukBaris.Add(KiriKanan("BAYAR", "QRIS"))
            strukBaris.Add("Ref: " & referensi)
        Else
            strukBaris.Add(KiriKanan("BAYAR (TUNAI)", Angka(bayar)))
            strukBaris.Add(KiriKanan("KEMBALI", Angka(kembali)))
        End If
        strukBaris.Add(garis)
        strukBaris.Add(TengahStruk("Terima kasih atas"))
        strukBaris.Add(TengahStruk("kunjungan Anda!"))
    End Sub

    Private Function KiriKanan(kiri As String, kanan As String) As String
        Return kiri & kanan.PadLeft(Math.Max(kanan.Length, LebarStruk - kiri.Length))
    End Function

    Private Function TengahStruk(teks As String) As String
        Dim spasi As Integer = Math.Max(0, (LebarStruk - teks.Length) \ 2)
        Return New String(" "c, spasi) & teks
    End Function

    Private Sub TampilkanStruk()
        Try
            previewStruk.ShowDialog(Me)
        Catch ex As Exception
            MessageBox.Show("Struk tidak dapat ditampilkan (cek printer): " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>Menggambar baris-baris struk ke halaman cetak.</summary>
    Private Sub printStruk_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles printStruk.PrintPage
        Using huruf As New Font("Consolas", 10)
            Dim y As Single = e.MarginBounds.Top
            Dim tinggiBaris As Single = huruf.GetHeight(e.Graphics)
            For Each baris As String In strukBaris
                e.Graphics.DrawString(baris, huruf, Brushes.Black, e.MarginBounds.Left, y)
                y += tinggiBaris
            Next
        End Using
        e.HasMorePages = False
    End Sub

End Class

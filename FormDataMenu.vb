Public Class FormDataMenu

    ' IdMenu dari baris yang sedang dipilih di tabel (0 = belum ada yang dipilih)
    Private idTerpilih As Integer = 0

    Private Sub FormDataMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GayaGrid(dgvMenu)
        GayaTombol(btnTambah, WarnaHijau)
        GayaTombol(btnUbah, WarnaBiru)
        GayaTombol(btnHapus, WarnaUtama)
        GayaTombolGaris(btnBersih)
        MuatData()
        Bersihkan()
    End Sub

    ''' <summary>Menampilkan daftar menu aktif ke DataGridView, sesuai kata kunci pencarian.</summary>
    Private Sub MuatData()
        Try
            Dim tabel As DataTable = AmbilTabel(
                "SELECT IdMenu, NamaMenu AS [Nama Menu], Kategori, Harga " &
                "FROM Menu WHERE Aktif = 1 AND NamaMenu LIKE @cari " &
                "ORDER BY Kategori, NamaMenu",
                Param("@cari", "%" & txtCari.Text.Trim() & "%"))

            dgvMenu.DataSource = tabel
            dgvMenu.Columns("IdMenu").Visible = False
            dgvMenu.Columns("Harga").DefaultCellStyle.Format = "N0"
            dgvMenu.Columns("Harga").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvMenu.Columns("Nama Menu").FillWeight = 200
            dgvMenu.ClearSelection()

            lblJumlahMenu.Text = "Total: " & tabel.Rows.Count & " menu"
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data menu: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>Mengosongkan form dan kembali ke mode tambah.</summary>
    Private Sub Bersihkan()
        idTerpilih = 0
        txtNama.Clear()
        cboKategori.SelectedIndex = -1
        txtHarga.Clear()
        btnTambah.Enabled = True
        btnUbah.Enabled = False
        btnHapus.Enabled = False
        dgvMenu.ClearSelection()
        txtNama.Focus()
    End Sub

    ''' <summary>
    ''' Memeriksa isi form. Mengembalikan True jika valid.
    ''' Harga yang valid dikembalikan lewat parameter ByRef.
    ''' </summary>
    Private Function Validasi(ByRef harga As Decimal) As Boolean
        If txtNama.Text.Trim() = "" Then
            MessageBox.Show("Nama menu wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNama.Focus()
            Return False
        End If

        If cboKategori.SelectedIndex = -1 Then
            MessageBox.Show("Pilih kategori menu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboKategori.Focus()
            Return False
        End If

        If Not BacaAngka(txtHarga.Text, harga) OrElse harga <= 0 Then
            MessageBox.Show("Harga harus berupa angka lebih dari 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHarga.Focus()
            Return False
        End If

        ' Cek nama menu kembar (selain menu yang sedang diubah)
        Dim jumlahKembar As Integer = CInt(AmbilNilai(
            "SELECT COUNT(*) FROM Menu WHERE Aktif = 1 AND NamaMenu = @nama AND IdMenu <> @id",
            Param("@nama", txtNama.Text.Trim()), Param("@id", idTerpilih)))
        If jumlahKembar > 0 Then
            MessageBox.Show("Menu dengan nama tersebut sudah ada.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNama.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Dim harga As Decimal
        If Not Validasi(harga) Then Return

        Jalankan("INSERT INTO Menu (NamaMenu, Kategori, Harga) VALUES (@nama, @kategori, @harga)",
                 Param("@nama", txtNama.Text.Trim()),
                 Param("@kategori", cboKategori.Text),
                 Param("@harga", harga))

        MessageBox.Show("Menu berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        MuatData()
        Bersihkan()
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If idTerpilih = 0 Then Return
        Dim harga As Decimal
        If Not Validasi(harga) Then Return

        Jalankan("UPDATE Menu SET NamaMenu = @nama, Kategori = @kategori, Harga = @harga WHERE IdMenu = @id",
                 Param("@nama", txtNama.Text.Trim()),
                 Param("@kategori", cboKategori.Text),
                 Param("@harga", harga),
                 Param("@id", idTerpilih))

        MessageBox.Show("Menu berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        MuatData()
        Bersihkan()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If idTerpilih = 0 Then Return

        If MessageBox.Show("Hapus menu """ & txtNama.Text & """?", "Konfirmasi Hapus",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        ' Menu tidak dihapus permanen, hanya dinonaktifkan (Aktif = 0),
        ' supaya data riwayat transaksi lama tetap utuh.
        Jalankan("UPDATE Menu SET Aktif = 0 WHERE IdMenu = @id", Param("@id", idTerpilih))

        MessageBox.Show("Menu berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        MuatData()
        Bersihkan()
    End Sub

    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        Bersihkan()
    End Sub

    ''' <summary>Klik baris tabel: data menu dipindahkan ke form untuk diubah atau dihapus.</summary>
    Private Sub dgvMenu_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMenu.CellClick
        If e.RowIndex < 0 Then Return ' klik di header kolom

        Dim baris As DataGridViewRow = dgvMenu.Rows(e.RowIndex)
        idTerpilih = CInt(baris.Cells("IdMenu").Value)
        txtNama.Text = CStr(baris.Cells("Nama Menu").Value)
        cboKategori.Text = CStr(baris.Cells("Kategori").Value)
        txtHarga.Text = CDec(baris.Cells("Harga").Value).ToString("0")

        btnTambah.Enabled = False
        btnUbah.Enabled = True
        btnHapus.Enabled = True
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        MuatData()
    End Sub

    Private Sub txtHarga_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtHarga.KeyPress
        HanyaAngka(e)
    End Sub

End Class

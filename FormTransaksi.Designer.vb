<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormTransaksi
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.btnKatSemua = New System.Windows.Forms.Button()
        Me.btnKatMakanan = New System.Windows.Forms.Button()
        Me.btnKatMinuman = New System.Windows.Forms.Button()
        Me.btnKatSnack = New System.Windows.Forms.Button()
        Me.txtCariMenu = New System.Windows.Forms.TextBox()
        Me.flpMenu = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblMenuKosong = New System.Windows.Forms.Label()
        Me.lblPesanan = New System.Windows.Forms.Label()
        Me.lblJumlahItem = New System.Windows.Forms.Label()
        Me.dgvKeranjang = New System.Windows.Forms.DataGridView()
        Me.colIdMenu = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colHarga = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSubtotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnKurang = New System.Windows.Forms.Button()
        Me.btnTambahQty = New System.Windows.Forms.Button()
        Me.btnHapusItem = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.pnlBayar = New System.Windows.Forms.Panel()
        Me.lblTotalJudul = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.rbTunai = New System.Windows.Forms.RadioButton()
        Me.rbQris = New System.Windows.Forms.RadioButton()
        Me.pnlTunai = New System.Windows.Forms.Panel()
        Me.lblBayarJudul = New System.Windows.Forms.Label()
        Me.txtBayar = New System.Windows.Forms.TextBox()
        Me.btnUangPas = New System.Windows.Forms.Button()
        Me.btn50rb = New System.Windows.Forms.Button()
        Me.btn100rb = New System.Windows.Forms.Button()
        Me.lblKembaliJudul = New System.Windows.Forms.Label()
        Me.lblKembali = New System.Windows.Forms.Label()
        Me.lblQrisInfo = New System.Windows.Forms.Label()
        Me.btnBayar = New System.Windows.Forms.Button()
        Me.printStruk = New System.Drawing.Printing.PrintDocument()
        Me.previewStruk = New System.Windows.Forms.PrintPreviewDialog()
        Me.pnlHeader.SuspendLayout()
        CType(Me.dgvKeranjang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBayar.SuspendLayout()
        Me.pnlTunai.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblInfo)
        Me.pnlHeader.Controls.Add(Me.lblJudul)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1180, 60)
        Me.pnlHeader.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Location = New System.Drawing.Point(18, 13)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(140, 30)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Kasir"
        '
        'lblInfo
        '
        Me.lblInfo.ForeColor = System.Drawing.Color.White
        Me.lblInfo.Location = New System.Drawing.Point(760, 20)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(400, 22)
        Me.lblInfo.TabIndex = 1
        Me.lblInfo.Text = "Kasir: -"
        Me.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnKatSemua
        '
        Me.btnKatSemua.Location = New System.Drawing.Point(20, 74)
        Me.btnKatSemua.Name = "btnKatSemua"
        Me.btnKatSemua.Size = New System.Drawing.Size(100, 34)
        Me.btnKatSemua.TabIndex = 1
        Me.btnKatSemua.Tag = ""
        Me.btnKatSemua.Text = "Semua"
        Me.btnKatSemua.UseVisualStyleBackColor = True
        '
        'btnKatMakanan
        '
        Me.btnKatMakanan.Location = New System.Drawing.Point(126, 74)
        Me.btnKatMakanan.Name = "btnKatMakanan"
        Me.btnKatMakanan.Size = New System.Drawing.Size(110, 34)
        Me.btnKatMakanan.TabIndex = 2
        Me.btnKatMakanan.Tag = "Makanan"
        Me.btnKatMakanan.Text = "Makanan"
        Me.btnKatMakanan.UseVisualStyleBackColor = True
        '
        'btnKatMinuman
        '
        Me.btnKatMinuman.Location = New System.Drawing.Point(242, 74)
        Me.btnKatMinuman.Name = "btnKatMinuman"
        Me.btnKatMinuman.Size = New System.Drawing.Size(110, 34)
        Me.btnKatMinuman.TabIndex = 3
        Me.btnKatMinuman.Tag = "Minuman"
        Me.btnKatMinuman.Text = "Minuman"
        Me.btnKatMinuman.UseVisualStyleBackColor = True
        '
        'btnKatSnack
        '
        Me.btnKatSnack.Location = New System.Drawing.Point(358, 74)
        Me.btnKatSnack.Name = "btnKatSnack"
        Me.btnKatSnack.Size = New System.Drawing.Size(90, 34)
        Me.btnKatSnack.TabIndex = 4
        Me.btnKatSnack.Tag = "Snack"
        Me.btnKatSnack.Text = "Snack"
        Me.btnKatSnack.UseVisualStyleBackColor = True
        '
        'txtCariMenu
        '
        Me.txtCariMenu.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtCariMenu.Location = New System.Drawing.Point(462, 77)
        Me.txtCariMenu.Name = "txtCariMenu"
        Me.txtCariMenu.PlaceholderText = "Cari menu... (Ctrl+F)"
        Me.txtCariMenu.Size = New System.Drawing.Size(238, 27)
        Me.txtCariMenu.TabIndex = 0
        '
        'flpMenu
        '
        Me.flpMenu.AutoScroll = True
        Me.flpMenu.Location = New System.Drawing.Point(20, 120)
        Me.flpMenu.Name = "flpMenu"
        Me.flpMenu.Size = New System.Drawing.Size(682, 540)
        Me.flpMenu.TabIndex = 5
        '
        'lblMenuKosong
        '
        Me.lblMenuKosong.ForeColor = System.Drawing.Color.Gray
        Me.lblMenuKosong.Location = New System.Drawing.Point(20, 300)
        Me.lblMenuKosong.Name = "lblMenuKosong"
        Me.lblMenuKosong.Size = New System.Drawing.Size(682, 30)
        Me.lblMenuKosong.TabIndex = 6
        Me.lblMenuKosong.Text = "Menu tidak ditemukan"
        Me.lblMenuKosong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblMenuKosong.Visible = False
        '
        'lblPesanan
        '
        Me.lblPesanan.AutoSize = True
        Me.lblPesanan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblPesanan.Location = New System.Drawing.Point(718, 79)
        Me.lblPesanan.Name = "lblPesanan"
        Me.lblPesanan.Size = New System.Drawing.Size(70, 21)
        Me.lblPesanan.TabIndex = 7
        Me.lblPesanan.Text = "Pesanan"
        '
        'lblJumlahItem
        '
        Me.lblJumlahItem.ForeColor = System.Drawing.Color.Gray
        Me.lblJumlahItem.Location = New System.Drawing.Point(900, 80)
        Me.lblJumlahItem.Name = "lblJumlahItem"
        Me.lblJumlahItem.Size = New System.Drawing.Size(260, 20)
        Me.lblJumlahItem.TabIndex = 8
        Me.lblJumlahItem.Text = "0 item"
        Me.lblJumlahItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'dgvKeranjang
        '
        Me.dgvKeranjang.AllowUserToAddRows = False
        Me.dgvKeranjang.AllowUserToDeleteRows = False
        Me.dgvKeranjang.AllowUserToResizeRows = False
        Me.dgvKeranjang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvKeranjang.BackgroundColor = System.Drawing.Color.White
        Me.dgvKeranjang.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colIdMenu, Me.colNama, Me.colHarga, Me.colQty, Me.colSubtotal})
        Me.dgvKeranjang.Location = New System.Drawing.Point(720, 110)
        Me.dgvKeranjang.MultiSelect = False
        Me.dgvKeranjang.Name = "dgvKeranjang"
        Me.dgvKeranjang.ReadOnly = True
        Me.dgvKeranjang.RowHeadersVisible = False
        Me.dgvKeranjang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvKeranjang.Size = New System.Drawing.Size(440, 268)
        Me.dgvKeranjang.TabIndex = 9
        '
        'colIdMenu
        '
        Me.colIdMenu.HeaderText = "IdMenu"
        Me.colIdMenu.Name = "colIdMenu"
        Me.colIdMenu.ReadOnly = True
        Me.colIdMenu.Visible = False
        '
        'colNama
        '
        Me.colNama.FillWeight = 200.0!
        Me.colNama.HeaderText = "Menu"
        Me.colNama.Name = "colNama"
        Me.colNama.ReadOnly = True
        '
        'colHarga
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N0"
        Me.colHarga.DefaultCellStyle = DataGridViewCellStyle1
        Me.colHarga.HeaderText = "Harga"
        Me.colHarga.Name = "colHarga"
        Me.colHarga.ReadOnly = True
        '
        'colQty
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.colQty.DefaultCellStyle = DataGridViewCellStyle2
        Me.colQty.FillWeight = 50.0!
        Me.colQty.HeaderText = "Qty"
        Me.colQty.Name = "colQty"
        Me.colQty.ReadOnly = True
        '
        'colSubtotal
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N0"
        Me.colSubtotal.DefaultCellStyle = DataGridViewCellStyle3
        Me.colSubtotal.HeaderText = "Subtotal"
        Me.colSubtotal.Name = "colSubtotal"
        Me.colSubtotal.ReadOnly = True
        '
        'btnKurang
        '
        Me.btnKurang.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnKurang.Location = New System.Drawing.Point(720, 386)
        Me.btnKurang.Name = "btnKurang"
        Me.btnKurang.Size = New System.Drawing.Size(40, 34)
        Me.btnKurang.TabIndex = 10
        Me.btnKurang.Text = "−"
        Me.btnKurang.UseVisualStyleBackColor = True
        '
        'btnTambahQty
        '
        Me.btnTambahQty.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnTambahQty.Location = New System.Drawing.Point(766, 386)
        Me.btnTambahQty.Name = "btnTambahQty"
        Me.btnTambahQty.Size = New System.Drawing.Size(40, 34)
        Me.btnTambahQty.TabIndex = 11
        Me.btnTambahQty.Text = "+"
        Me.btnTambahQty.UseVisualStyleBackColor = True
        '
        'btnHapusItem
        '
        Me.btnHapusItem.Location = New System.Drawing.Point(812, 386)
        Me.btnHapusItem.Name = "btnHapusItem"
        Me.btnHapusItem.Size = New System.Drawing.Size(90, 34)
        Me.btnHapusItem.TabIndex = 12
        Me.btnHapusItem.Text = "Hapus"
        Me.btnHapusItem.UseVisualStyleBackColor = True
        '
        'btnBatal
        '
        Me.btnBatal.Location = New System.Drawing.Point(1040, 386)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(120, 34)
        Me.btnBatal.TabIndex = 13
        Me.btnBatal.Text = "Kosongkan"
        Me.btnBatal.UseVisualStyleBackColor = True
        '
        'pnlBayar
        '
        Me.pnlBayar.BackColor = System.Drawing.Color.White
        Me.pnlBayar.Controls.Add(Me.btnBayar)
        Me.pnlBayar.Controls.Add(Me.lblQrisInfo)
        Me.pnlBayar.Controls.Add(Me.pnlTunai)
        Me.pnlBayar.Controls.Add(Me.rbQris)
        Me.pnlBayar.Controls.Add(Me.rbTunai)
        Me.pnlBayar.Controls.Add(Me.lblTotal)
        Me.pnlBayar.Controls.Add(Me.lblTotalJudul)
        Me.pnlBayar.Location = New System.Drawing.Point(720, 430)
        Me.pnlBayar.Name = "pnlBayar"
        Me.pnlBayar.Size = New System.Drawing.Size(440, 232)
        Me.pnlBayar.TabIndex = 14
        '
        'lblTotalJudul
        '
        Me.lblTotalJudul.AutoSize = True
        Me.lblTotalJudul.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalJudul.ForeColor = System.Drawing.Color.Gray
        Me.lblTotalJudul.Location = New System.Drawing.Point(14, 18)
        Me.lblTotalJudul.Name = "lblTotalJudul"
        Me.lblTotalJudul.Size = New System.Drawing.Size(51, 19)
        Me.lblTotalJudul.TabIndex = 0
        Me.lblTotalJudul.Text = "TOTAL"
        '
        'lblTotal
        '
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(110, 4)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(316, 46)
        Me.lblTotal.TabIndex = 1
        Me.lblTotal.Text = "Rp 0"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'rbTunai
        '
        Me.rbTunai.Appearance = System.Windows.Forms.Appearance.Button
        Me.rbTunai.Checked = True
        Me.rbTunai.Location = New System.Drawing.Point(14, 56)
        Me.rbTunai.Name = "rbTunai"
        Me.rbTunai.Size = New System.Drawing.Size(130, 34)
        Me.rbTunai.TabIndex = 2
        Me.rbTunai.TabStop = True
        Me.rbTunai.Text = "Tunai"
        Me.rbTunai.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.rbTunai.UseVisualStyleBackColor = True
        '
        'rbQris
        '
        Me.rbQris.Appearance = System.Windows.Forms.Appearance.Button
        Me.rbQris.Location = New System.Drawing.Point(150, 56)
        Me.rbQris.Name = "rbQris"
        Me.rbQris.Size = New System.Drawing.Size(160, 34)
        Me.rbQris.TabIndex = 3
        Me.rbQris.Text = "QRIS (Midtrans)"
        Me.rbQris.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.rbQris.UseVisualStyleBackColor = True
        '
        'pnlTunai
        '
        Me.pnlTunai.Controls.Add(Me.lblKembali)
        Me.pnlTunai.Controls.Add(Me.lblKembaliJudul)
        Me.pnlTunai.Controls.Add(Me.btn100rb)
        Me.pnlTunai.Controls.Add(Me.btn50rb)
        Me.pnlTunai.Controls.Add(Me.btnUangPas)
        Me.pnlTunai.Controls.Add(Me.txtBayar)
        Me.pnlTunai.Controls.Add(Me.lblBayarJudul)
        Me.pnlTunai.Location = New System.Drawing.Point(0, 96)
        Me.pnlTunai.Name = "pnlTunai"
        Me.pnlTunai.Size = New System.Drawing.Size(440, 88)
        Me.pnlTunai.TabIndex = 4
        '
        'lblBayarJudul
        '
        Me.lblBayarJudul.AutoSize = True
        Me.lblBayarJudul.Location = New System.Drawing.Point(14, 2)
        Me.lblBayarJudul.Name = "lblBayarJudul"
        Me.lblBayarJudul.Size = New System.Drawing.Size(115, 19)
        Me.lblBayarJudul.TabIndex = 0
        Me.lblBayarJudul.Text = "Uang Bayar (Rp)"
        '
        'txtBayar
        '
        Me.txtBayar.Font = New System.Drawing.Font("Segoe UI", 14.0!)
        Me.txtBayar.Location = New System.Drawing.Point(14, 24)
        Me.txtBayar.MaxLength = 12
        Me.txtBayar.Name = "txtBayar"
        Me.txtBayar.Size = New System.Drawing.Size(190, 32)
        Me.txtBayar.TabIndex = 1
        Me.txtBayar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnUangPas
        '
        Me.btnUangPas.Location = New System.Drawing.Point(212, 24)
        Me.btnUangPas.Name = "btnUangPas"
        Me.btnUangPas.Size = New System.Drawing.Size(70, 32)
        Me.btnUangPas.TabIndex = 2
        Me.btnUangPas.Text = "Pas"
        Me.btnUangPas.UseVisualStyleBackColor = True
        '
        'btn50rb
        '
        Me.btn50rb.Location = New System.Drawing.Point(286, 24)
        Me.btn50rb.Name = "btn50rb"
        Me.btn50rb.Size = New System.Drawing.Size(66, 32)
        Me.btn50rb.TabIndex = 3
        Me.btn50rb.Tag = "50000"
        Me.btn50rb.Text = "50rb"
        Me.btn50rb.UseVisualStyleBackColor = True
        '
        'btn100rb
        '
        Me.btn100rb.Location = New System.Drawing.Point(356, 24)
        Me.btn100rb.Name = "btn100rb"
        Me.btn100rb.Size = New System.Drawing.Size(70, 32)
        Me.btn100rb.TabIndex = 4
        Me.btn100rb.Tag = "100000"
        Me.btn100rb.Text = "100rb"
        Me.btn100rb.UseVisualStyleBackColor = True
        '
        'lblKembaliJudul
        '
        Me.lblKembaliJudul.AutoSize = True
        Me.lblKembaliJudul.Location = New System.Drawing.Point(14, 64)
        Me.lblKembaliJudul.Name = "lblKembaliJudul"
        Me.lblKembaliJudul.Size = New System.Drawing.Size(71, 19)
        Me.lblKembaliJudul.TabIndex = 5
        Me.lblKembaliJudul.Text = "Kembalian"
        '
        'lblKembali
        '
        Me.lblKembali.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblKembali.Location = New System.Drawing.Point(150, 59)
        Me.lblKembali.Name = "lblKembali"
        Me.lblKembali.Size = New System.Drawing.Size(276, 28)
        Me.lblKembali.TabIndex = 6
        Me.lblKembali.Text = "Rp 0"
        Me.lblKembali.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblQrisInfo
        '
        Me.lblQrisInfo.ForeColor = System.Drawing.Color.DimGray
        Me.lblQrisInfo.Location = New System.Drawing.Point(14, 100)
        Me.lblQrisInfo.Name = "lblQrisInfo"
        Me.lblQrisInfo.Size = New System.Drawing.Size(412, 80)
        Me.lblQrisInfo.TabIndex = 5
        Me.lblQrisInfo.Text = "Pelanggan membayar dengan scan kode QRIS. Klik BAYAR untuk menampilkan kode QR, status pembayaran dicek otomatis."
        Me.lblQrisInfo.Visible = False
        '
        'btnBayar
        '
        Me.btnBayar.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnBayar.Location = New System.Drawing.Point(14, 186)
        Me.btnBayar.Name = "btnBayar"
        Me.btnBayar.Size = New System.Drawing.Size(412, 40)
        Me.btnBayar.TabIndex = 6
        Me.btnBayar.Text = "BAYAR"
        Me.btnBayar.UseVisualStyleBackColor = True
        '
        'printStruk
        '
        Me.printStruk.DocumentName = "Struk KasirKu"
        '
        'previewStruk
        '
        Me.previewStruk.ClientSize = New System.Drawing.Size(500, 600)
        Me.previewStruk.Document = Me.printStruk
        Me.previewStruk.Name = "previewStruk"
        Me.previewStruk.Text = "Preview Struk"
        Me.previewStruk.UseAntiAlias = True
        '
        'FormTransaksi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1180, 680)
        Me.Controls.Add(Me.lblMenuKosong)
        Me.Controls.Add(Me.pnlBayar)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnHapusItem)
        Me.Controls.Add(Me.btnTambahQty)
        Me.Controls.Add(Me.btnKurang)
        Me.Controls.Add(Me.dgvKeranjang)
        Me.Controls.Add(Me.lblJumlahItem)
        Me.Controls.Add(Me.lblPesanan)
        Me.Controls.Add(Me.flpMenu)
        Me.Controls.Add(Me.txtCariMenu)
        Me.Controls.Add(Me.btnKatSnack)
        Me.Controls.Add(Me.btnKatMinuman)
        Me.Controls.Add(Me.btnKatMakanan)
        Me.Controls.Add(Me.btnKatSemua)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormTransaksi"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "KasirKu - Transaksi"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.dgvKeranjang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBayar.ResumeLayout(False)
        Me.pnlBayar.PerformLayout()
        Me.pnlTunai.ResumeLayout(False)
        Me.pnlTunai.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents btnKatSemua As System.Windows.Forms.Button
    Friend WithEvents btnKatMakanan As System.Windows.Forms.Button
    Friend WithEvents btnKatMinuman As System.Windows.Forms.Button
    Friend WithEvents btnKatSnack As System.Windows.Forms.Button
    Friend WithEvents txtCariMenu As System.Windows.Forms.TextBox
    Friend WithEvents flpMenu As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblMenuKosong As System.Windows.Forms.Label
    Friend WithEvents lblPesanan As System.Windows.Forms.Label
    Friend WithEvents lblJumlahItem As System.Windows.Forms.Label
    Friend WithEvents dgvKeranjang As System.Windows.Forms.DataGridView
    Friend WithEvents colIdMenu As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNama As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colHarga As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colQty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colSubtotal As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnKurang As System.Windows.Forms.Button
    Friend WithEvents btnTambahQty As System.Windows.Forms.Button
    Friend WithEvents btnHapusItem As System.Windows.Forms.Button
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents pnlBayar As System.Windows.Forms.Panel
    Friend WithEvents lblTotalJudul As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents rbTunai As System.Windows.Forms.RadioButton
    Friend WithEvents rbQris As System.Windows.Forms.RadioButton
    Friend WithEvents pnlTunai As System.Windows.Forms.Panel
    Friend WithEvents lblBayarJudul As System.Windows.Forms.Label
    Friend WithEvents txtBayar As System.Windows.Forms.TextBox
    Friend WithEvents btnUangPas As System.Windows.Forms.Button
    Friend WithEvents btn50rb As System.Windows.Forms.Button
    Friend WithEvents btn100rb As System.Windows.Forms.Button
    Friend WithEvents lblKembaliJudul As System.Windows.Forms.Label
    Friend WithEvents lblKembali As System.Windows.Forms.Label
    Friend WithEvents lblQrisInfo As System.Windows.Forms.Label
    Friend WithEvents btnBayar As System.Windows.Forms.Button
    Friend WithEvents printStruk As System.Drawing.Printing.PrintDocument
    Friend WithEvents previewStruk As System.Windows.Forms.PrintPreviewDialog
End Class

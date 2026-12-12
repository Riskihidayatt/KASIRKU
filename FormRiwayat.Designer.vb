<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRiwayat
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
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblDari = New System.Windows.Forms.Label()
        Me.dtpDari = New System.Windows.Forms.DateTimePicker()
        Me.lblSampai = New System.Windows.Forms.Label()
        Me.dtpSampai = New System.Windows.Forms.DateTimePicker()
        Me.btnTampilkan = New System.Windows.Forms.Button()
        Me.btnHariIni = New System.Windows.Forms.Button()
        Me.lblDaftar = New System.Windows.Forms.Label()
        Me.dgvTransaksi = New System.Windows.Forms.DataGridView()
        Me.lblDetail = New System.Windows.Forms.Label()
        Me.dgvDetail = New System.Windows.Forms.DataGridView()
        Me.lblJumlahTrx = New System.Windows.Forms.Label()
        Me.lblPendapatan = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        CType(Me.dgvTransaksi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblJudul)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(900, 60)
        Me.pnlHeader.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Location = New System.Drawing.Point(18, 13)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(200, 30)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Riwayat Transaksi"
        '
        'lblDari
        '
        Me.lblDari.AutoSize = True
        Me.lblDari.Location = New System.Drawing.Point(18, 81)
        Me.lblDari.Name = "lblDari"
        Me.lblDari.Size = New System.Drawing.Size(35, 19)
        Me.lblDari.TabIndex = 1
        Me.lblDari.Text = "Dari"
        '
        'dtpDari
        '
        Me.dtpDari.CustomFormat = "dd/MM/yyyy"
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDari.Location = New System.Drawing.Point(60, 77)
        Me.dtpDari.Name = "dtpDari"
        Me.dtpDari.Size = New System.Drawing.Size(150, 25)
        Me.dtpDari.TabIndex = 2
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.Location = New System.Drawing.Point(225, 81)
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.Size = New System.Drawing.Size(53, 19)
        Me.lblSampai.TabIndex = 3
        Me.lblSampai.Text = "Sampai"
        '
        'dtpSampai
        '
        Me.dtpSampai.CustomFormat = "dd/MM/yyyy"
        Me.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpSampai.Location = New System.Drawing.Point(285, 77)
        Me.dtpSampai.Name = "dtpSampai"
        Me.dtpSampai.Size = New System.Drawing.Size(150, 25)
        Me.dtpSampai.TabIndex = 4
        '
        'btnTampilkan
        '
        Me.btnTampilkan.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnTampilkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTampilkan.ForeColor = System.Drawing.Color.White
        Me.btnTampilkan.Location = New System.Drawing.Point(450, 74)
        Me.btnTampilkan.Name = "btnTampilkan"
        Me.btnTampilkan.Size = New System.Drawing.Size(120, 32)
        Me.btnTampilkan.TabIndex = 5
        Me.btnTampilkan.Text = "Tampilkan"
        Me.btnTampilkan.UseVisualStyleBackColor = False
        '
        'btnHariIni
        '
        Me.btnHariIni.Location = New System.Drawing.Point(580, 74)
        Me.btnHariIni.Name = "btnHariIni"
        Me.btnHariIni.Size = New System.Drawing.Size(100, 32)
        Me.btnHariIni.TabIndex = 6
        Me.btnHariIni.Text = "Hari Ini"
        Me.btnHariIni.UseVisualStyleBackColor = True
        '
        'lblDaftar
        '
        Me.lblDaftar.AutoSize = True
        Me.lblDaftar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblDaftar.Location = New System.Drawing.Point(18, 120)
        Me.lblDaftar.Name = "lblDaftar"
        Me.lblDaftar.Size = New System.Drawing.Size(120, 19)
        Me.lblDaftar.TabIndex = 7
        Me.lblDaftar.Text = "Daftar Transaksi"
        '
        'dgvTransaksi
        '
        Me.dgvTransaksi.AllowUserToAddRows = False
        Me.dgvTransaksi.AllowUserToDeleteRows = False
        Me.dgvTransaksi.AllowUserToResizeRows = False
        Me.dgvTransaksi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTransaksi.BackgroundColor = System.Drawing.Color.White
        Me.dgvTransaksi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransaksi.Location = New System.Drawing.Point(20, 145)
        Me.dgvTransaksi.MultiSelect = False
        Me.dgvTransaksi.Name = "dgvTransaksi"
        Me.dgvTransaksi.ReadOnly = True
        Me.dgvTransaksi.RowHeadersVisible = False
        Me.dgvTransaksi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTransaksi.Size = New System.Drawing.Size(860, 200)
        Me.dgvTransaksi.TabIndex = 8
        '
        'lblDetail
        '
        Me.lblDetail.AutoSize = True
        Me.lblDetail.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetail.Location = New System.Drawing.Point(18, 356)
        Me.lblDetail.Name = "lblDetail"
        Me.lblDetail.Size = New System.Drawing.Size(120, 19)
        Me.lblDetail.TabIndex = 9
        Me.lblDetail.Text = "Detail Transaksi"
        '
        'dgvDetail
        '
        Me.dgvDetail.AllowUserToAddRows = False
        Me.dgvDetail.AllowUserToDeleteRows = False
        Me.dgvDetail.AllowUserToResizeRows = False
        Me.dgvDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDetail.BackgroundColor = System.Drawing.Color.White
        Me.dgvDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDetail.Location = New System.Drawing.Point(20, 381)
        Me.dgvDetail.MultiSelect = False
        Me.dgvDetail.Name = "dgvDetail"
        Me.dgvDetail.ReadOnly = True
        Me.dgvDetail.RowHeadersVisible = False
        Me.dgvDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDetail.Size = New System.Drawing.Size(860, 150)
        Me.dgvDetail.TabIndex = 10
        '
        'lblJumlahTrx
        '
        Me.lblJumlahTrx.AutoSize = True
        Me.lblJumlahTrx.Location = New System.Drawing.Point(18, 548)
        Me.lblJumlahTrx.Name = "lblJumlahTrx"
        Me.lblJumlahTrx.Size = New System.Drawing.Size(140, 19)
        Me.lblJumlahTrx.TabIndex = 11
        Me.lblJumlahTrx.Text = "Jumlah transaksi: 0"
        '
        'lblPendapatan
        '
        Me.lblPendapatan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblPendapatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.lblPendapatan.Location = New System.Drawing.Point(440, 543)
        Me.lblPendapatan.Name = "lblPendapatan"
        Me.lblPendapatan.Size = New System.Drawing.Size(440, 28)
        Me.lblPendapatan.TabIndex = 12
        Me.lblPendapatan.Text = "Total Pendapatan: Rp 0"
        Me.lblPendapatan.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'FormRiwayat
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(900, 585)
        Me.Controls.Add(Me.lblPendapatan)
        Me.Controls.Add(Me.lblJumlahTrx)
        Me.Controls.Add(Me.dgvDetail)
        Me.Controls.Add(Me.lblDetail)
        Me.Controls.Add(Me.dgvTransaksi)
        Me.Controls.Add(Me.lblDaftar)
        Me.Controls.Add(Me.btnHariIni)
        Me.Controls.Add(Me.btnTampilkan)
        Me.Controls.Add(Me.dtpSampai)
        Me.Controls.Add(Me.lblSampai)
        Me.Controls.Add(Me.dtpDari)
        Me.Controls.Add(Me.lblDari)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormRiwayat"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "KasirKu - Riwayat Transaksi"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.dgvTransaksi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblDari As System.Windows.Forms.Label
    Friend WithEvents dtpDari As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampai As System.Windows.Forms.Label
    Friend WithEvents dtpSampai As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnTampilkan As System.Windows.Forms.Button
    Friend WithEvents btnHariIni As System.Windows.Forms.Button
    Friend WithEvents lblDaftar As System.Windows.Forms.Label
    Friend WithEvents dgvTransaksi As System.Windows.Forms.DataGridView
    Friend WithEvents lblDetail As System.Windows.Forms.Label
    Friend WithEvents dgvDetail As System.Windows.Forms.DataGridView
    Friend WithEvents lblJumlahTrx As System.Windows.Forms.Label
    Friend WithEvents lblPendapatan As System.Windows.Forms.Label
End Class

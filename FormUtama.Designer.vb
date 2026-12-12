<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormUtama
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
        Me.components = New System.ComponentModel.Container()
        Me.mnuUtama = New System.Windows.Forms.MenuStrip()
        Me.mnuTransaksi = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDataMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRiwayat = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuLogout = New System.Windows.Forms.ToolStripMenuItem()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblSelamat = New System.Windows.Forms.Label()
        Me.lblPeran = New System.Windows.Forms.Label()
        Me.lblRingkasan = New System.Windows.Forms.Label()
        Me.pnlPendapatan = New System.Windows.Forms.Panel()
        Me.lblJudulPendapatan = New System.Windows.Forms.Label()
        Me.lblPendapatan = New System.Windows.Forms.Label()
        Me.pnlJumlah = New System.Windows.Forms.Panel()
        Me.lblJudulJumlah = New System.Windows.Forms.Label()
        Me.lblJumlah = New System.Windows.Forms.Label()
        Me.pnlTerlaris = New System.Windows.Forms.Panel()
        Me.lblJudulTerlaris = New System.Windows.Forms.Label()
        Me.lblTerlaris = New System.Windows.Forms.Label()
        Me.lblMenuCepat = New System.Windows.Forms.Label()
        Me.btnTransaksi = New System.Windows.Forms.Button()
        Me.btnDataMenu = New System.Windows.Forms.Button()
        Me.btnRiwayat = New System.Windows.Forms.Button()
        Me.stsUtama = New System.Windows.Forms.StatusStrip()
        Me.lblStatusUser = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblStatusSpasi = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblStatusJam = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tmrJam = New System.Windows.Forms.Timer(Me.components)
        Me.mnuUtama.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlPendapatan.SuspendLayout()
        Me.pnlJumlah.SuspendLayout()
        Me.pnlTerlaris.SuspendLayout()
        Me.stsUtama.SuspendLayout()
        Me.SuspendLayout()
        '
        'mnuUtama
        '
        Me.mnuUtama.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuTransaksi, Me.mnuDataMenu, Me.mnuRiwayat, Me.mnuLogout})
        Me.mnuUtama.Location = New System.Drawing.Point(0, 0)
        Me.mnuUtama.Name = "mnuUtama"
        Me.mnuUtama.Size = New System.Drawing.Size(800, 27)
        Me.mnuUtama.TabIndex = 0
        '
        'mnuTransaksi
        '
        Me.mnuTransaksi.Name = "mnuTransaksi"
        Me.mnuTransaksi.Size = New System.Drawing.Size(80, 23)
        Me.mnuTransaksi.Text = "&Transaksi"
        '
        'mnuDataMenu
        '
        Me.mnuDataMenu.Name = "mnuDataMenu"
        Me.mnuDataMenu.Size = New System.Drawing.Size(88, 23)
        Me.mnuDataMenu.Text = "&Data Menu"
        '
        'mnuRiwayat
        '
        Me.mnuRiwayat.Name = "mnuRiwayat"
        Me.mnuRiwayat.Size = New System.Drawing.Size(70, 23)
        Me.mnuRiwayat.Text = "&Riwayat"
        '
        'mnuLogout
        '
        Me.mnuLogout.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.mnuLogout.Name = "mnuLogout"
        Me.mnuLogout.Size = New System.Drawing.Size(66, 23)
        Me.mnuLogout.Text = "&Logout"
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblPeran)
        Me.pnlHeader.Controls.Add(Me.lblSelamat)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 27)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(800, 80)
        Me.pnlHeader.TabIndex = 1
        '
        'lblSelamat
        '
        Me.lblSelamat.AutoSize = True
        Me.lblSelamat.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelamat.ForeColor = System.Drawing.Color.White
        Me.lblSelamat.Location = New System.Drawing.Point(18, 10)
        Me.lblSelamat.Name = "lblSelamat"
        Me.lblSelamat.Size = New System.Drawing.Size(210, 30)
        Me.lblSelamat.TabIndex = 0
        Me.lblSelamat.Text = "Selamat datang, ..."
        '
        'lblPeran
        '
        Me.lblPeran.AutoSize = True
        Me.lblPeran.ForeColor = System.Drawing.Color.White
        Me.lblPeran.Location = New System.Drawing.Point(21, 46)
        Me.lblPeran.Name = "lblPeran"
        Me.lblPeran.Size = New System.Drawing.Size(50, 19)
        Me.lblPeran.TabIndex = 1
        Me.lblPeran.Text = "Peran: -"
        '
        'lblRingkasan
        '
        Me.lblRingkasan.AutoSize = True
        Me.lblRingkasan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblRingkasan.Location = New System.Drawing.Point(18, 120)
        Me.lblRingkasan.Name = "lblRingkasan"
        Me.lblRingkasan.Size = New System.Drawing.Size(150, 21)
        Me.lblRingkasan.TabIndex = 2
        Me.lblRingkasan.Text = "Ringkasan Hari Ini"
        '
        'pnlPendapatan
        '
        Me.pnlPendapatan.BackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlPendapatan.Controls.Add(Me.lblPendapatan)
        Me.pnlPendapatan.Controls.Add(Me.lblJudulPendapatan)
        Me.pnlPendapatan.Location = New System.Drawing.Point(20, 150)
        Me.pnlPendapatan.Name = "pnlPendapatan"
        Me.pnlPendapatan.Size = New System.Drawing.Size(240, 100)
        Me.pnlPendapatan.TabIndex = 3
        '
        'lblJudulPendapatan
        '
        Me.lblJudulPendapatan.AutoSize = True
        Me.lblJudulPendapatan.ForeColor = System.Drawing.Color.DimGray
        Me.lblJudulPendapatan.Location = New System.Drawing.Point(12, 10)
        Me.lblJudulPendapatan.Name = "lblJudulPendapatan"
        Me.lblJudulPendapatan.Size = New System.Drawing.Size(80, 19)
        Me.lblJudulPendapatan.TabIndex = 0
        Me.lblJudulPendapatan.Text = "Pendapatan"
        '
        'lblPendapatan
        '
        Me.lblPendapatan.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblPendapatan.Location = New System.Drawing.Point(12, 40)
        Me.lblPendapatan.Name = "lblPendapatan"
        Me.lblPendapatan.Size = New System.Drawing.Size(216, 45)
        Me.lblPendapatan.TabIndex = 1
        Me.lblPendapatan.Text = "Rp 0"
        Me.lblPendapatan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlJumlah
        '
        Me.pnlJumlah.BackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlJumlah.Controls.Add(Me.lblJumlah)
        Me.pnlJumlah.Controls.Add(Me.lblJudulJumlah)
        Me.pnlJumlah.Location = New System.Drawing.Point(280, 150)
        Me.pnlJumlah.Name = "pnlJumlah"
        Me.pnlJumlah.Size = New System.Drawing.Size(240, 100)
        Me.pnlJumlah.TabIndex = 4
        '
        'lblJudulJumlah
        '
        Me.lblJudulJumlah.AutoSize = True
        Me.lblJudulJumlah.ForeColor = System.Drawing.Color.DimGray
        Me.lblJudulJumlah.Location = New System.Drawing.Point(12, 10)
        Me.lblJudulJumlah.Name = "lblJudulJumlah"
        Me.lblJudulJumlah.Size = New System.Drawing.Size(120, 19)
        Me.lblJudulJumlah.TabIndex = 0
        Me.lblJudulJumlah.Text = "Jumlah Transaksi"
        '
        'lblJumlah
        '
        Me.lblJumlah.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblJumlah.Location = New System.Drawing.Point(12, 40)
        Me.lblJumlah.Name = "lblJumlah"
        Me.lblJumlah.Size = New System.Drawing.Size(216, 45)
        Me.lblJumlah.TabIndex = 1
        Me.lblJumlah.Text = "0"
        Me.lblJumlah.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlTerlaris
        '
        Me.pnlTerlaris.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.pnlTerlaris.Controls.Add(Me.lblTerlaris)
        Me.pnlTerlaris.Controls.Add(Me.lblJudulTerlaris)
        Me.pnlTerlaris.Location = New System.Drawing.Point(540, 150)
        Me.pnlTerlaris.Name = "pnlTerlaris"
        Me.pnlTerlaris.Size = New System.Drawing.Size(240, 100)
        Me.pnlTerlaris.TabIndex = 5
        '
        'lblJudulTerlaris
        '
        Me.lblJudulTerlaris.AutoSize = True
        Me.lblJudulTerlaris.ForeColor = System.Drawing.Color.DimGray
        Me.lblJudulTerlaris.Location = New System.Drawing.Point(12, 10)
        Me.lblJudulTerlaris.Name = "lblJudulTerlaris"
        Me.lblJudulTerlaris.Size = New System.Drawing.Size(95, 19)
        Me.lblJudulTerlaris.TabIndex = 0
        Me.lblJudulTerlaris.Text = "Menu Terlaris"
        '
        'lblTerlaris
        '
        Me.lblTerlaris.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTerlaris.Location = New System.Drawing.Point(12, 36)
        Me.lblTerlaris.Name = "lblTerlaris"
        Me.lblTerlaris.Size = New System.Drawing.Size(216, 55)
        Me.lblTerlaris.TabIndex = 1
        Me.lblTerlaris.Text = "-"
        Me.lblTerlaris.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblMenuCepat
        '
        Me.lblMenuCepat.AutoSize = True
        Me.lblMenuCepat.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblMenuCepat.Location = New System.Drawing.Point(18, 268)
        Me.lblMenuCepat.Name = "lblMenuCepat"
        Me.lblMenuCepat.Size = New System.Drawing.Size(97, 21)
        Me.lblMenuCepat.TabIndex = 6
        Me.lblMenuCepat.Text = "Menu Cepat"
        '
        'btnTransaksi
        '
        Me.btnTransaksi.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.btnTransaksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTransaksi.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnTransaksi.ForeColor = System.Drawing.Color.White
        Me.btnTransaksi.Location = New System.Drawing.Point(20, 298)
        Me.btnTransaksi.Name = "btnTransaksi"
        Me.btnTransaksi.Size = New System.Drawing.Size(240, 90)
        Me.btnTransaksi.TabIndex = 7
        Me.btnTransaksi.Text = "Transaksi Baru"
        Me.btnTransaksi.UseVisualStyleBackColor = False
        '
        'btnDataMenu
        '
        Me.btnDataMenu.BackColor = System.Drawing.Color.White
        Me.btnDataMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDataMenu.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnDataMenu.Location = New System.Drawing.Point(280, 298)
        Me.btnDataMenu.Name = "btnDataMenu"
        Me.btnDataMenu.Size = New System.Drawing.Size(240, 90)
        Me.btnDataMenu.TabIndex = 8
        Me.btnDataMenu.Text = "Data Menu"
        Me.btnDataMenu.UseVisualStyleBackColor = False
        '
        'btnRiwayat
        '
        Me.btnRiwayat.BackColor = System.Drawing.Color.White
        Me.btnRiwayat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRiwayat.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnRiwayat.Location = New System.Drawing.Point(540, 298)
        Me.btnRiwayat.Name = "btnRiwayat"
        Me.btnRiwayat.Size = New System.Drawing.Size(240, 90)
        Me.btnRiwayat.TabIndex = 9
        Me.btnRiwayat.Text = "Riwayat Transaksi"
        Me.btnRiwayat.UseVisualStyleBackColor = False
        '
        'stsUtama
        '
        Me.stsUtama.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatusUser, Me.lblStatusSpasi, Me.lblStatusJam})
        Me.stsUtama.Location = New System.Drawing.Point(0, 418)
        Me.stsUtama.Name = "stsUtama"
        Me.stsUtama.Size = New System.Drawing.Size(800, 22)
        Me.stsUtama.TabIndex = 10
        '
        'lblStatusUser
        '
        Me.lblStatusUser.Name = "lblStatusUser"
        Me.lblStatusUser.Size = New System.Drawing.Size(100, 17)
        Me.lblStatusUser.Text = "Login sebagai: -"
        '
        'lblStatusSpasi
        '
        Me.lblStatusSpasi.Name = "lblStatusSpasi"
        Me.lblStatusSpasi.Size = New System.Drawing.Size(500, 17)
        Me.lblStatusSpasi.Spring = True
        '
        'lblStatusJam
        '
        Me.lblStatusJam.Name = "lblStatusJam"
        Me.lblStatusJam.Size = New System.Drawing.Size(150, 17)
        Me.lblStatusJam.Text = "-"
        '
        'tmrJam
        '
        Me.tmrJam.Enabled = True
        Me.tmrJam.Interval = 1000
        '
        'FormUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(800, 440)
        Me.Controls.Add(Me.btnRiwayat)
        Me.Controls.Add(Me.btnDataMenu)
        Me.Controls.Add(Me.btnTransaksi)
        Me.Controls.Add(Me.lblMenuCepat)
        Me.Controls.Add(Me.pnlTerlaris)
        Me.Controls.Add(Me.pnlJumlah)
        Me.Controls.Add(Me.pnlPendapatan)
        Me.Controls.Add(Me.lblRingkasan)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.stsUtama)
        Me.Controls.Add(Me.mnuUtama)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MainMenuStrip = Me.mnuUtama
        Me.MaximizeBox = False
        Me.Name = "FormUtama"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "KasirKu - Menu Utama"
        Me.mnuUtama.ResumeLayout(False)
        Me.mnuUtama.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlPendapatan.ResumeLayout(False)
        Me.pnlPendapatan.PerformLayout()
        Me.pnlJumlah.ResumeLayout(False)
        Me.pnlJumlah.PerformLayout()
        Me.pnlTerlaris.ResumeLayout(False)
        Me.pnlTerlaris.PerformLayout()
        Me.stsUtama.ResumeLayout(False)
        Me.stsUtama.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents mnuUtama As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuTransaksi As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuDataMenu As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuRiwayat As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuLogout As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblSelamat As System.Windows.Forms.Label
    Friend WithEvents lblPeran As System.Windows.Forms.Label
    Friend WithEvents lblRingkasan As System.Windows.Forms.Label
    Friend WithEvents pnlPendapatan As System.Windows.Forms.Panel
    Friend WithEvents lblJudulPendapatan As System.Windows.Forms.Label
    Friend WithEvents lblPendapatan As System.Windows.Forms.Label
    Friend WithEvents pnlJumlah As System.Windows.Forms.Panel
    Friend WithEvents lblJudulJumlah As System.Windows.Forms.Label
    Friend WithEvents lblJumlah As System.Windows.Forms.Label
    Friend WithEvents pnlTerlaris As System.Windows.Forms.Panel
    Friend WithEvents lblJudulTerlaris As System.Windows.Forms.Label
    Friend WithEvents lblTerlaris As System.Windows.Forms.Label
    Friend WithEvents lblMenuCepat As System.Windows.Forms.Label
    Friend WithEvents btnTransaksi As System.Windows.Forms.Button
    Friend WithEvents btnDataMenu As System.Windows.Forms.Button
    Friend WithEvents btnRiwayat As System.Windows.Forms.Button
    Friend WithEvents stsUtama As System.Windows.Forms.StatusStrip
    Friend WithEvents lblStatusUser As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblStatusSpasi As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblStatusJam As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tmrJam As System.Windows.Forms.Timer
End Class

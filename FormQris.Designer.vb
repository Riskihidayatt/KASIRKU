<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormQris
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
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblTotalJudul = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.picQr = New System.Windows.Forms.PictureBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblOrder = New System.Windows.Forms.Label()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.lnkSimulator = New System.Windows.Forms.LinkLabel()
        Me.btnAksi = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.tmrCek = New System.Windows.Forms.Timer(Me.components)
        Me.pnlHeader.SuspendLayout()
        CType(Me.picQr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblJudul)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(420, 56)
        Me.pnlHeader.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Location = New System.Drawing.Point(18, 13)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(180, 25)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Pembayaran QRIS"
        '
        'lblTotalJudul
        '
        Me.lblTotalJudul.ForeColor = System.Drawing.Color.Gray
        Me.lblTotalJudul.Location = New System.Drawing.Point(20, 68)
        Me.lblTotalJudul.Name = "lblTotalJudul"
        Me.lblTotalJudul.Size = New System.Drawing.Size(380, 20)
        Me.lblTotalJudul.TabIndex = 1
        Me.lblTotalJudul.Text = "Total Pembayaran"
        Me.lblTotalJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTotal
        '
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(20, 88)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(380, 40)
        Me.lblTotal.TabIndex = 2
        Me.lblTotal.Text = "Rp 0"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'picQr
        '
        Me.picQr.BackColor = System.Drawing.Color.White
        Me.picQr.Location = New System.Drawing.Point(70, 136)
        Me.picQr.Name = "picQr"
        Me.picQr.Size = New System.Drawing.Size(280, 280)
        Me.picQr.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picQr.TabIndex = 3
        Me.picQr.TabStop = False
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.Location = New System.Drawing.Point(20, 426)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(380, 26)
        Me.lblStatus.TabIndex = 4
        Me.lblStatus.Text = "Membuat kode QR..."
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblOrder
        '
        Me.lblOrder.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblOrder.ForeColor = System.Drawing.Color.Gray
        Me.lblOrder.Location = New System.Drawing.Point(20, 454)
        Me.lblOrder.Name = "lblOrder"
        Me.lblOrder.Size = New System.Drawing.Size(380, 18)
        Me.lblOrder.TabIndex = 5
        Me.lblOrder.Text = "Order ID: -"
        Me.lblOrder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblMode
        '
        Me.lblMode.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblMode.ForeColor = System.Drawing.Color.Gray
        Me.lblMode.Location = New System.Drawing.Point(20, 472)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.Size = New System.Drawing.Size(380, 18)
        Me.lblMode.TabIndex = 6
        Me.lblMode.Text = "Mode: -"
        Me.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lnkSimulator
        '
        Me.lnkSimulator.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkSimulator.Location = New System.Drawing.Point(20, 492)
        Me.lnkSimulator.Name = "lnkSimulator"
        Me.lnkSimulator.Size = New System.Drawing.Size(380, 18)
        Me.lnkSimulator.TabIndex = 7
        Me.lnkSimulator.TabStop = True
        Me.lnkSimulator.Text = "Buka Simulator Midtrans untuk uji bayar"
        Me.lnkSimulator.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lnkSimulator.Visible = False
        '
        'btnAksi
        '
        Me.btnAksi.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAksi.Location = New System.Drawing.Point(20, 522)
        Me.btnAksi.Name = "btnAksi"
        Me.btnAksi.Size = New System.Drawing.Size(225, 42)
        Me.btnAksi.TabIndex = 8
        Me.btnAksi.Text = "Cek Status"
        Me.btnAksi.UseVisualStyleBackColor = True
        '
        'btnBatal
        '
        Me.btnBatal.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnBatal.Location = New System.Drawing.Point(255, 522)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(145, 42)
        Me.btnBatal.TabIndex = 9
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = True
        '
        'tmrCek
        '
        Me.tmrCek.Interval = 3000
        '
        'FormQris
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btnBatal
        Me.ClientSize = New System.Drawing.Size(420, 580)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnAksi)
        Me.Controls.Add(Me.lnkSimulator)
        Me.Controls.Add(Me.lblMode)
        Me.Controls.Add(Me.lblOrder)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.picQr)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.lblTotalJudul)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormQris"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "KasirKu - QRIS"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.picQr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblTotalJudul As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents picQr As System.Windows.Forms.PictureBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents lblOrder As System.Windows.Forms.Label
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lnkSimulator As System.Windows.Forms.LinkLabel
    Friend WithEvents btnAksi As System.Windows.Forms.Button
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents tmrCek As System.Windows.Forms.Timer
End Class

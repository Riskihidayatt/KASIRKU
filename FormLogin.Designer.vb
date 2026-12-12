<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogin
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
        pnlHeader = New Panel()
        lblSub = New Label()
        lblJudul = New Label()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        chkTampil = New CheckBox()
        btnLogin = New Button()
        btnKeluar = New Button()
        lblInfo = New Label()
        SqlConnection1 = New Microsoft.Data.SqlClient.SqlConnection()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(192), CByte(57), CByte(43))
        pnlHeader.Controls.Add(lblSub)
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(400, 90)
        pnlHeader.TabIndex = 0
        ' 
        ' lblSub
        ' 
        lblSub.ForeColor = Color.White
        lblSub.Location = New Point(20, 56)
        lblSub.Name = "lblSub"
        lblSub.Size = New Size(360, 22)
        lblSub.TabIndex = 1
        lblSub.Text = "Aplikasi Kasir Restoran"
        lblSub.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblJudul
        ' 
        lblJudul.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(20, 12)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(360, 42)
        lblJudul.TabIndex = 0
        lblJudul.Text = "KasirKu"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(40, 112)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(71, 19)
        lblUsername.TabIndex = 1
        lblUsername.Text = "Username"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(40, 135)
        txtUsername.MaxLength = 50
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(320, 25)
        txtUsername.TabIndex = 2
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(40, 175)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(67, 19)
        lblPassword.TabIndex = 3
        lblPassword.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(40, 198)
        txtPassword.MaxLength = 100
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(320, 25)
        txtPassword.TabIndex = 4
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' chkTampil
        ' 
        chkTampil.AutoSize = True
        chkTampil.Location = New Point(40, 232)
        chkTampil.Name = "chkTampil"
        chkTampil.Size = New Size(150, 23)
        chkTampil.TabIndex = 5
        chkTampil.Text = "Tampilkan password"
        chkTampil.UseVisualStyleBackColor = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(192), CByte(57), CByte(43))
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(40, 272)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(155, 38)
        btnLogin.TabIndex = 6
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' btnKeluar
        ' 
        btnKeluar.DialogResult = DialogResult.Cancel
        btnKeluar.Location = New Point(205, 272)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(155, 38)
        btnKeluar.TabIndex = 7
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = True
        ' 
        ' lblInfo
        ' 
        lblInfo.Font = New Font("Segoe UI", 8.5F)
        lblInfo.ForeColor = Color.Gray
        lblInfo.Location = New Point(20, 322)
        lblInfo.Name = "lblInfo"
        lblInfo.Size = New Size(360, 20)
        lblInfo.TabIndex = 8
        lblInfo.Text = "Akun demo:  admin / admin123   •   kasir / kasir123"
        lblInfo.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' SqlConnection1
        ' 
        SqlConnection1.AccessTokenCallback = Nothing
        SqlConnection1.FireInfoMessageEventOnUserErrors = False
        SqlConnection1.RegisteredApplication = Microsoft.Data.SqlClient.RegisteredApplication.Unknown
        SqlConnection1.SspiContextProvider = Nothing
        ' 
        ' FormLogin
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        CancelButton = btnKeluar
        ClientSize = New Size(400, 355)
        Controls.Add(lblInfo)
        Controls.Add(btnKeluar)
        Controls.Add(btnLogin)
        Controls.Add(chkTampil)
        Controls.Add(txtPassword)
        Controls.Add(lblPassword)
        Controls.Add(txtUsername)
        Controls.Add(lblUsername)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 10.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "FormLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login - KasirKu"
        pnlHeader.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblSub As System.Windows.Forms.Label
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents chkTampil As System.Windows.Forms.CheckBox
    Friend WithEvents btnLogin As System.Windows.Forms.Button
    Friend WithEvents btnKeluar As System.Windows.Forms.Button
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents SqlConnection1 As Microsoft.Data.SqlClient.SqlConnection
End Class

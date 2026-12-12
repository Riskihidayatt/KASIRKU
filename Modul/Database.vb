Imports Microsoft.Data.SqlClient

''' <summary>
''' Modul koneksi database. Semua akses ke SQL Server LocalDB lewat modul ini.
''' </summary>
Module Database

    Private Const ServerLocalDB As String = "Data Source=(localdb)\MSSQLLocalDB;TrustServerCertificate=True;"
    Public Const NamaDatabase As String = "KasirKuDB"
    Public ReadOnly ConnString As String = ServerLocalDB & "Initial Catalog=" & NamaDatabase & ";"

    ''' <summary>
    ''' Membuat database, tabel, dan data awal jika belum ada.
    ''' Dipanggil sekali saat aplikasi dibuka.
    ''' </summary>
    Public Sub SiapkanDatabase()
        Using conn As New SqlConnection(ServerLocalDB & "Initial Catalog=master;")
            conn.Open()
            Using cmd As New SqlCommand("IF DB_ID('" & NamaDatabase & "') IS NULL CREATE DATABASE " & NamaDatabase & ";", conn)
                cmd.CommandTimeout = 120
                cmd.ExecuteNonQuery()
            End Using
        End Using

        Jalankan(SqlBuatTabel)

        If CInt(AmbilNilai("SELECT COUNT(*) FROM Pengguna")) = 0 Then
            Jalankan(SqlDataAwal)
        End If
    End Sub

    ''' <summary>Menjalankan SELECT dan mengembalikan hasilnya sebagai DataTable.</summary>
    Public Function AmbilTabel(sql As String, ParamArray parameter() As SqlParameter) As DataTable
        Using conn As New SqlConnection(ConnString)
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddRange(parameter)
                Dim tabel As New DataTable()
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(tabel)
                End Using
                Return tabel
            End Using
        End Using
    End Function

    ''' <summary>Menjalankan INSERT / UPDATE / DELETE. Mengembalikan jumlah baris yang berubah.</summary>
    Public Function Jalankan(sql As String, ParamArray parameter() As SqlParameter) As Integer
        Using conn As New SqlConnection(ConnString)
            conn.Open()
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddRange(parameter)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ''' <summary>Menjalankan query yang menghasilkan satu nilai (misal COUNT atau SUM).</summary>
    Public Function AmbilNilai(sql As String, ParamArray parameter() As SqlParameter) As Object
        Using conn As New SqlConnection(ConnString)
            conn.Open()
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddRange(parameter)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    ''' <summary>Membuat parameter SQL. Parameter mencegah SQL Injection.</summary>
    Public Function Param(nama As String, nilai As Object) As SqlParameter
        Return New SqlParameter(nama, If(nilai, DBNull.Value))
    End Function

    Private Const SqlBuatTabel As String = "
IF OBJECT_ID('Pengguna') IS NULL
CREATE TABLE Pengguna (
    IdPengguna INT IDENTITY(1,1) PRIMARY KEY,
    Username   NVARCHAR(50)  NOT NULL UNIQUE,
    Password   NVARCHAR(100) NOT NULL,
    Peran      NVARCHAR(10)  NOT NULL
);

IF OBJECT_ID('Menu') IS NULL
CREATE TABLE Menu (
    IdMenu   INT IDENTITY(1,1) PRIMARY KEY,
    NamaMenu NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(20)  NOT NULL,
    Harga    DECIMAL(12,0) NOT NULL,
    Aktif    BIT NOT NULL DEFAULT 1
);

IF OBJECT_ID('Transaksi') IS NULL
CREATE TABLE Transaksi (
    IdTransaksi INT IDENTITY(1,1) PRIMARY KEY,
    Tanggal     DATETIME NOT NULL DEFAULT GETDATE(),
    IdPengguna  INT NOT NULL REFERENCES Pengguna(IdPengguna),
    Total       DECIMAL(12,0) NOT NULL,
    Bayar       DECIMAL(12,0) NOT NULL,
    Kembalian   DECIMAL(12,0) NOT NULL
);

IF OBJECT_ID('DetailTransaksi') IS NULL
CREATE TABLE DetailTransaksi (
    IdDetail    INT IDENTITY(1,1) PRIMARY KEY,
    IdTransaksi INT NOT NULL REFERENCES Transaksi(IdTransaksi),
    IdMenu      INT NOT NULL REFERENCES Menu(IdMenu),
    Harga       DECIMAL(12,0) NOT NULL,
    Qty         INT NOT NULL,
    Subtotal    DECIMAL(12,0) NOT NULL
);

-- Kolom tambahan untuk pembayaran (Tunai / QRIS). Ditambahkan otomatis ke database lama.
IF COL_LENGTH('Transaksi', 'MetodeBayar') IS NULL
    ALTER TABLE Transaksi ADD MetodeBayar NVARCHAR(10) NOT NULL
        CONSTRAINT DF_Transaksi_MetodeBayar DEFAULT 'Tunai';

IF COL_LENGTH('Transaksi', 'RefPembayaran') IS NULL
    ALTER TABLE Transaksi ADD RefPembayaran NVARCHAR(50) NULL;"

    Private Const SqlDataAwal As String = "
INSERT INTO Pengguna (Username, Password, Peran) VALUES
    ('admin', 'admin123', 'Admin'),
    ('kasir', 'kasir123', 'Kasir');

INSERT INTO Menu (NamaMenu, Kategori, Harga) VALUES
    ('Nasi Goreng Spesial', 'Makanan', 20000),
    ('Mie Goreng',          'Makanan', 18000),
    ('Ayam Bakar',          'Makanan', 25000),
    ('Soto Ayam',           'Makanan', 17000),
    ('Sate Ayam (10 tusuk)','Makanan', 22000),
    ('Es Teh Manis',        'Minuman', 5000),
    ('Es Jeruk',            'Minuman', 7000),
    ('Kopi Hitam',          'Minuman', 6000),
    ('Jus Alpukat',         'Minuman', 12000),
    ('Kentang Goreng',      'Snack',   10000),
    ('Pisang Goreng',       'Snack',   8000);"

End Module

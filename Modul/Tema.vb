Imports System.Globalization

''' <summary>
''' Warna dan gaya tampilan yang dipakai semua form, supaya tampilan seragam.
''' </summary>
Module Tema

    Public ReadOnly WarnaUtama As Color = Color.FromArgb(192, 57, 43)      ' merah bata
    Public ReadOnly WarnaUtamaMuda As Color = Color.FromArgb(253, 237, 236)
    Public ReadOnly WarnaHijau As Color = Color.FromArgb(39, 174, 96)
    Public ReadOnly WarnaBiru As Color = Color.FromArgb(41, 128, 185)
    Public ReadOnly WarnaOranye As Color = Color.FromArgb(230, 126, 34)
    Public ReadOnly WarnaGelap As Color = Color.FromArgb(44, 62, 80)
    Public ReadOnly WarnaAbu As Color = Color.FromArgb(127, 140, 141)
    Public ReadOnly WarnaGaris As Color = Color.FromArgb(225, 228, 232)
    Public ReadOnly WarnaLatar As Color = Color.FromArgb(244, 246, 249)

    ''' <summary>Membuat warna sedikit lebih gelap (untuk efek hover tombol).</summary>
    Public Function Gelapkan(warna As Color, Optional persen As Double = 0.12) As Color
        Return Color.FromArgb(warna.A,
                              CInt(warna.R * (1 - persen)),
                              CInt(warna.G * (1 - persen)),
                              CInt(warna.B * (1 - persen)))
    End Function

    ''' <summary>Tombol datar berwarna tanpa garis tepi.</summary>
    Public Sub GayaTombol(tombol As Button, warna As Color)
        tombol.FlatStyle = FlatStyle.Flat
        tombol.FlatAppearance.BorderSize = 0
        tombol.BackColor = warna
        tombol.ForeColor = Color.White
        tombol.FlatAppearance.MouseOverBackColor = Gelapkan(warna)
        tombol.FlatAppearance.MouseDownBackColor = Gelapkan(warna, 0.2)
        tombol.Cursor = Cursors.Hand
    End Sub

    ''' <summary>Tombol putih dengan garis tepi tipis.</summary>
    Public Sub GayaTombolGaris(tombol As Button)
        tombol.FlatStyle = FlatStyle.Flat
        tombol.FlatAppearance.BorderSize = 1
        tombol.FlatAppearance.BorderColor = WarnaGaris
        tombol.BackColor = Color.White
        tombol.ForeColor = WarnaGelap
        tombol.FlatAppearance.MouseOverBackColor = WarnaLatar
        tombol.FlatAppearance.MouseDownBackColor = WarnaGaris
        tombol.Cursor = Cursors.Hand
    End Sub

    ''' <summary>Tampilan tabel modern: header gelap, baris tinggi, warna selang-seling.</summary>
    Public Sub GayaGrid(grid As DataGridView)
        grid.BorderStyle = BorderStyle.None
        grid.BackgroundColor = Color.White
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        grid.GridColor = WarnaGaris
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        grid.ColumnHeadersHeight = 38
        grid.RowTemplate.Height = 34

        With grid.ColumnHeadersDefaultCellStyle
            .BackColor = WarnaGelap
            .ForeColor = Color.White
            .SelectionBackColor = WarnaGelap
            .Font = New Font("Segoe UI", 9.5!, FontStyle.Bold)
            .Padding = New Padding(6, 0, 6, 0)
        End With

        With grid.DefaultCellStyle
            .ForeColor = WarnaGelap
            .SelectionBackColor = WarnaUtamaMuda
            .SelectionForeColor = WarnaGelap
            .Padding = New Padding(6, 0, 6, 0)
            .FormatProvider = New CultureInfo("id-ID")   ' angka 25.000 bukan 25,000
        End With

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253)
    End Sub

End Module

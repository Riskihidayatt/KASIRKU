Imports System.Globalization

''' <summary>
''' Menyimpan data pengguna yang sedang login dan fungsi bantu yang dipakai banyak form.
''' </summary>
Module Sesi

    Public IdPengguna As Integer
    Public Username As String = ""
    Public Peran As String = ""

    Public Function IsAdmin() As Boolean
        Return Peran = "Admin"
    End Function

    Public Sub Logout()
        IdPengguna = 0
        Username = ""
        Peran = ""
    End Sub

    Private ReadOnly BudayaIndonesia As New CultureInfo("id-ID")

    ''' <summary>Format angka menjadi Rupiah. Contoh: 15000 -> "Rp 15.000"</summary>
    Public Function Rupiah(nilai As Decimal) As String
        Return "Rp " & Angka(nilai)
    End Function

    ''' <summary>Format angka dengan titik ribuan. Contoh: 15000 -> "15.000"</summary>
    Public Function Angka(nilai As Decimal) As String
        Return nilai.ToString("N0", BudayaIndonesia)
    End Function

    ''' <summary>
    ''' Membaca angka dari teks. "50.000", "Rp 50000", dan "50000" dibaca sama.
    ''' Mengembalikan False jika teks bukan angka.
    ''' </summary>
    Public Function BacaAngka(teks As String, ByRef hasil As Decimal) As Boolean
        Dim bersih As String = teks.Replace("Rp", "").Replace(".", "").Replace(",", "").Trim()
        Return Decimal.TryParse(bersih, NumberStyles.None, CultureInfo.InvariantCulture, hasil)
    End Function

    ''' <summary>Dipasang di event KeyPress agar TextBox hanya menerima angka.</summary>
    Public Sub HanyaAngka(e As KeyPressEventArgs)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

End Module

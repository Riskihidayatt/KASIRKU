Imports System.IO
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Text.Json
Imports QRCoder

''' <summary>
''' Integrasi payment gateway Midtrans (Core API, QRIS) di lingkungan SANDBOX.
''' Sandbox = mode uji coba, tidak ada uang sungguhan yang berpindah.
'''
''' Cara mendapatkan Server Key:
'''   1. Daftar gratis di https://dashboard.midtrans.com/register
'''   2. Pindah ke mode Sandbox, buka Settings > Access Keys
'''   3. Salin "Server Key" (diawali "SB-Mid-server-") ke konstanta ServerKey di bawah
'''
''' Jika ServerKey dikosongkan, aplikasi memakai MODE SIMULASI (tanpa internet).
''' </summary>
Module Midtrans

    Public Const ServerKey As String = ""

    Private Const BaseUrl As String = "https://api.sandbox.midtrans.com"
    Public Const UrlSimulator As String = "https://simulator.sandbox.midtrans.com/v2/qris/index"

    Private ReadOnly Http As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(20)}

    ''' <summary>True jika Server Key sudah diisi (mode Midtrans Sandbox).</summary>
    Public Function Aktif() As Boolean
        Return ServerKey.Trim() <> ""
    End Function

    Public Class HasilQris
        Public OrderId As String
        Public QrUrl As String
        Public Gambar As Image
    End Class

    ''' <summary>Membuat request dengan header Basic Auth (Server Key + ":" di-encode Base64).</summary>
    Private Function BuatRequest(metode As HttpMethod, url As String, Optional isiJson As String = Nothing) As HttpRequestMessage
        Dim req As New HttpRequestMessage(metode, url)
        Dim kunci As String = Convert.ToBase64String(Encoding.UTF8.GetBytes(ServerKey & ":"))
        req.Headers.Authorization = New AuthenticationHeaderValue("Basic", kunci)
        req.Headers.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
        If isiJson IsNot Nothing Then
            req.Content = New StringContent(isiJson, Encoding.UTF8, "application/json")
        End If
        Return req
    End Function

    Private Function AmbilTeks(json As JsonElement, nama As String) As String
        Dim nilai As JsonElement
        If json.TryGetProperty(nama, nilai) AndAlso nilai.ValueKind = JsonValueKind.String Then
            Return nilai.GetString()
        End If
        Return ""
    End Function

    ''' <summary>Meminta Midtrans membuat transaksi QRIS, lalu mengunduh gambar QR-nya.</summary>
    Public Async Function BuatQrisAsync(orderId As String, jumlah As Decimal) As Task(Of HasilQris)
        Dim isi As String = JsonSerializer.Serialize(New With {
            .payment_type = "qris",
            .transaction_details = New With {.order_id = orderId, .gross_amount = CLng(jumlah)},
            .qris = New With {.acquirer = "gopay"}
        })

        Dim hasil As New HasilQris With {.OrderId = orderId}
        Dim qrString As String = ""

        Using resp As HttpResponseMessage = Await Http.SendAsync(BuatRequest(HttpMethod.Post, BaseUrl & "/v2/charge", isi))
            Dim teks As String = Await resp.Content.ReadAsStringAsync()
            Using doc As JsonDocument = JsonDocument.Parse(teks)
                Dim root As JsonElement = doc.RootElement
                If AmbilTeks(root, "status_code") <> "201" Then
                    Throw New Exception(AmbilTeks(root, "status_message") & " (kode " & AmbilTeks(root, "status_code") & ")")
                End If

                qrString = AmbilTeks(root, "qr_string")
                Dim actions As JsonElement
                If root.TryGetProperty("actions", actions) Then
                    For Each aksi As JsonElement In actions.EnumerateArray()
                        If AmbilTeks(aksi, "name") = "generate-qr-code" Then
                            hasil.QrUrl = AmbilTeks(aksi, "url")
                        End If
                    Next
                End If
            End Using
        End Using

        ' Unduh gambar QR dari URL Midtrans; jika gagal, buat sendiri dari qr_string
        If Not String.IsNullOrEmpty(hasil.QrUrl) Then
            Try
                Using resp As HttpResponseMessage = Await Http.SendAsync(BuatRequest(HttpMethod.Get, hasil.QrUrl))
                    resp.EnsureSuccessStatusCode()
                    Dim data As Byte() = Await resp.Content.ReadAsByteArrayAsync()
                    hasil.Gambar = GambarDariBytes(data)
                End Using
            Catch
                hasil.Gambar = Nothing
            End Try
        End If
        If hasil.Gambar Is Nothing AndAlso qrString <> "" Then
            hasil.Gambar = BuatGambarQr(qrString)
        End If
        If hasil.Gambar Is Nothing Then
            Throw New Exception("Gambar QR tidak tersedia dari Midtrans.")
        End If

        Return hasil
    End Function

    ''' <summary>Mengecek status transaksi. Hasil: pending, settlement, expire, cancel, deny.</summary>
    Public Async Function CekStatusAsync(orderId As String) As Task(Of String)
        Using resp As HttpResponseMessage = Await Http.SendAsync(BuatRequest(HttpMethod.Get, BaseUrl & "/v2/" & orderId & "/status"))
            Dim teks As String = Await resp.Content.ReadAsStringAsync()
            Using doc As JsonDocument = JsonDocument.Parse(teks)
                Return AmbilTeks(doc.RootElement, "transaction_status")
            End Using
        End Using
    End Function

    ''' <summary>Membatalkan transaksi QRIS yang belum dibayar.</summary>
    Public Async Function BatalkanAsync(orderId As String) As Task
        Try
            Using resp As HttpResponseMessage = Await Http.SendAsync(BuatRequest(HttpMethod.Post, BaseUrl & "/v2/" & orderId & "/cancel", "{}"))
            End Using
        Catch
            ' Gagal membatalkan tidak masalah: transaksi QRIS akan kedaluwarsa sendiri
        End Try
    End Function

    ''' <summary>Membuat gambar QR Code dari teks (dipakai di mode simulasi).</summary>
    Public Function BuatGambarQr(teks As String) As Image
        Using generator As New QRCodeGenerator()
            Using data As QRCodeData = generator.CreateQrCode(teks, QRCodeGenerator.ECCLevel.M)
                Using qr As New PngByteQRCode(data)
                    Return GambarDariBytes(qr.GetGraphic(10))
                End Using
            End Using
        End Using
    End Function

    Private Function GambarDariBytes(data As Byte()) As Image
        Using ms As New MemoryStream(data)
            Using sementara As Image = Image.FromStream(ms)
                Return New Bitmap(sementara)
            End Using
        End Using
    End Function

End Module

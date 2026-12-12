Public Class FormHasil

    Private nilaiAkhir As Integer
    Private persentase As Double

    ''' <summary>Form.Close() dari kode tetap melaporkan UserClosing; flag ini membedakannya dari klik tombol X.</summary>
    Private pindah As Boolean = False

    Private Sub FormHasil_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = NAMA_APLIKASI & " - Hasil Kuis"

        nilaiAkhir = jumlahBenar * NILAI_PER_SOAL
        Dim jumlahSalah As Integer = JUMLAH_SOAL - jumlahBenar
        persentase = jumlahBenar / JUMLAH_SOAL * 100
        Dim lulus As Boolean = nilaiAkhir >= KKM

        LabelNilai.Text = nilaiAkhir.ToString()
        LabelGrade.Text = "Grade " & HitungGrade(nilaiAkhir).ToString()
        LabelKKM.Text = "KKM: " & KKM
        LabelStatus.Text = If(lulus, "LULUS", "TIDAK LULUS")
        LabelStatus.BackColor = If(lulus, LulusLatar, GagalLatar)
        LabelStatus.ForeColor = If(lulus, LulusTeks, GagalTeks)
        LabelStatus.Width = If(lulus, 49, 92)

        LabelIsiNama.Text = namaSiswa
        LabelIsiKelas.Text = kelas
        LabelIsiMapel.Text = NamaMapel(mapelDipilih)
        LabelIsiBenar.Text = jumlahBenar.ToString()
        LabelIsiSalah.Text = jumlahSalah.ToString()
        LabelIsiPersen.Text = persentase.ToString("0") & "%"
        StatusLabelPesan.Text = "Kuis selesai"
        StatusLabelSiswa.Text = namaSiswa & " · " & kelas

        IsiRekap()
    End Sub

    Private Sub IsiRekap()
        Dim daftarSoal As List(Of Soal) = AmbilSoal(mapelDipilih)
        ListBoxRekap.Items.Clear()
        For i As Integer = 0 To JUMLAH_SOAL - 1
            Dim kunci As String = daftarSoal(i).Kunci
            Dim hasil As String = If(jawabanSiswa(i) = kunci, "Benar", "Salah")
            ListBoxRekap.Items.Add((i + 1) & ". Jawaban: " & jawabanSiswa(i) & " · Kunci: " & kunci & " · " & hasil)
        Next
    End Sub

    Private Sub ButtonUlangi_Click(sender As Object, e As EventArgs) Handles ButtonUlangi.Click
        ResetKuis()
        Dim formKuis As New FormKuis()
        formKuis.Show()
        pindah = True
        Me.Close()
    End Sub

    Private Sub ButtonKembali_Click(sender As Object, e As EventArgs) Handles ButtonKembali.Click
        Application.OpenForms("FormMenu").Show()
        pindah = True
        Me.Close()
    End Sub

    ''' <summary>FormMenu hanya disembunyikan, jadi menutup hasil lewat tombol X harus mengakhiri aplikasi.</summary>
    Private Sub FormHasil_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Not pindah AndAlso e.CloseReason = CloseReason.UserClosing Then Application.Exit()
    End Sub

End Class

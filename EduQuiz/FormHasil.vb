Public Class FormHasil

    Private nilaiAkhir As Integer
    Private persentase As Double
    Private daftarSoal As List(Of Soal)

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
        LabelStatus.Left = LabelGrade.Right + 8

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
        daftarSoal = AmbilSoal(mapelDipilih)
        ListBoxRekap.Items.Clear()
        For i As Integer = 0 To JUMLAH_SOAL - 1
            Dim s As Soal = daftarSoal(i)
            Dim hasil As String = If(jawabanSiswa(i) = s.Kunci, "Benar", "Salah")
            ListBoxRekap.Items.Add((i + 1) & ". " & s.Pertanyaan & "  [Jawaban: " & jawabanSiswa(i) & " · Kunci: " & s.Kunci & " · " & hasil & "]")
        Next
        If ListBoxRekap.Items.Count > 0 Then ListBoxRekap.SelectedIndex = 0
    End Sub

    Private Sub ListBoxRekap_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBoxRekap.SelectedIndexChanged
        Dim idx As Integer = ListBoxRekap.SelectedIndex
        If daftarSoal Is Nothing OrElse idx < 0 OrElse idx >= daftarSoal.Count Then Return

        Dim s As Soal = daftarSoal(idx)
        Dim status As String = If(jawabanSiswa(idx) = s.Kunci, "Benar", "Salah")
        LabelJudulPembahasan.Text = "Pembahasan Soal " & (idx + 1) & " (" & status & ")"
        LabelIsiPembahasan.Text = s.Pertanyaan & Environment.NewLine &
                                  "Jawaban kamu: " & jawabanSiswa(idx) & "   |   Kunci: " & s.Kunci & Environment.NewLine &
                                  "Penjelasan: " & s.Pembahasan
    End Sub

    Private Sub ButtonUlangi_Click(sender As Object, e As EventArgs) Handles ButtonUlangi.Click
        ResetKuis()
        SimpanStatusWindow(Me)
        Dim formKuis As New FormKuis()
        TerapkanStatusWindow(formKuis)
        formKuis.Show()
        pindah = True
        Me.Close()
    End Sub

    Private Sub ButtonKembali_Click(sender As Object, e As EventArgs) Handles ButtonKembali.Click
        SimpanStatusWindow(Me)
        Dim menu As Form = Application.OpenForms("FormMenu")
        If menu IsNot Nothing Then
            TerapkanStatusWindow(menu)
            menu.Show()
        End If
        pindah = True
        Me.Close()
    End Sub

    ''' <summary>FormMenu hanya disembunyikan, jadi menutup hasil lewat tombol X harus mengakhiri aplikasi.</summary>
    Private Sub FormHasil_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Not pindah AndAlso e.CloseReason = CloseReason.UserClosing Then Application.Exit()
    End Sub

End Class

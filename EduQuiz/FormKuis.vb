Public Class FormKuis

    Private daftarSoal As List(Of Soal)
    Private nomorSoal As Integer = 0

    ''' <summary>Form.Close() dari kode tetap melaporkan UserClosing; flag ini membedakannya dari klik tombol X.</summary>
    Private pindah As Boolean = False

    Private Sub FormKuis_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = NAMA_APLIKASI & " - Kuis " & NamaMapel(mapelDipilih)
        LabelMapel.Text = NamaMapel(mapelDipilih)
        LabelMapel.Left = ProgressBarSoal.Right - LabelMapel.Width
        StatusLabelSiswa.Text = namaSiswa & " · " & kelas
        ProgressBarSoal.Maximum = JUMLAH_SOAL

        SambungkanKartu(PanelA, RadioButtonA)
        SambungkanKartu(PanelB, RadioButtonB)
        SambungkanKartu(PanelC, RadioButtonC)
        SambungkanKartu(PanelD, RadioButtonD)

        ResetKuis()
        daftarSoal = AmbilSoal(mapelDipilih)
        TampilkanSoal()
    End Sub

    Private Sub FormKuis_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If ProgressBarSoal Is Nothing OrElse LabelMapel Is Nothing Then Return
        LabelMapel.Left = ProgressBarSoal.Right - LabelMapel.Width
    End Sub

    Private Sub SambungkanKartu(kartu As KartuPanel, pilihan As RadioButton)
        AddHandler kartu.Click, Sub() pilihan.Checked = True
        AddHandler pilihan.CheckedChanged, Sub()
                                               kartu.Terpilih = pilihan.Checked
                                               If pilihan.Checked Then
                                                   If pilihan IsNot RadioButtonA Then RadioButtonA.Checked = False
                                                   If pilihan IsNot RadioButtonB Then RadioButtonB.Checked = False
                                                   If pilihan IsNot RadioButtonC Then RadioButtonC.Checked = False
                                                   If pilihan IsNot RadioButtonD Then RadioButtonD.Checked = False
                                               End If
                                           End Sub
    End Sub

    Private Sub TampilkanSoal()
        Dim s As Soal = daftarSoal(nomorSoal)
        LabelNomor.Text = "Soal " & (nomorSoal + 1) & " dari " & JUMLAH_SOAL
        ProgressBarSoal.Value = nomorSoal + 1
        LabelSoal.Text = s.Pertanyaan
        RadioButtonA.Text = "A. " & s.OpsiA
        RadioButtonB.Text = "B. " & s.OpsiB
        RadioButtonC.Text = "C. " & s.OpsiC
        RadioButtonD.Text = "D. " & s.OpsiD

        'Reset jawaban tiap ganti soal.
        RadioButtonA.Checked = False
        RadioButtonB.Checked = False
        RadioButtonC.Checked = False
        RadioButtonD.Checked = False

        ButtonSelanjutnya.Text = If(nomorSoal = JUMLAH_SOAL - 1, "Selesai", "Selanjutnya")
        StatusLabelBenar.Text = "Jawaban benar: " & jumlahBenar
    End Sub

    Private Function PilihanSiswa() As String
        If RadioButtonA.Checked Then Return "A"
        If RadioButtonB.Checked Then Return "B"
        If RadioButtonC.Checked Then Return "C"
        If RadioButtonD.Checked Then Return "D"
        Return ""
    End Function

    Private Sub ButtonSelanjutnya_Click(sender As Object, e As EventArgs) Handles ButtonSelanjutnya.Click
        Dim pilihan As String = PilihanSiswa()
        If pilihan = "" Then
            MessageBox.Show("Pilih salah satu jawaban sebelum lanjut ke soal berikutnya.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        jawabanSiswa(nomorSoal) = pilihan
        If pilihan = daftarSoal(nomorSoal).Kunci Then jumlahBenar += 1
        nomorSoal += 1

        If nomorSoal >= JUMLAH_SOAL Then
            Dim nilai As Integer = jumlahBenar * NILAI_PER_SOAL
            MessageBox.Show("Kuis selesai! Nilai kamu: " & nilai & " (Grade " & HitungGrade(nilai).ToString() & ").",
                            "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            SimpanStatusWindow(Me)
            Dim formHasil As New FormHasil()
            TerapkanStatusWindow(formHasil)
            formHasil.Show()
            pindah = True
            Me.Close()
        Else
            TampilkanSoal()
        End If
    End Sub

    Private Sub ButtonKeluar_Click(sender As Object, e As EventArgs) Handles ButtonKeluar.Click
        Dim jawaban As DialogResult = MessageBox.Show("Yakin ingin keluar? Progres kuis akan hilang.", "Konfirmasi",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawaban <> DialogResult.Yes Then Return

        SimpanStatusWindow(Me)
        Dim menu As Form = Application.OpenForms("FormMenu")
        If menu IsNot Nothing Then
            TerapkanStatusWindow(menu)
            menu.Show()
        End If
        pindah = True
        Me.Close()
    End Sub

    Private Sub FormKuis_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not pindah AndAlso e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            ButtonKeluar.PerformClick()
        End If
    End Sub
End Class

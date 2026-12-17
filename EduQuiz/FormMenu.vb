Public Class FormMenu

    Private Sub FormMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = NAMA_APLIKASI & " - Menu Utama"
        LabelSapaan.Text = "Halo, " & namaSiswa & "!"
        LabelKeterangan.Text = "Kelas " & kelas & " · Pilih mata pelajaran untuk memulai latihan."
        LabelJumlahSoalNilai.Text = JUMLAH_SOAL.ToString()
        LabelNilaiPerSoalNilai.Text = NILAI_PER_SOAL.ToString()
        LabelKKMNilai.Text = KKM.ToString()
        StatusLabelPesan.Text = "Siap"
        StatusLabelSiswa.Text = namaSiswa & " · " & kelas

        SambungkanKartu(PanelMatematika, RadioButtonMatematika, LabelKetMatematika)
        SambungkanKartu(PanelIPA, RadioButtonIPA, LabelKetIPA)
        SambungkanKartu(PanelInggris, RadioButtonInggris, LabelKetInggris)
        ActiveControl = ButtonMulai
    End Sub

    Private Sub SambungkanKartu(kartu As KartuPanel, pilihan As RadioButton, keterangan As Label)
        AddHandler kartu.Click, Sub() pilihan.Checked = True
        AddHandler keterangan.Click, Sub() pilihan.Checked = True
        AddHandler pilihan.CheckedChanged, Sub()
                                               kartu.Terpilih = pilihan.Checked
                                               If pilihan.Checked Then
                                                   If pilihan IsNot RadioButtonMatematika Then RadioButtonMatematika.Checked = False
                                                   If pilihan IsNot RadioButtonIPA Then RadioButtonIPA.Checked = False
                                                   If pilihan IsNot RadioButtonInggris Then RadioButtonInggris.Checked = False
                                                   StatusLabelPesan.Text = "Siap · Mata pelajaran dipilih: " & pilihan.Text
                                               End If
                                           End Sub
    End Sub

    Private Sub ButtonMulai_Click(sender As Object, e As EventArgs) Handles ButtonMulai.Click
        MulaiKuis()
    End Sub

    Private Sub MenuMulai_Click(sender As Object, e As EventArgs) Handles MenuMulai.Click
        MulaiKuis()
    End Sub

    Private Sub MulaiKuis()
        If RadioButtonMatematika.Checked Then
            mapelDipilih = MataPelajaran.Matematika
        ElseIf RadioButtonIPA.Checked Then
            mapelDipilih = MataPelajaran.IPA
        ElseIf RadioButtonInggris.Checked Then
            mapelDipilih = MataPelajaran.BahasaInggris
        Else
            MessageBox.Show("Mata pelajaran belum dipilih. Silakan pilih salah satu mata pelajaran.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        SimpanStatusWindow(Me)
        Dim formKuis As New FormKuis()
        TerapkanStatusWindow(formKuis)
        formKuis.Show()
        Me.Hide()
    End Sub

    Private Sub MenuTentang_Click(sender As Object, e As EventArgs) Handles MenuTentang.Click
        Using dialogTentang As New FormTentang()
            dialogTentang.ShowDialog(Me)
        End Using
    End Sub

    Private Sub ButtonKeluar_Click(sender As Object, e As EventArgs) Handles ButtonKeluar.Click
        KonfirmasiKeluar()
    End Sub

    Private Sub MenuKeluar_Click(sender As Object, e As EventArgs) Handles MenuKeluar.Click
        KonfirmasiKeluar()
    End Sub

    Private Sub KonfirmasiKeluar()
        Dim jawaban As DialogResult = MessageBox.Show("Yakin ingin keluar dari " & NAMA_APLIKASI & "?", "Konfirmasi",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawaban = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub FormMenu_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            KonfirmasiKeluar()
        End If
    End Sub

End Class

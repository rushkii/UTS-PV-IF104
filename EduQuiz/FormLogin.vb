Public Class FormLogin

    ''' <summary>Form.Close() dari kode tetap melaporkan UserClosing; flag ini membedakannya dari klik tombol X.</summary>
    Private pindah As Boolean = False

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = NAMA_APLIKASI & " - Masuk"
        PictureBoxLogo.Image = BuatLogo(PictureBoxLogo.Width, Aksen, Color.White)
    End Sub

    Private Sub ButtonMasuk_Click(sender As Object, e As EventArgs) Handles ButtonMasuk.Click
        If String.IsNullOrWhiteSpace(TextBoxNama.Text) Then
            MessageBox.Show("Nama belum diisi. Silakan masukkan nama terlebih dahulu.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxNama.Focus()
            Return
        End If

        If ComboBoxKelas.SelectedIndex < 0 Then
            MessageBox.Show("Kelas belum dipilih. Silakan pilih kelas terlebih dahulu.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBoxKelas.Focus()
            Return
        End If

        namaSiswa = TextBoxNama.Text.Trim()
        kelas = ComboBoxKelas.SelectedItem.ToString()

        Dim formMenu As New FormMenu()
        formMenu.Show()
        pindah = True
        Me.Close()
    End Sub

    Private Sub ButtonKeluar_Click(sender As Object, e As EventArgs) Handles ButtonKeluar.Click
        Application.Exit()
    End Sub

    ''' <summary>Splash hanya disembunyikan, jadi menutup Login lewat tombol X harus mengakhiri aplikasi.</summary>
    Private Sub FormLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Not pindah AndAlso e.CloseReason = CloseReason.UserClosing Then Application.Exit()
    End Sub

End Class

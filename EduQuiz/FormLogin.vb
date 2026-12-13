Public Class FormLogin

    ''' <summary>Form.Close() dari kode tetap melaporkan UserClosing; flag ini membedakannya dari klik tombol X.</summary>
    Private pindah As Boolean = False

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = NAMA_APLIKASI & " - Masuk"
        PictureBoxLogo.Image = BuatLogo(PictureBoxLogo.Width, Aksen, Color.White)
    End Sub

    Private Sub ButtonMasuk_Click(sender As Object, e As EventArgs) Handles ButtonMasuk.Click
        Dim inputNama As String = TextBoxNama.Text.Trim()

        If String.IsNullOrWhiteSpace(inputNama) Then
            MessageBox.Show("Nama belum diisi. Silakan masukkan nama terlebih dahulu.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxNama.Focus()
            Return
        End If

        ' Validasi tambahan: pastikan nama hanya mengandung huruf dan spasi
        If Not inputNama.All(Function(c) Char.IsLetter(c) OrElse Char.IsWhiteSpace(c)) Then
            MessageBox.Show("Nama hanya boleh berisi huruf dan spasi (tanpa angka atau simbol).", "Peringatan",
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

        namaSiswa = inputNama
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

    Private Sub LabelJudul_Click(sender As Object, e As EventArgs) Handles LabelJudul.Click

    End Sub
End Class

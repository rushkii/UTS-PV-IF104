Public Class FormTentang

    Private Sub FormTentang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Tentang " & NAMA_APLIKASI
        LabelNamaApp.Text = NAMA_APLIKASI
        PictureBoxLogo.Image = BuatLogo(PictureBoxLogo.Width, Aksen, Color.White)
    End Sub

End Class

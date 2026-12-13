Public Class FormTentang

    Private Sub FormTentang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Tentang " & NAMA_APLIKASI
        LabelNamaApp.Text = NAMA_APLIKASI
        PictureBoxLogo.Image = BuatLogo(PictureBoxLogo.Width, Aksen, Color.White)
    End Sub

    Private Sub LabelVersi_Click(sender As Object, e As EventArgs) Handles LabelVersi.Click

    End Sub

    Private Sub LabelAnggota1_Click(sender As Object, e As EventArgs) Handles LabelAnggota1.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles LabelAnggota5.Click

    End Sub

    Private Sub LabelNim1_Click(sender As Object, e As EventArgs) Handles LabelNim1.Click

    End Sub

    Private Sub LabelInfo_Click(sender As Object, e As EventArgs) Handles LabelInfo.Click

    End Sub
End Class

Public Class FormSplash

    Private Sub FormSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = NAMA_APLIKASI
        LabelJudul.Text = NAMA_APLIKASI
        PictureBoxLogo.Image = BuatLogo(PictureBoxLogo.Width, Color.White, Aksen)
        ProgressBarLoading.Maximum = 100
        TimerLoading.Start()
    End Sub

    Private Sub TimerLoading_Tick(sender As Object, e As EventArgs) Handles TimerLoading.Tick
        ProgressBarLoading.Value = Math.Min(ProgressBarLoading.Value + 5, ProgressBarLoading.Maximum)
        LabelPersen.Text = ProgressBarLoading.Value & "%"

        If ProgressBarLoading.Value >= ProgressBarLoading.Maximum Then
            TimerLoading.Stop()
            Dim formLogin As New FormLogin()
            formLogin.Show()
            Me.Hide()
        End If
    End Sub

End Class

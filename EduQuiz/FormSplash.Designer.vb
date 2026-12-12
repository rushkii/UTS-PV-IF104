<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSplash
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.PictureBoxLogo = New System.Windows.Forms.PictureBox()
        Me.LabelJudul = New System.Windows.Forms.Label()
        Me.LabelSubjudul = New System.Windows.Forms.Label()
        Me.LabelStatus = New System.Windows.Forms.Label()
        Me.LabelPersen = New System.Windows.Forms.Label()
        Me.ProgressBarLoading = New BarProgress()
        Me.LabelVersi = New System.Windows.Forms.Label()
        Me.TimerLoading = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'PictureBoxLogo
        '
        Me.PictureBoxLogo.Name = "PictureBoxLogo"
        Me.PictureBoxLogo.BackColor = System.Drawing.Color.Transparent
        Me.PictureBoxLogo.Location = New System.Drawing.Point(33, 34)
        Me.PictureBoxLogo.Size = New System.Drawing.Size(48, 48)
        '
        'LabelJudul
        '
        Me.LabelJudul.Name = "LabelJudul"
        Me.LabelJudul.AutoSize = True
        Me.LabelJudul.BackColor = System.Drawing.Color.Transparent
        Me.LabelJudul.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.LabelJudul.Location = New System.Drawing.Point(87, 28)
        Me.LabelJudul.Text = "EduQuiz"
        Me.LabelJudul.Font = New System.Drawing.Font("Segoe UI", 32!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelSubjudul
        '
        Me.LabelSubjudul.Name = "LabelSubjudul"
        Me.LabelSubjudul.AutoSize = True
        Me.LabelSubjudul.BackColor = System.Drawing.Color.Transparent
        Me.LabelSubjudul.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.LabelSubjudul.Location = New System.Drawing.Point(95, 70)
        Me.LabelSubjudul.Text = "Aplikasi Kuis Interaktif untuk Siswa"
        Me.LabelSubjudul.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelStatus
        '
        Me.LabelStatus.Name = "LabelStatus"
        Me.LabelStatus.AutoSize = True
        Me.LabelStatus.BackColor = System.Drawing.Color.Transparent
        Me.LabelStatus.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.LabelStatus.Location = New System.Drawing.Point(33, 179)
        Me.LabelStatus.Text = "Memuat bank soal..."
        Me.LabelStatus.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelPersen
        '
        Me.LabelPersen.Name = "LabelPersen"
        Me.LabelPersen.AutoSize = False
        Me.LabelPersen.BackColor = System.Drawing.Color.Transparent
        Me.LabelPersen.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.LabelPersen.Location = New System.Drawing.Point(327, 179)
        Me.LabelPersen.Text = "0%"
        Me.LabelPersen.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelPersen.Size = New System.Drawing.Size(60, 14)
        Me.LabelPersen.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'ProgressBarLoading
        '
        Me.ProgressBarLoading.Name = "ProgressBarLoading"
        Me.ProgressBarLoading.Location = New System.Drawing.Point(33, 197)
        Me.ProgressBarLoading.Size = New System.Drawing.Size(354, 6)
        Me.ProgressBarLoading.Maximum = 100
        Me.ProgressBarLoading.Minimum = 0
        Me.ProgressBarLoading.WarnaBar = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.ProgressBarLoading.WarnaTrack = System.Drawing.Color.FromArgb(0, 71, 143)
        '
        'LabelVersi
        '
        Me.LabelVersi.Name = "LabelVersi"
        Me.LabelVersi.AutoSize = True
        Me.LabelVersi.BackColor = System.Drawing.Color.Transparent
        Me.LabelVersi.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.LabelVersi.Location = New System.Drawing.Point(33, 219)
        Me.LabelVersi.Text = "Versi 1.0 · Kelompok [NAMA KELOMPOK] · [NAMA MATA KULIAH]"
        Me.LabelVersi.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'TimerLoading
        '
        Me.TimerLoading.Interval = 150
        '
        'FormSplash
        '
        Me.Name = "FormSplash"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(4, 99, 188)
        Me.ClientSize = New System.Drawing.Size(420, 255)
        Me.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EduQuiz"
        Me.MaximizeBox = False
        Me.Controls.Add(Me.PictureBoxLogo)
        Me.Controls.Add(Me.LabelJudul)
        Me.Controls.Add(Me.LabelSubjudul)
        Me.Controls.Add(Me.LabelStatus)
        Me.Controls.Add(Me.LabelPersen)
        Me.Controls.Add(Me.ProgressBarLoading)
        Me.Controls.Add(Me.LabelVersi)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PictureBoxLogo As System.Windows.Forms.PictureBox
    Friend WithEvents LabelJudul As System.Windows.Forms.Label
    Friend WithEvents LabelSubjudul As System.Windows.Forms.Label
    Friend WithEvents LabelStatus As System.Windows.Forms.Label
    Friend WithEvents LabelPersen As System.Windows.Forms.Label
    Friend WithEvents ProgressBarLoading As BarProgress
    Friend WithEvents LabelVersi As System.Windows.Forms.Label
    Friend WithEvents TimerLoading As System.Windows.Forms.Timer
End Class

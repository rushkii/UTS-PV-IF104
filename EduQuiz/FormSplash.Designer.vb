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
        components = New ComponentModel.Container()
        PictureBoxLogo = New PictureBox()
        LabelJudul = New Label()
        LabelSubjudul = New Label()
        LabelStatus = New Label()
        LabelPersen = New Label()
        ProgressBarLoading = New BarProgress()
        LabelVersi = New Label()
        TimerLoading = New Timer(components)
        CType(PictureBoxLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBoxLogo
        ' 
        PictureBoxLogo.BackColor = Color.Transparent
        PictureBoxLogo.Location = New Point(38, 38)
        PictureBoxLogo.Name = "PictureBoxLogo"
        PictureBoxLogo.Size = New Size(56, 56)
        PictureBoxLogo.TabIndex = 0
        PictureBoxLogo.TabStop = False
        ' 
        ' LabelJudul
        ' 
        LabelJudul.AutoSize = True
        LabelJudul.BackColor = Color.Transparent
        LabelJudul.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        LabelJudul.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LabelJudul.Location = New Point(106, 30)
        LabelJudul.Name = "LabelJudul"
        LabelJudul.Size = New Size(143, 45)
        LabelJudul.TabIndex = 1
        LabelJudul.Text = "EduQuiz"
        ' 
        ' LabelSubjudul
        ' 
        LabelSubjudul.AutoSize = True
        LabelSubjudul.BackColor = Color.Transparent
        LabelSubjudul.Font = New Font("Segoe UI", 10F)
        LabelSubjudul.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LabelSubjudul.Location = New Point(110, 76)
        LabelSubjudul.Name = "LabelSubjudul"
        LabelSubjudul.Size = New Size(220, 19)
        LabelSubjudul.TabIndex = 2
        LabelSubjudul.Text = "Aplikasi Kuis Interaktif untuk Siswa"
        ' 
        ' LabelStatus
        ' 
        LabelStatus.AutoSize = True
        LabelStatus.BackColor = Color.Transparent
        LabelStatus.Font = New Font("Segoe UI", 9F)
        LabelStatus.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LabelStatus.Location = New Point(38, 196)
        LabelStatus.Name = "LabelStatus"
        LabelStatus.Size = New Size(114, 15)
        LabelStatus.TabIndex = 3
        LabelStatus.Text = "Memuat bank soal..."
        ' 
        ' LabelPersen
        ' 
        LabelPersen.BackColor = Color.Transparent
        LabelPersen.Font = New Font("Segoe UI", 9F)
        LabelPersen.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LabelPersen.Location = New Point(372, 196)
        LabelPersen.Name = "LabelPersen"
        LabelPersen.Size = New Size(70, 17)
        LabelPersen.TabIndex = 4
        LabelPersen.Text = "0%"
        LabelPersen.TextAlign = ContentAlignment.TopRight
        ' 
        ' ProgressBarLoading
        ' 
        ProgressBarLoading.Location = New Point(38, 218)
        ProgressBarLoading.Name = "ProgressBarLoading"
        ProgressBarLoading.Size = New Size(404, 8)
        ProgressBarLoading.TabIndex = 5
        ProgressBarLoading.WarnaBar = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        ProgressBarLoading.WarnaTrack = Color.FromArgb(CByte(0), CByte(71), CByte(143))
        ' 
        ' LabelVersi
        ' 
        LabelVersi.AutoSize = True
        LabelVersi.BackColor = Color.Transparent
        LabelVersi.Font = New Font("Segoe UI", 8.5F)
        LabelVersi.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LabelVersi.Location = New Point(38, 244)
        LabelVersi.Name = "LabelVersi"
        LabelVersi.Size = New Size(242, 15)
        LabelVersi.TabIndex = 6
        LabelVersi.Text = "Versi 1.2 · Kelompok G · Pemrograman Visual"
        ' 
        ' TimerLoading
        ' 
        TimerLoading.Interval = 150
        ' 
        ' FormSplash
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(4), CByte(99), CByte(188))
        ClientSize = New Size(480, 285)
        Controls.Add(PictureBoxLogo)
        Controls.Add(LabelJudul)
        Controls.Add(LabelSubjudul)
        Controls.Add(LabelStatus)
        Controls.Add(LabelPersen)
        Controls.Add(ProgressBarLoading)
        Controls.Add(LabelVersi)
        Font = New Font("Segoe UI", 9.5F)
        ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        Name = "FormSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EduQuiz"
        CType(PictureBoxLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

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

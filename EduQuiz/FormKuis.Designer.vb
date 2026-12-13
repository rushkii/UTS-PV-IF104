<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormKuis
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
        LabelNomor = New Label()
        LabelMapel = New Label()
        ProgressBarSoal = New BarProgress()
        PanelSoal = New KartuPanel()
        LabelPertanyaan = New Label()
        LabelSoal = New Label()
        GroupBoxJawaban = New GroupBox()
        PanelA = New KartuPanel()
        RadioButtonA = New RadioButton()
        PanelB = New KartuPanel()
        RadioButtonB = New RadioButton()
        PanelC = New KartuPanel()
        RadioButtonC = New RadioButton()
        PanelD = New KartuPanel()
        RadioButtonD = New RadioButton()
        ButtonKeluar = New Button()
        ButtonSelanjutnya = New Button()
        StatusStripInfo = New StatusStrip()
        StatusLabelBenar = New ToolStripStatusLabel()
        StatusLabelSiswa = New ToolStripStatusLabel()
        PanelSoal.SuspendLayout()
        GroupBoxJawaban.SuspendLayout()
        PanelA.SuspendLayout()
        PanelB.SuspendLayout()
        PanelC.SuspendLayout()
        PanelD.SuspendLayout()
        StatusStripInfo.SuspendLayout()
        SuspendLayout()
        ' 
        ' LabelNomor
        ' 
        LabelNomor.AutoSize = True
        LabelNomor.BackColor = Color.Transparent
        LabelNomor.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelNomor.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelNomor.Location = New Point(22, 15)
        LabelNomor.Name = "LabelNomor"
        LabelNomor.Size = New Size(74, 15)
        LabelNomor.TabIndex = 0
        LabelNomor.Text = "Soal 1 dari 5"
        ' 
        ' LabelMapel
        ' 
        LabelMapel.BackColor = Color.FromArgb(CByte(227), CByte(240), CByte(252))
        LabelMapel.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelMapel.ForeColor = Color.FromArgb(CByte(10), CByte(79), CByte(150))
        LabelMapel.Location = New Point(484, 15)
        LabelMapel.Name = "LabelMapel"
        LabelMapel.Size = New Size(64, 16)
        LabelMapel.TabIndex = 1
        LabelMapel.Text = "Matematika"
        LabelMapel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ProgressBarSoal
        ' 
        ProgressBarSoal.Location = New Point(22, 42)
        ProgressBarSoal.Maximum = 5
        ProgressBarSoal.Name = "ProgressBarSoal"
        ProgressBarSoal.Size = New Size(526, 8)
        ProgressBarSoal.TabIndex = 2
        ProgressBarSoal.WarnaBar = Color.FromArgb(CByte(0), CByte(103), CByte(192))
        ProgressBarSoal.WarnaTrack = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        ' 
        ' PanelSoal
        ' 
        PanelSoal.BackColor = Color.FromArgb(CByte(252), CByte(252), CByte(252))
        PanelSoal.Controls.Add(LabelPertanyaan)
        PanelSoal.Controls.Add(LabelSoal)
        PanelSoal.Location = New Point(22, 61)
        PanelSoal.Name = "PanelSoal"
        PanelSoal.Size = New Size(526, 69)
        PanelSoal.TabIndex = 3
        PanelSoal.Terpilih = False
        PanelSoal.WarnaDasar = Color.FromArgb(CByte(252), CByte(252), CByte(252))
        ' 
        ' LabelPertanyaan
        ' 
        LabelPertanyaan.AutoSize = True
        LabelPertanyaan.BackColor = Color.Transparent
        LabelPertanyaan.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Pixel)
        LabelPertanyaan.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelPertanyaan.Location = New Point(18, 12)
        LabelPertanyaan.Name = "LabelPertanyaan"
        LabelPertanyaan.Size = New Size(54, 12)
        LabelPertanyaan.TabIndex = 0
        LabelPertanyaan.Text = "Pertanyaan"
        ' 
        ' LabelSoal
        ' 
        LabelSoal.AutoSize = True
        LabelSoal.BackColor = Color.Transparent
        LabelSoal.Font = New Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelSoal.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelSoal.Location = New Point(18, 31)
        LabelSoal.Name = "LabelSoal"
        LabelSoal.Size = New Size(139, 23)
        LabelSoal.TabIndex = 1
        LabelSoal.Text = "Teks pertanyaan"
        ' 
        ' GroupBoxJawaban
        ' 
        GroupBoxJawaban.Controls.Add(PanelA)
        GroupBoxJawaban.Controls.Add(PanelB)
        GroupBoxJawaban.Controls.Add(PanelC)
        GroupBoxJawaban.Controls.Add(PanelD)
        GroupBoxJawaban.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Pixel)
        GroupBoxJawaban.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        GroupBoxJawaban.Location = New Point(22, 146)
        GroupBoxJawaban.Name = "GroupBoxJawaban"
        GroupBoxJawaban.Size = New Size(526, 99)
        GroupBoxJawaban.TabIndex = 4
        GroupBoxJawaban.TabStop = False
        GroupBoxJawaban.Text = "Pilih Jawaban"
        ' 
        ' PanelA
        ' 
        PanelA.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelA.Controls.Add(RadioButtonA)
        PanelA.Location = New Point(11, 13)
        PanelA.Name = "PanelA"
        PanelA.Size = New Size(248, 33)
        PanelA.TabIndex = 0
        PanelA.Terpilih = False
        PanelA.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonA
        ' 
        RadioButtonA.AutoSize = True
        RadioButtonA.BackColor = Color.Transparent
        RadioButtonA.Font = New Font("Segoe UI", 11.5F, FontStyle.Regular, GraphicsUnit.Pixel)
        RadioButtonA.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonA.Location = New Point(12, 8)
        RadioButtonA.Name = "RadioButtonA"
        RadioButtonA.Size = New Size(39, 19)
        RadioButtonA.TabIndex = 0
        RadioButtonA.Text = "A. "
        RadioButtonA.UseVisualStyleBackColor = False
        ' 
        ' PanelB
        ' 
        PanelB.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelB.Controls.Add(RadioButtonB)
        PanelB.Location = New Point(267, 13)
        PanelB.Name = "PanelB"
        PanelB.Size = New Size(248, 33)
        PanelB.TabIndex = 1
        PanelB.Terpilih = False
        PanelB.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonB
        ' 
        RadioButtonB.AutoSize = True
        RadioButtonB.BackColor = Color.Transparent
        RadioButtonB.Font = New Font("Segoe UI", 11.5F, FontStyle.Regular, GraphicsUnit.Pixel)
        RadioButtonB.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonB.Location = New Point(12, 8)
        RadioButtonB.Name = "RadioButtonB"
        RadioButtonB.Size = New Size(38, 19)
        RadioButtonB.TabIndex = 0
        RadioButtonB.Text = "B. "
        RadioButtonB.UseVisualStyleBackColor = False
        ' 
        ' PanelC
        ' 
        PanelC.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelC.Controls.Add(RadioButtonC)
        PanelC.Location = New Point(11, 54)
        PanelC.Name = "PanelC"
        PanelC.Size = New Size(248, 33)
        PanelC.TabIndex = 2
        PanelC.Terpilih = False
        PanelC.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonC
        ' 
        RadioButtonC.AutoSize = True
        RadioButtonC.BackColor = Color.Transparent
        RadioButtonC.Font = New Font("Segoe UI", 11.5F, FontStyle.Regular, GraphicsUnit.Pixel)
        RadioButtonC.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonC.Location = New Point(12, 8)
        RadioButtonC.Name = "RadioButtonC"
        RadioButtonC.Size = New Size(39, 19)
        RadioButtonC.TabIndex = 0
        RadioButtonC.Text = "C. "
        RadioButtonC.UseVisualStyleBackColor = False
        ' 
        ' PanelD
        ' 
        PanelD.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelD.Controls.Add(RadioButtonD)
        PanelD.Location = New Point(267, 54)
        PanelD.Name = "PanelD"
        PanelD.Size = New Size(248, 33)
        PanelD.TabIndex = 3
        PanelD.Terpilih = False
        PanelD.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonD
        ' 
        RadioButtonD.AutoSize = True
        RadioButtonD.BackColor = Color.Transparent
        RadioButtonD.Font = New Font("Segoe UI", 11.5F, FontStyle.Regular, GraphicsUnit.Pixel)
        RadioButtonD.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonD.Location = New Point(12, 8)
        RadioButtonD.Name = "RadioButtonD"
        RadioButtonD.Size = New Size(39, 19)
        RadioButtonD.TabIndex = 0
        RadioButtonD.Text = "D. "
        RadioButtonD.UseVisualStyleBackColor = False
        ' 
        ' ButtonKeluar
        ' 
        ButtonKeluar.BackColor = Color.FromArgb(CByte(253), CByte(253), CByte(253))
        ButtonKeluar.FlatAppearance.BorderColor = Color.FromArgb(CByte(189), CByte(189), CByte(189))
        ButtonKeluar.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(228), CByte(228), CByte(228))
        ButtonKeluar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(240), CByte(240), CByte(240))
        ButtonKeluar.FlatStyle = FlatStyle.Flat
        ButtonKeluar.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        ButtonKeluar.Location = New Point(22, 322)
        ButtonKeluar.Name = "ButtonKeluar"
        ButtonKeluar.Size = New Size(61, 23)
        ButtonKeluar.TabIndex = 5
        ButtonKeluar.Text = "Keluar"
        ButtonKeluar.UseVisualStyleBackColor = False
        ' 
        ' ButtonSelanjutnya
        ' 
        ButtonSelanjutnya.BackColor = Color.FromArgb(CByte(0), CByte(103), CByte(192))
        ButtonSelanjutnya.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonSelanjutnya.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonSelanjutnya.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(26), CByte(120), CByte(201))
        ButtonSelanjutnya.FlatStyle = FlatStyle.Flat
        ButtonSelanjutnya.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel)
        ButtonSelanjutnya.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        ButtonSelanjutnya.Location = New Point(455, 322)
        ButtonSelanjutnya.Name = "ButtonSelanjutnya"
        ButtonSelanjutnya.Size = New Size(93, 23)
        ButtonSelanjutnya.TabIndex = 6
        ButtonSelanjutnya.Text = "Selanjutnya"
        ButtonSelanjutnya.UseVisualStyleBackColor = False
        ' 
        ' StatusStripInfo
        ' 
        StatusStripInfo.BackColor = Color.FromArgb(CByte(237), CByte(237), CByte(237))
        StatusStripInfo.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Pixel)
        StatusStripInfo.Items.AddRange(New ToolStripItem() {StatusLabelBenar, StatusLabelSiswa})
        StatusStripInfo.Location = New Point(0, 358)
        StatusStripInfo.Name = "StatusStripInfo"
        StatusStripInfo.Size = New Size(570, 22)
        StatusStripInfo.SizingGrip = False
        StatusStripInfo.TabIndex = 7
        ' 
        ' StatusLabelBenar
        ' 
        StatusLabelBenar.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        StatusLabelBenar.Name = "StatusLabelBenar"
        StatusLabelBenar.Size = New Size(555, 17)
        StatusLabelBenar.Spring = True
        StatusLabelBenar.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' StatusLabelSiswa
        ' 
        StatusLabelSiswa.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        StatusLabelSiswa.Name = "StatusLabelSiswa"
        StatusLabelSiswa.Size = New Size(0, 17)
        ' 
        ' FormKuis
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(249), CByte(249), CByte(249))
        ClientSize = New Size(570, 380)
        Controls.Add(LabelNomor)
        Controls.Add(LabelMapel)
        Controls.Add(ProgressBarSoal)
        Controls.Add(PanelSoal)
        Controls.Add(GroupBoxJawaban)
        Controls.Add(ButtonKeluar)
        Controls.Add(ButtonSelanjutnya)
        Controls.Add(StatusStripInfo)
        Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel)
        ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FormKuis"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EduQuiz - Kuis"
        PanelSoal.ResumeLayout(False)
        PanelSoal.PerformLayout()
        GroupBoxJawaban.ResumeLayout(False)
        PanelA.ResumeLayout(False)
        PanelA.PerformLayout()
        PanelB.ResumeLayout(False)
        PanelB.PerformLayout()
        PanelC.ResumeLayout(False)
        PanelC.PerformLayout()
        PanelD.ResumeLayout(False)
        PanelD.PerformLayout()
        StatusStripInfo.ResumeLayout(False)
        StatusStripInfo.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents LabelNomor As System.Windows.Forms.Label
    Friend WithEvents LabelMapel As System.Windows.Forms.Label
    Friend WithEvents ProgressBarSoal As BarProgress
    Friend WithEvents PanelSoal As KartuPanel
    Friend WithEvents LabelPertanyaan As System.Windows.Forms.Label
    Friend WithEvents LabelSoal As System.Windows.Forms.Label
    Friend WithEvents GroupBoxJawaban As System.Windows.Forms.GroupBox
    Friend WithEvents PanelA As KartuPanel
    Friend WithEvents RadioButtonA As System.Windows.Forms.RadioButton
    Friend WithEvents PanelB As KartuPanel
    Friend WithEvents RadioButtonB As System.Windows.Forms.RadioButton
    Friend WithEvents PanelC As KartuPanel
    Friend WithEvents RadioButtonC As System.Windows.Forms.RadioButton
    Friend WithEvents PanelD As KartuPanel
    Friend WithEvents RadioButtonD As System.Windows.Forms.RadioButton
    Friend WithEvents ButtonKeluar As System.Windows.Forms.Button
    Friend WithEvents ButtonSelanjutnya As System.Windows.Forms.Button
    Friend WithEvents StatusStripInfo As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabelBenar As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents StatusLabelSiswa As System.Windows.Forms.ToolStripStatusLabel
End Class

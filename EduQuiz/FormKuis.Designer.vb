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
        Me.components = New System.ComponentModel.Container()
        Me.LabelNomor = New System.Windows.Forms.Label()
        Me.LabelMapel = New System.Windows.Forms.Label()
        Me.ProgressBarSoal = New BarProgress()
        Me.PanelSoal = New KartuPanel()
        Me.LabelPertanyaan = New System.Windows.Forms.Label()
        Me.LabelSoal = New System.Windows.Forms.Label()
        Me.GroupBoxJawaban = New System.Windows.Forms.GroupBox()
        Me.PanelA = New KartuPanel()
        Me.RadioButtonA = New System.Windows.Forms.RadioButton()
        Me.PanelB = New KartuPanel()
        Me.RadioButtonB = New System.Windows.Forms.RadioButton()
        Me.PanelC = New KartuPanel()
        Me.RadioButtonC = New System.Windows.Forms.RadioButton()
        Me.PanelD = New KartuPanel()
        Me.RadioButtonD = New System.Windows.Forms.RadioButton()
        Me.ButtonKeluar = New System.Windows.Forms.Button()
        Me.ButtonSelanjutnya = New System.Windows.Forms.Button()
        Me.StatusStripInfo = New System.Windows.Forms.StatusStrip()
        Me.StatusLabelBenar = New System.Windows.Forms.ToolStripStatusLabel()
        Me.StatusLabelSiswa = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SuspendLayout()
        '
        'LabelNomor
        '
        Me.LabelNomor.Name = "LabelNomor"
        Me.LabelNomor.AutoSize = True
        Me.LabelNomor.BackColor = System.Drawing.Color.Transparent
        Me.LabelNomor.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelNomor.Location = New System.Drawing.Point(22, 15)
        Me.LabelNomor.Text = "Soal 1 dari 5"
        Me.LabelNomor.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelMapel
        '
        Me.LabelMapel.Name = "LabelMapel"
        Me.LabelMapel.AutoSize = False
        Me.LabelMapel.BackColor = System.Drawing.Color.FromArgb(227, 240, 252)
        Me.LabelMapel.ForeColor = System.Drawing.Color.FromArgb(10, 79, 150)
        Me.LabelMapel.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelMapel.Location = New System.Drawing.Point(484, 15)
        Me.LabelMapel.Size = New System.Drawing.Size(64, 16)
        Me.LabelMapel.Text = "Matematika"
        Me.LabelMapel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ProgressBarSoal
        '
        Me.ProgressBarSoal.Name = "ProgressBarSoal"
        Me.ProgressBarSoal.Location = New System.Drawing.Point(22, 42)
        Me.ProgressBarSoal.Size = New System.Drawing.Size(526, 8)
        Me.ProgressBarSoal.Minimum = 0
        Me.ProgressBarSoal.Maximum = 5
        Me.ProgressBarSoal.WarnaBar = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.ProgressBarSoal.WarnaTrack = System.Drawing.Color.FromArgb(224, 224, 224)
        '
        'PanelSoal
        '
        Me.PanelSoal.Name = "PanelSoal"
        Me.PanelSoal.Location = New System.Drawing.Point(22, 61)
        Me.PanelSoal.Size = New System.Drawing.Size(526, 69)
        Me.PanelSoal.WarnaDasar = System.Drawing.Color.FromArgb(252, 252, 252)
        '
        'LabelPertanyaan
        '
        Me.LabelPertanyaan.Name = "LabelPertanyaan"
        Me.LabelPertanyaan.AutoSize = True
        Me.LabelPertanyaan.BackColor = System.Drawing.Color.Transparent
        Me.LabelPertanyaan.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.LabelPertanyaan.Location = New System.Drawing.Point(18, 12)
        Me.LabelPertanyaan.Text = "Pertanyaan"
        Me.LabelPertanyaan.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelSoal
        '
        Me.LabelSoal.Name = "LabelSoal"
        Me.LabelSoal.AutoSize = True
        Me.LabelSoal.BackColor = System.Drawing.Color.Transparent
        Me.LabelSoal.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelSoal.Location = New System.Drawing.Point(18, 31)
        Me.LabelSoal.Text = "Teks pertanyaan"
        Me.LabelSoal.Font = New System.Drawing.Font("Segoe UI", 17!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        '
        'GroupBoxJawaban
        '
        Me.GroupBoxJawaban.Name = "GroupBoxJawaban"
        Me.GroupBoxJawaban.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.GroupBoxJawaban.Location = New System.Drawing.Point(22, 146)
        Me.GroupBoxJawaban.Size = New System.Drawing.Size(526, 99)
        Me.GroupBoxJawaban.Text = "Pilih Jawaban"
        Me.GroupBoxJawaban.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'PanelA
        '
        Me.PanelA.Name = "PanelA"
        Me.PanelA.Location = New System.Drawing.Point(11, 13)
        Me.PanelA.Size = New System.Drawing.Size(248, 33)
        Me.PanelA.WarnaDasar = System.Drawing.Color.FromArgb(246, 246, 246)
        '
        'RadioButtonA
        '
        Me.RadioButtonA.Name = "RadioButtonA"
        Me.RadioButtonA.AutoSize = True
        Me.RadioButtonA.BackColor = System.Drawing.Color.Transparent
        Me.RadioButtonA.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.RadioButtonA.Location = New System.Drawing.Point(12, 8)
        Me.RadioButtonA.Text = "A. "
        Me.RadioButtonA.UseVisualStyleBackColor = False
        Me.RadioButtonA.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'PanelB
        '
        Me.PanelB.Name = "PanelB"
        Me.PanelB.Location = New System.Drawing.Point(267, 13)
        Me.PanelB.Size = New System.Drawing.Size(248, 33)
        Me.PanelB.WarnaDasar = System.Drawing.Color.FromArgb(246, 246, 246)
        '
        'RadioButtonB
        '
        Me.RadioButtonB.Name = "RadioButtonB"
        Me.RadioButtonB.AutoSize = True
        Me.RadioButtonB.BackColor = System.Drawing.Color.Transparent
        Me.RadioButtonB.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.RadioButtonB.Location = New System.Drawing.Point(12, 8)
        Me.RadioButtonB.Text = "B. "
        Me.RadioButtonB.UseVisualStyleBackColor = False
        Me.RadioButtonB.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'PanelC
        '
        Me.PanelC.Name = "PanelC"
        Me.PanelC.Location = New System.Drawing.Point(11, 54)
        Me.PanelC.Size = New System.Drawing.Size(248, 33)
        Me.PanelC.WarnaDasar = System.Drawing.Color.FromArgb(246, 246, 246)
        '
        'RadioButtonC
        '
        Me.RadioButtonC.Name = "RadioButtonC"
        Me.RadioButtonC.AutoSize = True
        Me.RadioButtonC.BackColor = System.Drawing.Color.Transparent
        Me.RadioButtonC.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.RadioButtonC.Location = New System.Drawing.Point(12, 8)
        Me.RadioButtonC.Text = "C. "
        Me.RadioButtonC.UseVisualStyleBackColor = False
        Me.RadioButtonC.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'PanelD
        '
        Me.PanelD.Name = "PanelD"
        Me.PanelD.Location = New System.Drawing.Point(267, 54)
        Me.PanelD.Size = New System.Drawing.Size(248, 33)
        Me.PanelD.WarnaDasar = System.Drawing.Color.FromArgb(246, 246, 246)
        '
        'RadioButtonD
        '
        Me.RadioButtonD.Name = "RadioButtonD"
        Me.RadioButtonD.AutoSize = True
        Me.RadioButtonD.BackColor = System.Drawing.Color.Transparent
        Me.RadioButtonD.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.RadioButtonD.Location = New System.Drawing.Point(12, 8)
        Me.RadioButtonD.Text = "D. "
        Me.RadioButtonD.UseVisualStyleBackColor = False
        Me.RadioButtonD.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'ButtonKeluar
        '
        Me.ButtonKeluar.Name = "ButtonKeluar"
        Me.ButtonKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonKeluar.Location = New System.Drawing.Point(22, 322)
        Me.ButtonKeluar.Size = New System.Drawing.Size(61, 23)
        Me.ButtonKeluar.Text = "Keluar"
        Me.ButtonKeluar.UseVisualStyleBackColor = False
        Me.ButtonKeluar.Cursor = System.Windows.Forms.Cursors.Default
        Me.ButtonKeluar.BackColor = System.Drawing.Color.FromArgb(253, 253, 253)
        Me.ButtonKeluar.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.ButtonKeluar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(189, 189, 189)
        Me.ButtonKeluar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 240, 240)
        Me.ButtonKeluar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(228, 228, 228)
        '
        'ButtonSelanjutnya
        '
        Me.ButtonSelanjutnya.Name = "ButtonSelanjutnya"
        Me.ButtonSelanjutnya.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonSelanjutnya.Location = New System.Drawing.Point(455, 322)
        Me.ButtonSelanjutnya.Size = New System.Drawing.Size(93, 23)
        Me.ButtonSelanjutnya.Text = "Selanjutnya"
        Me.ButtonSelanjutnya.UseVisualStyleBackColor = False
        Me.ButtonSelanjutnya.Cursor = System.Windows.Forms.Cursors.Default
        Me.ButtonSelanjutnya.BackColor = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.ButtonSelanjutnya.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.ButtonSelanjutnya.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.ButtonSelanjutnya.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 90, 158)
        Me.ButtonSelanjutnya.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(26, 120, 201)
        Me.ButtonSelanjutnya.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 90, 158)
        '
        'StatusStripInfo
        '
        Me.StatusStripInfo.Name = "StatusStripInfo"
        Me.StatusStripInfo.BackColor = System.Drawing.Color.FromArgb(237, 237, 237)
        Me.StatusStripInfo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.StatusStripInfo.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.StatusStripInfo.SizingGrip = False
        Me.StatusStripInfo.Location = New System.Drawing.Point(0, 0)
        Me.StatusStripInfo.Size = New System.Drawing.Size(100, 19)
        '
        'StatusLabelBenar
        '
        Me.StatusLabelBenar.Name = "StatusLabelBenar"
        Me.StatusLabelBenar.Spring = True
        Me.StatusLabelBenar.Text = ""
        Me.StatusLabelBenar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.StatusLabelBenar.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51)
        '
        'StatusLabelSiswa
        '
        Me.StatusLabelSiswa.Name = "StatusLabelSiswa"
        Me.StatusLabelSiswa.Text = ""
        Me.StatusLabelSiswa.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51)
        '
        'FormKuis
        '
        Me.Name = "FormKuis"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(249, 249, 249)
        Me.ClientSize = New System.Drawing.Size(570, 380)
        Me.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EduQuiz - Kuis"
        Me.MaximizeBox = False
        Me.Controls.Add(Me.LabelNomor)
        Me.Controls.Add(Me.LabelMapel)
        Me.Controls.Add(Me.ProgressBarSoal)
        Me.Controls.Add(Me.PanelSoal)
        Me.PanelSoal.Controls.Add(Me.LabelPertanyaan)
        Me.PanelSoal.Controls.Add(Me.LabelSoal)
        Me.Controls.Add(Me.GroupBoxJawaban)
        Me.GroupBoxJawaban.Controls.Add(Me.PanelA)
        Me.PanelA.Controls.Add(Me.RadioButtonA)
        Me.GroupBoxJawaban.Controls.Add(Me.PanelB)
        Me.PanelB.Controls.Add(Me.RadioButtonB)
        Me.GroupBoxJawaban.Controls.Add(Me.PanelC)
        Me.PanelC.Controls.Add(Me.RadioButtonC)
        Me.GroupBoxJawaban.Controls.Add(Me.PanelD)
        Me.PanelD.Controls.Add(Me.RadioButtonD)
        Me.Controls.Add(Me.ButtonKeluar)
        Me.Controls.Add(Me.ButtonSelanjutnya)
        Me.Controls.Add(Me.StatusStripInfo)
        Me.StatusStripInfo.Items.Add(Me.StatusLabelBenar)
        Me.StatusStripInfo.Items.Add(Me.StatusLabelSiswa)
        Me.ResumeLayout(False)
        Me.PerformLayout()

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

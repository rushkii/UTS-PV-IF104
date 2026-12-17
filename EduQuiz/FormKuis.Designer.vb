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
        TableLayoutJawaban = New TableLayoutPanel()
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
        TableLayoutJawaban.SuspendLayout()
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
        LabelNomor.Font = New Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point)
        LabelNomor.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelNomor.Location = New Point(28, 20)
        LabelNomor.Name = "LabelNomor"
        LabelNomor.Size = New Size(103, 21)
        LabelNomor.TabIndex = 0
        LabelNomor.Text = "Soal 1 dari 5"
        ' 
        ' LabelMapel
        ' 
        LabelMapel.Anchor = CType((AnchorStyles.Top Or AnchorStyles.Right), AnchorStyles)
        LabelMapel.AutoSize = True
        LabelMapel.BackColor = Color.FromArgb(CByte(227), CByte(240), CByte(252))
        LabelMapel.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        LabelMapel.ForeColor = Color.FromArgb(CByte(10), CByte(79), CByte(150))
        LabelMapel.Location = New Point(732, 18)
        LabelMapel.Name = "LabelMapel"
        LabelMapel.Padding = New Padding(10, 4, 10, 4)
        LabelMapel.Size = New Size(100, 25)
        LabelMapel.TabIndex = 1
        LabelMapel.Text = "Matematika"
        LabelMapel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ProgressBarSoal
        ' 
        ProgressBarSoal.Anchor = CType(((AnchorStyles.Top Or AnchorStyles.Left) Or AnchorStyles.Right), AnchorStyles)
        ProgressBarSoal.Location = New Point(28, 52)
        ProgressBarSoal.Maximum = 5
        ProgressBarSoal.Name = "ProgressBarSoal"
        ProgressBarSoal.Size = New Size(804, 10)
        ProgressBarSoal.TabIndex = 2
        ProgressBarSoal.WarnaBar = Color.FromArgb(CByte(0), CByte(103), CByte(192))
        ProgressBarSoal.WarnaTrack = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        ' 
        ' PanelSoal
        ' 
        PanelSoal.Anchor = CType(((AnchorStyles.Top Or AnchorStyles.Left) Or AnchorStyles.Right), AnchorStyles)
        PanelSoal.BackColor = Color.FromArgb(CByte(252), CByte(252), CByte(252))
        PanelSoal.Controls.Add(LabelPertanyaan)
        PanelSoal.Controls.Add(LabelSoal)
        PanelSoal.Location = New Point(28, 76)
        PanelSoal.Name = "PanelSoal"
        PanelSoal.Size = New Size(804, 118)
        PanelSoal.TabIndex = 3
        PanelSoal.Terpilih = False
        PanelSoal.WarnaDasar = Color.FromArgb(CByte(252), CByte(252), CByte(252))
        ' 
        ' LabelPertanyaan
        ' 
        LabelPertanyaan.AutoSize = True
        LabelPertanyaan.BackColor = Color.Transparent
        LabelPertanyaan.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LabelPertanyaan.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelPertanyaan.Location = New Point(22, 14)
        LabelPertanyaan.Name = "LabelPertanyaan"
        LabelPertanyaan.Size = New Size(72, 15)
        LabelPertanyaan.TabIndex = 0
        LabelPertanyaan.Text = "Pertanyaan"
        ' 
        ' LabelSoal
        ' 
        LabelSoal.Anchor = CType((((AnchorStyles.Top Or AnchorStyles.Bottom) Or AnchorStyles.Left) Or AnchorStyles.Right), AnchorStyles)
        LabelSoal.BackColor = Color.Transparent
        LabelSoal.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point)
        LabelSoal.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelSoal.Location = New Point(22, 38)
        LabelSoal.Name = "LabelSoal"
        LabelSoal.Size = New Size(760, 68)
        LabelSoal.TabIndex = 1
        LabelSoal.Text = "Teks pertanyaan"
        ' 
        ' GroupBoxJawaban
        ' 
        GroupBoxJawaban.Anchor = CType((((AnchorStyles.Top Or AnchorStyles.Bottom) Or AnchorStyles.Left) Or AnchorStyles.Right), AnchorStyles)
        GroupBoxJawaban.Controls.Add(TableLayoutJawaban)
        GroupBoxJawaban.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        GroupBoxJawaban.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        GroupBoxJawaban.Location = New Point(28, 210)
        GroupBoxJawaban.Name = "GroupBoxJawaban"
        GroupBoxJawaban.Size = New Size(804, 256)
        GroupBoxJawaban.TabIndex = 4
        GroupBoxJawaban.TabStop = False
        GroupBoxJawaban.Text = "Pilih Jawaban"
        ' 
        ' TableLayoutJawaban
        ' 
        TableLayoutJawaban.ColumnCount = 2
        TableLayoutJawaban.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        TableLayoutJawaban.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        TableLayoutJawaban.Controls.Add(PanelA, 0, 0)
        TableLayoutJawaban.Controls.Add(PanelB, 1, 0)
        TableLayoutJawaban.Controls.Add(PanelC, 0, 1)
        TableLayoutJawaban.Controls.Add(PanelD, 1, 1)
        TableLayoutJawaban.Dock = DockStyle.Fill
        TableLayoutJawaban.Location = New Point(3, 20)
        TableLayoutJawaban.Name = "TableLayoutJawaban"
        TableLayoutJawaban.Padding = New Padding(8, 6, 8, 8)
        TableLayoutJawaban.RowCount = 2
        TableLayoutJawaban.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutJawaban.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutJawaban.Size = New Size(798, 233)
        TableLayoutJawaban.TabIndex = 0
        ' 
        ' PanelA
        ' 
        PanelA.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelA.Controls.Add(RadioButtonA)
        PanelA.Cursor = Cursors.Hand
        PanelA.Dock = DockStyle.Fill
        PanelA.Location = New Point(14, 12)
        PanelA.Margin = New Padding(6)
        PanelA.Name = "PanelA"
        PanelA.Size = New Size(379, 97)
        PanelA.TabIndex = 0
        PanelA.Terpilih = False
        PanelA.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonA
        ' 
        RadioButtonA.BackColor = Color.Transparent
        RadioButtonA.Cursor = Cursors.Hand
        RadioButtonA.Dock = DockStyle.Fill
        RadioButtonA.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
        RadioButtonA.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonA.Location = New Point(0, 0)
        RadioButtonA.Name = "RadioButtonA"
        RadioButtonA.Padding = New Padding(16, 6, 12, 6)
        RadioButtonA.Size = New Size(379, 97)
        RadioButtonA.TabIndex = 0
        RadioButtonA.Text = "A. "
        RadioButtonA.UseVisualStyleBackColor = False
        ' 
        ' PanelB
        ' 
        PanelB.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelB.Controls.Add(RadioButtonB)
        PanelB.Cursor = Cursors.Hand
        PanelB.Dock = DockStyle.Fill
        PanelB.Location = New Point(405, 12)
        PanelB.Margin = New Padding(6)
        PanelB.Name = "PanelB"
        PanelB.Size = New Size(379, 97)
        PanelB.TabIndex = 1
        PanelB.Terpilih = False
        PanelB.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonB
        ' 
        RadioButtonB.BackColor = Color.Transparent
        RadioButtonB.Cursor = Cursors.Hand
        RadioButtonB.Dock = DockStyle.Fill
        RadioButtonB.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
        RadioButtonB.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonB.Location = New Point(0, 0)
        RadioButtonB.Name = "RadioButtonB"
        RadioButtonB.Padding = New Padding(16, 6, 12, 6)
        RadioButtonB.Size = New Size(379, 97)
        RadioButtonB.TabIndex = 0
        RadioButtonB.Text = "B. "
        RadioButtonB.UseVisualStyleBackColor = False
        ' 
        ' PanelC
        ' 
        PanelC.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelC.Controls.Add(RadioButtonC)
        PanelC.Cursor = Cursors.Hand
        PanelC.Dock = DockStyle.Fill
        PanelC.Location = New Point(14, 121)
        PanelC.Margin = New Padding(6)
        PanelC.Name = "PanelC"
        PanelC.Size = New Size(379, 98)
        PanelC.TabIndex = 2
        PanelC.Terpilih = False
        PanelC.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonC
        ' 
        RadioButtonC.BackColor = Color.Transparent
        RadioButtonC.Cursor = Cursors.Hand
        RadioButtonC.Dock = DockStyle.Fill
        RadioButtonC.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
        RadioButtonC.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonC.Location = New Point(0, 0)
        RadioButtonC.Name = "RadioButtonC"
        RadioButtonC.Padding = New Padding(16, 6, 12, 6)
        RadioButtonC.Size = New Size(379, 98)
        RadioButtonC.TabIndex = 0
        RadioButtonC.Text = "C. "
        RadioButtonC.UseVisualStyleBackColor = False
        ' 
        ' PanelD
        ' 
        PanelD.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelD.Controls.Add(RadioButtonD)
        PanelD.Cursor = Cursors.Hand
        PanelD.Dock = DockStyle.Fill
        PanelD.Location = New Point(405, 121)
        PanelD.Margin = New Padding(6)
        PanelD.Name = "PanelD"
        PanelD.Size = New Size(379, 98)
        PanelD.TabIndex = 3
        PanelD.Terpilih = False
        PanelD.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonD
        ' 
        RadioButtonD.BackColor = Color.Transparent
        RadioButtonD.Cursor = Cursors.Hand
        RadioButtonD.Dock = DockStyle.Fill
        RadioButtonD.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
        RadioButtonD.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonD.Location = New Point(0, 0)
        RadioButtonD.Name = "RadioButtonD"
        RadioButtonD.Padding = New Padding(16, 6, 12, 6)
        RadioButtonD.Size = New Size(379, 98)
        RadioButtonD.TabIndex = 0
        RadioButtonD.Text = "D. "
        RadioButtonD.UseVisualStyleBackColor = False
        ' 
        ' ButtonKeluar
        ' 
        ButtonKeluar.Anchor = CType((AnchorStyles.Bottom Or AnchorStyles.Left), AnchorStyles)
        ButtonKeluar.BackColor = Color.FromArgb(CByte(253), CByte(253), CByte(253))
        ButtonKeluar.FlatAppearance.BorderColor = Color.FromArgb(CByte(189), CByte(189), CByte(189))
        ButtonKeluar.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(228), CByte(228), CByte(228))
        ButtonKeluar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(240), CByte(240), CByte(240))
        ButtonKeluar.FlatStyle = FlatStyle.Flat
        ButtonKeluar.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        ButtonKeluar.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        ButtonKeluar.Location = New Point(28, 484)
        ButtonKeluar.Name = "ButtonKeluar"
        ButtonKeluar.Size = New Size(98, 34)
        ButtonKeluar.TabIndex = 5
        ButtonKeluar.Text = "Keluar"
        ButtonKeluar.UseVisualStyleBackColor = False
        ' 
        ' ButtonSelanjutnya
        ' 
        ButtonSelanjutnya.Anchor = CType((AnchorStyles.Bottom Or AnchorStyles.Right), AnchorStyles)
        ButtonSelanjutnya.BackColor = Color.FromArgb(CByte(0), CByte(103), CByte(192))
        ButtonSelanjutnya.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonSelanjutnya.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonSelanjutnya.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(26), CByte(120), CByte(201))
        ButtonSelanjutnya.FlatStyle = FlatStyle.Flat
        ButtonSelanjutnya.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        ButtonSelanjutnya.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        ButtonSelanjutnya.Location = New Point(712, 484)
        ButtonSelanjutnya.Name = "ButtonSelanjutnya"
        ButtonSelanjutnya.Size = New Size(120, 34)
        ButtonSelanjutnya.TabIndex = 6
        ButtonSelanjutnya.Text = "Selanjutnya"
        ButtonSelanjutnya.UseVisualStyleBackColor = False
        ' 
        ' StatusStripInfo
        ' 
        StatusStripInfo.BackColor = Color.FromArgb(CByte(237), CByte(237), CByte(237))
        StatusStripInfo.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        StatusStripInfo.Items.AddRange(New ToolStripItem() {StatusLabelBenar, StatusLabelSiswa})
        StatusStripInfo.Location = New Point(0, 534)
        StatusStripInfo.Name = "StatusStripInfo"
        StatusStripInfo.Size = New Size(860, 26)
        StatusStripInfo.SizingGrip = True
        StatusStripInfo.TabIndex = 7
        ' 
        ' StatusLabelBenar
        ' 
        StatusLabelBenar.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        StatusLabelBenar.Name = "StatusLabelBenar"
        StatusLabelBenar.Size = New Size(845, 21)
        StatusLabelBenar.Spring = True
        StatusLabelBenar.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' StatusLabelSiswa
        ' 
        StatusLabelSiswa.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        StatusLabelSiswa.Name = "StatusLabelSiswa"
        StatusLabelSiswa.Size = New Size(0, 21)
        ' 
        ' FormKuis
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(249), CByte(249), CByte(249))
        ClientSize = New Size(860, 560)
        Controls.Add(LabelNomor)
        Controls.Add(LabelMapel)
        Controls.Add(ProgressBarSoal)
        Controls.Add(PanelSoal)
        Controls.Add(GroupBoxJawaban)
        Controls.Add(ButtonKeluar)
        Controls.Add(ButtonSelanjutnya)
        Controls.Add(StatusStripInfo)
        Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        MinimumSize = New Size(740, 520)
        Name = "FormKuis"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EduQuiz - Kuis"
        PanelSoal.ResumeLayout(False)
        PanelSoal.PerformLayout()
        GroupBoxJawaban.ResumeLayout(False)
        TableLayoutJawaban.ResumeLayout(False)
        PanelA.ResumeLayout(False)
        PanelB.ResumeLayout(False)
        PanelC.ResumeLayout(False)
        PanelD.ResumeLayout(False)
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
    Friend WithEvents TableLayoutJawaban As System.Windows.Forms.TableLayoutPanel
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

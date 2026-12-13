<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormHasil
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
        TabControlHasil = New TabControl()
        TabPageSkor = New TabPage()
        LabelNilaiCaption = New Label()
        LabelNilai = New Label()
        LabelGrade = New Label()
        LabelStatus = New Label()
        LabelKKM = New Label()
        PanelGarisTegak = New Panel()
        LabelCapNama = New Label()
        LabelIsiNama = New Label()
        PanelGarisDetail1 = New Panel()
        LabelCapKelas = New Label()
        LabelIsiKelas = New Label()
        PanelGarisDetail2 = New Panel()
        LabelCapMapel = New Label()
        LabelIsiMapel = New Label()
        PanelGarisDetail3 = New Panel()
        LabelCapBenar = New Label()
        LabelIsiBenar = New Label()
        PanelGarisDetail4 = New Panel()
        LabelCapSalah = New Label()
        LabelIsiSalah = New Label()
        PanelGarisDetail5 = New Panel()
        LabelCapPersen = New Label()
        LabelIsiPersen = New Label()
        TabPageRekap = New TabPage()
        ListBoxRekap = New ListBox()
        ButtonKembali = New Button()
        ButtonUlangi = New Button()
        StatusStripInfo = New StatusStrip()
        StatusLabelPesan = New ToolStripStatusLabel()
        StatusLabelSiswa = New ToolStripStatusLabel()
        TabControlHasil.SuspendLayout()
        TabPageSkor.SuspendLayout()
        TabPageRekap.SuspendLayout()
        StatusStripInfo.SuspendLayout()
        SuspendLayout()
        ' 
        ' TabControlHasil
        ' 
        TabControlHasil.Controls.Add(TabPageSkor)
        TabControlHasil.Controls.Add(TabPageRekap)
        TabControlHasil.Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel)
        TabControlHasil.Location = New Point(22, 15)
        TabControlHasil.Name = "TabControlHasil"
        TabControlHasil.SelectedIndex = 0
        TabControlHasil.Size = New Size(526, 200)
        TabControlHasil.TabIndex = 0
        ' 
        ' TabPageSkor
        ' 
        TabPageSkor.BackColor = Color.FromArgb(CByte(253), CByte(253), CByte(253))
        TabPageSkor.Controls.Add(LabelNilaiCaption)
        TabPageSkor.Controls.Add(LabelNilai)
        TabPageSkor.Controls.Add(LabelGrade)
        TabPageSkor.Controls.Add(LabelStatus)
        TabPageSkor.Controls.Add(LabelKKM)
        TabPageSkor.Controls.Add(PanelGarisTegak)
        TabPageSkor.Controls.Add(LabelCapNama)
        TabPageSkor.Controls.Add(LabelIsiNama)
        TabPageSkor.Controls.Add(PanelGarisDetail1)
        TabPageSkor.Controls.Add(LabelCapKelas)
        TabPageSkor.Controls.Add(LabelIsiKelas)
        TabPageSkor.Controls.Add(PanelGarisDetail2)
        TabPageSkor.Controls.Add(LabelCapMapel)
        TabPageSkor.Controls.Add(LabelIsiMapel)
        TabPageSkor.Controls.Add(PanelGarisDetail3)
        TabPageSkor.Controls.Add(LabelCapBenar)
        TabPageSkor.Controls.Add(LabelIsiBenar)
        TabPageSkor.Controls.Add(PanelGarisDetail4)
        TabPageSkor.Controls.Add(LabelCapSalah)
        TabPageSkor.Controls.Add(LabelIsiSalah)
        TabPageSkor.Controls.Add(PanelGarisDetail5)
        TabPageSkor.Controls.Add(LabelCapPersen)
        TabPageSkor.Controls.Add(LabelIsiPersen)
        TabPageSkor.Location = New Point(4, 22)
        TabPageSkor.Name = "TabPageSkor"
        TabPageSkor.Padding = New Padding(3)
        TabPageSkor.Size = New Size(518, 174)
        TabPageSkor.TabIndex = 0
        TabPageSkor.Text = "Skor"
        ' 
        ' LabelNilaiCaption
        ' 
        LabelNilaiCaption.AutoSize = True
        LabelNilaiCaption.BackColor = Color.Transparent
        LabelNilaiCaption.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelNilaiCaption.Location = New Point(20, 14)
        LabelNilaiCaption.Name = "LabelNilaiCaption"
        LabelNilaiCaption.Size = New Size(60, 13)
        LabelNilaiCaption.TabIndex = 0
        LabelNilaiCaption.Text = "Nilai Akhir"
        ' 
        ' LabelNilai
        ' 
        LabelNilai.AutoSize = True
        LabelNilai.BackColor = Color.Transparent
        LabelNilai.Font = New Font("Segoe UI", 64F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelNilai.ForeColor = Color.FromArgb(CByte(0), CByte(103), CByte(192))
        LabelNilai.Location = New Point(18, 27)
        LabelNilai.Name = "LabelNilai"
        LabelNilai.Size = New Size(74, 86)
        LabelNilai.TabIndex = 1
        LabelNilai.Text = "0"
        ' 
        ' LabelGrade
        ' 
        LabelGrade.BackColor = Color.FromArgb(CByte(220), CByte(235), CByte(250))
        LabelGrade.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelGrade.ForeColor = Color.FromArgb(CByte(10), CByte(79), CByte(150))
        LabelGrade.Location = New Point(18, 117)
        LabelGrade.Name = "LabelGrade"
        LabelGrade.Size = New Size(55, 17)
        LabelGrade.TabIndex = 2
        LabelGrade.Text = "Grade -"
        LabelGrade.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LabelStatus
        ' 
        LabelStatus.BackColor = Color.FromArgb(CByte(223), CByte(243), CByte(223))
        LabelStatus.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelStatus.ForeColor = Color.FromArgb(CByte(11), CByte(106), CByte(11))
        LabelStatus.Location = New Point(79, 117)
        LabelStatus.Name = "LabelStatus"
        LabelStatus.Size = New Size(49, 17)
        LabelStatus.TabIndex = 3
        LabelStatus.Text = "LULUS"
        LabelStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LabelKKM
        ' 
        LabelKKM.AutoSize = True
        LabelKKM.BackColor = Color.Transparent
        LabelKKM.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Pixel)
        LabelKKM.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelKKM.Location = New Point(18, 144)
        LabelKKM.Name = "LabelKKM"
        LabelKKM.Size = New Size(41, 12)
        LabelKKM.TabIndex = 4
        LabelKKM.Text = "KKM: 75"
        ' 
        ' PanelGarisTegak
        ' 
        PanelGarisTegak.BackColor = Color.FromArgb(CByte(227), CByte(227), CByte(227))
        PanelGarisTegak.Location = New Point(202, 16)
        PanelGarisTegak.Name = "PanelGarisTegak"
        PanelGarisTegak.Size = New Size(1, 140)
        PanelGarisTegak.TabIndex = 5
        ' 
        ' LabelCapNama
        ' 
        LabelCapNama.AutoSize = True
        LabelCapNama.BackColor = Color.Transparent
        LabelCapNama.ForeColor = Color.FromArgb(CByte(68), CByte(68), CByte(68))
        LabelCapNama.Location = New Point(223, 21)
        LabelCapNama.Name = "LabelCapNama"
        LabelCapNama.Size = New Size(36, 13)
        LabelCapNama.TabIndex = 6
        LabelCapNama.Text = "Nama"
        ' 
        ' LabelIsiNama
        ' 
        LabelIsiNama.BackColor = Color.Transparent
        LabelIsiNama.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelIsiNama.Location = New Point(352, 21)
        LabelIsiNama.Name = "LabelIsiNama"
        LabelIsiNama.Size = New Size(150, 15)
        LabelIsiNama.TabIndex = 7
        LabelIsiNama.Text = "-"
        LabelIsiNama.TextAlign = ContentAlignment.TopRight
        ' 
        ' PanelGarisDetail1
        ' 
        PanelGarisDetail1.BackColor = Color.FromArgb(CByte(227), CByte(227), CByte(227))
        PanelGarisDetail1.Location = New Point(223, 39)
        PanelGarisDetail1.Name = "PanelGarisDetail1"
        PanelGarisDetail1.Size = New Size(279, 1)
        PanelGarisDetail1.TabIndex = 8
        ' 
        ' LabelCapKelas
        ' 
        LabelCapKelas.AutoSize = True
        LabelCapKelas.BackColor = Color.Transparent
        LabelCapKelas.ForeColor = Color.FromArgb(CByte(68), CByte(68), CByte(68))
        LabelCapKelas.Location = New Point(223, 44)
        LabelCapKelas.Name = "LabelCapKelas"
        LabelCapKelas.Size = New Size(33, 13)
        LabelCapKelas.TabIndex = 9
        LabelCapKelas.Text = "Kelas"
        ' 
        ' LabelIsiKelas
        ' 
        LabelIsiKelas.BackColor = Color.Transparent
        LabelIsiKelas.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelIsiKelas.Location = New Point(352, 44)
        LabelIsiKelas.Name = "LabelIsiKelas"
        LabelIsiKelas.Size = New Size(150, 15)
        LabelIsiKelas.TabIndex = 10
        LabelIsiKelas.Text = "-"
        LabelIsiKelas.TextAlign = ContentAlignment.TopRight
        ' 
        ' PanelGarisDetail2
        ' 
        PanelGarisDetail2.BackColor = Color.FromArgb(CByte(227), CByte(227), CByte(227))
        PanelGarisDetail2.Location = New Point(223, 63)
        PanelGarisDetail2.Name = "PanelGarisDetail2"
        PanelGarisDetail2.Size = New Size(279, 1)
        PanelGarisDetail2.TabIndex = 11
        ' 
        ' LabelCapMapel
        ' 
        LabelCapMapel.AutoSize = True
        LabelCapMapel.BackColor = Color.Transparent
        LabelCapMapel.ForeColor = Color.FromArgb(CByte(68), CByte(68), CByte(68))
        LabelCapMapel.Location = New Point(223, 67)
        LabelCapMapel.Name = "LabelCapMapel"
        LabelCapMapel.Size = New Size(84, 13)
        LabelCapMapel.TabIndex = 12
        LabelCapMapel.Text = "Mata pelajaran"
        ' 
        ' LabelIsiMapel
        ' 
        LabelIsiMapel.BackColor = Color.Transparent
        LabelIsiMapel.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelIsiMapel.Location = New Point(352, 67)
        LabelIsiMapel.Name = "LabelIsiMapel"
        LabelIsiMapel.Size = New Size(150, 15)
        LabelIsiMapel.TabIndex = 13
        LabelIsiMapel.Text = "-"
        LabelIsiMapel.TextAlign = ContentAlignment.TopRight
        ' 
        ' PanelGarisDetail3
        ' 
        PanelGarisDetail3.BackColor = Color.FromArgb(CByte(227), CByte(227), CByte(227))
        PanelGarisDetail3.Location = New Point(223, 86)
        PanelGarisDetail3.Name = "PanelGarisDetail3"
        PanelGarisDetail3.Size = New Size(279, 1)
        PanelGarisDetail3.TabIndex = 14
        ' 
        ' LabelCapBenar
        ' 
        LabelCapBenar.AutoSize = True
        LabelCapBenar.BackColor = Color.Transparent
        LabelCapBenar.ForeColor = Color.FromArgb(CByte(68), CByte(68), CByte(68))
        LabelCapBenar.Location = New Point(223, 91)
        LabelCapBenar.Name = "LabelCapBenar"
        LabelCapBenar.Size = New Size(85, 13)
        LabelCapBenar.TabIndex = 15
        LabelCapBenar.Text = "Jawaban benar"
        ' 
        ' LabelIsiBenar
        ' 
        LabelIsiBenar.BackColor = Color.Transparent
        LabelIsiBenar.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelIsiBenar.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelIsiBenar.Location = New Point(352, 91)
        LabelIsiBenar.Name = "LabelIsiBenar"
        LabelIsiBenar.Size = New Size(150, 15)
        LabelIsiBenar.TabIndex = 16
        LabelIsiBenar.Text = "-"
        LabelIsiBenar.TextAlign = ContentAlignment.TopRight
        ' 
        ' PanelGarisDetail4
        ' 
        PanelGarisDetail4.BackColor = Color.FromArgb(CByte(227), CByte(227), CByte(227))
        PanelGarisDetail4.Location = New Point(223, 110)
        PanelGarisDetail4.Name = "PanelGarisDetail4"
        PanelGarisDetail4.Size = New Size(279, 1)
        PanelGarisDetail4.TabIndex = 17
        ' 
        ' LabelCapSalah
        ' 
        LabelCapSalah.AutoSize = True
        LabelCapSalah.BackColor = Color.Transparent
        LabelCapSalah.ForeColor = Color.FromArgb(CByte(68), CByte(68), CByte(68))
        LabelCapSalah.Location = New Point(223, 114)
        LabelCapSalah.Name = "LabelCapSalah"
        LabelCapSalah.Size = New Size(82, 13)
        LabelCapSalah.TabIndex = 18
        LabelCapSalah.Text = "Jawaban salah"
        ' 
        ' LabelIsiSalah
        ' 
        LabelIsiSalah.BackColor = Color.Transparent
        LabelIsiSalah.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelIsiSalah.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelIsiSalah.Location = New Point(352, 114)
        LabelIsiSalah.Name = "LabelIsiSalah"
        LabelIsiSalah.Size = New Size(150, 15)
        LabelIsiSalah.TabIndex = 19
        LabelIsiSalah.Text = "-"
        LabelIsiSalah.TextAlign = ContentAlignment.TopRight
        ' 
        ' PanelGarisDetail5
        ' 
        PanelGarisDetail5.BackColor = Color.FromArgb(CByte(227), CByte(227), CByte(227))
        PanelGarisDetail5.Location = New Point(223, 133)
        PanelGarisDetail5.Name = "PanelGarisDetail5"
        PanelGarisDetail5.Size = New Size(279, 1)
        PanelGarisDetail5.TabIndex = 20
        ' 
        ' LabelCapPersen
        ' 
        LabelCapPersen.AutoSize = True
        LabelCapPersen.BackColor = Color.Transparent
        LabelCapPersen.ForeColor = Color.FromArgb(CByte(68), CByte(68), CByte(68))
        LabelCapPersen.Location = New Point(223, 137)
        LabelCapPersen.Name = "LabelCapPersen"
        LabelCapPersen.Size = New Size(95, 13)
        LabelCapPersen.TabIndex = 21
        LabelCapPersen.Text = "Persentase benar"
        ' 
        ' LabelIsiPersen
        ' 
        LabelIsiPersen.BackColor = Color.Transparent
        LabelIsiPersen.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelIsiPersen.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelIsiPersen.Location = New Point(352, 137)
        LabelIsiPersen.Name = "LabelIsiPersen"
        LabelIsiPersen.Size = New Size(150, 15)
        LabelIsiPersen.TabIndex = 22
        LabelIsiPersen.Text = "-"
        LabelIsiPersen.TextAlign = ContentAlignment.TopRight
        ' 
        ' TabPageRekap
        ' 
        TabPageRekap.BackColor = Color.FromArgb(CByte(253), CByte(253), CByte(253))
        TabPageRekap.Controls.Add(ListBoxRekap)
        TabPageRekap.Location = New Point(4, 22)
        TabPageRekap.Name = "TabPageRekap"
        TabPageRekap.Padding = New Padding(3)
        TabPageRekap.Size = New Size(518, 174)
        TabPageRekap.TabIndex = 1
        TabPageRekap.Text = "Rekap Jawaban"
        ' 
        ' ListBoxRekap
        ' 
        ListBoxRekap.BorderStyle = BorderStyle.FixedSingle
        ListBoxRekap.Font = New Font("Segoe UI", 11.5F, FontStyle.Regular, GraphicsUnit.Pixel)
        ListBoxRekap.FormattingEnabled = True
        ListBoxRekap.IntegralHeight = False
        ListBoxRekap.ItemHeight = 15
        ListBoxRekap.Location = New Point(8, 8)
        ListBoxRekap.Name = "ListBoxRekap"
        ListBoxRekap.Size = New Size(494, 148)
        ListBoxRekap.TabIndex = 0
        ' 
        ' ButtonKembali
        ' 
        ButtonKembali.BackColor = Color.FromArgb(CByte(253), CByte(253), CByte(253))
        ButtonKembali.FlatAppearance.BorderColor = Color.FromArgb(CByte(189), CByte(189), CByte(189))
        ButtonKembali.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(228), CByte(228), CByte(228))
        ButtonKembali.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(240), CByte(240), CByte(240))
        ButtonKembali.FlatStyle = FlatStyle.Flat
        ButtonKembali.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        ButtonKembali.Location = New Point(342, 322)
        ButtonKembali.Name = "ButtonKembali"
        ButtonKembali.Size = New Size(110, 23)
        ButtonKembali.TabIndex = 1
        ButtonKembali.Text = "Kembali ke Menu"
        ButtonKembali.UseVisualStyleBackColor = False
        ' 
        ' ButtonUlangi
        ' 
        ButtonUlangi.BackColor = Color.FromArgb(CByte(0), CByte(103), CByte(192))
        ButtonUlangi.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonUlangi.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonUlangi.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(26), CByte(120), CByte(201))
        ButtonUlangi.FlatStyle = FlatStyle.Flat
        ButtonUlangi.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel)
        ButtonUlangi.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        ButtonUlangi.Location = New Point(458, 322)
        ButtonUlangi.Name = "ButtonUlangi"
        ButtonUlangi.Size = New Size(90, 23)
        ButtonUlangi.TabIndex = 2
        ButtonUlangi.Text = "Ulangi Kuis"
        ButtonUlangi.UseVisualStyleBackColor = False
        ' 
        ' StatusStripInfo
        ' 
        StatusStripInfo.BackColor = Color.FromArgb(CByte(237), CByte(237), CByte(237))
        StatusStripInfo.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Pixel)
        StatusStripInfo.Items.AddRange(New ToolStripItem() {StatusLabelPesan, StatusLabelSiswa})
        StatusStripInfo.Location = New Point(0, 358)
        StatusStripInfo.Name = "StatusStripInfo"
        StatusStripInfo.Size = New Size(570, 22)
        StatusStripInfo.SizingGrip = False
        StatusStripInfo.TabIndex = 3
        ' 
        ' StatusLabelPesan
        ' 
        StatusLabelPesan.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        StatusLabelPesan.Name = "StatusLabelPesan"
        StatusLabelPesan.Size = New Size(555, 17)
        StatusLabelPesan.Spring = True
        StatusLabelPesan.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' StatusLabelSiswa
        ' 
        StatusLabelSiswa.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        StatusLabelSiswa.Name = "StatusLabelSiswa"
        StatusLabelSiswa.Size = New Size(0, 17)
        ' 
        ' FormHasil
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(249), CByte(249), CByte(249))
        ClientSize = New Size(570, 380)
        Controls.Add(TabControlHasil)
        Controls.Add(ButtonKembali)
        Controls.Add(ButtonUlangi)
        Controls.Add(StatusStripInfo)
        Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel)
        ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FormHasil"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EduQuiz - Hasil Kuis"
        TabControlHasil.ResumeLayout(False)
        TabPageSkor.ResumeLayout(False)
        TabPageSkor.PerformLayout()
        TabPageRekap.ResumeLayout(False)
        StatusStripInfo.ResumeLayout(False)
        StatusStripInfo.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents TabControlHasil As System.Windows.Forms.TabControl
    Friend WithEvents TabPageSkor As System.Windows.Forms.TabPage
    Friend WithEvents TabPageRekap As System.Windows.Forms.TabPage
    Friend WithEvents LabelNilaiCaption As System.Windows.Forms.Label
    Friend WithEvents LabelNilai As System.Windows.Forms.Label
    Friend WithEvents LabelGrade As System.Windows.Forms.Label
    Friend WithEvents LabelStatus As System.Windows.Forms.Label
    Friend WithEvents LabelKKM As System.Windows.Forms.Label
    Friend WithEvents PanelGarisTegak As System.Windows.Forms.Panel
    Friend WithEvents LabelCapNama As System.Windows.Forms.Label
    Friend WithEvents LabelIsiNama As System.Windows.Forms.Label
    Friend WithEvents PanelGarisDetail1 As System.Windows.Forms.Panel
    Friend WithEvents LabelCapKelas As System.Windows.Forms.Label
    Friend WithEvents LabelIsiKelas As System.Windows.Forms.Label
    Friend WithEvents PanelGarisDetail2 As System.Windows.Forms.Panel
    Friend WithEvents LabelCapMapel As System.Windows.Forms.Label
    Friend WithEvents LabelIsiMapel As System.Windows.Forms.Label
    Friend WithEvents PanelGarisDetail3 As System.Windows.Forms.Panel
    Friend WithEvents LabelCapBenar As System.Windows.Forms.Label
    Friend WithEvents LabelIsiBenar As System.Windows.Forms.Label
    Friend WithEvents PanelGarisDetail4 As System.Windows.Forms.Panel
    Friend WithEvents LabelCapSalah As System.Windows.Forms.Label
    Friend WithEvents LabelIsiSalah As System.Windows.Forms.Label
    Friend WithEvents PanelGarisDetail5 As System.Windows.Forms.Panel
    Friend WithEvents LabelCapPersen As System.Windows.Forms.Label
    Friend WithEvents LabelIsiPersen As System.Windows.Forms.Label
    Friend WithEvents ListBoxRekap As System.Windows.Forms.ListBox
    Friend WithEvents ButtonKembali As System.Windows.Forms.Button
    Friend WithEvents ButtonUlangi As System.Windows.Forms.Button
    Friend WithEvents StatusStripInfo As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabelPesan As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents StatusLabelSiswa As System.Windows.Forms.ToolStripStatusLabel
End Class

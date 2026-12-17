<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMenu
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
        MenuStripUtama = New MenuStrip()
        MenuFile = New ToolStripMenuItem()
        MenuKeluar = New ToolStripMenuItem()
        MenuKuis = New ToolStripMenuItem()
        MenuMulai = New ToolStripMenuItem()
        MenuBantuan = New ToolStripMenuItem()
        MenuTentang = New ToolStripMenuItem()
        LabelSapaan = New Label()
        LabelKeterangan = New Label()
        GroupBoxMapel = New GroupBox()
        TableLayoutMapel = New TableLayoutPanel()
        PanelMatematika = New KartuPanel()
        RadioButtonMatematika = New RadioButton()
        LabelKetMatematika = New Label()
        PanelIPA = New KartuPanel()
        RadioButtonIPA = New RadioButton()
        LabelKetIPA = New Label()
        PanelInggris = New KartuPanel()
        RadioButtonInggris = New RadioButton()
        LabelKetInggris = New Label()
        GroupBoxInfo = New GroupBox()
        LabelJumlahSoal = New Label()
        LabelJumlahSoalNilai = New Label()
        PanelGaris1 = New Panel()
        LabelNilaiPerSoal = New Label()
        LabelNilaiPerSoalNilai = New Label()
        PanelGaris2 = New Panel()
        LabelKKM = New Label()
        LabelKKMNilai = New Label()
        ButtonKeluar = New Button()
        ButtonMulai = New Button()
        StatusStripInfo = New StatusStrip()
        StatusLabelPesan = New ToolStripStatusLabel()
        StatusLabelSiswa = New ToolStripStatusLabel()
        MenuStripUtama.SuspendLayout()
        GroupBoxMapel.SuspendLayout()
        TableLayoutMapel.SuspendLayout()
        PanelMatematika.SuspendLayout()
        PanelIPA.SuspendLayout()
        PanelInggris.SuspendLayout()
        GroupBoxInfo.SuspendLayout()
        StatusStripInfo.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStripUtama
        ' 
        MenuStripUtama.BackColor = Color.FromArgb(CByte(249), CByte(249), CByte(249))
        MenuStripUtama.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        MenuStripUtama.Items.AddRange(New ToolStripItem() {MenuFile, MenuKuis, MenuBantuan})
        MenuStripUtama.Location = New Point(0, 0)
        MenuStripUtama.Name = "MenuStripUtama"
        MenuStripUtama.Size = New Size(860, 26)
        MenuStripUtama.TabIndex = 0
        ' 
        ' MenuFile
        ' 
        MenuFile.DropDownItems.AddRange(New ToolStripItem() {MenuKeluar})
        MenuFile.Name = "MenuFile"
        MenuFile.Size = New Size(41, 22)
        MenuFile.Text = "File"
        ' 
        ' MenuKeluar
        ' 
        MenuKeluar.Name = "MenuKeluar"
        MenuKeluar.ShortcutKeys = CType((Keys.Control Or Keys.Q), Keys)
        MenuKeluar.Size = New Size(154, 24)
        MenuKeluar.Text = "Keluar"
        ' 
        ' MenuKuis
        ' 
        MenuKuis.DropDownItems.AddRange(New ToolStripItem() {MenuMulai})
        MenuKuis.Name = "MenuKuis"
        MenuKuis.Size = New Size(45, 22)
        MenuKuis.Text = "Kuis"
        ' 
        ' MenuMulai
        ' 
        MenuMulai.Name = "MenuMulai"
        MenuMulai.ShortcutKeys = Keys.F5
        MenuMulai.Size = New Size(155, 24)
        MenuMulai.Text = "Mulai Kuis"
        ' 
        ' MenuBantuan
        ' 
        MenuBantuan.DropDownItems.AddRange(New ToolStripItem() {MenuTentang})
        MenuBantuan.Name = "MenuBantuan"
        MenuBantuan.Size = New Size(72, 22)
        MenuBantuan.Text = "Bantuan"
        ' 
        ' MenuTentang
        ' 
        MenuTentang.Name = "MenuTentang"
        MenuTentang.ShortcutKeys = Keys.F1
        MenuTentang.Size = New Size(194, 24)
        MenuTentang.Text = "Tentang EduQuiz..."
        ' 
        ' LabelSapaan
        ' 
        LabelSapaan.AutoSize = True
        LabelSapaan.BackColor = Color.Transparent
        LabelSapaan.Font = New Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point)
        LabelSapaan.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelSapaan.Location = New Point(28, 42)
        LabelSapaan.Name = "LabelSapaan"
        LabelSapaan.Size = New Size(146, 30)
        LabelSapaan.TabIndex = 1
        LabelSapaan.Text = "Halo, [nama]!"
        ' 
        ' LabelKeterangan
        ' 
        LabelKeterangan.AutoSize = True
        LabelKeterangan.BackColor = Color.Transparent
        LabelKeterangan.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        LabelKeterangan.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelKeterangan.Location = New Point(28, 76)
        LabelKeterangan.Name = "LabelKeterangan"
        LabelKeterangan.Size = New Size(381, 19)
        LabelKeterangan.TabIndex = 2
        LabelKeterangan.Text = "Kelas [kelas] · Pilih mata pelajaran untuk memulai latihan."
        ' 
        ' GroupBoxMapel
        ' 
        GroupBoxMapel.Anchor = CType((((AnchorStyles.Top Or AnchorStyles.Bottom) Or AnchorStyles.Left) Or AnchorStyles.Right), AnchorStyles)
        GroupBoxMapel.Controls.Add(TableLayoutMapel)
        GroupBoxMapel.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        GroupBoxMapel.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        GroupBoxMapel.Location = New Point(28, 114)
        GroupBoxMapel.Name = "GroupBoxMapel"
        GroupBoxMapel.Size = New Size(520, 356)
        GroupBoxMapel.TabIndex = 3
        GroupBoxMapel.TabStop = False
        GroupBoxMapel.Text = "Pilih Mata Pelajaran"
        ' 
        ' TableLayoutMapel
        ' 
        TableLayoutMapel.ColumnCount = 1
        TableLayoutMapel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TableLayoutMapel.Controls.Add(PanelMatematika, 0, 0)
        TableLayoutMapel.Controls.Add(PanelIPA, 0, 1)
        TableLayoutMapel.Controls.Add(PanelInggris, 0, 2)
        TableLayoutMapel.Dock = DockStyle.Fill
        TableLayoutMapel.Location = New Point(3, 20)
        TableLayoutMapel.Name = "TableLayoutMapel"
        TableLayoutMapel.Padding = New Padding(12, 4, 12, 8)
        TableLayoutMapel.RowCount = 3
        TableLayoutMapel.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutMapel.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutMapel.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutMapel.Size = New Size(514, 333)
        TableLayoutMapel.TabIndex = 0
        ' 
        ' PanelMatematika
        ' 
        PanelMatematika.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelMatematika.Controls.Add(RadioButtonMatematika)
        PanelMatematika.Controls.Add(LabelKetMatematika)
        PanelMatematika.Cursor = Cursors.Hand
        PanelMatematika.Dock = DockStyle.Fill
        PanelMatematika.Location = New Point(15, 9)
        PanelMatematika.Margin = New Padding(0, 5, 0, 5)
        PanelMatematika.Name = "PanelMatematika"
        PanelMatematika.Size = New Size(484, 96)
        PanelMatematika.TabIndex = 0
        PanelMatematika.Terpilih = False
        PanelMatematika.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonMatematika
        ' 
        RadioButtonMatematika.AutoSize = True
        RadioButtonMatematika.BackColor = Color.Transparent
        RadioButtonMatematika.Cursor = Cursors.Hand
        RadioButtonMatematika.Font = New Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point)
        RadioButtonMatematika.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonMatematika.Location = New Point(18, 12)
        RadioButtonMatematika.Name = "RadioButtonMatematika"
        RadioButtonMatematika.Size = New Size(118, 25)
        RadioButtonMatematika.TabIndex = 0
        RadioButtonMatematika.Text = "Matematika"
        RadioButtonMatematika.UseVisualStyleBackColor = False
        ' 
        ' LabelKetMatematika
        ' 
        LabelKetMatematika.AutoSize = True
        LabelKetMatematika.BackColor = Color.Transparent
        LabelKetMatematika.Cursor = Cursors.Hand
        LabelKetMatematika.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        LabelKetMatematika.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelKetMatematika.Location = New Point(38, 40)
        LabelKetMatematika.Name = "LabelKetMatematika"
        LabelKetMatematika.Size = New Size(227, 17)
        LabelKetMatematika.TabIndex = 1
        LabelKetMatematika.Text = "5 soal pilihan ganda · Aljabar & logika"
        ' 
        ' PanelIPA
        ' 
        PanelIPA.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelIPA.Controls.Add(RadioButtonIPA)
        PanelIPA.Controls.Add(LabelKetIPA)
        PanelIPA.Cursor = Cursors.Hand
        PanelIPA.Dock = DockStyle.Fill
        PanelIPA.Location = New Point(15, 115)
        PanelIPA.Margin = New Padding(0, 5, 0, 5)
        PanelIPA.Name = "PanelIPA"
        PanelIPA.Size = New Size(484, 96)
        PanelIPA.TabIndex = 1
        PanelIPA.Terpilih = False
        PanelIPA.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonIPA
        ' 
        RadioButtonIPA.AutoSize = True
        RadioButtonIPA.BackColor = Color.Transparent
        RadioButtonIPA.Cursor = Cursors.Hand
        RadioButtonIPA.Font = New Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point)
        RadioButtonIPA.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonIPA.Location = New Point(18, 12)
        RadioButtonIPA.Name = "RadioButtonIPA"
        RadioButtonIPA.Size = New Size(56, 25)
        RadioButtonIPA.TabIndex = 0
        RadioButtonIPA.Text = "IPA"
        RadioButtonIPA.UseVisualStyleBackColor = False
        ' 
        ' LabelKetIPA
        ' 
        LabelKetIPA.AutoSize = True
        LabelKetIPA.BackColor = Color.Transparent
        LabelKetIPA.Cursor = Cursors.Hand
        LabelKetIPA.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        LabelKetIPA.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelKetIPA.Location = New Point(38, 40)
        LabelKetIPA.Name = "LabelKetIPA"
        LabelKetIPA.Size = New Size(224, 17)
        LabelKetIPA.TabIndex = 1
        LabelKetIPA.Text = "5 soal pilihan ganda · Fisika, kimia & biologi"
        ' 
        ' PanelInggris
        ' 
        PanelInggris.BackColor = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        PanelInggris.Controls.Add(RadioButtonInggris)
        PanelInggris.Controls.Add(LabelKetInggris)
        PanelInggris.Cursor = Cursors.Hand
        PanelInggris.Dock = DockStyle.Fill
        PanelInggris.Location = New Point(15, 221)
        PanelInggris.Margin = New Padding(0, 5, 0, 5)
        PanelInggris.Name = "PanelInggris"
        PanelInggris.Size = New Size(484, 97)
        PanelInggris.TabIndex = 2
        PanelInggris.Terpilih = False
        PanelInggris.WarnaDasar = Color.FromArgb(CByte(246), CByte(246), CByte(246))
        ' 
        ' RadioButtonInggris
        ' 
        RadioButtonInggris.AutoSize = True
        RadioButtonInggris.BackColor = Color.Transparent
        RadioButtonInggris.Cursor = Cursors.Hand
        RadioButtonInggris.Font = New Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point)
        RadioButtonInggris.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        RadioButtonInggris.Location = New Point(18, 12)
        RadioButtonInggris.Name = "RadioButtonInggris"
        RadioButtonInggris.Size = New Size(134, 25)
        RadioButtonInggris.TabIndex = 0
        RadioButtonInggris.Text = "Bahasa Inggris"
        RadioButtonInggris.UseVisualStyleBackColor = False
        ' 
        ' LabelKetInggris
        ' 
        LabelKetInggris.AutoSize = True
        LabelKetInggris.BackColor = Color.Transparent
        LabelKetInggris.Cursor = Cursors.Hand
        LabelKetInggris.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        LabelKetInggris.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelKetInggris.Location = New Point(38, 40)
        LabelKetInggris.Name = "LabelKetInggris"
        LabelKetInggris.Size = New Size(227, 17)
        LabelKetInggris.TabIndex = 1
        LabelKetInggris.Text = "5 soal pilihan ganda · Grammar & kosakata"
        ' 
        ' GroupBoxInfo
        ' 
        GroupBoxInfo.Anchor = CType(((AnchorStyles.Top Or AnchorStyles.Bottom) Or AnchorStyles.Right), AnchorStyles)
        GroupBoxInfo.Controls.Add(LabelJumlahSoal)
        GroupBoxInfo.Controls.Add(LabelJumlahSoalNilai)
        GroupBoxInfo.Controls.Add(PanelGaris1)
        GroupBoxInfo.Controls.Add(LabelNilaiPerSoal)
        GroupBoxInfo.Controls.Add(LabelNilaiPerSoalNilai)
        GroupBoxInfo.Controls.Add(PanelGaris2)
        GroupBoxInfo.Controls.Add(LabelKKM)
        GroupBoxInfo.Controls.Add(LabelKKMNilai)
        GroupBoxInfo.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        GroupBoxInfo.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        GroupBoxInfo.Location = New Point(564, 114)
        GroupBoxInfo.Name = "GroupBoxInfo"
        GroupBoxInfo.Size = New Size(268, 356)
        GroupBoxInfo.TabIndex = 4
        GroupBoxInfo.TabStop = False
        GroupBoxInfo.Text = "Info Kuis"
        ' 
        ' LabelJumlahSoal
        ' 
        LabelJumlahSoal.AutoSize = True
        LabelJumlahSoal.BackColor = Color.Transparent
        LabelJumlahSoal.ForeColor = Color.FromArgb(CByte(68), CByte(68), CByte(68))
        LabelJumlahSoal.Location = New Point(16, 32)
        LabelJumlahSoal.Name = "LabelJumlahSoal"
        LabelJumlahSoal.Size = New Size(78, 17)
        LabelJumlahSoal.TabIndex = 0
        LabelJumlahSoal.Text = "Jumlah soal"
        ' 
        ' LabelJumlahSoalNilai
        ' 
        LabelJumlahSoalNilai.Anchor = CType((AnchorStyles.Top Or AnchorStyles.Right), AnchorStyles)
        LabelJumlahSoalNilai.BackColor = Color.Transparent
        LabelJumlahSoalNilai.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
        LabelJumlahSoalNilai.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelJumlahSoalNilai.Location = New Point(200, 31)
        LabelJumlahSoalNilai.Name = "LabelJumlahSoalNilai"
        LabelJumlahSoalNilai.Size = New Size(52, 20)
        LabelJumlahSoalNilai.TabIndex = 1
        LabelJumlahSoalNilai.Text = "5"
        LabelJumlahSoalNilai.TextAlign = ContentAlignment.TopRight
        ' 
        ' PanelGaris1
        ' 
        PanelGaris1.Anchor = CType(((AnchorStyles.Top Or AnchorStyles.Left) Or AnchorStyles.Right), AnchorStyles)
        PanelGaris1.BackColor = Color.FromArgb(CByte(227), CByte(227), CByte(227))
        PanelGaris1.Location = New Point(16, 62)
        PanelGaris1.Name = "PanelGaris1"
        PanelGaris1.Size = New Size(236, 1)
        PanelGaris1.TabIndex = 2
        ' 
        ' LabelNilaiPerSoal
        ' 
        LabelNilaiPerSoal.AutoSize = True
        LabelNilaiPerSoal.BackColor = Color.Transparent
        LabelNilaiPerSoal.ForeColor = Color.FromArgb(CByte(68), CByte(68), CByte(68))
        LabelNilaiPerSoal.Location = New Point(16, 78)
        LabelNilaiPerSoal.Name = "LabelNilaiPerSoal"
        LabelNilaiPerSoal.Size = New Size(82, 17)
        LabelNilaiPerSoal.TabIndex = 3
        LabelNilaiPerSoal.Text = "Nilai per soal"
        ' 
        ' LabelNilaiPerSoalNilai
        ' 
        LabelNilaiPerSoalNilai.Anchor = CType((AnchorStyles.Top Or AnchorStyles.Right), AnchorStyles)
        LabelNilaiPerSoalNilai.BackColor = Color.Transparent
        LabelNilaiPerSoalNilai.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
        LabelNilaiPerSoalNilai.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelNilaiPerSoalNilai.Location = New Point(200, 77)
        LabelNilaiPerSoalNilai.Name = "LabelNilaiPerSoalNilai"
        LabelNilaiPerSoalNilai.Size = New Size(52, 20)
        LabelNilaiPerSoalNilai.TabIndex = 4
        LabelNilaiPerSoalNilai.Text = "20"
        LabelNilaiPerSoalNilai.TextAlign = ContentAlignment.TopRight
        ' 
        ' PanelGaris2
        ' 
        PanelGaris2.Anchor = CType(((AnchorStyles.Top Or AnchorStyles.Left) Or AnchorStyles.Right), AnchorStyles)
        PanelGaris2.BackColor = Color.FromArgb(CByte(227), CByte(227), CByte(227))
        PanelGaris2.Location = New Point(16, 108)
        PanelGaris2.Name = "PanelGaris2"
        PanelGaris2.Size = New Size(236, 1)
        PanelGaris2.TabIndex = 5
        ' 
        ' LabelKKM
        ' 
        LabelKKM.AutoSize = True
        LabelKKM.BackColor = Color.Transparent
        LabelKKM.ForeColor = Color.FromArgb(CByte(68), CByte(68), CByte(68))
        LabelKKM.Location = New Point(16, 124)
        LabelKKM.Name = "LabelKKM"
        LabelKKM.Size = New Size(35, 17)
        LabelKKM.TabIndex = 6
        LabelKKM.Text = "KKM"
        ' 
        ' LabelKKMNilai
        ' 
        LabelKKMNilai.Anchor = CType((AnchorStyles.Top Or AnchorStyles.Right), AnchorStyles)
        LabelKKMNilai.BackColor = Color.Transparent
        LabelKKMNilai.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
        LabelKKMNilai.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelKKMNilai.Location = New Point(200, 123)
        LabelKKMNilai.Name = "LabelKKMNilai"
        LabelKKMNilai.Size = New Size(52, 20)
        LabelKKMNilai.TabIndex = 7
        LabelKKMNilai.Text = "75"
        LabelKKMNilai.TextAlign = ContentAlignment.TopRight
        ' 
        ' ButtonKeluar
        ' 
        ButtonKeluar.Anchor = CType((AnchorStyles.Bottom Or AnchorStyles.Right), AnchorStyles)
        ButtonKeluar.BackColor = Color.FromArgb(CByte(253), CByte(253), CByte(253))
        ButtonKeluar.FlatAppearance.BorderColor = Color.FromArgb(CByte(189), CByte(189), CByte(189))
        ButtonKeluar.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(228), CByte(228), CByte(228))
        ButtonKeluar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(240), CByte(240), CByte(240))
        ButtonKeluar.FlatStyle = FlatStyle.Flat
        ButtonKeluar.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        ButtonKeluar.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        ButtonKeluar.Location = New Point(618, 486)
        ButtonKeluar.Name = "ButtonKeluar"
        ButtonKeluar.Size = New Size(94, 34)
        ButtonKeluar.TabIndex = 5
        ButtonKeluar.Text = "Keluar"
        ButtonKeluar.UseVisualStyleBackColor = False
        ' 
        ' ButtonMulai
        ' 
        ButtonMulai.Anchor = CType((AnchorStyles.Bottom Or AnchorStyles.Right), AnchorStyles)
        ButtonMulai.BackColor = Color.FromArgb(CByte(0), CByte(103), CByte(192))
        ButtonMulai.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonMulai.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonMulai.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(26), CByte(120), CByte(201))
        ButtonMulai.FlatStyle = FlatStyle.Flat
        ButtonMulai.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        ButtonMulai.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        ButtonMulai.Location = New Point(722, 486)
        ButtonMulai.Name = "ButtonMulai"
        ButtonMulai.Size = New Size(110, 34)
        ButtonMulai.TabIndex = 6
        ButtonMulai.Text = "Mulai Kuis"
        ButtonMulai.UseVisualStyleBackColor = False
        ' 
        ' StatusStripInfo
        ' 
        StatusStripInfo.BackColor = Color.FromArgb(CByte(237), CByte(237), CByte(237))
        StatusStripInfo.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        StatusStripInfo.Items.AddRange(New ToolStripItem() {StatusLabelPesan, StatusLabelSiswa})
        StatusStripInfo.Location = New Point(0, 534)
        StatusStripInfo.Name = "StatusStripInfo"
        StatusStripInfo.Size = New Size(860, 26)
        StatusStripInfo.SizingGrip = True
        StatusStripInfo.TabIndex = 7
        ' 
        ' StatusLabelPesan
        ' 
        StatusLabelPesan.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        StatusLabelPesan.Name = "StatusLabelPesan"
        StatusLabelPesan.Size = New Size(845, 21)
        StatusLabelPesan.Spring = True
        StatusLabelPesan.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' StatusLabelSiswa
        ' 
        StatusLabelSiswa.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        StatusLabelSiswa.Name = "StatusLabelSiswa"
        StatusLabelSiswa.Size = New Size(0, 21)
        ' 
        ' FormMenu
        ' 
        AcceptButton = ButtonMulai
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(249), CByte(249), CByte(249))
        ClientSize = New Size(860, 560)
        Controls.Add(MenuStripUtama)
        Controls.Add(LabelSapaan)
        Controls.Add(LabelKeterangan)
        Controls.Add(GroupBoxMapel)
        Controls.Add(GroupBoxInfo)
        Controls.Add(ButtonKeluar)
        Controls.Add(ButtonMulai)
        Controls.Add(StatusStripInfo)
        Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        MainMenuStrip = MenuStripUtama
        MinimumSize = New Size(740, 520)
        Name = "FormMenu"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EduQuiz - Menu Utama"
        MenuStripUtama.ResumeLayout(False)
        MenuStripUtama.PerformLayout()
        GroupBoxMapel.ResumeLayout(False)
        TableLayoutMapel.ResumeLayout(False)
        PanelMatematika.ResumeLayout(False)
        PanelMatematika.PerformLayout()
        PanelIPA.ResumeLayout(False)
        PanelIPA.PerformLayout()
        PanelInggris.ResumeLayout(False)
        PanelInggris.PerformLayout()
        GroupBoxInfo.ResumeLayout(False)
        GroupBoxInfo.PerformLayout()
        StatusStripInfo.ResumeLayout(False)
        StatusStripInfo.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents MenuStripUtama As System.Windows.Forms.MenuStrip
    Friend WithEvents MenuFile As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MenuKeluar As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MenuKuis As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MenuMulai As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MenuBantuan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MenuTentang As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LabelSapaan As System.Windows.Forms.Label
    Friend WithEvents LabelKeterangan As System.Windows.Forms.Label
    Friend WithEvents GroupBoxMapel As System.Windows.Forms.GroupBox
    Friend WithEvents TableLayoutMapel As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents PanelMatematika As KartuPanel
    Friend WithEvents RadioButtonMatematika As System.Windows.Forms.RadioButton
    Friend WithEvents LabelKetMatematika As System.Windows.Forms.Label
    Friend WithEvents PanelIPA As KartuPanel
    Friend WithEvents RadioButtonIPA As System.Windows.Forms.RadioButton
    Friend WithEvents LabelKetIPA As System.Windows.Forms.Label
    Friend WithEvents PanelInggris As KartuPanel
    Friend WithEvents RadioButtonInggris As System.Windows.Forms.RadioButton
    Friend WithEvents LabelKetInggris As System.Windows.Forms.Label
    Friend WithEvents GroupBoxInfo As System.Windows.Forms.GroupBox
    Friend WithEvents LabelJumlahSoal As System.Windows.Forms.Label
    Friend WithEvents LabelJumlahSoalNilai As System.Windows.Forms.Label
    Friend WithEvents PanelGaris1 As System.Windows.Forms.Panel
    Friend WithEvents LabelNilaiPerSoal As System.Windows.Forms.Label
    Friend WithEvents LabelNilaiPerSoalNilai As System.Windows.Forms.Label
    Friend WithEvents PanelGaris2 As System.Windows.Forms.Panel
    Friend WithEvents LabelKKM As System.Windows.Forms.Label
    Friend WithEvents LabelKKMNilai As System.Windows.Forms.Label
    Friend WithEvents ButtonKeluar As System.Windows.Forms.Button
    Friend WithEvents ButtonMulai As System.Windows.Forms.Button
    Friend WithEvents StatusStripInfo As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabelPesan As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents StatusLabelSiswa As System.Windows.Forms.ToolStripStatusLabel
End Class

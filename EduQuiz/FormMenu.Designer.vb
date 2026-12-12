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
        Me.components = New System.ComponentModel.Container()
        Me.MenuStripUtama = New System.Windows.Forms.MenuStrip()
        Me.MenuFile = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuKeluar = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuKuis = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuMulai = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuBantuan = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuTentang = New System.Windows.Forms.ToolStripMenuItem()
        Me.LabelSapaan = New System.Windows.Forms.Label()
        Me.LabelKeterangan = New System.Windows.Forms.Label()
        Me.GroupBoxMapel = New System.Windows.Forms.GroupBox()
        Me.PanelMatematika = New KartuPanel()
        Me.RadioButtonMatematika = New System.Windows.Forms.RadioButton()
        Me.LabelKetMatematika = New System.Windows.Forms.Label()
        Me.PanelIPA = New KartuPanel()
        Me.RadioButtonIPA = New System.Windows.Forms.RadioButton()
        Me.LabelKetIPA = New System.Windows.Forms.Label()
        Me.PanelInggris = New KartuPanel()
        Me.RadioButtonInggris = New System.Windows.Forms.RadioButton()
        Me.LabelKetInggris = New System.Windows.Forms.Label()
        Me.GroupBoxInfo = New System.Windows.Forms.GroupBox()
        Me.LabelJumlahSoal = New System.Windows.Forms.Label()
        Me.LabelJumlahSoalNilai = New System.Windows.Forms.Label()
        Me.PanelGaris1 = New System.Windows.Forms.Panel()
        Me.LabelNilaiPerSoal = New System.Windows.Forms.Label()
        Me.LabelNilaiPerSoalNilai = New System.Windows.Forms.Label()
        Me.PanelGaris2 = New System.Windows.Forms.Panel()
        Me.LabelKKM = New System.Windows.Forms.Label()
        Me.LabelKKMNilai = New System.Windows.Forms.Label()
        Me.ButtonKeluar = New System.Windows.Forms.Button()
        Me.ButtonMulai = New System.Windows.Forms.Button()
        Me.StatusStripInfo = New System.Windows.Forms.StatusStrip()
        Me.StatusLabelPesan = New System.Windows.Forms.ToolStripStatusLabel()
        Me.StatusLabelSiswa = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SuspendLayout()
        '
        'MenuStripUtama
        '
        Me.MenuStripUtama.Name = "MenuStripUtama"
        Me.MenuStripUtama.BackColor = System.Drawing.Color.FromArgb(249, 249, 249)
        Me.MenuStripUtama.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.MenuStripUtama.Location = New System.Drawing.Point(0, 0)
        Me.MenuStripUtama.Size = New System.Drawing.Size(570, 20)
        '
        'MenuFile
        '
        Me.MenuFile.Name = "MenuFile"
        Me.MenuFile.Text = "File"
        '
        'MenuKeluar
        '
        Me.MenuKeluar.Name = "MenuKeluar"
        Me.MenuKeluar.Text = "Keluar"
        '
        'MenuKuis
        '
        Me.MenuKuis.Name = "MenuKuis"
        Me.MenuKuis.Text = "Kuis"
        '
        'MenuMulai
        '
        Me.MenuMulai.Name = "MenuMulai"
        Me.MenuMulai.Text = "Mulai Kuis"
        '
        'MenuBantuan
        '
        Me.MenuBantuan.Name = "MenuBantuan"
        Me.MenuBantuan.Text = "Bantuan"
        '
        'MenuTentang
        '
        Me.MenuTentang.Name = "MenuTentang"
        Me.MenuTentang.Text = "Tentang EduQuiz..."
        '
        'LabelSapaan
        '
        Me.LabelSapaan.Name = "LabelSapaan"
        Me.LabelSapaan.AutoSize = True
        Me.LabelSapaan.BackColor = System.Drawing.Color.Transparent
        Me.LabelSapaan.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelSapaan.Location = New System.Drawing.Point(22, 34)
        Me.LabelSapaan.Text = "Halo, [nama]!"
        Me.LabelSapaan.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelKeterangan
        '
        Me.LabelKeterangan.Name = "LabelKeterangan"
        Me.LabelKeterangan.AutoSize = True
        Me.LabelKeterangan.BackColor = System.Drawing.Color.Transparent
        Me.LabelKeterangan.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.LabelKeterangan.Location = New System.Drawing.Point(22, 57)
        Me.LabelKeterangan.Text = "Kelas [kelas] · Pilih mata pelajaran untuk memulai latihan."
        '
        'GroupBoxMapel
        '
        Me.GroupBoxMapel.Name = "GroupBoxMapel"
        Me.GroupBoxMapel.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.GroupBoxMapel.Location = New System.Drawing.Point(22, 90)
        Me.GroupBoxMapel.Size = New System.Drawing.Size(311, 157)
        Me.GroupBoxMapel.Text = "Pilih Mata Pelajaran"
        Me.GroupBoxMapel.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'PanelMatematika
        '
        Me.PanelMatematika.Name = "PanelMatematika"
        Me.PanelMatematika.Location = New System.Drawing.Point(11, 13)
        Me.PanelMatematika.Size = New System.Drawing.Size(289, 41)
        Me.PanelMatematika.WarnaDasar = System.Drawing.Color.FromArgb(246, 246, 246)
        '
        'RadioButtonMatematika
        '
        Me.RadioButtonMatematika.Name = "RadioButtonMatematika"
        Me.RadioButtonMatematika.AutoSize = True
        Me.RadioButtonMatematika.BackColor = System.Drawing.Color.Transparent
        Me.RadioButtonMatematika.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.RadioButtonMatematika.Location = New System.Drawing.Point(12, 5)
        Me.RadioButtonMatematika.Text = "Matematika"
        Me.RadioButtonMatematika.UseVisualStyleBackColor = False
        Me.RadioButtonMatematika.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelKetMatematika
        '
        Me.LabelKetMatematika.Name = "LabelKetMatematika"
        Me.LabelKetMatematika.AutoSize = True
        Me.LabelKetMatematika.BackColor = System.Drawing.Color.Transparent
        Me.LabelKetMatematika.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.LabelKetMatematika.Location = New System.Drawing.Point(30, 22)
        Me.LabelKetMatematika.Text = "5 soal pilihan ganda"
        Me.LabelKetMatematika.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'PanelIPA
        '
        Me.PanelIPA.Name = "PanelIPA"
        Me.PanelIPA.Location = New System.Drawing.Point(11, 60)
        Me.PanelIPA.Size = New System.Drawing.Size(289, 41)
        Me.PanelIPA.WarnaDasar = System.Drawing.Color.FromArgb(246, 246, 246)
        '
        'RadioButtonIPA
        '
        Me.RadioButtonIPA.Name = "RadioButtonIPA"
        Me.RadioButtonIPA.AutoSize = True
        Me.RadioButtonIPA.BackColor = System.Drawing.Color.Transparent
        Me.RadioButtonIPA.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.RadioButtonIPA.Location = New System.Drawing.Point(12, 5)
        Me.RadioButtonIPA.Text = "IPA"
        Me.RadioButtonIPA.UseVisualStyleBackColor = False
        Me.RadioButtonIPA.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelKetIPA
        '
        Me.LabelKetIPA.Name = "LabelKetIPA"
        Me.LabelKetIPA.AutoSize = True
        Me.LabelKetIPA.BackColor = System.Drawing.Color.Transparent
        Me.LabelKetIPA.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.LabelKetIPA.Location = New System.Drawing.Point(30, 22)
        Me.LabelKetIPA.Text = "5 soal pilihan ganda"
        Me.LabelKetIPA.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'PanelInggris
        '
        Me.PanelInggris.Name = "PanelInggris"
        Me.PanelInggris.Location = New System.Drawing.Point(11, 107)
        Me.PanelInggris.Size = New System.Drawing.Size(289, 41)
        Me.PanelInggris.WarnaDasar = System.Drawing.Color.FromArgb(246, 246, 246)
        '
        'RadioButtonInggris
        '
        Me.RadioButtonInggris.Name = "RadioButtonInggris"
        Me.RadioButtonInggris.AutoSize = True
        Me.RadioButtonInggris.BackColor = System.Drawing.Color.Transparent
        Me.RadioButtonInggris.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.RadioButtonInggris.Location = New System.Drawing.Point(12, 5)
        Me.RadioButtonInggris.Text = "Bahasa Inggris"
        Me.RadioButtonInggris.UseVisualStyleBackColor = False
        Me.RadioButtonInggris.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelKetInggris
        '
        Me.LabelKetInggris.Name = "LabelKetInggris"
        Me.LabelKetInggris.AutoSize = True
        Me.LabelKetInggris.BackColor = System.Drawing.Color.Transparent
        Me.LabelKetInggris.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.LabelKetInggris.Location = New System.Drawing.Point(30, 22)
        Me.LabelKetInggris.Text = "5 soal pilihan ganda"
        Me.LabelKetInggris.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'GroupBoxInfo
        '
        Me.GroupBoxInfo.Name = "GroupBoxInfo"
        Me.GroupBoxInfo.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.GroupBoxInfo.Location = New System.Drawing.Point(345, 90)
        Me.GroupBoxInfo.Size = New System.Drawing.Size(203, 157)
        Me.GroupBoxInfo.Text = "Info Kuis"
        Me.GroupBoxInfo.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelJumlahSoal
        '
        Me.LabelJumlahSoal.Name = "LabelJumlahSoal"
        Me.LabelJumlahSoal.AutoSize = True
        Me.LabelJumlahSoal.BackColor = System.Drawing.Color.Transparent
        Me.LabelJumlahSoal.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68)
        Me.LabelJumlahSoal.Location = New System.Drawing.Point(11, 12)
        Me.LabelJumlahSoal.Text = "Jumlah soal"
        '
        'LabelJumlahSoalNilai
        '
        Me.LabelJumlahSoalNilai.Name = "LabelJumlahSoalNilai"
        Me.LabelJumlahSoalNilai.AutoSize = False
        Me.LabelJumlahSoalNilai.BackColor = System.Drawing.Color.Transparent
        Me.LabelJumlahSoalNilai.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelJumlahSoalNilai.Location = New System.Drawing.Point(152, 12)
        Me.LabelJumlahSoalNilai.Text = "5"
        Me.LabelJumlahSoalNilai.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelJumlahSoalNilai.Size = New System.Drawing.Size(40, 15)
        Me.LabelJumlahSoalNilai.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'PanelGaris1
        '
        Me.PanelGaris1.Name = "PanelGaris1"
        Me.PanelGaris1.BackColor = System.Drawing.Color.FromArgb(227, 227, 227)
        Me.PanelGaris1.Location = New System.Drawing.Point(11, 32)
        Me.PanelGaris1.Size = New System.Drawing.Size(181, 1)
        '
        'LabelNilaiPerSoal
        '
        Me.LabelNilaiPerSoal.Name = "LabelNilaiPerSoal"
        Me.LabelNilaiPerSoal.AutoSize = True
        Me.LabelNilaiPerSoal.BackColor = System.Drawing.Color.Transparent
        Me.LabelNilaiPerSoal.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68)
        Me.LabelNilaiPerSoal.Location = New System.Drawing.Point(11, 38)
        Me.LabelNilaiPerSoal.Text = "Nilai per soal"
        '
        'LabelNilaiPerSoalNilai
        '
        Me.LabelNilaiPerSoalNilai.Name = "LabelNilaiPerSoalNilai"
        Me.LabelNilaiPerSoalNilai.AutoSize = False
        Me.LabelNilaiPerSoalNilai.BackColor = System.Drawing.Color.Transparent
        Me.LabelNilaiPerSoalNilai.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelNilaiPerSoalNilai.Location = New System.Drawing.Point(152, 38)
        Me.LabelNilaiPerSoalNilai.Text = "20"
        Me.LabelNilaiPerSoalNilai.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelNilaiPerSoalNilai.Size = New System.Drawing.Size(40, 15)
        Me.LabelNilaiPerSoalNilai.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'PanelGaris2
        '
        Me.PanelGaris2.Name = "PanelGaris2"
        Me.PanelGaris2.BackColor = System.Drawing.Color.FromArgb(227, 227, 227)
        Me.PanelGaris2.Location = New System.Drawing.Point(11, 58)
        Me.PanelGaris2.Size = New System.Drawing.Size(181, 1)
        '
        'LabelKKM
        '
        Me.LabelKKM.Name = "LabelKKM"
        Me.LabelKKM.AutoSize = True
        Me.LabelKKM.BackColor = System.Drawing.Color.Transparent
        Me.LabelKKM.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68)
        Me.LabelKKM.Location = New System.Drawing.Point(11, 64)
        Me.LabelKKM.Text = "KKM"
        '
        'LabelKKMNilai
        '
        Me.LabelKKMNilai.Name = "LabelKKMNilai"
        Me.LabelKKMNilai.AutoSize = False
        Me.LabelKKMNilai.BackColor = System.Drawing.Color.Transparent
        Me.LabelKKMNilai.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelKKMNilai.Location = New System.Drawing.Point(152, 64)
        Me.LabelKKMNilai.Text = "75"
        Me.LabelKKMNilai.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelKKMNilai.Size = New System.Drawing.Size(40, 15)
        Me.LabelKKMNilai.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'ButtonKeluar
        '
        Me.ButtonKeluar.Name = "ButtonKeluar"
        Me.ButtonKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonKeluar.Location = New System.Drawing.Point(395, 322)
        Me.ButtonKeluar.Size = New System.Drawing.Size(62, 23)
        Me.ButtonKeluar.Text = "Keluar"
        Me.ButtonKeluar.UseVisualStyleBackColor = False
        Me.ButtonKeluar.Cursor = System.Windows.Forms.Cursors.Default
        Me.ButtonKeluar.BackColor = System.Drawing.Color.FromArgb(253, 253, 253)
        Me.ButtonKeluar.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.ButtonKeluar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(189, 189, 189)
        Me.ButtonKeluar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 240, 240)
        Me.ButtonKeluar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(228, 228, 228)
        '
        'ButtonMulai
        '
        Me.ButtonMulai.Name = "ButtonMulai"
        Me.ButtonMulai.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonMulai.Location = New System.Drawing.Point(462, 322)
        Me.ButtonMulai.Size = New System.Drawing.Size(86, 23)
        Me.ButtonMulai.Text = "Mulai Kuis"
        Me.ButtonMulai.UseVisualStyleBackColor = False
        Me.ButtonMulai.Cursor = System.Windows.Forms.Cursors.Default
        Me.ButtonMulai.BackColor = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.ButtonMulai.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.ButtonMulai.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.ButtonMulai.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 90, 158)
        Me.ButtonMulai.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(26, 120, 201)
        Me.ButtonMulai.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 90, 158)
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
        'StatusLabelPesan
        '
        Me.StatusLabelPesan.Name = "StatusLabelPesan"
        Me.StatusLabelPesan.Spring = True
        Me.StatusLabelPesan.Text = ""
        Me.StatusLabelPesan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.StatusLabelPesan.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51)
        '
        'StatusLabelSiswa
        '
        Me.StatusLabelSiswa.Name = "StatusLabelSiswa"
        Me.StatusLabelSiswa.Text = ""
        Me.StatusLabelSiswa.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51)
        '
        'FormMenu
        '
        Me.Name = "FormMenu"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(249, 249, 249)
        Me.ClientSize = New System.Drawing.Size(570, 380)
        Me.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EduQuiz - Menu Utama"
        Me.MaximizeBox = False
        Me.AcceptButton = Me.ButtonMulai
        Me.MainMenuStrip = Me.MenuStripUtama
        Me.Controls.Add(Me.MenuStripUtama)
        Me.MenuStripUtama.Items.Add(Me.MenuFile)
        Me.MenuFile.DropDownItems.Add(Me.MenuKeluar)
        Me.MenuStripUtama.Items.Add(Me.MenuKuis)
        Me.MenuKuis.DropDownItems.Add(Me.MenuMulai)
        Me.MenuStripUtama.Items.Add(Me.MenuBantuan)
        Me.MenuBantuan.DropDownItems.Add(Me.MenuTentang)
        Me.Controls.Add(Me.LabelSapaan)
        Me.Controls.Add(Me.LabelKeterangan)
        Me.Controls.Add(Me.GroupBoxMapel)
        Me.GroupBoxMapel.Controls.Add(Me.PanelMatematika)
        Me.PanelMatematika.Controls.Add(Me.RadioButtonMatematika)
        Me.PanelMatematika.Controls.Add(Me.LabelKetMatematika)
        Me.GroupBoxMapel.Controls.Add(Me.PanelIPA)
        Me.PanelIPA.Controls.Add(Me.RadioButtonIPA)
        Me.PanelIPA.Controls.Add(Me.LabelKetIPA)
        Me.GroupBoxMapel.Controls.Add(Me.PanelInggris)
        Me.PanelInggris.Controls.Add(Me.RadioButtonInggris)
        Me.PanelInggris.Controls.Add(Me.LabelKetInggris)
        Me.Controls.Add(Me.GroupBoxInfo)
        Me.GroupBoxInfo.Controls.Add(Me.LabelJumlahSoal)
        Me.GroupBoxInfo.Controls.Add(Me.LabelJumlahSoalNilai)
        Me.GroupBoxInfo.Controls.Add(Me.PanelGaris1)
        Me.GroupBoxInfo.Controls.Add(Me.LabelNilaiPerSoal)
        Me.GroupBoxInfo.Controls.Add(Me.LabelNilaiPerSoalNilai)
        Me.GroupBoxInfo.Controls.Add(Me.PanelGaris2)
        Me.GroupBoxInfo.Controls.Add(Me.LabelKKM)
        Me.GroupBoxInfo.Controls.Add(Me.LabelKKMNilai)
        Me.Controls.Add(Me.ButtonKeluar)
        Me.Controls.Add(Me.ButtonMulai)
        Me.Controls.Add(Me.StatusStripInfo)
        Me.StatusStripInfo.Items.Add(Me.StatusLabelPesan)
        Me.StatusStripInfo.Items.Add(Me.StatusLabelSiswa)
        Me.ResumeLayout(False)
        Me.PerformLayout()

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

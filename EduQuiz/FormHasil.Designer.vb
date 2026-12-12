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
        Me.components = New System.ComponentModel.Container()
        Me.TabControlHasil = New System.Windows.Forms.TabControl()
        Me.TabPageSkor = New System.Windows.Forms.TabPage()
        Me.TabPageRekap = New System.Windows.Forms.TabPage()
        Me.LabelNilaiCaption = New System.Windows.Forms.Label()
        Me.LabelNilai = New System.Windows.Forms.Label()
        Me.LabelGrade = New System.Windows.Forms.Label()
        Me.LabelStatus = New System.Windows.Forms.Label()
        Me.LabelKKM = New System.Windows.Forms.Label()
        Me.PanelGarisTegak = New System.Windows.Forms.Panel()
        Me.LabelCapNama = New System.Windows.Forms.Label()
        Me.LabelIsiNama = New System.Windows.Forms.Label()
        Me.PanelGarisDetail1 = New System.Windows.Forms.Panel()
        Me.LabelCapKelas = New System.Windows.Forms.Label()
        Me.LabelIsiKelas = New System.Windows.Forms.Label()
        Me.PanelGarisDetail2 = New System.Windows.Forms.Panel()
        Me.LabelCapMapel = New System.Windows.Forms.Label()
        Me.LabelIsiMapel = New System.Windows.Forms.Label()
        Me.PanelGarisDetail3 = New System.Windows.Forms.Panel()
        Me.LabelCapBenar = New System.Windows.Forms.Label()
        Me.LabelIsiBenar = New System.Windows.Forms.Label()
        Me.PanelGarisDetail4 = New System.Windows.Forms.Panel()
        Me.LabelCapSalah = New System.Windows.Forms.Label()
        Me.LabelIsiSalah = New System.Windows.Forms.Label()
        Me.PanelGarisDetail5 = New System.Windows.Forms.Panel()
        Me.LabelCapPersen = New System.Windows.Forms.Label()
        Me.LabelIsiPersen = New System.Windows.Forms.Label()
        Me.ListBoxRekap = New System.Windows.Forms.ListBox()
        Me.ButtonKembali = New System.Windows.Forms.Button()
        Me.ButtonUlangi = New System.Windows.Forms.Button()
        Me.StatusStripInfo = New System.Windows.Forms.StatusStrip()
        Me.StatusLabelPesan = New System.Windows.Forms.ToolStripStatusLabel()
        Me.StatusLabelSiswa = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SuspendLayout()
        '
        'TabControlHasil
        '
        Me.TabControlHasil.Name = "TabControlHasil"
        Me.TabControlHasil.Location = New System.Drawing.Point(22, 15)
        Me.TabControlHasil.Size = New System.Drawing.Size(526, 200)
        Me.TabControlHasil.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'TabPageSkor
        '
        Me.TabPageSkor.Name = "TabPageSkor"
        Me.TabPageSkor.Text = "Skor"
        Me.TabPageSkor.BackColor = System.Drawing.Color.FromArgb(253, 253, 253)
        Me.TabPageSkor.Padding = New System.Windows.Forms.Padding(3)
        '
        'TabPageRekap
        '
        Me.TabPageRekap.Name = "TabPageRekap"
        Me.TabPageRekap.Text = "Rekap Jawaban"
        Me.TabPageRekap.BackColor = System.Drawing.Color.FromArgb(253, 253, 253)
        Me.TabPageRekap.Padding = New System.Windows.Forms.Padding(3)
        '
        'LabelNilaiCaption
        '
        Me.LabelNilaiCaption.Name = "LabelNilaiCaption"
        Me.LabelNilaiCaption.AutoSize = True
        Me.LabelNilaiCaption.BackColor = System.Drawing.Color.Transparent
        Me.LabelNilaiCaption.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.LabelNilaiCaption.Location = New System.Drawing.Point(20, 14)
        Me.LabelNilaiCaption.Text = "Nilai Akhir"
        '
        'LabelNilai
        '
        Me.LabelNilai.Name = "LabelNilai"
        Me.LabelNilai.AutoSize = True
        Me.LabelNilai.BackColor = System.Drawing.Color.Transparent
        Me.LabelNilai.ForeColor = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.LabelNilai.Location = New System.Drawing.Point(18, 27)
        Me.LabelNilai.Text = "0"
        Me.LabelNilai.Font = New System.Drawing.Font("Segoe UI", 64!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelGrade
        '
        Me.LabelGrade.Name = "LabelGrade"
        Me.LabelGrade.AutoSize = False
        Me.LabelGrade.BackColor = System.Drawing.Color.FromArgb(220, 235, 250)
        Me.LabelGrade.ForeColor = System.Drawing.Color.FromArgb(10, 79, 150)
        Me.LabelGrade.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelGrade.Location = New System.Drawing.Point(20, 101)
        Me.LabelGrade.Size = New System.Drawing.Size(55, 17)
        Me.LabelGrade.Text = "Grade -"
        Me.LabelGrade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LabelStatus
        '
        Me.LabelStatus.Name = "LabelStatus"
        Me.LabelStatus.AutoSize = False
        Me.LabelStatus.BackColor = System.Drawing.Color.FromArgb(223, 243, 223)
        Me.LabelStatus.ForeColor = System.Drawing.Color.FromArgb(11, 106, 11)
        Me.LabelStatus.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelStatus.Location = New System.Drawing.Point(81, 101)
        Me.LabelStatus.Size = New System.Drawing.Size(49, 17)
        Me.LabelStatus.Text = "LULUS"
        Me.LabelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LabelKKM
        '
        Me.LabelKKM.Name = "LabelKKM"
        Me.LabelKKM.AutoSize = True
        Me.LabelKKM.BackColor = System.Drawing.Color.Transparent
        Me.LabelKKM.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.LabelKKM.Location = New System.Drawing.Point(20, 124)
        Me.LabelKKM.Text = "KKM: 75"
        Me.LabelKKM.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        '
        'PanelGarisTegak
        '
        Me.PanelGarisTegak.Name = "PanelGarisTegak"
        Me.PanelGarisTegak.BackColor = System.Drawing.Color.FromArgb(227, 227, 227)
        Me.PanelGarisTegak.Location = New System.Drawing.Point(202, 16)
        Me.PanelGarisTegak.Size = New System.Drawing.Size(1, 140)
        '
        'LabelCapNama
        '
        Me.LabelCapNama.Name = "LabelCapNama"
        Me.LabelCapNama.AutoSize = True
        Me.LabelCapNama.BackColor = System.Drawing.Color.Transparent
        Me.LabelCapNama.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68)
        Me.LabelCapNama.Location = New System.Drawing.Point(223, 21)
        Me.LabelCapNama.Text = "Nama"
        '
        'LabelIsiNama
        '
        Me.LabelIsiNama.Name = "LabelIsiNama"
        Me.LabelIsiNama.AutoSize = False
        Me.LabelIsiNama.BackColor = System.Drawing.Color.Transparent
        Me.LabelIsiNama.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelIsiNama.Location = New System.Drawing.Point(352, 21)
        Me.LabelIsiNama.Text = "-"
        Me.LabelIsiNama.Size = New System.Drawing.Size(150, 15)
        Me.LabelIsiNama.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'PanelGarisDetail1
        '
        Me.PanelGarisDetail1.Name = "PanelGarisDetail1"
        Me.PanelGarisDetail1.BackColor = System.Drawing.Color.FromArgb(227, 227, 227)
        Me.PanelGarisDetail1.Location = New System.Drawing.Point(223, 39)
        Me.PanelGarisDetail1.Size = New System.Drawing.Size(279, 1)
        '
        'LabelCapKelas
        '
        Me.LabelCapKelas.Name = "LabelCapKelas"
        Me.LabelCapKelas.AutoSize = True
        Me.LabelCapKelas.BackColor = System.Drawing.Color.Transparent
        Me.LabelCapKelas.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68)
        Me.LabelCapKelas.Location = New System.Drawing.Point(223, 44)
        Me.LabelCapKelas.Text = "Kelas"
        '
        'LabelIsiKelas
        '
        Me.LabelIsiKelas.Name = "LabelIsiKelas"
        Me.LabelIsiKelas.AutoSize = False
        Me.LabelIsiKelas.BackColor = System.Drawing.Color.Transparent
        Me.LabelIsiKelas.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelIsiKelas.Location = New System.Drawing.Point(352, 44)
        Me.LabelIsiKelas.Text = "-"
        Me.LabelIsiKelas.Size = New System.Drawing.Size(150, 15)
        Me.LabelIsiKelas.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'PanelGarisDetail2
        '
        Me.PanelGarisDetail2.Name = "PanelGarisDetail2"
        Me.PanelGarisDetail2.BackColor = System.Drawing.Color.FromArgb(227, 227, 227)
        Me.PanelGarisDetail2.Location = New System.Drawing.Point(223, 63)
        Me.PanelGarisDetail2.Size = New System.Drawing.Size(279, 1)
        '
        'LabelCapMapel
        '
        Me.LabelCapMapel.Name = "LabelCapMapel"
        Me.LabelCapMapel.AutoSize = True
        Me.LabelCapMapel.BackColor = System.Drawing.Color.Transparent
        Me.LabelCapMapel.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68)
        Me.LabelCapMapel.Location = New System.Drawing.Point(223, 67)
        Me.LabelCapMapel.Text = "Mata pelajaran"
        '
        'LabelIsiMapel
        '
        Me.LabelIsiMapel.Name = "LabelIsiMapel"
        Me.LabelIsiMapel.AutoSize = False
        Me.LabelIsiMapel.BackColor = System.Drawing.Color.Transparent
        Me.LabelIsiMapel.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelIsiMapel.Location = New System.Drawing.Point(352, 67)
        Me.LabelIsiMapel.Text = "-"
        Me.LabelIsiMapel.Size = New System.Drawing.Size(150, 15)
        Me.LabelIsiMapel.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'PanelGarisDetail3
        '
        Me.PanelGarisDetail3.Name = "PanelGarisDetail3"
        Me.PanelGarisDetail3.BackColor = System.Drawing.Color.FromArgb(227, 227, 227)
        Me.PanelGarisDetail3.Location = New System.Drawing.Point(223, 86)
        Me.PanelGarisDetail3.Size = New System.Drawing.Size(279, 1)
        '
        'LabelCapBenar
        '
        Me.LabelCapBenar.Name = "LabelCapBenar"
        Me.LabelCapBenar.AutoSize = True
        Me.LabelCapBenar.BackColor = System.Drawing.Color.Transparent
        Me.LabelCapBenar.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68)
        Me.LabelCapBenar.Location = New System.Drawing.Point(223, 91)
        Me.LabelCapBenar.Text = "Jawaban benar"
        '
        'LabelIsiBenar
        '
        Me.LabelIsiBenar.Name = "LabelIsiBenar"
        Me.LabelIsiBenar.AutoSize = False
        Me.LabelIsiBenar.BackColor = System.Drawing.Color.Transparent
        Me.LabelIsiBenar.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelIsiBenar.Location = New System.Drawing.Point(352, 91)
        Me.LabelIsiBenar.Text = "-"
        Me.LabelIsiBenar.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelIsiBenar.Size = New System.Drawing.Size(150, 15)
        Me.LabelIsiBenar.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'PanelGarisDetail4
        '
        Me.PanelGarisDetail4.Name = "PanelGarisDetail4"
        Me.PanelGarisDetail4.BackColor = System.Drawing.Color.FromArgb(227, 227, 227)
        Me.PanelGarisDetail4.Location = New System.Drawing.Point(223, 110)
        Me.PanelGarisDetail4.Size = New System.Drawing.Size(279, 1)
        '
        'LabelCapSalah
        '
        Me.LabelCapSalah.Name = "LabelCapSalah"
        Me.LabelCapSalah.AutoSize = True
        Me.LabelCapSalah.BackColor = System.Drawing.Color.Transparent
        Me.LabelCapSalah.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68)
        Me.LabelCapSalah.Location = New System.Drawing.Point(223, 114)
        Me.LabelCapSalah.Text = "Jawaban salah"
        '
        'LabelIsiSalah
        '
        Me.LabelIsiSalah.Name = "LabelIsiSalah"
        Me.LabelIsiSalah.AutoSize = False
        Me.LabelIsiSalah.BackColor = System.Drawing.Color.Transparent
        Me.LabelIsiSalah.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelIsiSalah.Location = New System.Drawing.Point(352, 114)
        Me.LabelIsiSalah.Text = "-"
        Me.LabelIsiSalah.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelIsiSalah.Size = New System.Drawing.Size(150, 15)
        Me.LabelIsiSalah.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'PanelGarisDetail5
        '
        Me.PanelGarisDetail5.Name = "PanelGarisDetail5"
        Me.PanelGarisDetail5.BackColor = System.Drawing.Color.FromArgb(227, 227, 227)
        Me.PanelGarisDetail5.Location = New System.Drawing.Point(223, 133)
        Me.PanelGarisDetail5.Size = New System.Drawing.Size(279, 1)
        '
        'LabelCapPersen
        '
        Me.LabelCapPersen.Name = "LabelCapPersen"
        Me.LabelCapPersen.AutoSize = True
        Me.LabelCapPersen.BackColor = System.Drawing.Color.Transparent
        Me.LabelCapPersen.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68)
        Me.LabelCapPersen.Location = New System.Drawing.Point(223, 137)
        Me.LabelCapPersen.Text = "Persentase benar"
        '
        'LabelIsiPersen
        '
        Me.LabelIsiPersen.Name = "LabelIsiPersen"
        Me.LabelIsiPersen.AutoSize = False
        Me.LabelIsiPersen.BackColor = System.Drawing.Color.Transparent
        Me.LabelIsiPersen.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelIsiPersen.Location = New System.Drawing.Point(352, 137)
        Me.LabelIsiPersen.Text = "-"
        Me.LabelIsiPersen.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.LabelIsiPersen.Size = New System.Drawing.Size(150, 15)
        Me.LabelIsiPersen.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'ListBoxRekap
        '
        Me.ListBoxRekap.Name = "ListBoxRekap"
        Me.ListBoxRekap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ListBoxRekap.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.ListBoxRekap.FormattingEnabled = True
        Me.ListBoxRekap.ItemHeight = 17
        Me.ListBoxRekap.Location = New System.Drawing.Point(8, 8)
        Me.ListBoxRekap.Size = New System.Drawing.Size(494, 148)
        Me.ListBoxRekap.IntegralHeight = False
        '
        'ButtonKembali
        '
        Me.ButtonKembali.Name = "ButtonKembali"
        Me.ButtonKembali.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonKembali.Location = New System.Drawing.Point(342, 322)
        Me.ButtonKembali.Size = New System.Drawing.Size(110, 23)
        Me.ButtonKembali.Text = "Kembali ke Menu"
        Me.ButtonKembali.UseVisualStyleBackColor = False
        Me.ButtonKembali.Cursor = System.Windows.Forms.Cursors.Default
        Me.ButtonKembali.BackColor = System.Drawing.Color.FromArgb(253, 253, 253)
        Me.ButtonKembali.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.ButtonKembali.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(189, 189, 189)
        Me.ButtonKembali.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 240, 240)
        Me.ButtonKembali.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(228, 228, 228)
        '
        'ButtonUlangi
        '
        Me.ButtonUlangi.Name = "ButtonUlangi"
        Me.ButtonUlangi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonUlangi.Location = New System.Drawing.Point(458, 322)
        Me.ButtonUlangi.Size = New System.Drawing.Size(90, 23)
        Me.ButtonUlangi.Text = "Ulangi Kuis"
        Me.ButtonUlangi.UseVisualStyleBackColor = False
        Me.ButtonUlangi.Cursor = System.Windows.Forms.Cursors.Default
        Me.ButtonUlangi.BackColor = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.ButtonUlangi.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.ButtonUlangi.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.ButtonUlangi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 90, 158)
        Me.ButtonUlangi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(26, 120, 201)
        Me.ButtonUlangi.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 90, 158)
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
        'FormHasil
        '
        Me.Name = "FormHasil"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(249, 249, 249)
        Me.ClientSize = New System.Drawing.Size(570, 380)
        Me.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EduQuiz - Hasil Kuis"
        Me.MaximizeBox = False
        Me.Controls.Add(Me.TabControlHasil)
        Me.TabControlHasil.TabPages.Add(Me.TabPageSkor)
        Me.TabControlHasil.TabPages.Add(Me.TabPageRekap)
        Me.TabPageSkor.Controls.Add(Me.LabelNilaiCaption)
        Me.TabPageSkor.Controls.Add(Me.LabelNilai)
        Me.TabPageSkor.Controls.Add(Me.LabelGrade)
        Me.TabPageSkor.Controls.Add(Me.LabelStatus)
        Me.TabPageSkor.Controls.Add(Me.LabelKKM)
        Me.TabPageSkor.Controls.Add(Me.PanelGarisTegak)
        Me.TabPageSkor.Controls.Add(Me.LabelCapNama)
        Me.TabPageSkor.Controls.Add(Me.LabelIsiNama)
        Me.TabPageSkor.Controls.Add(Me.PanelGarisDetail1)
        Me.TabPageSkor.Controls.Add(Me.LabelCapKelas)
        Me.TabPageSkor.Controls.Add(Me.LabelIsiKelas)
        Me.TabPageSkor.Controls.Add(Me.PanelGarisDetail2)
        Me.TabPageSkor.Controls.Add(Me.LabelCapMapel)
        Me.TabPageSkor.Controls.Add(Me.LabelIsiMapel)
        Me.TabPageSkor.Controls.Add(Me.PanelGarisDetail3)
        Me.TabPageSkor.Controls.Add(Me.LabelCapBenar)
        Me.TabPageSkor.Controls.Add(Me.LabelIsiBenar)
        Me.TabPageSkor.Controls.Add(Me.PanelGarisDetail4)
        Me.TabPageSkor.Controls.Add(Me.LabelCapSalah)
        Me.TabPageSkor.Controls.Add(Me.LabelIsiSalah)
        Me.TabPageSkor.Controls.Add(Me.PanelGarisDetail5)
        Me.TabPageSkor.Controls.Add(Me.LabelCapPersen)
        Me.TabPageSkor.Controls.Add(Me.LabelIsiPersen)
        Me.TabPageRekap.Controls.Add(Me.ListBoxRekap)
        Me.Controls.Add(Me.ButtonKembali)
        Me.Controls.Add(Me.ButtonUlangi)
        Me.Controls.Add(Me.StatusStripInfo)
        Me.StatusStripInfo.Items.Add(Me.StatusLabelPesan)
        Me.StatusStripInfo.Items.Add(Me.StatusLabelSiswa)
        Me.ResumeLayout(False)
        Me.PerformLayout()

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

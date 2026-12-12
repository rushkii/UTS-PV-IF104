<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogin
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
        Me.LabelNama = New System.Windows.Forms.Label()
        Me.TextBoxNama = New System.Windows.Forms.TextBox()
        Me.LabelKelas = New System.Windows.Forms.Label()
        Me.ComboBoxKelas = New System.Windows.Forms.ComboBox()
        Me.LabelCatatan = New System.Windows.Forms.Label()
        Me.ButtonKeluar = New System.Windows.Forms.Button()
        Me.ButtonMasuk = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'PictureBoxLogo
        '
        Me.PictureBoxLogo.Name = "PictureBoxLogo"
        Me.PictureBoxLogo.BackColor = System.Drawing.Color.Transparent
        Me.PictureBoxLogo.Location = New System.Drawing.Point(25, 21)
        Me.PictureBoxLogo.Size = New System.Drawing.Size(33, 33)
        '
        'LabelJudul
        '
        Me.LabelJudul.Name = "LabelJudul"
        Me.LabelJudul.AutoSize = True
        Me.LabelJudul.BackColor = System.Drawing.Color.Transparent
        Me.LabelJudul.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelJudul.Location = New System.Drawing.Point(69, 18)
        Me.LabelJudul.Text = "Selamat datang di EduQuiz"
        Me.LabelJudul.Font = New System.Drawing.Font("Segoe UI", 17!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        '
        'LabelSubjudul
        '
        Me.LabelSubjudul.Name = "LabelSubjudul"
        Me.LabelSubjudul.AutoSize = True
        Me.LabelSubjudul.BackColor = System.Drawing.Color.Transparent
        Me.LabelSubjudul.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.LabelSubjudul.Location = New System.Drawing.Point(69, 42)
        Me.LabelSubjudul.Text = "Isi identitas kamu untuk memulai latihan."
        '
        'LabelNama
        '
        Me.LabelNama.Name = "LabelNama"
        Me.LabelNama.AutoSize = True
        Me.LabelNama.BackColor = System.Drawing.Color.Transparent
        Me.LabelNama.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelNama.Location = New System.Drawing.Point(25, 67)
        Me.LabelNama.Text = "Nama lengkap"
        '
        'TextBoxNama
        '
        Me.TextBoxNama.Name = "TextBoxNama"
        Me.TextBoxNama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TextBoxNama.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.TextBoxNama.Location = New System.Drawing.Point(25, 86)
        Me.TextBoxNama.Size = New System.Drawing.Size(340, 22)
        Me.TextBoxNama.BackColor = System.Drawing.Color.FromArgb(252, 252, 252)
        '
        'LabelKelas
        '
        Me.LabelKelas.Name = "LabelKelas"
        Me.LabelKelas.AutoSize = True
        Me.LabelKelas.BackColor = System.Drawing.Color.Transparent
        Me.LabelKelas.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.LabelKelas.Location = New System.Drawing.Point(25, 120)
        Me.LabelKelas.Text = "Kelas"
        '
        'ComboBoxKelas
        '
        Me.ComboBoxKelas.Name = "ComboBoxKelas"
        Me.ComboBoxKelas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxKelas.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.ComboBoxKelas.FormattingEnabled = True
        Me.ComboBoxKelas.Location = New System.Drawing.Point(25, 139)
        Me.ComboBoxKelas.Size = New System.Drawing.Size(340, 23)
        Me.ComboBoxKelas.Items.AddRange(New Object() {"XI IPA 1", "XI IPA 2", "XI IPS 1", "XI IPS 2"})
        '
        'LabelCatatan
        '
        Me.LabelCatatan.Name = "LabelCatatan"
        Me.LabelCatatan.AutoSize = True
        Me.LabelCatatan.BackColor = System.Drawing.Color.Transparent
        Me.LabelCatatan.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.LabelCatatan.Location = New System.Drawing.Point(25, 221)
        Me.LabelCatatan.Text = "Data hanya tersimpan selama aplikasi berjalan."
        '
        'ButtonKeluar
        '
        Me.ButtonKeluar.Name = "ButtonKeluar"
        Me.ButtonKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonKeluar.Location = New System.Drawing.Point(230, 248)
        Me.ButtonKeluar.Size = New System.Drawing.Size(60, 23)
        Me.ButtonKeluar.Text = "Keluar"
        Me.ButtonKeluar.UseVisualStyleBackColor = False
        Me.ButtonKeluar.Cursor = System.Windows.Forms.Cursors.Default
        Me.ButtonKeluar.BackColor = System.Drawing.Color.FromArgb(253, 253, 253)
        Me.ButtonKeluar.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.ButtonKeluar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(189, 189, 189)
        Me.ButtonKeluar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 240, 240)
        Me.ButtonKeluar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(228, 228, 228)
        '
        'ButtonMasuk
        '
        Me.ButtonMasuk.Name = "ButtonMasuk"
        Me.ButtonMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonMasuk.Location = New System.Drawing.Point(296, 248)
        Me.ButtonMasuk.Size = New System.Drawing.Size(69, 23)
        Me.ButtonMasuk.Text = "Masuk"
        Me.ButtonMasuk.UseVisualStyleBackColor = False
        Me.ButtonMasuk.Cursor = System.Windows.Forms.Cursors.Default
        Me.ButtonMasuk.BackColor = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.ButtonMasuk.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.ButtonMasuk.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.ButtonMasuk.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 90, 158)
        Me.ButtonMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(26, 120, 201)
        Me.ButtonMasuk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 90, 158)
        '
        'FormLogin
        '
        Me.Name = "FormLogin"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(249, 249, 249)
        Me.ClientSize = New System.Drawing.Size(390, 290)
        Me.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EduQuiz - Masuk"
        Me.MaximizeBox = False
        Me.AcceptButton = Me.ButtonMasuk
        Me.Controls.Add(Me.PictureBoxLogo)
        Me.Controls.Add(Me.LabelJudul)
        Me.Controls.Add(Me.LabelSubjudul)
        Me.Controls.Add(Me.LabelNama)
        Me.Controls.Add(Me.TextBoxNama)
        Me.Controls.Add(Me.LabelKelas)
        Me.Controls.Add(Me.ComboBoxKelas)
        Me.Controls.Add(Me.LabelCatatan)
        Me.Controls.Add(Me.ButtonKeluar)
        Me.Controls.Add(Me.ButtonMasuk)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PictureBoxLogo As System.Windows.Forms.PictureBox
    Friend WithEvents LabelJudul As System.Windows.Forms.Label
    Friend WithEvents LabelSubjudul As System.Windows.Forms.Label
    Friend WithEvents LabelNama As System.Windows.Forms.Label
    Friend WithEvents TextBoxNama As System.Windows.Forms.TextBox
    Friend WithEvents LabelKelas As System.Windows.Forms.Label
    Friend WithEvents ComboBoxKelas As System.Windows.Forms.ComboBox
    Friend WithEvents LabelCatatan As System.Windows.Forms.Label
    Friend WithEvents ButtonKeluar As System.Windows.Forms.Button
    Friend WithEvents ButtonMasuk As System.Windows.Forms.Button
End Class

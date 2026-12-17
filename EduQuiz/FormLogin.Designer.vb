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
        PanelKartuLogin = New KartuPanel()
        PictureBoxLogo = New PictureBox()
        LabelJudul = New Label()
        LabelSubjudul = New Label()
        LabelNama = New Label()
        TextBoxNama = New TextBox()
        LabelKelas = New Label()
        ComboBoxKelas = New ComboBox()
        LabelCatatan = New Label()
        ButtonKeluar = New Button()
        ButtonMasuk = New Button()
        PanelKartuLogin.SuspendLayout()
        CType(PictureBoxLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PanelKartuLogin
        ' 
        PanelKartuLogin.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        PanelKartuLogin.Controls.Add(PictureBoxLogo)
        PanelKartuLogin.Controls.Add(LabelJudul)
        PanelKartuLogin.Controls.Add(LabelSubjudul)
        PanelKartuLogin.Controls.Add(LabelNama)
        PanelKartuLogin.Controls.Add(TextBoxNama)
        PanelKartuLogin.Controls.Add(LabelKelas)
        PanelKartuLogin.Controls.Add(ComboBoxKelas)
        PanelKartuLogin.Controls.Add(LabelCatatan)
        PanelKartuLogin.Controls.Add(ButtonKeluar)
        PanelKartuLogin.Controls.Add(ButtonMasuk)
        PanelKartuLogin.Location = New Point(200, 100)
        PanelKartuLogin.Name = "PanelKartuLogin"
        PanelKartuLogin.Size = New Size(460, 360)
        PanelKartuLogin.TabIndex = 0
        PanelKartuLogin.Terpilih = False
        PanelKartuLogin.WarnaDasar = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        ' 
        ' PictureBoxLogo
        ' 
        PictureBoxLogo.BackColor = Color.Transparent
        PictureBoxLogo.Location = New Point(32, 28)
        PictureBoxLogo.Name = "PictureBoxLogo"
        PictureBoxLogo.Size = New Size(42, 42)
        PictureBoxLogo.TabIndex = 0
        PictureBoxLogo.TabStop = False
        ' 
        ' LabelJudul
        ' 
        LabelJudul.AutoSize = True
        LabelJudul.BackColor = Color.Transparent
        LabelJudul.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point)
        LabelJudul.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelJudul.Location = New Point(86, 26)
        LabelJudul.Name = "LabelJudul"
        LabelJudul.Size = New Size(256, 25)
        LabelJudul.TabIndex = 1
        LabelJudul.Text = "Selamat datang di EduQuiz"
        ' 
        ' LabelSubjudul
        ' 
        LabelSubjudul.AutoSize = True
        LabelSubjudul.BackColor = Color.Transparent
        LabelSubjudul.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        LabelSubjudul.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelSubjudul.Location = New Point(88, 53)
        LabelSubjudul.Name = "LabelSubjudul"
        LabelSubjudul.Size = New Size(243, 17)
        LabelSubjudul.TabIndex = 2
        LabelSubjudul.Text = "Isi identitas kamu untuk memulai latihan."
        ' 
        ' LabelNama
        ' 
        LabelNama.AutoSize = True
        LabelNama.BackColor = Color.Transparent
        LabelNama.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        LabelNama.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelNama.Location = New Point(32, 92)
        LabelNama.Name = "LabelNama"
        LabelNama.Size = New Size(93, 17)
        LabelNama.TabIndex = 3
        LabelNama.Text = "Nama lengkap"
        ' 
        ' TextBoxNama
        ' 
        TextBoxNama.BackColor = Color.FromArgb(CByte(252), CByte(252), CByte(252))
        TextBoxNama.BorderStyle = BorderStyle.FixedSingle
        TextBoxNama.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
        TextBoxNama.Location = New Point(32, 114)
        TextBoxNama.Name = "TextBoxNama"
        TextBoxNama.Size = New Size(396, 26)
        TextBoxNama.TabIndex = 4
        ' 
        ' LabelKelas
        ' 
        LabelKelas.AutoSize = True
        LabelKelas.BackColor = Color.Transparent
        LabelKelas.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        LabelKelas.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelKelas.Location = New Point(32, 156)
        LabelKelas.Name = "LabelKelas"
        LabelKelas.Size = New Size(39, 17)
        LabelKelas.TabIndex = 5
        LabelKelas.Text = "Kelas"
        ' 
        ' ComboBoxKelas
        ' 
        ComboBoxKelas.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxKelas.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
        ComboBoxKelas.FormattingEnabled = True
        ComboBoxKelas.Items.AddRange(New Object() {"XI IPA 1", "XI IPA 2", "XI IPS 1", "XI IPS 2"})
        ComboBoxKelas.Location = New Point(32, 178)
        ComboBoxKelas.Name = "ComboBoxKelas"
        ComboBoxKelas.Size = New Size(396, 27)
        ComboBoxKelas.TabIndex = 6
        ' 
        ' LabelCatatan
        ' 
        LabelCatatan.AutoSize = True
        LabelCatatan.BackColor = Color.Transparent
        LabelCatatan.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LabelCatatan.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelCatatan.Location = New Point(32, 262)
        LabelCatatan.Name = "LabelCatatan"
        LabelCatatan.Size = New Size(268, 15)
        LabelCatatan.TabIndex = 7
        LabelCatatan.Text = "Data hanya tersimpan selama aplikasi berjalan."
        ' 
        ' ButtonKeluar
        ' 
        ButtonKeluar.BackColor = Color.FromArgb(CByte(253), CByte(253), CByte(253))
        ButtonKeluar.FlatAppearance.BorderColor = Color.FromArgb(CByte(189), CByte(189), CByte(189))
        ButtonKeluar.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(228), CByte(228), CByte(228))
        ButtonKeluar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(240), CByte(240), CByte(240))
        ButtonKeluar.FlatStyle = FlatStyle.Flat
        ButtonKeluar.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        ButtonKeluar.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        ButtonKeluar.Location = New Point(242, 296)
        ButtonKeluar.Name = "ButtonKeluar"
        ButtonKeluar.Size = New Size(86, 34)
        ButtonKeluar.TabIndex = 8
        ButtonKeluar.Text = "Keluar"
        ButtonKeluar.UseVisualStyleBackColor = False
        ' 
        ' ButtonMasuk
        ' 
        ButtonMasuk.BackColor = Color.FromArgb(CByte(0), CByte(103), CByte(192))
        ButtonMasuk.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonMasuk.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(0), CByte(90), CByte(158))
        ButtonMasuk.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(26), CByte(120), CByte(201))
        ButtonMasuk.FlatStyle = FlatStyle.Flat
        ButtonMasuk.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        ButtonMasuk.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        ButtonMasuk.Location = New Point(338, 296)
        ButtonMasuk.Name = "ButtonMasuk"
        ButtonMasuk.Size = New Size(90, 34)
        ButtonMasuk.TabIndex = 9
        ButtonMasuk.Text = "Masuk"
        ButtonMasuk.UseVisualStyleBackColor = False
        ' 
        ' FormLogin
        ' 
        AcceptButton = ButtonMasuk
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(860, 560)
        Controls.Add(PanelKartuLogin)
        Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        MinimumSize = New Size(740, 520)
        Name = "FormLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EduQuiz - Masuk"
        PanelKartuLogin.ResumeLayout(False)
        PanelKartuLogin.PerformLayout()
        CType(PictureBoxLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents PanelKartuLogin As KartuPanel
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

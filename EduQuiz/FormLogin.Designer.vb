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
        CType(PictureBoxLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBoxLogo
        ' 
        PictureBoxLogo.BackColor = Color.Transparent
        PictureBoxLogo.Location = New Point(25, 21)
        PictureBoxLogo.Name = "PictureBoxLogo"
        PictureBoxLogo.Size = New Size(33, 33)
        PictureBoxLogo.TabIndex = 0
        PictureBoxLogo.TabStop = False
        ' 
        ' LabelJudul
        ' 
        LabelJudul.AutoSize = True
        LabelJudul.BackColor = Color.Transparent
        LabelJudul.Font = New Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel)
        LabelJudul.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelJudul.Location = New Point(69, 18)
        LabelJudul.Name = "LabelJudul"
        LabelJudul.Size = New Size(229, 23)
        LabelJudul.TabIndex = 1
        LabelJudul.Text = "Selamat datang di EduQuiz"
        ' 
        ' LabelSubjudul
        ' 
        LabelSubjudul.AutoSize = True
        LabelSubjudul.BackColor = Color.Transparent
        LabelSubjudul.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelSubjudul.Location = New Point(69, 42)
        LabelSubjudul.Name = "LabelSubjudul"
        LabelSubjudul.Size = New Size(219, 13)
        LabelSubjudul.TabIndex = 2
        LabelSubjudul.Text = "Isi identitas kamu untuk memulai latihan."
        ' 
        ' LabelNama
        ' 
        LabelNama.AutoSize = True
        LabelNama.BackColor = Color.Transparent
        LabelNama.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelNama.Location = New Point(25, 67)
        LabelNama.Name = "LabelNama"
        LabelNama.Size = New Size(81, 13)
        LabelNama.TabIndex = 3
        LabelNama.Text = "Nama lengkap"
        ' 
        ' TextBoxNama
        ' 
        TextBoxNama.BackColor = Color.FromArgb(CByte(252), CByte(252), CByte(252))
        TextBoxNama.BorderStyle = BorderStyle.FixedSingle
        TextBoxNama.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel)
        TextBoxNama.Location = New Point(25, 86)
        TextBoxNama.Name = "TextBoxNama"
        TextBoxNama.Size = New Size(340, 23)
        TextBoxNama.TabIndex = 4
        ' 
        ' LabelKelas
        ' 
        LabelKelas.AutoSize = True
        LabelKelas.BackColor = Color.Transparent
        LabelKelas.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        LabelKelas.Location = New Point(25, 120)
        LabelKelas.Name = "LabelKelas"
        LabelKelas.Size = New Size(33, 13)
        LabelKelas.TabIndex = 5
        LabelKelas.Text = "Kelas"
        ' 
        ' ComboBoxKelas
        ' 
        ComboBoxKelas.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxKelas.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel)
        ComboBoxKelas.FormattingEnabled = True
        ComboBoxKelas.Items.AddRange(New Object() {"XI IPA 1", "XI IPA 2", "XI IPS 1", "XI IPS 2"})
        ComboBoxKelas.Location = New Point(25, 139)
        ComboBoxKelas.Name = "ComboBoxKelas"
        ComboBoxKelas.Size = New Size(340, 23)
        ComboBoxKelas.TabIndex = 6
        ' 
        ' LabelCatatan
        ' 
        LabelCatatan.AutoSize = True
        LabelCatatan.BackColor = Color.Transparent
        LabelCatatan.ForeColor = Color.FromArgb(CByte(95), CByte(95), CByte(95))
        LabelCatatan.Location = New Point(25, 221)
        LabelCatatan.Name = "LabelCatatan"
        LabelCatatan.Size = New Size(247, 13)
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
        ButtonKeluar.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        ButtonKeluar.Location = New Point(230, 248)
        ButtonKeluar.Name = "ButtonKeluar"
        ButtonKeluar.Size = New Size(60, 23)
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
        ButtonMasuk.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel)
        ButtonMasuk.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        ButtonMasuk.Location = New Point(296, 248)
        ButtonMasuk.Name = "ButtonMasuk"
        ButtonMasuk.Size = New Size(69, 23)
        ButtonMasuk.TabIndex = 9
        ButtonMasuk.Text = "Masuk"
        ButtonMasuk.UseVisualStyleBackColor = False
        ' 
        ' FormLogin
        ' 
        AcceptButton = ButtonMasuk
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(249), CByte(249), CByte(249))
        ClientSize = New Size(390, 290)
        Controls.Add(PictureBoxLogo)
        Controls.Add(LabelJudul)
        Controls.Add(LabelSubjudul)
        Controls.Add(LabelNama)
        Controls.Add(TextBoxNama)
        Controls.Add(LabelKelas)
        Controls.Add(ComboBoxKelas)
        Controls.Add(LabelCatatan)
        Controls.Add(ButtonKeluar)
        Controls.Add(ButtonMasuk)
        Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel)
        ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FormLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EduQuiz - Masuk"
        CType(PictureBoxLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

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

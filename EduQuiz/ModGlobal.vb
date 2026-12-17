Public Module ModGlobal
    Public Const JUMLAH_SOAL As Integer = 5
    Public Const NILAI_PER_SOAL As Integer = 20
    Public Const KKM As Integer = 75
    Public Const NAMA_APLIKASI As String = "EduQuiz"

    Public Enum MataPelajaran
        Matematika
        IPA
        BahasaInggris
    End Enum

    Public Enum Grade
        A
        B
        C
        D
        E
    End Enum

    Public namaSiswa As String = ""
    Public kelas As String = ""
    Public mapelDipilih As MataPelajaran
    Public jumlahBenar As Integer = 0
    Public jawabanSiswa(JUMLAH_SOAL - 1) As String

    Public ukuranWindowTerakhir As Size = Size.Empty
    Public posisiWindowTerakhir As Point = Point.Empty
    Public statusWindowTerakhir As FormWindowState = FormWindowState.Normal

    Public Sub SimpanStatusWindow(frm As Form)
        statusWindowTerakhir = frm.WindowState
        If frm.WindowState = FormWindowState.Normal Then
            ukuranWindowTerakhir = frm.Size
            posisiWindowTerakhir = frm.Location
        Else
            ukuranWindowTerakhir = frm.RestoreBounds.Size
            posisiWindowTerakhir = frm.RestoreBounds.Location
        End If
    End Sub

    Public Sub TerapkanStatusWindow(frm As Form)
        If ukuranWindowTerakhir.IsEmpty Then Return

        Dim lebar As Integer = Math.Max(ukuranWindowTerakhir.Width, frm.MinimumSize.Width)
        Dim tinggi As Integer = Math.Max(ukuranWindowTerakhir.Height, frm.MinimumSize.Height)

        frm.StartPosition = FormStartPosition.Manual
        If statusWindowTerakhir = FormWindowState.Maximized Then
            If Not frm.Visible Then
                frm.Size = New Size(lebar, tinggi)
                frm.Location = posisiWindowTerakhir
            End If
            frm.WindowState = FormWindowState.Maximized
        Else
            frm.WindowState = FormWindowState.Normal
            frm.Size = New Size(lebar, tinggi)
            frm.Location = posisiWindowTerakhir
        End If
    End Sub

    Public Function HitungGrade(nilai As Integer) As Grade
        If nilai >= 90 Then Return Grade.A
        If nilai >= 80 Then Return Grade.B
        If nilai >= 60 Then Return Grade.C
        If nilai >= 40 Then Return Grade.D
        Return Grade.E
    End Function

    Public Function NamaMapel(mapel As MataPelajaran) As String
        Select Case mapel
            Case MataPelajaran.Matematika
                Return "Matematika"
            Case MataPelajaran.IPA
                Return "IPA"
            Case Else
                Return "Bahasa Inggris"
        End Select
    End Function

    Public Sub ResetKuis()
        jumlahBenar = 0
        Array.Clear(jawabanSiswa, 0, jawabanSiswa.Length)
    End Sub
End Module

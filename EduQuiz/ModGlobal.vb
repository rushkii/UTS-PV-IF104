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

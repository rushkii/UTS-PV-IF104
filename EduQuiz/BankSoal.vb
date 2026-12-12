Public Class Soal
    Public ReadOnly Property Pertanyaan As String
    Public ReadOnly Property OpsiA As String
    Public ReadOnly Property OpsiB As String
    Public ReadOnly Property OpsiC As String
    Public ReadOnly Property OpsiD As String
    Public ReadOnly Property Kunci As String
    Public ReadOnly Property Pembahasan As String

    Public Sub New(pertanyaan As String, opsiA As String, opsiB As String, opsiC As String, opsiD As String,
                   kunci As String, pembahasan As String)
        Me.Pertanyaan = pertanyaan
        Me.OpsiA = opsiA
        Me.OpsiB = opsiB
        Me.OpsiC = opsiC
        Me.OpsiD = opsiD
        Me.Kunci = kunci
        Me.Pembahasan = pembahasan
    End Sub
End Class

Public Module BankSoal
    Public Function AmbilSoal(mapel As MataPelajaran) As List(Of Soal)
        Select Case mapel
            Case MataPelajaran.Matematika
                Return SoalMatematika()
            Case MataPelajaran.IPA
                Return SoalIPA()
            Case Else
                Return SoalBahasaInggris()
        End Select
    End Function

    Private Function SoalMatematika() As List(Of Soal)
        Return New List(Of Soal) From {
            New Soal("Berapakah nilai dari 2 pangkat 5?", "10", "25", "32", "64", "C", "2 × 2 × 2 × 2 × 2 = 32"),
            New Soal("Jika 3x + 5 = 20, berapakah nilai x?", "5", "6", "4", "15", "A", "3x = 15, jadi x = 5"),
            New Soal("Berapakah hasil dari 12 × 8?", "86", "96", "104", "92", "B", "12 × 8 = 96"),
            New Soal("Berapakah 25% dari 240?", "40", "48", "50", "60", "D", "25/100 × 240 = 60"),
            New Soal("Berapakah nilai dari sin 30°?", "1/2", "1", "√3/2", "0", "A", "Sudut istimewa: sin 30° = 1/2")
        }
    End Function

    Private Function SoalIPA() As List(Of Soal)
        Return New List(Of Soal) From {
            New Soal("Satuan gaya dalam Sistem Internasional (SI) adalah ...", "Joule", "Watt", "Newton", "Pascal", "C",
                     "Gaya diukur dalam Newton (N)"),
            New Soal("Rumus kimia air adalah ...", "H2O", "CO2", "NaCl", "O2", "A",
                     "Dua atom hidrogen dan satu atom oksigen"),
            New Soal("Organel sel yang menjadi tempat respirasi sel adalah ...", "Ribosom", "Mitokondria", "Lisosom", "Vakuola", "B",
                     "Mitokondria menghasilkan energi (ATP)"),
            New Soal("Gas yang dihasilkan tumbuhan saat fotosintesis adalah ...", "Karbon dioksida", "Nitrogen", "Hidrogen", "Oksigen", "D",
                     "Fotosintesis menghasilkan glukosa dan oksigen"),
            New Soal("Partikel atom yang bermuatan negatif adalah ...", "Proton", "Neutron", "Elektron", "Ion", "C",
                     "Elektron negatif, proton positif, neutron netral")
        }
    End Function

    Private Function SoalBahasaInggris() As List(Of Soal)
        Return New List(Of Soal) From {
            New Soal("She ___ to school every day.", "go", "goes", "going", "gone", "B",
                     "Subjek she pada simple present: kata kerja + s/es"),
            New Soal("What is the past tense of ""buy""?", "buyed", "bought", "brought", "buys", "B",
                     "buy → bought; brought adalah bentuk lampau bring"),
            New Soal("The antonym of ""difficult"" is ...", "easy", "hard", "heavy", "slow", "A",
                     "difficult = sulit, lawannya easy = mudah"),
            New Soal("They ___ watching TV when I arrived.", "was", "is", "were", "are", "C",
                     "Subjek they pada past continuous memakai were"),
            New Soal("""Perpustakaan"" in English is ...", "Laboratory", "Bookstore", "Classroom", "Library", "D",
                     "Library = perpustakaan, bookstore = toko buku")
        }
    End Function
End Module

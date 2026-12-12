# EduQuiz

Aplikasi kuis sederhana berbasis VB.NET Windows Forms (.NET 8), dibuat untuk tugas UTS Pemrograman Visual.

Siswa mengisi nama dan kelas, memilih mata pelajaran (Matematika, IPA, atau Bahasa Inggris), menjawab 5 soal pilihan ganda, lalu melihat nilai, grade, dan rekap jawabannya.

## Cara menjalankan

Butuh Windows dan [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0) atau lebih baru.

```powershell
dotnet run --project EduQuiz\EduQuiz.vbproj
```

Atau buka `EduQuiz\EduQuiz.vbproj` di Visual Studio 2022 lalu jalankan.

## Penilaian

Tiap soal bernilai 20. Lulus jika nilai minimal 75.

| Nilai | Grade |
|---|---|
| 90 - 100 | A |
| 80 - 89 | B |
| 60 - 79 | C |
| 40 - 59 | D |
| 0 - 39 | E |

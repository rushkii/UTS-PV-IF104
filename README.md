# EduQuiz

Aplikasi kuis interaktif untuk latihan siswa, dibuat dengan **VB.NET Windows Forms** (.NET 8) sebagai tugas UTS mata kuliah Pemrograman Visual.

Siswa mengisi nama dan kelas, memilih mata pelajaran, menjawab 5 soal pilihan ganda, lalu melihat nilai, grade, status kelulusan, dan rekap jawaban. Tidak ada database, register, atau password; semua data hanya hidup di variabel selama aplikasi berjalan.

## Fitur

- **Splash screen** dengan progress bar yang otomatis membuka halaman login (sekitar 3 detik).
- **Login** dengan validasi nama dan kelas.
- **Menu utama** untuk memilih mata pelajaran, dengan `MenuStrip` (File, Kuis, Bantuan).
- **Kuis** 5 soal per mata pelajaran, dengan progress bar, penghitung jawaban benar, dan konfirmasi saat keluar.
- **Hasil** dalam dua tab: *Skor* (nilai, grade, status, detail) dan *Rekap Jawaban* (jawaban siswa, kunci, benar atau salah).
- **Tentang**, dialog informasi aplikasi dan anggota kelompok.
- **3 mata pelajaran × 5 soal = 15 soal**: Matematika, IPA, dan Bahasa Inggris.

## Alur aplikasi

```mermaid
flowchart LR
    Splash[Splash] --> Login[Login]
    Login -->|Masuk| Menu[Menu Utama]
    Login -->|Keluar| Selesai((Keluar))
    Menu -->|Mulai Kuis| Kuis[Kuis]
    Menu -->|Bantuan > Tentang| Tentang[Tentang]
    Tentang -->|OK| Menu
    Menu -->|Keluar| Selesai
    Kuis -->|Soal terakhir| Hasil[Hasil]
    Kuis -->|Keluar| Menu
    Hasil -->|Ulangi Kuis| Kuis
    Hasil -->|Kembali ke Menu| Menu
```

## Aturan nilai

| Ketentuan | Nilai |
|---|---|
| Nilai per soal | 20 |
| KKM (batas lulus) | 75 |
| Nilai akhir | jumlah jawaban benar × 20 |

| Nilai | Grade |
|---|---|
| 90 – 100 | A |
| 80 – 89 | B |
| 60 – 79 | C |
| 40 – 59 | D |
| 0 – 39 | E |

Status **LULUS** jika nilai ≥ 75, selain itu **TIDAK LULUS**.

## Menjalankan

Butuh sistem operasi **Windows**, dengan:

- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0) atau lebih baru untuk membangun dan menjalankan dari kode.
- .NET 8 Desktop Runtime saja, kalau hanya menjalankan `.exe` yang sudah jadi.

Dari folder proyek ini:

```powershell
dotnet run --project EduQuiz\EduQuiz.vbproj
```

Untuk membuat `.exe`:

```powershell
dotnet build EduQuiz\EduQuiz.vbproj -c Release
```

Hasilnya ada di `EduQuiz\bin\Release\net8.0-windows\EduQuiz.exe`. Proyek juga bisa dibuka di Visual Studio 2022 lewat `EduQuiz\EduQuiz.vbproj`.

## Struktur proyek

```
EduQuiz/
  EduQuiz.vbproj
  Program.vb          titik masuk aplikasi (membuka FormSplash)
  ModGlobal.vb        konstanta, enum, variabel global, HitungGrade
  BankSoal.vb         Class Soal dan AmbilSoal(mapel): 15 soal beserta kunci
  Tema.vb             warna, logo, BarProgress, dan KartuPanel
  FormSplash.vb       splash screen
  FormLogin.vb        input nama dan kelas
  FormMenu.vb         pilih mata pelajaran
  FormKuis.vb         tampilan soal dan penilaian
  FormHasil.vb        skor dan rekap jawaban
  FormTentang.vb      dialog Tentang
```

Setiap form punya file `.Designer.vb` yang berisi tata letak kontrol.

## Catatan

- `BarProgress` adalah turunan `ProgressBar` yang menggambar bar biru sendiri, karena `ProgressBar` biasa selalu berwarna hijau di tema Windows.
- `KartuPanel` adalah turunan `Panel` untuk kartu pilihan mata pelajaran dan jawaban; klik di mana saja pada kartu memilih `RadioButton` di dalamnya.
- Menutup aplikasi selalu lewat `Application.Exit()`, karena `FormSplash` hanya disembunyikan dan prosesnya tidak berhenti sendiri.

## Yang masih harus diisi

Teks pengganti berikut perlu diganti sebelum dikumpulkan:

- `[NAMA KELOMPOK]` dan `[NAMA MATA KULIAH]` di `FormSplash.Designer.vb`.
- `[Nama Anggota n]` dan `[NIM]` di `FormTentang.Designer.vb`.

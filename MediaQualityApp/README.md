# Media Quality Manager

Aplikasi desktop Windows untuk mengelola dan menghapus file video berdasarkan kualitas.

## Fitur

- 📁 Scan folder untuk menemukan semua file video
- 📊 Menampilkan informasi detail setiap video:
  - Nama file
  - Resolusi (width × height)
  - Bitrate video (Mbps/kbps)
  - Ukuran file (MB/GB)
  - Durasi video
  - Codec video
  - Tanggal modified
- ☑️ Pilih multiple file dengan checkbox
- 🗑️ Hapus file terpilih ke Recycle Bin (bisa di-restore)
- ⬆️⬇️ Sorting data berdasarkan kolom

## Format Video yang Didukung

- MP4, AVI, MKV, MOV, WMV
- FLV, MPG, MPEG, M4V
- WEBM, 3GP

## Cara Menggunakan

1. **Jalankan aplikasi** `MediaQualityApp.exe`
2. **Klik "Browse Folder"** untuk memilih folder yang berisi video
3. **Klik "Scan Videos"** untuk mulai scanning
4. Tunggu proses ekstraksi metadata selesai (progress bar akan menunjukkan kemajuan)
5. **Centang video** yang ingin dihapus
6. **Klik "Delete Selected"** untuk menghapus ke Recycle Bin
7. Konfirmasi penghapusan

## Teknologi

- **Framework**: .NET 9.0 WPF (Windows Presentation Foundation)
- **Video Metadata**: FFMpegCore
- **UI**: XAML dengan DataGrid sorting

## Struktur Project

```
MediaQualityApp/
├── Models/
│   └── VideoFileInfo.cs          # Data model untuk info video
├── Services/
│   ├── VideoScanner.cs            # Scan folder untuk file video
│   └── MetadataExtractor.cs       # Ekstrak metadata via FFmpeg
├── ffmpeg_tools/
│   ├── ffmpeg.exe                 # FFmpeg binary (bundled)
│   └── ffprobe.exe                # FFprobe binary (bundled)
├── MainWindow.xaml                # UI layout
└── MainWindow.xaml.cs             # Logic aplikasi
```

## Build dari Source

```powershell
cd MediaQualityApp
dotnet restore
dotnet build
dotnet run
```

## Catatan

- Aplikasi ini **TIDAK menghapus permanen** - semua file dipindahkan ke Recycle Bin
- Scanning hanya dilakukan pada folder yang dipilih (tidak recursive ke subfolder)
- Ekstraksi metadata berjalan parallel untuk performa lebih cepat
- FFmpeg sudah dibundle dalam aplikasi, tidak perlu install terpisah

## Requirements

- Windows 10/11
- .NET 9.0 Runtime (atau lebih tinggi)

## Screenshots

### Main Window
Aplikasi menampilkan list video dengan informasi detail kualitas dan opsi untuk select & delete.

## License

Free to use

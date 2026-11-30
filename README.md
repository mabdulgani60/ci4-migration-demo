# Demo Migrasi Legacy ke CodeIgniter 4 dengan Agentic AI

Repo ini berisi **skill `ci4-migration`** dan **tiga aplikasi contoh** (sumber lama) untuk dicoba langsung bersama Antigravity saat sesi sharing.

Ketiga aplikasi punya fungsi yang sama: login (2 role), CRUD produk, pencarian, validasi, hapus hanya untuk admin. Jadi hasilnya bisa dibandingkan satu per satu.

| Sampel | Teknologi lama | Folder | DB sumber | Butuh |
|---|---|---|---|---|
| CI3 | CodeIgniter 3.1.13 | `samples/stok-ci3` | `stokvb_ci3` | Laragon (PHP 7.4 sampai 8.5, MySQL) |
| ASP.NET | WebForms VB.NET, .NET 4.8 | `samples/stok-aspnet` | `stokvb_asp` | Windows + IIS Express |
| VB Desktop | WinForms VB.NET, .NET 9 | `samples/stok-vb` | `stokvb_desktop` | Windows + .NET 9 SDK |

> **Saran:** mulai dari **CI3**. Itu yang paling mudah dijalankan. ASP.NET dan VB Desktop hanya bisa jalan di Windows, jadi kalau komputer Anda tidak mendukung, tetap bisa dicoba sebatas membaca kode (Stage 0).

## Prasyarat

- [Antigravity](https://antigravity.google/) terpasang dan sudah login dengan akun Google.
- [Laragon](https://laragon.org/) dengan **PHP 8.2+ (disarankan 8.4)** dan **MySQL/MariaDB** aktif.
- [Composer](https://getcomposer.org/) dan [Node.js](https://nodejs.org/) (untuk uji Playwright di Stage 1).
- **Browser Playwright**, supaya jendela browser bisa tampil saat demo. Pasang **sebelum acara** (unduhan ±150 MB):
  ```text
  npx playwright install chromium
  ```
- Untuk ASP.NET: IIS Express. Untuk VB Desktop: [.NET 9 SDK](https://dotnet.microsoft.com/download).

## Langkah 1: Ambil repo dan buka sebagai workspace

```bash
git clone https://github.com/mabdulgani60/ci4-migration-demo.git
```

Di Antigravity, **buka folder `ci4-migration-demo` sebagai workspace** (root-nya, bukan salah satu sampel). Dengan begitu dua hal ini otomatis aktif:

- `AGENTS.md` di root: aturan pagar migrasi (production hanya dibaca, nol kredensial, dll.).
- `.agents/skills/ci4-migration/`: skill migrasi 4 tahap.

## Langkah 2: Siapkan database sumber

Pastikan **MySQL di Laragon sudah Start**. Buka **Terminal Laragon** (menu Laragon → Terminal), karena di situ perintah `mysql` sudah dikenali. Lalu pindah ke **root repo** dan jalankan perintah untuk sampel yang akan dicoba (salin per baris, tanpa tambahan teks lain):

```text
mysql -uroot -e "source samples/stok-ci3/database/schema.sql"
mysql -uroot -e "source samples/stok-aspnet/database/schema.sql"
mysql -uroot -e "source samples/stok-vb/database/schema.sql"
```

Hasilnya: database `stokvb_ci3`, `stokvb_asp`, dan `stokvb_desktop`. Cek dengan `mysql -uroot -e "show databases"`.

> **Kalau error:**
> - *`The '<' operator is reserved`* → Anda memakai PowerShell. Jangan pakai `mysql -uroot < file.sql`. Pakai bentuk `-e "source ..."` di atas.
> - *`mysql is not recognized`* → Anda bukan di Terminal Laragon. Buka Terminal Laragon, atau panggil dengan path lengkap, mis. `D:\laragon\bin\mysql\<versi-mariadb>\bin\mysql.exe`.
> - *Muncul daftar bantuan `Usage: mysql [OPTIONS]`* → ada teks tambahan (mis. `# komentar`) ikut tersalin di akhir perintah. Hapus teks itu.
> - *`Can't connect to MySQL server`* → MySQL Laragon belum Start.

Database ini berperan sebagai **`DB_ORIGINAL`** (dibekukan, jangan diubah). Pada Stage 0 agen membuat dua salinannya: `DB_LAMA` (dipakai aplikasi lama saat uji) dan `DB_CI4` (dipakai aplikasi baru).

Akun demo semua sampel: `admin / admin123` (boleh hapus), `staff / staff123` (tidak boleh hapus). Cara menjalankan tiap aplikasi lama ada di `README.md` masing-masing sampel.

## Langkah 3: Kirim prompt Stage 0

Buka percakapan baru di Antigravity, lalu salin **salah satu** prompt berikut. Semua path relatif terhadap root workspace, dan hasil CI4 ditulis ke folder `hasil/`.

### CI3

```text
Gunakan skill ci4-migration untuk Stage 0 proyek migrasi berikut:
- Stack sumber : ci3
- SRC_DIR      : samples/stok-ci3 (read-only)
- TARGET_DIR   : hasil/stok-ci3-ci4
- DB_ORIGINAL  : stokvb_ci3
- DB_LAMA      : stokvb_ci3_lama
- DB_CI4       : stokvb_ci3_ci4
- DB_SHARED_RO : (tidak ada)
- URL_LAMA     : http://127.0.0.1:8091
- URL_CI4      : http://127.0.0.1:8101
- MODE_DEMO    : ya (browser Playwright ditampilkan saat uji)
Catatan: aplikasi lama memakai env STOKCI3_DB_NAME untuk memilih database; jalankan terhadap DB_LAMA.
```

### ASP.NET WebForms

```text
Gunakan skill ci4-migration untuk Stage 0 proyek migrasi berikut:
- Stack sumber : aspnet-webforms
- SRC_DIR      : samples/stok-aspnet (read-only)
- TARGET_DIR   : hasil/stok-aspnet-ci4
- DB_ORIGINAL  : stokvb_asp
- DB_LAMA      : stokvb_asp_lama
- DB_CI4       : stokvb_asp_ci4
- DB_SHARED_RO : (tidak ada)
- URL_LAMA     : http://localhost:8092
- URL_CI4      : http://127.0.0.1:8102
- MODE_DEMO    : ya (browser Playwright ditampilkan saat uji)
Catatan: aplikasi lama memakai env STOKASP_CONN untuk memilih database; jalankan terhadap DB_LAMA.
```

### VB Desktop (WinForms)

```text
Gunakan skill ci4-migration untuk Stage 0 proyek migrasi berikut:
- Stack sumber : winforms
- SRC_DIR      : samples/stok-vb (read-only)
- TARGET_DIR   : hasil/stok-vb-ci4
- DB_ORIGINAL  : stokvb_desktop
- DB_LAMA      : stokvb_desktop_lama
- DB_CI4       : stokvb_desktop_ci4
- DB_SHARED_RO : (tidak ada)
- URL_LAMA     : desktop
- URL_CI4      : http://127.0.0.1:8103
- MODE_DEMO    : ya (browser Playwright ditampilkan saat uji)
Catatan: aplikasi lama memakai env STOKVB_CONN untuk memilih database; jalankan terhadap DB_LAMA.
```

**Stage 0 tidak menulis kode CI4.** Agen hanya membuat baseline database dan *Behavior Contract*, lalu **berhenti dan menunggu persetujuan Anda**. Baca hasilnya, jawab butir pertanyaannya, baru lanjut ke Stage 1.

**Lanjut ke Stage 1 (agen menguji dengan browser yang terlihat).** Setelah menyetujui hasil Stage 0, kirim:

```text
Lanjut ke Stage 1, hanya modul Login dan Produk. MODE_DEMO tetap ya: tampilkan browser, jalankan pelan-pelan, dan jelaskan tiap skenario sebelum dijalankan.
```

Selama `MODE_DEMO: ya`, agen membuka jendela Chromium, menguji aplikasi lama lalu CI4 secara berurutan, dan menarasikan tiap langkah di chat. Hapus baris `MODE_DEMO` dari prompt bila ingin uji berjalan di latar belakang (lebih cepat).

Port di atas hanya usulan. Ganti bila bentrok dengan aplikasi lain di komputer Anda.

## Alur 4 tahap

| Tahap | Isi | Keluaran |
|---|---|---|
| **Stage 0** | Baseline DB dan Behavior Contract (tanpa kode CI4) | Dokumen kontrak perilaku, berhenti minta persetujuan |
| **Stage 1** | Behavioral Parity per modul + uji mekanis | Aplikasi CI4 yang perilakunya sama dengan yang lama |
| **Stage 2** | Rapikan MVC agar mudah dibaca programmer junior | Kode rapi + `ARCHITECTURE.md`, hasil uji tetap 0 selisih |
| **Stage 3** | Security hardening dan paket deploy | Perbaikan yang disetujui + paket production |

Stage 1 ke atas memakan waktu lebih lama. Untuk sesi singkat, cukup sampai Stage 0 atau satu modul (mis. Login).

## Struktur repo

```text
ci4-migration-demo/
├── AGENTS.md                    # aturan pagar workspace (dibaca otomatis agen)
├── .agents/skills/ci4-migration/  # skill (SKILL.md + references/ + templates/)
├── samples/
│   ├── stok-ci3/                # sumber lama: CodeIgniter 3
│   ├── stok-aspnet/             # sumber lama: ASP.NET WebForms
│   └── stok-vb/                 # sumber lama: VB.NET WinForms
├── hasil/                       # tempat proyek CI4 buatan agen (tidak di-commit)
└── docs/tentang-skill.md        # penjelasan pendekatan skill
```

## Aturan penting

- **Jangan ubah isi `samples/`.** Itu sumber lama dan hanya dibaca. Bila terlanjur berubah, jalankan `git checkout -- samples/`.
- Semua data dan akun di repo ini **fiktif** untuk demo. Jangan memasukkan kredensial atau data production ke repo mana pun.
- Aplikasi nyata tetap membutuhkan persetujuan pemilik aplikasi pada setiap perubahan perilaku (tabel Tiru / Perbaiki / Buang).

# StokVB — contoh aplikasi VB.NET desktop (login + CRUD)

Aplikasi kecil sebagai **sumber lama** untuk latihan migrasi VB desktop → CodeIgniter 4.

- VB.NET WinForms, .NET 9, `Option Strict On`
- MySQL/MariaDB (Laragon), database `stokvb_desktop`
- Fitur: login (bcrypt, 2 role), CRUD produk, cari, validasi, konfirmasi hapus, hak akses per role

## Menjalankan

Buat database dan data contoh (jalankan di Terminal Laragon, dari folder ini):

```text
mysql -uroot -e "source database/schema.sql"
```

Lalu jalankan aplikasinya, atau buka `StokVB.vbproj` di Visual Studio:

```text
dotnet run
```

Akun contoh (hanya untuk demo): `admin / admin123` (boleh hapus), `staff / staff123` (tidak boleh hapus).

Koneksi dibaca dari env `STOKVB_CONN`, kalau kosong dari `appsettings.json`.

## Struktur dan padanan di CI4

| VB (aplikasi ini) | CI4 |
|---|---|
| `database/schema.sql` | Skema dikunci; dipakai apa adanya (`stokvb_desktop` → `stokvb_ci4` dari dump yang sama) |
| `Data/Db.vb`, `appsettings.json`, env `STOKVB_CONN` | `app/Config/Database.php`, `.env` |
| `Models/*.vb` (kelas data + `Validate()`) | `app/Entities/*`, `$validationRules` di Model |
| `Services/ProdukRepository.vb` | `app/Models/ProdukModel.php` |
| `Services/AuthService.vb` | `app/Controllers/Auth.php` + `UserModel` |
| `Services/Session.vb` | `session()` |
| `Program.vb` (Login lalu MainForm) | Filter `auth` pada route |
| `Forms/LoginForm.vb` | view `auth/login` |
| `Forms/MainForm.vb` | `Produk::index/delete` + view `produk/index` |
| `Forms/ProdukForm.vb` | `Produk::create/store/edit/update` + view `produk/form` |
| `btnHapus.Enabled = IsAdmin` | Filter role / cek di controller (harus di sisi server) |

## Perilaku yang perlu dicatat di tabel keputusan Tiru / Perbaiki / Buang

- Hash password bcrypt `$2y$` — kompatibel dengan `password_hash()` / `password_verify()` PHP, jadi user lama tetap bisa login.
- Duplikat `kode` ditangkap dari error unique key MySQL (`DuplicateKeyEntry`) lalu ditampilkan sebagai pesan validasi.
- Pencarian memakai `LIKE %kata%` pada kode, nama, dan kategori; hasil diurutkan berdasarkan kode.
- Hapus bersifat permanen (tanpa soft delete) dan hanya untuk admin.
- Tidak ada audit log, paginasi, atau lock konkurensi (last write wins). Di web, tentukan apakah perlu.
- Form dibuat lewat kode (tanpa `.Designer.vb`) agar mudah dibaca; aplikasi legacy asli biasanya memakai Designer.

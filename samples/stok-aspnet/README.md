# StokASP — contoh aplikasi ASP.NET WebForms VB.NET (login + CRUD)

Sumber lama untuk latihan migrasi **ASP.NET WebForms → CI4**.
Fungsinya sama dengan `StokVB` (VB desktop) dan `StokCI3` (CodeIgniter 3).

- ASP.NET WebForms, VB.NET, .NET Framework 4.8, model **Web Site** (tanpa `.vbproj`, dikompilasi saat request — sama seperti `SPB`)
- MySQL/MariaDB, database `stokvb_asp`, driver `MySql.Data` 6.9.12 (di `Bin/`)
- Fitur: login (bcrypt, 2 role, Forms Authentication), CRUD produk, cari, validasi, hapus hanya admin (dicek di server)

## Menjalankan

```bash
mysql -uroot -e "source database/schema.sql"
```

Lalu klik dua kali `run-iisexpress.bat` dan buka `http://localhost:8092`.
(IIS Express hanya menerima host `localhost`, bukan `127.0.0.1`.)

Akun demo: `admin / admin123` (boleh hapus), `staff / staff123` (tidak boleh hapus).
Koneksi DB di `Web.config` (`connectionStrings`), bisa dioverride dengan env `STOKASP_CONN`.

## Struktur dan padanan di CI4

| ASP.NET (aplikasi ini) | CI4 |
|---|---|
| `Web.config` `connectionStrings` + env `STOKASP_CONN` | `app/Config/Database.php`, `.env` |
| `Web.config` `<authentication>` + `<deny users="?"/>` | Filter `auth` pada route |
| `Login.aspx` + `.vb` | `Auth::login` + view `auth/login` |
| `AuthService.vb` (`Login`, `SignIn`, `CurrentUser`) | `Auth` + `UserModel` + `session()` |
| `MasterPage.master` | layout `$this->extend('layout')` |
| `Produk.aspx` (GridView, cari, hapus) | `Produk::index/delete` + view `produk/index` |
| `ProdukEdit.aspx` (tambah/ubah) | `Produk::create/store/edit/update` + view `produk/form` |
| `App_Code/ProdukRepository.vb` | `app/Models/ProdukModel.php` |
| `App_Code/Models.vb` (`Produk.Validate`) | `$validationRules` / Entity |
| `BasePage.ViewStateUserKey` | `csrf_field()` + filter `csrf` |
| `Session("flash")` | `session()->setFlashdata()` |

## Catatan perilaku untuk tabel keputusan Tiru / Perbaiki / Buang

- Role dan nama disimpan di tiket Forms Authentication (terenkripsi), bukan Session, jadi tidak hilang saat Session kedaluwarsa.
- Hash bcrypt `$2y$` kompatibel dengan `password_hash()` PHP.
- Hapus lewat postback GridView; `IsAdmin` dicek lagi di server pada `RowCommand`. Event validation ASP.NET juga menolak postback palsu.
- Duplikat kode ditangkap dari error MySQL 1062 lalu ditampilkan sebagai pesan.
- Validasi harga dan stok dilakukan di server (`TryParse` dengan `InvariantCulture`).
- `returnUrl` setelah login hanya diterima bila berupa path lokal (cegah open redirect).
- Tidak ada paginasi, soft delete, atau audit log.
- Folder `Bin/` berisi DLL pihak ketiga (`MySql.Data`, `BCrypt.Net-Next`, dan dependensi `System.Memory`); di CI4 diganti Composer dan PHP bawaan.

# StokCI3 — contoh aplikasi CodeIgniter 3 (login + CRUD)

Sumber lama untuk latihan migrasi **CI3 → CI4**.
Fungsinya sama dengan `StokVB` (VB desktop) dan `StokASP` (ASP.NET WebForms), jadi bisa dibandingkan satu per satu.

- CodeIgniter **3.1.13** (folder `system/` disalin dari proyek `engineering`), PHP 7.4 sampai 8.5 (diuji di 8.2, 8.4, 8.5; notice *deprecated* PHP 8.2+ disembunyikan di `index.php`)
- MySQL/MariaDB, database `stokvb_ci3`
- Fitur: login (bcrypt, 2 role), CRUD produk, cari, validasi, CSRF, hapus hanya admin (dicek di server)

## Menjalankan

```bash
mysql -uroot -e "source database/schema.sql"
```

Lalu buka lewat Laragon (reload Apache agar `http://stokci3.test` terbentuk), atau tanpa Apache:

```bash
php -S 127.0.0.1:8091 index.php
```

Akun demo: `admin / admin123` (boleh hapus), `staff / staff123` (tidak boleh hapus).
Koneksi DB bisa dioverride dengan env `STOKCI3_DB_HOST`, `STOKCI3_DB_USER`, `STOKCI3_DB_PASS`, `STOKCI3_DB_NAME`.

## Struktur dan padanan di CI4

| CI3 (aplikasi ini) | CI4 |
|---|---|
| `application/config/database.php` (+ env `STOKCI3_DB_*`) | `app/Config/Database.php`, `.env` |
| `application/config/routes.php` | `app/Config/Routes.php` |
| `application/core/MY_Controller.php` (`Auth_Controller`) | Filter `auth` (`app/Filters`) |
| `controllers/Auth.php` | `app/Controllers/Auth.php` |
| `controllers/Produk.php` | `app/Controllers/Produk.php` |
| `models/User_model.php`, `models/Produk_model.php` | `app/Models/UserModel.php`, `ProdukModel.php` |
| `form_validation->set_rules(...)` | `$validationRules` di Model / `$this->validate()` |
| `callback_kode_unik` | rule `is_unique[produk.kode,id,{id}]` |
| `views/*.php` + `layout/header,footer` | `app/Views/*` + `$this->extend('layout')` |
| `$this->session->userdata()` / `set_flashdata()` | `session()->get()` / `session()->setFlashdata()` |
| `$this->security->get_csrf_*` + `form_open()` | `csrf_field()` + filter `csrf` |
| `.htaccess` + `index.php` di root | `public/` sebagai document root |

## Catatan perilaku untuk tabel keputusan Tiru / Perbaiki / Buang

- Password: bcrypt `$2y$`, diverifikasi dengan `password_verify()`. Tabel `users` dipakai apa adanya oleh CI4.
- Hapus dan logout memakai POST + token CSRF. Hapus ditolak 403 bila bukan admin.
- Kode produk unik dicek lewat validasi (bukan menunggu error MySQL); segmen URI ke-3 dipakai untuk mengecualikan id yang sedang diubah.
- Pencarian `LIKE %kata%` pada kode, nama, kategori; urut berdasarkan kode.
- Tidak ada paginasi, soft delete, atau audit log.
- `encryption_key` di `config.php` hanya contoh; pindahkan ke luar repo untuk aplikasi nyata.

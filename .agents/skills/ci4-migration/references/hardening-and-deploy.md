# Panduan Stage 3: Security Hardening & Build Deploy

Baca file ini saat memulai **Stage 3** (setelah Stage 2 *Junior-Friendly MVC Polish* lulus verifikasi 0 selisih).

---

## Bagian A — Security Hardening & Pembersihan Bug Bawaan

### 1. Daftar Keputusan Sebelum Mengubah Kode
1. Kumpulkan seluruh item dari `docs/02-legacy-issues.md` dan seluruh baris bertanda `// [LEGACY]` di kode CI4.
2. Kelompokkan per risiko (`Kritis` / `Tinggi` / `Sedang` / `Kode Mati`), sertakan rekomendasi perbaikan dan dampaknya terhadap perilaku pengguna.
3. **Ajukan ke manusia/pemilik aplikasi** dan tunggu persetujuan sebelum menerapkan perbaikan yang mengubah perilaku yang terlihat pengguna.

### 2. Checklist Hardening Wajib
- [ ] **SQL Injection:**
  - Semua query harus memakai Query Builder (`->where(...)`, `->insert(...)`, `->update(...)`) atau parameter binding (`$this->db->query($sql, [$a, $b])`).
  - Pindai kode dengan grep untuk memastikan tidak ada concatenasi variabel `$this->request->get*` atau `$_POST`/`$_GET` ke string SQL.
  - Uji negatif: kirim input berisi tanda kutip `'` dan `--` di form login/search/CRUD → aplikasi harus aman (tidak crash SQL syntax error 500 dan tidak lolos autentikasi).
- [ ] **XSS (Cross-Site Scripting):**
  - Pastikan semua output variabel dari database atau input user di `app/Views/` memakai `esc($var)` (atau `esc($var, 'attr')`, `esc($var, 'js')`, `esc($var, 'url')` sesuai konteks).
  - Uji negatif: simpan teks `<script>alert(1)</script>` pada field nama/catatan → harus tampil sebagai teks biasa, tidak mengeksekusi script.
- [ ] **CSRF Protection:**
  - Aktifkan filter `csrf` di `app/Config/Filters.php` untuk seluruh request web state-changing (`POST`/`PUT`/`DELETE`).
  - Pastikan semua `<form method="post">` memuat `<?= csrf_field() ?>` dan seluruh AJAX `POST` mengirim token CSRF (perbarui hash token dari header/respons bila multi-request).
  - Kecualikan hanya endpoint API stateless/webhook eksternal (jika ada) dan dokumentasikan alasannya.
- [ ] **Auth, Session & Batasan DB Bersama:**
  - Pastikan seluruh route terproteksi dilindungi oleh `AuthFilter` di `Routes.php` (bukan cek manual yang mudah terlupa di sebagian controller).
  - Panggil `session()->regenerate()` setelah login berhasil.
  - Atur cookie session: `httponly = true`, `samesite = 'Lax'` (dan `secure = true` bila production sudah HTTPS).
  - **Aturan khusus DB bersama (mis. tabel `users` di `shared_ref`):**
    - Jika tabel user berada di DB bersama (read-only) atau dipakai bersama aplikasi legacy lain: **JANGAN** mengubah skema tabel maupun format hash password secara sepihak karena akan merusak login aplikasi lain!
    - Dokumentasikan hal ini di `MIGRASI_CI4.md`, jangan simpan password di cookie/session, aktifkan pembatasan percobaan login (throttling), dan pastikan koneksi login memakai HTTPS.
    - Jika tabel user eksklusif milik aplikasi ini saja, terapkan upgrade hash bertahap ke `password_hash(..., PASSWORD_DEFAULT)` saat user berhasil login.
- [ ] **Upload & Download File Aman:**
  - Simpan file upload di `writable/uploads/<modul>/` (di luar `public/`), **bukan** di folder yang dapat diakses langsung oleh web server.
  - Validasi ekstensi, ukuran maksimum, **dan MIME type asli** (`$file->getMimeType()`), lalu simpan dengan `$file->getRandomName()`. Pastikan daftar ekstensi/MIME yang diizinkan **selaras dengan cara UI merender file** (mis. kolom foto yang selalu dirender memakai tag `<img>` hanya boleh mengizinkan `jpg/jpeg/png`, bukan `pdf`).
  - Endpoint download wajib berada di balik `AuthFilter`, memvalidasi kepemilikan/akses, dan memakai `basename()` untuk mencegah *path traversal*.
- [ ] **Audit Read-Only DB Bersama:**
  - Grep seluruh pemakaian koneksi `shared_ref` (atau nama grup DB bersama) dan pastikan **hanya** melakukan `SELECT` (`get()`, `getRowArray()`, `getResultArray()`), tidak ada `insert`/`update`/`delete`/`query` tulis.
- [ ] **Production Safety & Error Handling:**
  - `CI_ENVIRONMENT = production` saat live; Debug Toolbar dinonaktifkan; `display_errors` mati; halaman error 404/500 tidak membocorkan stack trace, query SQL, atau kredensial.
  - Di `app/Config/Database.php`, setel `'DBDebug' => ENVIRONMENT !== 'production'` pada seluruh grup koneksi (`default`, `shared_ref`) sebagai pengaman berlapis.

---

## Bagian B — Build Paket & Deploy Production (Apache)

Pola standar server perusahaan: isi `public/` diratakan ke root folder deploy agar DocumentRoot web server langsung menunjuk root paket tanpa konfigurasi virtual host khusus, sementara `app/`, `vendor/`, dan `writable/` dilindungi `.htaccess`.

### 1. Langkah Build Paket Deploy (`build_deploy.sh` / `build_deploy.ps1`)
Salin template [htaccess.root](../templates/htaccess.root) ke `deploy/htaccess.root` di dalam repo proyek CI4, lalu buat skrip build yang **100% *self-contained*** di folder `deploy/` (hanya merujuk path relatif terhadap folder `deploy/` atau repo, **jangan** path absolut ke direktori `~/.gemini/` agar bisa dijalankan di laptop rekan tim mana pun):
1. Salin kode proyek ke folder output (`<app>_deploy`), **kecualikan:** `.env`, `.git`, `tests/`, `docs/`, `deploy/`, `phpunit*`, `*.md` internal, dan seluruh isi runtime `writable/logs/*.log`, `writable/session/*`, `writable/cache/*`, `writable/debugbar/*`, `writable/uploads/*` (pertahankan `index.html` placeholder pada folder `writable/*`).
2. Jalankan `composer install --no-dev --optimize-autoloader --no-interaction` di folder output.
3. Ratakan seluruh isi `public/` ke root folder output (kecuali `public/.htaccess` dan `public/robots.txt` bila diganti).
4. Ubah baris `require FCPATH . '../app/Config/Paths.php';` di `index.php` root menjadi `require FCPATH . 'app/Config/Paths.php';` dan verifikasi penggantiannya berhasil.
5. Salin `deploy/htaccess.root` menjadi `.htaccess` di root output (atur `SetEnv CI_ENVIRONMENT production` dan blokir berkas sensitif).
6. Pastikan folder `app/`, `vendor/`, dan `writable/` masing-masing memiliki `.htaccess` berisi `Require all denied` / `Deny from all` (syarat wajib: aset AdminLTE/BS4/JS berada di `public/assets/`, bukan di `vendor/`).
7. **Verifikasi lokal paket deploy:** uji folder output di Apache Laragon, pastikan halaman utama & aset tampil normal, dan akses HTTP ke `/.env`, `/app/Config/Database.php`, `/vendor/autoload.php`, `/writable/`, `/composer.json`, `/spark` semuanya menghasilkan **403 atau 404**.

### 2. Checklist Prasyarat Server & Cutover
**Sebelum jendela cutover:**
1. **Cadangkan** database production dan folder aplikasi lama; pastikan cadangan bisa dipulihkan.
2. Pastikan PHP 8.2/8.4 di server tujuan memiliki ekstensi wajib (`intl`, `mbstring`, `mysqli` atau `sqlsrv`, `curl`, `json`, `fileinfo`), `zlib.output_compression = Off` (CI4 menolak berjalan bila aktif), `session.auto_start = 0`, `mod_rewrite` & `mod_env` aktif, dan `AllowOverride` mengizinkan `.htaccess`.
3. **Minta DBA mengizinkan IP server baru (whitelist)** untuk user DB utama maupun user DB referensi bersama (`shared_ref`).
4. Buat `.env` production **langsung di server** (tidak pernah dikirim dari laptop atau masuk paket deploy) dengan akun DB berhak minimum.
5. Uji *smoke test* read-only (buka halaman login, login akun uji, buka halaman daftar/laporan baca) di server tujuan sebelum memindahkan trafik.

**Saat cutover & pasca-cutover:**
6. Salin file upload terbaru dari server lama ke `writable/uploads/` tepat sebelum pengalihan trafik.
7. Alihkan trafik (proxy / DNS / binding). Informasikan ke pengguna bahwa sesi aktif akan diminta login ulang 1 kali.
8. Uji simpan 1 transaksi kecil dengan akun uji yang disepakati, cek upload/unduh, dan pantau `writable/logs/`.
9. **Rencana rollback:** kembalikan routing/proxy ke aplikasi lama (skema database utama identik sehingga aplikasi lama tetap bisa membaca data; salin balik file upload baru bila sudah ada transaksi).

### 3. Dokumentasi Penutup (`MIGRASI_CI4.md`)
Buat `MIGRASI_CI4.md` di root proyek CI4 yang merangkum:
- Sumber legacy & daftar modul yang dimigrasi.
- Daftar koneksi DB (utama vs `shared_ref` read-only).
- Daftar perubahan perilaku / perbaikan keamanan yang disetujui di Stage 3.
- Hasil verifikasi akhir (Stage 1–3) & catatan khusus deploy/cutover.

# Panduan Migrasi: CodeIgniter 3 (PHP 5/7) → CodeIgniter 4 (PHP 8.2+/8.4)

Baca file ini **hanya** jika aplikasi sumber menggunakan CodeIgniter 3.

---

## 1. Pemetaan Konsep CI3 → CI4

| Komponen CI3 | Padanan *Boring CI4* | Catatan Penting |
|---|---|---|
| `application/controllers/` | `app/Controllers/` | Namespace `App\Controllers`, extend `BaseController`. |
| `application/models/` | `app/Models/` | Gunakan `$this->db->table(...)` atau `$this->db->query($sql, $params)`. |
| `application/views/` | `app/Views/` | Pecah layout master ke `app/Views/layouts/main.php` di Stage 1/2. |
| `application/hooks/` (`post_controller_constructor`) | `app/Filters/AuthFilter.php` atau `BaseController::initController()` | Jangan buat mekanisme hook manual. |
| `application/helpers/` | `app/Helpers/*_helper.php` | Muat dengan `helper(['nama'])` (tanpa akhiran `_helper`). |
| `$this->input->post('x')` / `get('x')` | `$this->request->getPost('x')` / `getGet('x')` | Di CI4 kembaliannya `null` bila key tidak ada (bukan selalu string). |
| `$this->session->userdata('k')` | `session()->get('k')` / `session('k')` | Penulisan flashdata: `session()->setFlashdata(...)` atau `->with(...)`. |
| `redirect('url')` | `return redirect()->to('/url');` | **WAJIB `return`!** `redirect()` di CI3 langsung `exit()`, sedangkan di CI4 hanya mengembalikan object Response. |
| `application/uploads/` | `writable/uploads/` | File upload privat wajib di luar `public/`. Unduh lewat controller dengan `$this->response->download(...)`. |
| `assets/`, `dok/`, `images/` di root | `public/assets/`, `public/dok/`, `public/images/` | Saat deploy, isi `public/` diratakan ke root web. |
| `application/language/` | `app/Language/` atau helper baca array terstruktur | Fungsi `lang('File.key')` di CI4 memakai dot notation. |
| `codeigniter-restserver` (`*_get`, `*_post`) | Controller API standar + route eksplisit di `Routes.php` | Jawab JSON via `$this->response->setJSON(...)`. |

---

## 2. Jebakan Nyata PHP 5/7 → PHP 8 & CI3 → CI4

Berdasarkan kasus nyata migrasi CI3 ke CI4 di production, periksa 7 hal ini sejak Stage 0–1:

1. **`TypeError` PHP 8 (di PHP 7 hanya Warning dan kode lanjut jalan):**
   - `count($x)` bila `$x` `null` → pastikan `count($x ?? [])` atau pastikan Model selalu mengembalikan array `[]`.
   - Operasi aritmetika pada string kosong/null (mis. `round($target / $week)`) → lakukan cast eksplisit `(float) $target` dan cek pembagi `> 0`.
   - `mktime()` atau `cal_days_in_month()` dengan argumen kosong/null di PHP 8 melempar error → validasi/normalisasi angka tanggal sebelum memanggil fungsi.
   - Akses array `$_GET['k']`, `$row[0]['col']` yang berpotensi kosong → gunakan `$this->request->getGet('k') ?? null` atau `$row[0]['col'] ?? null`.
2. **Kebocoran Koneksi Database (`Too many connections`) pada Multi-DB:**
   - Di CI3, memanggil `$this->load->database('hris', TRUE)` di dalam loop sering terasa aman karena objek langsung dibersihkan saat keluar scope. Di CI4, `Database::connect()` menyimpan referensi internal (dan objek `Connection` saling mereferensi dengan `Query` terakhir), sehingga koneksi baru bisa menumpuk sampai limit MySQL habis!
   - **Solusi wajib:** buka koneksi grup (`db_connect('shared_ref')`) **satu kali di luar loop** lalu gunakan ulang. Jika terpaksa membuka koneksi dinamis berulang, panggil `close()` / `gc_collect_cycles()`.
3. **Debug Toolbar CI4 Merusak Respons AJAX JSON Lama:**
   - Controller CI3 lama sering memakai `echo json_encode($data);` tanpa mengirim header `Content-Type: application/json`. Pada environment `development`, Debug Toolbar CI4 akan menyisipkan `<script>` HTML ke respons tersebut dan merusak `JSON.parse()` di jQuery.
   - **Solusi:** selalu pakai `return $this->response->setJSON($data);` di CI4. Selama uji parity Stage 1 terhadap endpoint legacy yang belum diubah, nonaktifkan filter `toolbar` sementara di `app/Config/Filters.php`.
4. **Redirect 301 Trailing-Slash / WWW Mengubah `POST` Menjadi `GET`:**
   - `.htaccess` bawaan CI4 memiliki aturan redirect 301 trailing-slash yang dapat mengubah request `POST` (mis. `/save/`) menjadi `GET` dan menghilangkan payload form.
   - **Solusi:** gunakan pola aturan rewrite tanpa 301 seperti di [htaccess.root](../templates/htaccess.root).
5. **`sql_mode` Lokal (`ONLY_FULL_GROUP_BY`):**
   - Banyak query CI3 lama menulis `GROUP BY` tanpa semua kolom non-agregat. Jika server production (mis. MariaDB lama) tidak mengaktifkan `ONLY_FULL_GROUP_BY` sedangkan Laragon lokal mengaktifkannya, puluhan query akan gagal di lokal.
   - **Tindakan Stage 0:** periksa `SELECT @@sql_mode;` di lokal dan samakan dengan server production sebelum menguji parity.
6. **Kompatibilitas Helper/Perilaku Kecil:**
   - `$this->db->where_in('col', $val)` di CI3 kadang menerima nilai tunggal atau `null`; di CI4 selalu pastikan argumen kedua adalah `array` tidak kosong (jika kosong, tangani eksplisit agar tidak menghasilkan SQL error).
   - Method controller lama bernama `validate()` akan bentrok dengan `CodeIgniter\Controller::validate()` → ganti nama method menjadi deskriptif (mis. `validateToken()`).
   - Jika ada file duplikat/cadangan di folder lama (mis. `*_backup.php`, `*_old.php`), **jangan** dimigrasi ke CI4 kecuali dipakai aktif di route (catat di `02-legacy-issues.md` sebagai kode mati). Jika harus ada sementara, masukkan ke `autoload.exclude-from-classmap` di `composer.json`.
7. **Sesi Saat Cutover:**
   - Format cookie/file session CI3 dan CI4 berbeda. Pastikan saat cutover nanti pengguna diberi tahu bahwa mereka perlu login ulang satu kali (kecuali ada kebutuhan SSO lintas aplikasi yang harus disepakati di Stage 0).

---

## 3. Strategi Verifikasi Stage 1 untuk CI3 → CI4

Karena keduanya berjalan di HTTP + PHP + Database yang sama, verifikasi CI3 → CI4 dapat dilakukan paling ketat:
1. **Differential HTTP/Playwright:** jalankan skenario yang sama ke URL CI3 (`DB_LAMA`) dan URL CI4 (`DB_CI4`), bandingkan status HTTP, redirect target, teks terlihat, dan tabel DB per aksi tulis.
2. **Differential Model/SQL (opsional untuk modul hitung berat):** jalankan method model CI3 vs CI4 pada database tiruan/salinan identik dan bandingkan nilai kembalian serta jumlah baris hasil query.
3. **Aturan batas:** perbedaan halaman error 500/404 bawaan framework (halaman kosong CI3 vs halaman error CI4) dicatat sebagai pengecualian framework yang disetujui—bukan dengan meniru halaman crash CI3.

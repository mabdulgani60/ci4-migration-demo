# Panduan Konversi: ASP.NET WebForms (VB.NET + Telerik/Ajax) → Boring CI4

Baca file ini **hanya** jika aplikasi sumber menggunakan ASP.NET WebForms (`.aspx`, `.aspx.vb`, `.master`, `Global.asax`, `web.config`).

---

## 1. Aturan Tegas: Dilarang Membangun Emulator WebForms

Di pendekatan lama, mencoba meniru siklus hidup WebForms (`__VIEWSTATE`, `__EVENTTARGET`, `RadAjaxManagerShim`, `MySqlCommandShim`, `DataTableShim`, `DOMXPath` HTML slicer) menghasilkan kode yang sangat sulit dipahami programmer junior.

**Aturan baku:**
- **Jangan** membuat `BasePageController` yang mensimulasikan `IsPostBack` / `ViewState` / `Page_Load`.
- **Terjemahkan maksud bisnis pengguna** ke request HTTP biasa (`GET` untuk tampil, `POST` untuk ubah data, `GET/POST JSON` untuk dropdown/lookup dinamis) dengan **AdminLTE / Bootstrap 4 + jQuery + DataTables**.

---

## 2. Pemetaan Paradigma WebForms / Telerik → Boring CI4

| Fitur WebForms / VB.NET | Padanan *Boring CI4* | Catatan |
|---|---|---|
| `MasterPage` (`.master`) + `ContentPlaceHolder` | `app/Views/layouts/main.php` + `$this->renderSection('content')` | Cek kondisi login di `AuthFilter` (pengganti cek session di `MasterPage.Page_Load`). |
| `Page_Load` (`If Not IsPostBack`) | Method `index()` (`GET`) di Controller | Muat data awal + kirim ke View. |
| `btnSave_Click` / `ServerClick` | `<form method="post" action="...">` atau `$.post(...)` ke method `save()` | Satu aksi = satu method & satu route eksplisit. |
| `ViewState("id")` / `ViewState("mode")` | `<input type="hidden" name="id">`, parameter URL, atau `session()` | **Dilarang keras** menyimpan data biner/BLOB atau seluruh isi tabel grid di hidden input/ViewState! |
| `MultiView` / `Panel` (ganti mode List ↔ Form) | Modal Bootstrap 4, Tab Bootstrap, atau halaman terpisah (`/modul` & `/modul/form`) | Pilih pola paling sederhana (modal untuk form kecil, halaman terpisah untuk form kompleks). |
| `RadGrid` / `GridView` (`NeedDataSource`, `ItemCommand`) | Tabel HTML Bootstrap 4 + **DataTables** + tombol Edit/Hapus eksplisit | Paging, search, dan sort ditangani DataTables (client-side untuk data kecil, server-side DataTables bila ribuan baris). |
| `RadComboBox` / `DropDownList` (`AutoPostBack=True`) | `<select class="form-control">` + jQuery `.on('change', ...)` | Panggil endpoint `GET /modul/options?...` (JSON) untuk mengisi dropdown anak tanpa reload seluruh halaman. |
| `RadAsyncUpload` + kolom BLOB | `<input type="file">` + `$this->request->getFile('file')` | Jika DB lama menyimpan biner di kolom `BLOB`, tetap simpan ke kolom `BLOB` pada Stage 1–2 agar skema & rollback tidak terganggu. |
| `DownloadAttch.aspx` / `Response.BinaryWrite` | Controller `download($id)` dengan `$this->response->setHeader(...)` | Pastikan cek login & validasi ID sebelum mengirim biner. |
| `RadAjaxManager1.Alert("...")` / `RegisterStartupScript` | `session()->setFlashdata('success'/'error', ...)` atau modal alert Bootstrap | Untuk aksi AJAX JSON, kembalikan `{ ok: true, message: "..." }` lalu tampilkan alert JS. |

---

## 3. Jebakan Khas VB.NET → PHP 8

Saat membaca `.aspx.vb` dan memindahkan logikanya ke PHP 8, periksa hal-hal berikut:

1. **Kredensial tertinggal di `web.config` (termasuk di komentar):**
   - `web.config` sering menyimpan connection string production di bagian `<connectionStrings>` atau `<appSettings>` yang dikomentari `<!-- ... -->`. Bersihkan seluruhnya saat Stage 0.
2. **Perbandingan string VB.NET default *Case-Insensitive* (`Option Compare Text` / `=` pada string tertentu):**
   - Periksa apakah kode VB memakai `=` yang tidak peka huruf besar-kecil (mis. bandingkan kode role `'Admin'` vs `'admin'`) atau `String.Equals(..., OrdinalIgnoreCase)`. Di PHP `===` peka huruf besar-kecil; gunakan `strcasecmp()` bila perlu identik.
3. **Indeks string `Mid()` dan tanggal:**
   - `Mid(str, start, len)` di VB dimulai dari **indeks 1**, sedangkan `substr($str, $start, $len)` di PHP dimulai dari **indeks 0**.
   - Format tanggal regional (`dd/MM/yyyy` vs `yyyy-MM-dd`) di parser `CDate()` / `DateTime.ParseExact()`: samakan parsing eksplisit dengan `DateTimeImmutable::createFromFormat()`.
4. **`Nothing`, `DBNull.Value`, dan nilai default:**
   - Cek bagaimana VB menangani `IsDBNull(row("kolom"))` → di PHP array hasil DB berisi `null` atau `''`. Gunakan `?? ''` atau `?? null` secara sadar agar tidak mengubah aturan validasi lama.
5. **Pembulatan (`Math.Round` / `CInt`):**
   - VB.NET default memakai *banker's rounding* (`RoundHalfToEven`) sedangkan `round()` PHP default memakai `PHP_ROUND_HALF_UP`. Bila ada modul hitung keuangan/skor, samakan mode pembulatan (`PHP_ROUND_HALF_EVEN`) dan catat di kontrak perilaku!
6. **SQL berparameter `@param` (`AddWithValue`) & SQL tergabung (`&`):**
   - Di Stage 1: jika kode lama menggabung string SQL langsung dengan input (`"WHERE user = '" & tbUser.Text & "'"`), putuskan di Stage 0 atau beri tag `// [LEGACY]` jika bug kutipnya sengaja dipertahankan sementara hingga Stage 3. Untuk parameter `AddWithValue("@x", val)`, langsung gunakan binding CI4 (`$this->db->query($sql, ['x' => $val])` atau `?`).
   - Untuk nilai biner BLOB pada `AddWithValue`, di PHP/CI4 cukup kirim string biner `file_get_contents($file->getTempName())` lewat Query Builder / parameter binding (jangan format literal hex manual kecuali terbukti driver memerlukannya).

---

## 4. Strategi Verifikasi Stage 1 untuk WebForms → CI4

1. **Jangan memakai selektor ID ASP.NET (`#ctl00_MainContent_tbName`) di skrip Playwright.**
   - Gunakan selektor berbasis **peran, label, placeholder, atau teks tombol/menu** (`getByRole`, `getByLabel`, `getByText`, `locator('tr', { hasText: '...' })`) sehingga skrip uji yang sama persis dapat dijalankan pada ASP.NET lama maupun CI4 baru.
2. **Perbandingan mekanis:**
   - Jalankan skrip Playwright identik terhadap `URL_LAMA` (`DB_LAMA`) dan `URL_CI4` (`DB_CI4`) dari baseline DB yang identik.
   - Rekam **delta tabel DB per aksi tulis** memakai **snapshot JSON per baris/kolom + `OCTET_LENGTH:MD5(kolom_blob)` untuk kolom BLOB + masking kolom timestamp** (jauh lebih tajam daripada sekadar `CHECKSUM TABLE`), bersama teks/pesan terlihat, kontrol utama, dan dialog.
   - Perbedaan halaman error 500/404 bawaan IIS vs CI4 dicatat sebagai pengecualian yang disetujui; seluruh perbedaan bisnis atau DB wajib 0 selisih.

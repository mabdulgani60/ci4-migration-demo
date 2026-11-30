# Panduan Konversi: VB6 Desktop & VB.NET WinForms → Boring CI4

Baca file ini **hanya** jika aplikasi sumber berupa aplikasi desktop VB6 (`.vbp`, `.frm`, `.bas`, `.cls`) atau VB.NET WinForms (`.vbproj`, `.vb`, `.Designer.vb`).

Konversi Desktop → Web CI4 adalah **perubahan paradigma** (*stateful single-user desktop* → *stateless multi-user HTTP*). Jangan memaksa struktur form/event desktop menjadi struktur controller PHP 1:1.

---

## 1. Cara Membedah Sumber Desktop di Stage 0

1. **Baca file proyek dulu (`.vbp` atau `.vbproj`):**
   - Catat seluruh daftar `Form`, `Module` (`.bas` / `Module`), `Class` (`.cls`), serta **referensi ActiveX/OCX/COM/DLL** (mis. Crystal Reports `craxdrt`, `MSFlexGrid`, `MSCOMM32`, `Excel.Application`, `ADODB`).
2. **Pisahkan deklarasi UI dari logika:**
   - **VB6 `.frm`:** bagian atas (`VERSION` s/d `Attribute VB_...`) adalah layout kontrol; kode bisnis ada di bawah baris `Attribute VB_Exposed` (event `Sub cmdSimpan_Click()`, dll.).
   - **WinForms:** fokus baca `FormX.vb` (logika) dan gunakan `FormX.Designer.vb` hanya untuk mengetahui nama kontrol, properti `MaxLength`, `Visible`, `Enabled`, serta tabel/kolom yang terikat (`DataPropertyName`).
3. **Lacak seluruh State Global (`.bas` / `Shared` / `Module`):**
   - Variabel `Public gUserID`, `Public gCabang`, `Public gPeriode` di VB6/WinForms bersifat per-komputer. Di aplikasi web PHP, variabel global antar-request tidak ada dan **variabel static/file bersama akan bercampur antar user**. Semua state sesi user wajib dipindah ke `session()`.

---

## 2. Pemetaan Paradigma Desktop → Boring CI4 (AdminLTE/BS4)

| Pola VB6 / WinForms | Padanan *Boring CI4* | Catatan |
|---|---|---|
| `MDIForm` + `Menu` / `MenuStrip` | Sidebar & Navbar AdminLTE (`layouts/main.php`) | Kelompokkan menu sama dengan menu desktop agar user tidak bingung. |
| Form Master tunggal (`TextBox` + `Add/Edit/Delete`) | Halaman Daftar (DataTables) + Modal/Form POST | Tampilkan daftar + tombol Tambah/Edit/Hapus yang jelas. |
| Form Master-Detail (`MSFlexGrid` / `DataGridView` editable) | Form header + tabel baris dinamis (jQuery) + simpan `POST` dalam 1 transaksi DB | Gunakan `$this->db->transStart()` / `transComplete()` saat menyimpan header + detail sekaligus. |
| `LostFocus` / `Leave` / `KeyPress(vbKeyReturn)` untuk auto-isi nama barang/karyawan | jQuery `.on('blur change', ...)` ke endpoint `GET /api-internal/...` (JSON) | Jika user ketik kode lalu pindah kolom, AJAX mengisi nama/harga tanpa reload form. |
| Form Popup Pencarian (`frmCari.Show vbModal`) | Modal Bootstrap 4 + DataTables AJAX pencarian | Klik baris di modal langsung mengisi input form induk. |
| `MsgBox` (`vbYesNo`, `vbInformation`, `vbCritical`) | `confirm()` / Modal Bootstrap / Flashdata alert | Pastikan teks pesan dan kondisi cabang `Yes/No` persis sama. |
| `Timer` (`tmrRefresh_Timer`) | `setInterval` jQuery `fetch`/`$.get` (hanya jika memang dibutuhkan) | Evaluasi di Stage 0 apakah polling otomatis masih diperlukan di web. |
| `App.Path` / file `.ini` / Registry (`GetSetting`) | `.env` atau tabel konfigurasi di database | Jangan simpan konfigurasi user di file `.ini` lokal server. |

---

## 3. Daftar Keputusan Wajib Stage 0 (Dilarang Ditebak AI)

Untuk aplikasi desktop, butir berikut **wajib ditanyakan ke pemilik aplikasi/atasan** di Gerbang 0 sebelum mulai Stage 1:

1. **Laporan & Cetak:**
   - Apakah memakai Crystal Reports (`.rpt`), DataReport, RDLC, atau cetak langsung ke printer (`Printer.Print`)?
   - Pilihan pengganti di CI4: tampilan cetak HTML/CSS `@media print` (Ctrl+P), export PDF (`dompdf`/`mpdf`), atau cetak struk/dot-matrix (raw/ESC-POS via service cetak lokal atau PDF).
2. **Integrasi Excel / File Lokal:**
   - Banyak kode VB memanggil `CreateObject("Excel.Application")` untuk export/import. Di server Linux/web tanpa Excel terpasang, ganti dengan `phpoffice/phpspreadsheet` (upload file dari browser, hasil download `.xlsx`).
3. **Hardware & Akses Sistem Lokal:**
   - **Barcode scanner:** tipe *keyboard-wedge* (USB seperti keyboard) **langsung jalan** di input browser (tangkap tombol `Enter`); tipe serial COM (`MSComm`) butuh jembatan Web Serial API atau alat pengganti.
   - **Timbangan / printer khusus / baca folder jaringan (`\\server\share`):** konfirmasi apakah tetap dipakai, diganti upload manual, atau di luar lingkup migrasi web.
4. **Database Desktop:**
   - Jika sumber memakai **SQL Server** (`ADODB` / `SqlConnection`), konfigurasikan driver `SQLSRV` di CI4 (`Config/Database.php`) dan pastikan query tidak memakai fungsi khusus T-SQL yang berbeda jika DB juga dipindahkan.
   - Jika sumber memakai **Microsoft Access (`.mdb`/`.accdb`)**, putuskan di Stage 0 apakah datanya dimigrasi dulu ke MySQL/SQL Server karena CI4 production tidak dirancang memakai `.mdb` multi-user.
5. **Autentikasi:**
   - Jika VB lama mengandalkan `Environ("USERNAME")` (login Windows otomatis) tanpa form login, atau memakai tabel user di **DB bersama (read-only)**, putuskan mekanisme login web di Stage 0.

---

## 4. Jebakan Khas Kode VB6 / WinForms → PHP 8

1. **`On Error Resume Next` & `On Error GoTo`:**
   - Kode VB6 sering menelan error diam-diam dengan `On Error Resume Next`. Baca teliti setiap bloknya di Stage 0: apakah itu memang mengabaikan kasus tertentu (mis. record belum ada) atau menutupi bug? Jangan langsung menulis `try {} catch (\Throwable $e) {}` kosong tanpa catatan di `01-behavior-contract.md`.
2. **`Option Base 1` & Array VB6 (`ReDim Preserve`):**
   - Cek apakah modul VB6 memiliki `Option Base 1` (indeks array mulai 1). PHP selalu mulai dari indeks `0`.
3. **Tipe `Currency` / `Decimal` untuk Uang:**
   - Jangan memakai `float` mentah jika kode VB memakai `Currency` atau `Decimal` dengan kalkulasi pajak/diskon bertingkat; gunakan fungsi `bcadd`/`bcmul`/`bcsub`/`bcdiv` atau bilangan bulat sen agar tidak terjadi selisih pembulatan 1 rupiah.
4. **`Val()`, `Mid()`, `Format()`, `IIf()`:**
   - `Val("123abc")` di VB menghasilkan `123`; `(float) "123abc"` di PHP 8 bisa berbeda perilakunya bila string non-numerik → tulis parsing eksplisit bila input kotor sering masuk.
   - `Mid(s, 1, 3)` (1-based) → `substr($s, 0, 3)` (0-based).
   - `IIf(cond, a, b)` di VB **selalu mengevaluasi kedua cabang `a` dan `b`** sebelum memilih; di PHP ternary `cond ? a : b` bersifat *short-circuit*. Cek efek sampingnya!
5. **`ADODB.Recordset` Loop & Mutasi:**
   - Pola `Do While Not rs.EOF ... rs.MoveNext Loop` → `foreach ($rows as $row)`. Waspadai jika di dalam loop VB ada `rs.Edit` / `rs.Update` langsung pada cursor atau filter `rs.Filter = ...`.

---

## 5. Strategi Verifikasi Stage 1 untuk Desktop → CI4 *(Non-Playwright pada App Lama)*

Karena aplikasi VB6/WinForms tidak berjalan di browser, jangan paksakan Playwright pada aplikasi lama. Gunakan **Data & Business-Rule Contract Harness**:

1. **Siapkan skenario kontrak bernomor** di `docs/01-behavior-contract.md` yang mencakup kasus normal, batas (*edge case* desimal/pembulatan/stok nol), dan kasus gagal (input kosong, hak akses ditolak).
2. **Jalankan di kedua sisi dari baseline DB yang sama (`DB_LAMA` dan `DB_CI4`):**
   - Di aplikasi VB (`DB_LAMA`): manusia atau skrip uji menjalankan input skenario → rekam **delta baris DB sebelum & sesudah** (per skenario/aksi tulis) + screenshot/output PDF/Excel.
   - Di aplikasi CI4 (`DB_CI4`): jalankan skenario yang sama via Playwright atau HTTP test → rekam **delta baris DB** + output layar/PDF/Excel.
3. **Bandingkan secara mekanis:**
   - Tabel yang berubah, jumlah baris, dan nilai kolom hasil kalkulasi harus **identik** (selain kolom timestamp `created_at`/`updated_at` atau nomor urut auto-increment jika di-reset).
   - Output file export (Excel/CSV/PDF) diperiksa isi datanya (kolom, rumus/total, urutan baris).

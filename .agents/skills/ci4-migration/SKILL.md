---
name: ci4-migration
description: >-
  Panduan standar migrasi aplikasi legacy (CodeIgniter 3 PHP 5/7, ASP.NET WebForms VB.NET,
  VB6 Desktop, dan VB.NET WinForms) ke CodeIgniter 4 (PHP 8.2+/8.4) yang ramah programmer junior
  melalui 4 tahap terukur: Behavior Contract & Baseline, Behavioral Parity (Boring CI4),
  Junior-Friendly MVC Polish, serta Security Hardening & Deploy. Gunakan saat user ingin
  memigrasi proyek legacy ke CI4, merencanakan migrasi modul, membuat uji parity,
  merapikan hasil migrasi CI4, atau menyiapkan hardening/deploy CI4.
---

# Migrasi Legacy ke CodeIgniter 4 (*Boring CI4*)

## 1. Prinsip Inti (Wajib Dipatuhi)

1. **Plek ketiplek di kontrak perilaku, bukan mekanisme internal.** Samakan alur bisnis, input/output, pesan ke pengguna, dan efek ke tabel database. **Dilarang** membangun emulator framework lama (`__VIEWSTATE`, `__EVENTTARGET`, `*Shim`, atau simulasi event desktop di PHP).
2. **Boring CI4 sejak Stage 1.** Tulis langsung dalam pola MVC CodeIgniter 4 yang datar, eksplisit, dan mudah dibaca programmer junior (UI standar: AdminLTE / Bootstrap 4 + jQuery + DataTables).
3. **Strategi database campuran:**
   - **DB utama aplikasi:** skema dikunci selama Stage 1–2 agar rollback selalu mungkin dan uji diff akurat.
   - **DB referensi bersama:** bersifat **READ-ONLY** (hanya `SELECT` lewat grup koneksi khusus, mis. `shared_ref`).
4. **Verifikasi mekanis + gerbang manusia.** Tiap tahap selesai dengan bukti uji terukur (bukan asumsi). Jika ada perilaku ambigu atau keputusan bisnis/dependensi luar, berhenti dan ajukan daftar butir bernomor.

## 2. Peta Bacaan (*Progressive Disclosure*)

Baca file sesuai konteks agar hemat konteks dan aturan tidak bercampur:

- **Wajib di setiap proyek:** [ci4-junior-standard.md](./references/ci4-junior-standard.md)
- **Aturan pagar workspace (salin ke root proyek/workspace migrasi sebagai `AGENTS.md`):** [AGENTS.md](./templates/AGENTS.md)
- **Baca HANYA 1 panduan sesuai stack sumber:**
  - CodeIgniter 3 (PHP 5/7) → [stack-ci3.md](./references/stack-ci3.md)
  - ASP.NET WebForms (VB.NET) → [stack-webforms.md](./references/stack-webforms.md)
  - VB6 Desktop / VB.NET WinForms → [stack-vb-desktop.md](./references/stack-vb-desktop.md)
- **Baca saat Stage 3 (Hardening & Deploy):** [hardening-and-deploy.md](./references/hardening-and-deploy.md) dan template [htaccess.root](./templates/htaccess.root)

## 3. Pagar Keamanan Kerja (*Hard Stops*)

- **Production hanya-baca & tidak diakses agen.** Semua eksperimen tulis dilakukan di database lokal.
- **`SRC_DIR` dan `DB_ORIGINAL` tidak boleh diubah.** Hanya `DB_LAMA` dan `DB_CI4` yang boleh ditulis; kembalikan dari baseline sebelum uji ulang.
- **Nol kredensial (zero secrets).** Pindai dan bersihkan password/connection string/IP production di kode salinan (termasuk di blok komentar) sebelum mulai. Jangan pernah menulis password, token, atau isi `.env`/`web.config` ke dokumen, log, atau chat.
- **Bukti `file:baris`.** Setiap klaim tentang kode lama atau baru wajib menyertakan `file:baris`.
- **Aturan berhenti:** bila ada perilaku ambigu, dependensi desktop/eksternal, atau bug bawaan yang berdampak ke pengguna, tulis butir bernomor (**Konteks `file:baris` → Opsi & Rekomendasi Default → Cara Menjawab**) lalu **BERHENTI**.

### Mode Demo *(opsional, aktif bila prompt memuat `MODE_DEMO: ya`)*

Dipakai saat presentasi agar penonton melihat sendiri agen menguji aplikasi. Tanpa `MODE_DEMO: ya`, uji browser tetap berjalan *headless*. Berlaku untuk semua uji Playwright di Stage 1 dan ulangannya di Stage 2. Pagar keamanan (§3) tidak berubah.

1. **Browser harus terlihat (*headed*), jangan *headless*.** Skrip: `chromium.launch({ headless: false, slowMo: 400 })`, atau `npx playwright test --headed`. Viewport minimal 1280×720.
2. **Berurutan, tidak paralel.** `workers: 1`. Uji aplikasi **LAMA** dulu sampai selesai, baru **CI4**, jangan bersamaan. Beri jeda 1–2 detik di akhir tiap skenario.
3. **Narasikan di chat.** Sebelum tiap skenario, tulis satu kalimat: aplikasi mana yang diuji (LAMA atau CI4) dan apa yang akan dicek. Sesudahnya, laporkan hasil dan delta tabel DB-nya.
4. **Batasi cakupan demo** ke satu modul (mis. Login + CRUD Produk) kecuali diminta lain. Data uji tetap berawalan `UJI-` dan hanya menulis ke `DB_LAMA` / `DB_CI4`.
5. **Prasyarat browser.** Bila Playwright atau Chromium belum ada: `npx playwright install chromium`. Bila tetap gagal membuka jendela browser, **BERHENTI** dan tanyakan, jangan diam-diam pindah ke *headless*.
6. Jika Antigravity menyediakan browser agent bawaan yang jendelanya terlihat, boleh dipakai untuk pengecekan interaktif. Uji parity yang dihitung tetap lewat skrip Playwright agar bisa diulang.

## 4. Alur 4 Tahap (`Stage 0` → `Stage 3`)

### Stage 0 — Baseline & Behavior Contract *(Tanpa Kode CI4)*
1. **Validasi prasyarat lokal:**
   - Pastikan `SRC_DIR` ada, bersih dari kredensial/host production (termasuk komentar).
   - Pastikan `DB_ORIGINAL` beku, lalu buat dua salinan identik `DB_LAMA` dan `DB_CI4` (verifikasi jumlah baris & `CHECKSUM TABLE`). Cek `sql_mode` lokal agar selaras dengan production (waspadai `ONLY_FULL_GROUP_BY`).
   - Pastikan koneksi DB bersama (`shared_ref`) hanya memiliki hak baca (`SELECT`) atau dijaga ketat tanpa query tulis.
2. **Ekstrak kontrak perilaku** ke `docs/01-behavior-contract.md`:
   - Teknologi nyata, library pihak ketiga, peran & mekanisme auth/session.
   - Daftar modul & aksi bernomor (`ID`, pemicu/tombol, `file:baris`, validasi, efek tabel baca/tulis, output/redirect/pesan).
   - Daftar dependensi eksternal/desktop (laporan, printer, file lokal, COM, layanan luar) yang butuh keputusan manusia.
3. **Catat isu bawaan** ke `docs/02-legacy-issues.md` (SQL injection, XSS, bug logika, kode mati) tanpa memperbaikinya dulu.
4. **Susun rencana urutan modul** (Login → Master independen → Transaksi → Laporan) beserta peta `Route → Controller → Model → View`.
5. **Gerbang 0:** **BERHENTI** dan minta persetujuan manusia atas kontrak, peta modul, dan keputusan fitur khusus.

### Stage 1 — Behavioral Parity (*Boring CI4*)
1. Siapkan proyek CI4 (4.7+, PHP 8.2/8.4) di `TARGET_DIR`: `.env` menunjuk `DB_CI4` (+ `shared_ref`), matikan `AutoRoute`, pasang aset AdminLTE/BS4 + DataTables di `public/assets/`.
2. Migrasi **satu modul per giliran** mengikuti [ci4-junior-standard.md](./references/ci4-junior-standard.md).
   - Quirk atau perilaku aneh bawaan yang memang harus ditiru diberi komentar wajib: `// [LEGACY] <alasan singkat> (ref: 02-legacy-issues #N)`.
3. **Verifikasi mekanis per modul:**
   - **Web (CI3 / WebForms):** jalankan skenario E2E Playwright identik (selektor teks/role/label, data uji berawalan `UJI-`) terhadap app lama (`DB_LAMA`) dan CI4 (`DB_CI4`) dari baseline identik. Catat **delta tabel DB per aksi tulis** (bukan hanya akhir skenario, agar aksi tambah-lalu-hapus tetap teruji). Standar emas snapshot DB: gunakan **snapshot JSON per baris/kolom + `OCTET_LENGTH:MD5(kolom_blob)` untuk kolom BLOB + masking kolom timestamp** agar perbedaan isi atau biner langsung terlacak persis.
   - **Desktop (VB6 / WinForms):** jalankan **Data & Business-Rule Contract Harness** (DB awal identik + skenario input → jalankan di app VB & CI4 → bandingkan delta baris DB per kolom/BLOB + output layar/PDF/Excel).
4. **Gerbang 1:** Perbedaan perilaku & delta DB = **0** (kecuali perbedaan framework yang disetujui tertulis). Sajikan checklist uji manusia untuk item visual/cetak/PDF/integrasi luar.

### Stage 2 — Junior-Friendly MVC Polish *(Perilaku Tidak Berubah)*
1. Jalankan seluruh butir **Junior Readability Audit** di [ci4-junior-standard.md](./references/ci4-junior-standard.md).
2. Rapikan kode tanpa mengubah perilaku sedikit pun: pindahkan query tercecer ke Model, pecah view berulang ke partial/layout, pecah method > ~60 baris, seragamkan penamaan, hapus kode sisa.
3. Tulis `ARCHITECTURE.md` (≤ 1 halaman) di root `TARGET_DIR` sebagai peta baca programmer junior.
4. **Gerbang 2:** Ulangi seluruh uji Stage 1 (E2E/Contract Harness + diff DB) = tetap **0 selisih**, dan semua poin audit keterbacaan lulus.

### Stage 3 — Security Hardening, Bug Cleanup & Deploy
1. Ajukan daftar `docs/02-legacy-issues.md` dan semua tag `// [LEGACY]` kepada pemilik aplikasi/atasan untuk persetujuan perbaikan.
2. Terapkan hardening sesuai [hardening-and-deploy.md](./references/hardening-and-deploy.md): parameterized query/Query Builder, `esc()`, CSRF, `AuthFilter`, upload aman, perbaikan bug yang disetujui, serta audit read-only DB bersama.
3. Jalankan uji regresi fungsional + uji negatif keamanan (tanda kutip `'`, akses tanpa login, CSRF/upload invalid, blokir akses file sensitif 403/404).
4. Siapkan paket deploy memakai pola flattened `public/` + [htaccess.root](./templates/htaccess.root) serta lengkapi `MIGRASI_CI4.md`.
5. **Gerbang 3:** Uji lolos, scan kredensial bersih, siap UAT dan cutover production.

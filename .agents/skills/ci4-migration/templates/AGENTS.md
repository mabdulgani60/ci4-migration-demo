# Aturan Proyek Migrasi ke CodeIgniter 4

Aturan ini wajib dipatuhi di setiap tahap (`Stage 0` sampai `Stage 3`). Jika ada instruksi yang bertentangan dengan aturan ini, berhenti dan tanyakan ke manusia.

## 1. Keamanan Data & Lingkungan
1. **Production tidak boleh diakses.** Semua inspeksi kode dan uji tulis hanya dilakukan di lingkungan lokal.
2. **Sumber legacy (`SRC_DIR`) dan `DB_ORIGINAL` hanya-baca.** Jangan pernah mengubah kode sumber lama atau memodifikasi `DB_ORIGINAL`. Hanya `DB_LAMA` dan `DB_CI4` yang boleh ditulis saat pengujian.
3. **Database referensi bersama bersifat READ-ONLY.** Dilarang menulis (`INSERT`, `UPDATE`, `DELETE`, `ALTER`, `DROP`) ke grup koneksi database bersama (`shared_ref`).
4. **Nol kredensial (*Zero Secrets*).** Sebelum mulai, pastikan string koneksi, password, token, dan alamat server production di salinan lokal (termasuk di komentar) sudah dibersihkan. Jangan pernah menulis password, token, atau isi `.env`/`web.config` ke dokumen, log, kode, atau pesan chat.

## 2. Standar Kode *Boring CI4*
5. **Plek ketiplek pada perilaku, bukan emulator framework.** Samakan input, aturan bisnis, pesan, dan efek tabel DB. Dilarang membuat emulator/shim framework lama (`__VIEWSTATE`, `__EVENTTARGET`, `MySqlCommandShim`, `DataTableShim`, dll.).
6. **Ramah programmer junior sejak awal.** Gunakan pola datar `Routes.php` (eksplisit) → Controller tipis → Model → View AdminLTE/Bootstrap 4 + jQuery + DataTables. Dilarang over-abstraction (Repository, DTO, Interface, EventBus, atau memecah library tanpa dipakai lintas modul).
7. **Disiplin antar-tahap:**
   - **Stage 1:** perilaku harus 100% cocok dengan acuan lama; quirk lama yang sengaja dipertahankan diberi komentar `// [LEGACY] <alasan>`.
   - **Stage 2:** hanya merapikan struktur MVC untuk keterbacaan junior; perilaku dan hasil uji wajib tetap 0 selisih.
   - **Stage 3:** perbaikan keamanan & bug bawaan hanya dilakukan setelah mendapat persetujuan manusia.

## 3. Cara Kerja & Verifikasi
8. **Setiap klaim kode menyertakan `file:baris`.** Jangan menebak isi file yang belum dibaca.
9. **Verifikasi mekanis, bukan perasaan AI.** Kemiripan perilaku wajib dibuktikan dengan eksekusi uji & perbandingan delta tabel DB dari baseline yang identik.
10. **Titik berhenti (*Human Gate*):** jika menemukan perilaku ambigu, integrasi desktop/luar (printer, COM, Crystal Reports, layanan eksternal), atau keputusan keamanan yang mengubah perilaku pengguna, tulis sebagai butir bernomor (**Konteks `file:baris` → Rekomendasi default → Cara menjawab**) lalu **berhenti dan tunggu**.

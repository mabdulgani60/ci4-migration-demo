# Skill Migrasi Legacy ke CodeIgniter 4 (`ci4-migration`)

Skill siap pakai untuk memandu agentic AI (Antigravity maupun Claude Code) memigrasi aplikasi **CodeIgniter 3**, **ASP.NET WebForms (VB.NET)**, **VB6 Desktop**, dan **VB.NET WinForms** ke **CodeIgniter 4** dengan hasil kode yang **sederhana dan mudah dipelihara programmer junior**.

## Pendekatan: *Behavioral Parity* + *Boring CI4*

1. **Samakan perilaku bisnis, bukan cara kerja internal framework lama.** Tidak ada lagi emulator `__VIEWSTATE`/`__EVENTTARGET` atau `*Shim` di dalam PHP, sekaligus dilarang *over-abstraction* (Repository, DTO, atau pecahan library berlapis).
2. **Standar UI & MVC seragam sejak awal:** `Routes.php` eksplisit → Controller tipis → Model → View **AdminLTE / Bootstrap 4 + jQuery + DataTables**.
3. **Sadar database campuran:** DB utama dikunci skemanya selama Stage 1–2 agar aman rollback; DB referensi bersama dijaga ketat sebagai **READ-ONLY** (`SELECT` saja).
4. **4 Tahap Terukur:**
   - **Stage 0:** Baseline DB & *Behavior Contract* (tanpa kode CI4, berhenti minta persetujuan manusia).
   - **Stage 1:** *Behavioral Parity* per modul + uji mekanis (Playwright E2E + delta DB per aksi untuk web; *Contract Harness* + delta DB untuk VB Desktop).
   - **Stage 2:** *Junior-Friendly MVC Polish* + *Readability Audit* + `ARCHITECTURE.md` (tetap 0 selisih).
   - **Stage 3:** *Security Hardening*, pembersihan bug disetujui, & paket deploy production.

## Isi Paket

```text
ci4-migration-skill/
├── README.md
└── skills/ci4-migration/
    ├── SKILL.md                          # Orkestrator Stage 0–3
    ├── references/
    │   ├── ci4-junior-standard.md        # Standar "Boring CI4" + contoh modul utuh + audit
    │   ├── stack-ci3.md                  # Pemetaan & jebakan nyata CI3 -> CI4 (PHP 8)
    │   ├── stack-webforms.md             # Konversi WebForms/Telerik -> CI4 biasa
    │   ├── stack-vb-desktop.md           # Konversi VB6/WinForms -> Web CI4 + uji kontrak
    │   └── hardening-and-deploy.md       # Checklist Stage 3 + pola build deploy Apache
    └── templates/
        ├── AGENTS.md                     # Aturan pagar workspace proyek migrasi
        └── htaccess.root                 # Template .htaccess deploy flattened public/
```

## Cara Pasang untuk Tim

Salin folder `skills/ci4-migration/` ke salah satu lokasi berikut:

- **Antigravity (Global — otomatis aktif di semua proyek pada laptop Anda):**
  `~/.gemini/config/skills/ci4-migration/` (Windows: `C:\Users\<User>\.gemini\config\skills\ci4-migration\`)
- **Antigravity (Per Proyek / Git repo bersama):**
  `<root-workspace-proyek>/.agents/skills/ci4-migration/`
- **Claude Code:**
  `~/.claude/skills/ci4-migration/` atau `<root-workspace-proyek>/.claude/skills/ci4-migration/`

*(Opsional)* Salin `skills/ci4-migration/templates/AGENTS.md` ke root folder kerja migrasi Anda agar pagar keamanan selalu terbaca otomatis oleh agen.

## Contoh Prompt Singkat Memulai Proyek Baru (Stage 0)

Tidak perlu copy-paste prompt panjang. Buka percakapan baru dan cukup kirim detail proyek seperti contoh berikut:

```text
Gunakan skill ci4-migration untuk Stage 0 proyek migrasi berikut:
- Stack sumber : vb6-desktop (atau: ci3 | aspnet-webforms | winforms)
- SRC_DIR      : D:/laragon/www/NamaAppLama (read-only)
- TARGET_DIR   : D:/laragon/www/NamaAppLama-ci4
- DB_ORIGINAL  : db_app_orig
- DB_LAMA      : db_app_lama
- DB_CI4       : db_app_ci4
- DB_SHARED_RO : db_referensi_bersama (read-only, kosongkan jika tidak ada)
- URL_LAMA     : http://localhost:xxxx (atau "desktop" jika VB6/WinForms)
- URL_CI4      : http://localhost/NamaAppLama-ci4/public
- MODE_DEMO    : ya (opsional; tampilkan browser Playwright saat uji, untuk presentasi)
```

`MODE_DEMO: ya` membuat agen membuka browser yang terlihat, menguji aplikasi lama lalu CI4 secara berurutan, dan menarasikan tiap skenario. Tanpa baris itu, uji berjalan *headless* (lebih cepat). Pasang browser sekali: `npx playwright install chromium`.

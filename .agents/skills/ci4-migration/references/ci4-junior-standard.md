# Standar Kode "Boring CI4" (Ramah Programmer Junior)

Standar ini berlaku mulai **Stage 1** hingga **Stage 3**. Tujuannya agar setiap programmer junior dapat melacak alur satu tombol dari `Routes.php` sampai database dalam hitungan menit tanpa menebak lapisan tersembunyi.

---

## 1. Pilihan Teknis Baku

- **Framework & PHP:** CodeIgniter 4.7+ pada PHP 8.2 / 8.4 (`declare(strict_types=1)` opsional; prioritaskan type hint yang jelas pada parameter & return method).
- **Routing:** eksplisit di `app/Config/Routes.php` dan wajib `$routes->setAutoRoute(false);`.
- **UI & Aset Frontend:** **AdminLTE / Bootstrap 4 + jQuery + DataTables**.
  - Seluruh aset JS/CSS/font/gambar wajib disimpan **lokal di `public/assets/`** (mis. `public/assets/adminlte/`, `public/assets/datatables/`) — **tanpa CDN eksternal** agar aman di jaringan intranet dan **jangan** ditaruh di dalam `vendor/` agar folder `vendor/` dapat diblokir total oleh `.htaccess` saat deploy.
- **CSRF untuk Halaman Modal AJAX:** jika satu halaman memiliki beberapa modal AJAX beruntun, gunakan `$csrfProtection = 'session';` dan `$regenerate = false;` di `app/Config/Security.php`, lalu kirim token lewat header `X-CSRF-TOKEN` di `$.ajaxSetup(...)` agar submission antar-modal tidak gagal 403 palsu.
- **Form Mode Edit (`old()` Priority):** selalu prioritaskan input sesi sebelumnya di atas data DB agar ketikan pengguna tidak tertimpa saat validasi mode Edit gagal:
  `old('company_name', $isEdit ? (string) $editing['company_name'] : '')` *(bukan `$isEdit ? $editing[...] : old(...)`)*.
- **Database Campuran:**
  - Grup `default`: database utama aplikasi (baca & tulis).
  - Grup `shared_ref` (atau nama domain yang jelas): database referensi bersama yang **READ-ONLY** (hanya `SELECT`). Tandai dengan komentar jelas di `app/Config/Database.php` dan di setiap Model yang memakainya.

---

## 2. Daftar DILARANG KERAS (*Anti-Pattern*)

1. **Emulator / Shim Framework Lama:**
   - Dilarang membuat `__VIEWSTATE`, `__EVENTTARGET`, `BasePageController` postback dispatcher, `RadAjaxManagerShim`, `MySqlCommandShim`, `DataTableShim`, `DOMDocument`/`DOMXPath` pemotong HTML, atau simulasi event desktop (`Form_Load`, `LostFocus`) di server PHP.
2. **Over-Abstraction:**
   - Dilarang menambah `Repository`, `DTO`, `Transformer`, `ServiceInterface`, `EventBus`, atau memecah 1 fitur menjadi banyak class kecil (`*Store`, `*Lists`, `*Lookup`, `*Workflow`) jika tidak dipakai ulang lintas modul.
   - **`app/Libraries/` hanya boleh dibuat** bila: (a) dipakai oleh **≥ 2 controller berbeda**, atau (b) membungkus integrasi eksternal/library berat (mis. SAP client, generator PDF/Excel).
3. **Logika di Tempat Salah:**
   - Dilarang menaruh query SQL atau `db_connect()` di dalam `app/Views/`.
   - Dilarang menaruh blok HTML besar di Controller atau Model.
   - Hindari method Controller panjang (> ~60 baris); jika melebihi, pindahkan logika data ke Model atau pecah helper privat yang jelas.
4. **Sihir Otomatis Model yang Mengubah Perilaku (Stage 1–2):**
   - Jangan aktifkan `$useTimestamps`, `$useSoftDeletes`, atau validasi otomatis di Model jika tabel lama memiliki format kolom/nilai khusus (mis. datetime manual, flag char `'Y'/'N'`, atau behavior lama yang belum diaudit). Tulis eksplisit di method Model agar junior langsung melihat apa yang dikirim ke DB.

---

## 3. Contoh *Gold Standard* Satu Modul Utuh

Pola baku untuk 1 modul master/CRUD (`Company`):

### `app/Config/Routes.php`
```php
$routes->setAutoRoute(false);

$routes->group('company', ['filter' => 'auth'], static function ($routes) {
    $routes->get('/', 'CompanyController::index');
    $routes->post('save', 'CompanyController::save');
    $routes->post('delete/(:num)', 'CompanyController::delete/$1');
});
```

### `app/Controllers/CompanyController.php`
```php
<?php

namespace App\Controllers;

use App\Models\CompanyModel;

class CompanyController extends BaseController
{
    public function index(): string
    {
        $model = new CompanyModel();

        return view('company/index', [
            'title'     => 'Master Company',
            'companies' => $model->getAllWithRegion(),
            'regions'   => $model->getSharedRegions(),
        ]);
    }

    public function save()
    {
        $id   = (int) $this->request->getPost('company_id');
        $data = [
            'company_code' => trim((string) $this->request->getPost('company_code')),
            'company_name' => trim((string) $this->request->getPost('company_name')),
        ];

        if ($data['company_code'] === '' || $data['company_name'] === '') {
            return redirect()->back()->withInput()->with('error', 'Kode dan nama wajib diisi.');
        }

        $model = new CompanyModel();
        $model->saveCompany($id, $data);

        return redirect()->to('/company')->with('success', 'Data company berhasil disimpan.');
    }

    public function delete(int $id)
    {
        $model = new CompanyModel();
        $model->deleteCompany($id);

        return redirect()->to('/company')->with('success', 'Data company dihapus.');
    }
}
```

### `app/Models/CompanyModel.php`
```php
<?php

namespace App\Models;

use CodeIgniter\Model;

class CompanyModel extends Model
{
    protected $table      = 'm_company';
    protected $primaryKey = 'company_id';

    public function getAllWithRegion(): array
    {
        return $this->db->table('m_company')
            ->orderBy('company_name', 'ASC')
            ->get()
            ->getResultArray();
    }

    /**
     * Contoh akses DB referensi bersama (READ-ONLY).
     * DILARANG melakukan INSERT/UPDATE/DELETE ke grup 'shared_ref'.
     */
    public function getSharedRegions(): array
    {
        $sharedDb = db_connect('shared_ref');

        return $sharedDb->table('ref_region')
            ->select('region_code, region_name')
            ->orderBy('region_name', 'ASC')
            ->get()
            ->getResultArray();
    }

    public function saveCompany(int $id, array $data): void
    {
        if ($id > 0) {
            $this->db->table('m_company')->where('company_id', $id)->update($data);
            return;
        }
        $this->db->table('m_company')->insert($data);
    }

    public function deleteCompany(int $id): void
    {
        $this->db->table('m_company')->where('company_id', $id)->delete();
    }
}
```

### `app/Views/layouts/main.php` (Ringkas)
```php
<!DOCTYPE html>
<html lang="id">
<head>
  <meta charset="utf-8">
  <meta name="csrf-token-value" content="<?= esc(csrf_hash(), 'attr') ?>">
  <title><?= esc($title ?? 'Aplikasi') ?></title>
  <link rel="stylesheet" href="<?= base_url('assets/adminlte/css/adminlte.min.css') ?>">
  <link rel="stylesheet" href="<?= base_url('assets/datatables/dataTables.bootstrap4.min.css') ?>">
</head>
<body class="hold-transition sidebar-mini">
<div class="wrapper">
  <?= $this->include('layouts/navbar') ?>
  <?= $this->include('layouts/sidebar') ?>
  <div class="content-wrapper p-3">
    <?php if (session()->getFlashdata('error')): ?>
      <div class="alert alert-danger"><?= esc(session()->getFlashdata('error')) ?></div>
    <?php endif; ?>
    <?php if (session()->getFlashdata('success')): ?>
      <div class="alert alert-success"><?= esc(session()->getFlashdata('success')) ?></div>
    <?php endif; ?>
    <?= $this->renderSection('content') ?>
  </div>
</div>
<script src="<?= base_url('assets/jquery/jquery.min.js') ?>"></script>
<script src="<?= base_url('assets/bootstrap/js/bootstrap.bundle.min.js') ?>"></script>
<script src="<?= base_url('assets/adminlte/js/adminlte.min.js') ?>"></script>
<script src="<?= base_url('assets/datatables/jquery.dataTables.min.js') ?>"></script>
<script src="<?= base_url('assets/datatables/dataTables.bootstrap4.min.js') ?>"></script>
<script>
  $.ajaxSetup({
    headers: { 'X-CSRF-TOKEN': $('meta[name="csrf-token-value"]').attr('content') }
  });
  $(document).ajaxError(function (_e, xhr) {
    if (xhr.status === 401) {
      alert('Sesi Anda telah berakhir. Silakan login kembali.');
      window.location.href = '<?= base_url('login') ?>';
    } else if (xhr.status === 403 || xhr.status >= 500) {
      alert('Terjadi gangguan permintaan (' + xhr.status + '). Muat ulang halaman dan coba lagi.');
    }
  });
</script>
<?= $this->renderSection('scripts') ?>
</body>
</html>
```

### `app/Views/company/index.php` (Ringkas)
```php
<?= $this->extend('layouts/main') ?>

<?= $this->section('content') ?>
<div class="card">
  <div class="card-header d-flex justify-content-between align-items-center">
    <h3 class="card-title">Daftar Company</h3>
    <button type="button" class="btn btn-primary btn-sm" id="btnAdd">Tambah</button>
  </div>
  <div class="card-body">
    <table id="tblCompany" class="table table-bordered table-striped">
      <thead><tr><th>Kode</th><th>Nama</th><th>Aksi</th></tr></thead>
      <tbody>
      <?php foreach ($companies as $row): ?>
        <tr>
          <td><?= esc($row['company_code']) ?></td>
          <td><?= esc($row['company_name']) ?></td>
          <td>
            <button type="button" class="btn btn-warning btn-xs btn-edit"
              data-id="<?= esc((string) $row['company_id'], 'attr') ?>"
              data-code="<?= esc($row['company_code'], 'attr') ?>"
              data-name="<?= esc($row['company_name'], 'attr') ?>">Edit</button>
            <form action="<?= base_url('company/delete/' . (int) $row['company_id']) ?>" method="post" class="d-inline">
              <?= csrf_field() ?>
              <button type="submit" class="btn btn-danger btn-xs" onclick="return confirm('Hapus data ini?')">Hapus</button>
            </form>
          </td>
        </tr>
      <?php endforeach; ?>
      </tbody>
    </table>
  </div>
</div>
<!-- Modal form POST ke base_url('company/save') dengan csrf_field() -->
<?= $this->endSection() ?>

<?= $this->section('scripts') ?>
<script>
$(function () {
  $('#tblCompany').DataTable();
  // Handler tombol #btnAdd & .btn-edit isi modal lalu tampilkan
});
</script>
<?= $this->endSection() ?>
```

---

## 4. *Junior Readability Audit* (Gerbang Wajib Stage 2)

Sebelum Stage 2 dinyatakan selesai, periksa seluruh poin berikut:

- [ ] **Route jelas:** `Routes.php` memakai `AutoRoute = false` dan seluruh endpoint terbaca eksplisit.
- [ ] **Controller tipis:** tidak ada query SQL langsung di Controller (kecuali `transStart()`/`transComplete()` pembungkus), tidak ada method > ~60 baris, tidak ada HTML string.
- [ ] **View bersih:** tidak ada query DB di View; layout memakai `layouts/main.php`; bagian berulang memakai `$this->include(...)`; form mode Edit memakai `old('field', $isEdit ? ... : '')`.
- [ ] **Aset lokal & AJAX aman:** seluruh JS/CSS/font dimuat lokal dari `public/assets/` (tanpa CDN eksternal), dan `layouts/main.php` sudah memasang global `ajaxError` handler (`401`/`403`/`500`).
- [ ] **Bebas emulator & over-abstraction:** 0 shim framework lama, 0 Repository/DTO/Interface berlebih; setiap file di `app/Libraries/` memang dipakai lintas modul atau membungkus layanan eksternal.
- [ ] **Penamaan konsisten:** nama Controller, Model, View, dan method mencerminkan domain bisnis (bukan nama handler legacy seperti `btnSave_ServerClick` atau `Form1_Load`).
- [ ] **Komentar bermakna:** komentar `// [LEGACY]` tercatat rapi, komentar aturan bisnis tetap terjaga, tidak ada komentar sampah/kode mati yang tidak disetujui.
- [ ] **DB bersama aman:** tidak ada satu pun perintah tulis ke grup koneksi `shared_ref`.
- [ ] **`ARCHITECTURE.md` tersedia** (maksimal 1 halaman di root proyek CI4) berisi: peta folder, daftar grup DB (mana write, mana read-only), daftar filter/auth, alur 1 modul contoh, dan daftar file di `app/Libraries/`.

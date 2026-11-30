<!DOCTYPE html>
<html lang="id">
<head>
<meta charset="utf-8">
<title>StokCI3 - Data Produk</title>
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>
body{font-family:Segoe UI,Arial,sans-serif;margin:0;background:#f4f5f7;color:#222}
header{background:#2b3a55;color:#fff;padding:10px 20px;display:flex;justify-content:space-between;align-items:center}
header form{margin:0}
main{max-width:900px;margin:20px auto;padding:0 16px}
table{width:100%;border-collapse:collapse;background:#fff}
th,td{padding:8px 10px;border-bottom:1px solid #e3e5e8;text-align:left}
th{background:#eef0f3}td.r,th.r{text-align:right}
.btn{display:inline-block;padding:6px 12px;border:1px solid #2b3a55;background:#2b3a55;color:#fff;border-radius:3px;text-decoration:none;cursor:pointer;font-size:14px}
.btn.alt{background:#fff;color:#2b3a55}.btn.del{background:#b3261e;border-color:#b3261e}
.alert{padding:8px 12px;margin-bottom:12px;border-radius:3px}
.ok{background:#e3f4e5;color:#1b5e20}.err{background:#fde7e7;color:#8c1d18}
label{display:block;margin-top:10px}input[type=text],input[type=number],input[type=password]{width:100%;padding:6px;box-sizing:border-box}
.card{background:#fff;padding:16px 20px;border-radius:4px}.bar{display:flex;gap:8px;margin-bottom:12px}
.bar input{flex:1;max-width:300px}.inline{display:inline;margin:0}
</style>
</head>
<body>
<header>
	<strong>StokCI3</strong>
	<?php if (!empty($user)): ?>
	<form method="post" action="<?= site_url('logout') ?>">
		<input type="hidden" name="<?= $this->security->get_csrf_token_name() ?>" value="<?= $this->security->get_csrf_hash() ?>">
		<?= html_escape($user['nama_lengkap']) ?> (<?= html_escape($user['role']) ?>)
		<button class="btn alt" type="submit">Keluar</button>
	</form>
	<?php endif; ?>
</header>
<main>
<?php if ($this->session->flashdata('success')): ?><div class="alert ok"><?= html_escape($this->session->flashdata('success')) ?></div><?php endif; ?>
<?php if ($this->session->flashdata('error')): ?><div class="alert err"><?= html_escape($this->session->flashdata('error')) ?></div><?php endif; ?>

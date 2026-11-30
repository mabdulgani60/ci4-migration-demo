<!DOCTYPE html>
<html lang="id">
<head>
<meta charset="utf-8">
<title>StokCI3 - Login</title>
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>
body{font-family:Segoe UI,Arial,sans-serif;background:#f4f5f7;display:flex;justify-content:center;padding-top:10vh}
.card{background:#fff;padding:24px 28px;border-radius:4px;width:320px;box-shadow:0 1px 4px #0002}
label{display:block;margin-top:10px}input{width:100%;padding:6px;box-sizing:border-box}
.btn{margin-top:16px;padding:7px 14px;border:0;background:#2b3a55;color:#fff;border-radius:3px;cursor:pointer}
.err{background:#fde7e7;color:#8c1d18;padding:8px 12px;border-radius:3px;margin-top:10px}
</style>
</head>
<body>
<div class="card">
	<h2 style="margin:0">StokCI3 - Login</h2>
	<?php if ($this->session->flashdata('error')): ?><div class="err"><?= html_escape($this->session->flashdata('error')) ?></div><?php endif; ?>
	<?php if (validation_errors()): ?><div class="err"><?= validation_errors('<div>', '</div>') ?></div><?php endif; ?>
	<?= form_open('login') ?>
		<label>Username <input type="text" name="username" value="<?= set_value('username') ?>" autofocus></label>
		<label>Password <input type="password" name="password"></label>
		<button class="btn" type="submit">Masuk</button>
	<?= form_close() ?>
</div>
</body>
</html>

<h2><?= html_escape($title) ?></h2>
<div class="card">
<?php if (validation_errors()): ?><div class="alert err"><?= validation_errors('<div>', '</div>') ?></div><?php endif; ?>
<?= form_open(uri_string()) ?>
	<label>Kode <input type="text" name="kode" maxlength="20" value="<?= set_value('kode', isset($row['kode']) ? $row['kode'] : '') ?>"></label>
	<label>Nama <input type="text" name="nama" maxlength="100" value="<?= set_value('nama', isset($row['nama']) ? $row['nama'] : '') ?>"></label>
	<label>Kategori <input type="text" name="kategori" maxlength="50" value="<?= set_value('kategori', isset($row['kategori']) ? $row['kategori'] : '') ?>"></label>
	<label>Harga <input type="number" name="harga" min="0" step="1" value="<?= set_value('harga', isset($row['harga']) ? (int) $row['harga'] : 0) ?>"></label>
	<label>Stok <input type="number" name="stok" min="0" step="1" value="<?= set_value('stok', isset($row['stok']) ? $row['stok'] : 0) ?>"></label>
	<p>
		<button class="btn" type="submit">Simpan</button>
		<a class="btn alt" href="<?= site_url('produk') ?>">Batal</a>
	</p>
<?= form_close() ?>
</div>

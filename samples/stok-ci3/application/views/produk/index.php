<h2>Data Produk</h2>
<div class="bar">
	<a class="btn" href="<?= site_url('produk/tambah') ?>">Tambah</a>
	<form method="get" action="<?= site_url('produk') ?>" class="bar" style="margin:0">
		<input type="text" name="q" value="<?= html_escape($q) ?>" placeholder="Cari kode / nama / kategori">
		<button class="btn alt" type="submit">Cari</button>
	</form>
</div>
<table>
	<tr><th>Kode</th><th>Nama</th><th>Kategori</th><th class="r">Harga</th><th class="r">Stok</th><th></th></tr>
	<?php foreach ($rows as $r): ?>
	<tr>
		<td><?= html_escape($r['kode']) ?></td>
		<td><?= html_escape($r['nama']) ?></td>
		<td><?= html_escape($r['kategori']) ?></td>
		<td class="r"><?= number_format($r['harga'], 0, ',', '.') ?></td>
		<td class="r"><?= number_format($r['stok'], 0, ',', '.') ?></td>
		<td>
			<a class="btn alt" href="<?= site_url('produk/ubah/' . $r['id']) ?>">Ubah</a>
			<?php if ($is_admin): ?>
			<form class="inline" method="post" action="<?= site_url('produk/hapus/' . $r['id']) ?>"
				onsubmit="return confirm(<?= html_escape(json_encode('Hapus produk ' . $r['nama'] . '?')) ?>)">
				<input type="hidden" name="<?= $this->security->get_csrf_token_name() ?>" value="<?= $this->security->get_csrf_hash() ?>">
				<button class="btn del" type="submit">Hapus</button>
			</form>
			<?php endif; ?>
		</td>
	</tr>
	<?php endforeach; ?>
	<?php if (!$rows): ?><tr><td colspan="6">Tidak ada data.</td></tr><?php endif; ?>
</table>

<?php
defined('BASEPATH') OR exit('No direct script access allowed');

/** Padanan VB: ProdukRepository. Padanan CI4: ProdukModel */
class Produk_model extends CI_Model
{
	public function search($keyword = '')
	{
		$keyword = trim($keyword);
		if ($keyword !== '') {
			$this->db->group_start()
				->like('kode', $keyword)
				->or_like('nama', $keyword)
				->or_like('kategori', $keyword)
				->group_end();
		}
		return $this->db->order_by('kode')->get('produk')->result_array();
	}

	public function find($id)
	{
		return $this->db->get_where('produk', array('id' => (int) $id), 1)->row_array();
	}

	public function insert($data)
	{
		$this->db->insert('produk', $data);
		return $this->db->insert_id();
	}

	public function update($id, $data)
	{
		$data['updated_at'] = date('Y-m-d H:i:s');
		$this->db->where('id', (int) $id)->update('produk', $data);
	}

	public function delete($id)
	{
		$this->db->where('id', (int) $id)->delete('produk');
	}

	/** True bila kode sudah dipakai produk lain (abaikan id yang sedang diubah). */
	public function kode_exists($kode, $except_id = 0)
	{
		$this->db->where('kode', trim($kode));
		if ($except_id) {
			$this->db->where('id !=', (int) $except_id);
		}
		return $this->db->count_all_results('produk') > 0;
	}
}

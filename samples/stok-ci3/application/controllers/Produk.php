<?php
defined('BASEPATH') OR exit('No direct script access allowed');

/** Padanan VB: MainForm + ProdukForm. Padanan CI4: Controllers/Produk.php */
class Produk extends Auth_Controller
{
	public function __construct()
	{
		parent::__construct();
		$this->load->library('form_validation');
		$this->load->model('produk_model');
	}

	public function index()
	{
		$q = (string) $this->input->get('q');
		$this->render('produk/index', array(
			'rows'     => $this->produk_model->search($q),
			'q'        => $q,
			'is_admin' => $this->is_admin(),
		));
	}

	public function tambah()
	{
		if ($this->input->method() === 'post') {
			$this->set_rules();
			if ($this->form_validation->run()) {
				$this->produk_model->insert($this->form_data());
				$this->session->set_flashdata('success', 'Produk ditambahkan.');
				redirect('produk');
			}
		}
		$this->render('produk/form', array('title' => 'Tambah Produk', 'row' => array()));
	}

	public function ubah($id = 0)
	{
		$row = $this->produk_model->find($id);
		if (!$row) {
			show_404();
		}
		if ($this->input->method() === 'post') {
			$this->set_rules();
			if ($this->form_validation->run()) {
				$this->produk_model->update($row['id'], $this->form_data());
				$this->session->set_flashdata('success', 'Produk diperbarui.');
				redirect('produk');
			}
		}
		$this->render('produk/form', array('title' => 'Ubah Produk', 'row' => $row));
	}

	public function hapus($id = 0)
	{
		// Hak akses dicek di server (di VB hanya menonaktifkan tombol)
		if ($this->input->method() !== 'post' || !$this->is_admin()) {
			show_error('Hanya admin yang boleh menghapus.', 403);
		}
		if ($this->produk_model->find($id)) {
			$this->produk_model->delete($id);
			$this->session->set_flashdata('success', 'Produk dihapus.');
		}
		redirect('produk');
	}

	/** Callback validasi: kode unik. Padanan VB: IsDuplicate(). Segmen 3 = id saat ubah, 0 saat tambah. */
	public function kode_unik($kode)
	{
		$id = (int) $this->uri->segment(3);
		if ($this->produk_model->kode_exists($kode, $id)) {
			$this->form_validation->set_message('kode_unik', 'Kode sudah dipakai produk lain.');
			return FALSE;
		}
		return TRUE;
	}

	private function set_rules()
	{
		$this->form_validation->set_rules('kode', 'Kode', 'trim|required|max_length[20]|callback_kode_unik');
		$this->form_validation->set_rules('nama', 'Nama', 'trim|required|max_length[100]');
		$this->form_validation->set_rules('kategori', 'Kategori', 'trim|max_length[50]');
		$this->form_validation->set_rules('harga', 'Harga', 'trim|required|numeric|greater_than_equal_to[0]');
		$this->form_validation->set_rules('stok', 'Stok', 'trim|required|integer|greater_than_equal_to[0]');
	}

	private function form_data()
	{
		return array(
			'kode'     => $this->input->post('kode', TRUE),
			'nama'     => $this->input->post('nama', TRUE),
			'kategori' => (string) $this->input->post('kategori', TRUE),
			'harga'    => $this->input->post('harga'),
			'stok'     => (int) $this->input->post('stok'),
		);
	}

	private function render($view, $data)
	{
		$data['user'] = $this->user;
		$this->load->view('layout/header', $data);
		$this->load->view($view, $data);
		$this->load->view('layout/footer');
	}
}

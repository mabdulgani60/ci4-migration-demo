<?php
defined('BASEPATH') OR exit('No direct script access allowed');

/** Padanan VB: LoginForm. Padanan CI4: Controllers/Auth.php */
class Auth extends CI_Controller
{
	public function __construct()
	{
		parent::__construct();
		$this->load->library('form_validation');
		$this->load->model('user_model');
	}

	public function login()
	{
		if ($this->session->userdata('user_id')) {
			redirect('produk');
		}

		$this->form_validation->set_rules('username', 'Username', 'trim|required');
		$this->form_validation->set_rules('password', 'Password', 'required');

		if ($this->form_validation->run()) {
			$user = $this->user_model->login($this->input->post('username'), $this->input->post('password'));
			if ($user) {
				$this->session->sess_regenerate(TRUE);
				$this->session->set_userdata(array(
					'user_id'      => (int) $user['id'],
					'nama_lengkap' => $user['nama_lengkap'],
					'role'         => $user['role'],
				));
				redirect('produk');
			}
			$this->session->set_flashdata('error', 'Username atau password salah.');
			redirect('login');
		}

		$this->load->view('auth/login');
	}

	public function logout()
	{
		if ($this->input->method() === 'post') {
			$this->session->sess_destroy();
		}
		redirect('login');
	}
}

<?php
defined('BASEPATH') OR exit('No direct script access allowed');

/**
 * Controller dasar untuk halaman yang butuh login.
 * Padanan VB: LoginForm sebelum MainForm. Padanan CI4: Filter 'auth'.
 */
class Auth_Controller extends CI_Controller
{
	protected $user;

	public function __construct()
	{
		parent::__construct();
		if (!$this->session->userdata('user_id')) {
			redirect('login');
		}
		$this->user = array(
			'id'           => $this->session->userdata('user_id'),
			'nama_lengkap' => $this->session->userdata('nama_lengkap'),
			'role'         => $this->session->userdata('role'),
		);
	}

	protected function is_admin()
	{
		return $this->user['role'] === 'admin';
	}
}

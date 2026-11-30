<?php
defined('BASEPATH') OR exit('No direct script access allowed');

/** Padanan VB: AuthService. Padanan CI4: UserModel */
class User_model extends CI_Model
{
	/** Mengembalikan baris user bila kredensial benar dan aktif, selain itu NULL. */
	public function login($username, $password)
	{
		$u = $this->db->get_where('users', array('username' => trim($username)), 1)->row_array();
		if (!$u || !$u['aktif']) {
			return NULL;
		}
		return password_verify($password, $u['password_hash']) ? $u : NULL;
	}
}

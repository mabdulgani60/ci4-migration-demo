<?php
defined('BASEPATH') OR exit('No direct script access allowed');

$active_group = 'default';
$query_builder = TRUE;

// Env var STOKCI3_DB_* menang atas nilai bawaan (padanan .env di CI4)
$db['default'] = array(
	'dsn'      => '',
	'hostname' => getenv('STOKCI3_DB_HOST') ?: '127.0.0.1',
	'username' => getenv('STOKCI3_DB_USER') ?: 'root',
	'password' => getenv('STOKCI3_DB_PASS') ?: '',
	'database' => getenv('STOKCI3_DB_NAME') ?: 'stokvb_ci3',
	'dbdriver' => 'mysqli',
	'dbprefix' => '',
	'pconnect' => FALSE,
	'db_debug' => (ENVIRONMENT !== 'production'),
	'cache_on' => FALSE,
	'cachedir' => '',
	'char_set' => 'utf8mb4',
	'dbcollat' => 'utf8mb4_general_ci',
	'swap_pre' => '',
	'encrypt'  => FALSE,
	'compress' => FALSE,
	'stricton' => FALSE,
	'failover' => array(),
	'save_queries' => TRUE
);

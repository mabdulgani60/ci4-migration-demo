-- Database contoh aplikasi desktop StokVB (VB.NET WinForms).
-- Jalankan:  mysql -uroot < database/schema.sql
-- Hash password memakai bcrypt ($2y$), sama dengan password_hash() PHP,
-- jadi tabel `users` ini bisa dipakai apa adanya oleh CI4.

CREATE DATABASE IF NOT EXISTS stokvb_desktop CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE stokvb_desktop;

DROP TABLE IF EXISTS produk;
DROP TABLE IF EXISTS users;

CREATE TABLE users (
  id            INT AUTO_INCREMENT PRIMARY KEY,
  username      VARCHAR(50)  NOT NULL UNIQUE,
  password_hash VARCHAR(100) NOT NULL,
  nama_lengkap  VARCHAR(100) NOT NULL,
  role          ENUM('admin','staff') NOT NULL DEFAULT 'staff',
  aktif         TINYINT(1)   NOT NULL DEFAULT 1,
  created_at    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE produk (
  id         INT AUTO_INCREMENT PRIMARY KEY,
  kode       VARCHAR(20)   NOT NULL UNIQUE,
  nama       VARCHAR(100)  NOT NULL,
  kategori   VARCHAR(50)   NOT NULL DEFAULT '',
  harga      DECIMAL(15,2) NOT NULL DEFAULT 0,
  stok       INT           NOT NULL DEFAULT 0,
  created_at DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at DATETIME      NULL
) ENGINE=InnoDB;

-- admin / admin123  dan  staff / staff123  (hanya untuk contoh)
INSERT INTO users (username, password_hash, nama_lengkap, role) VALUES
('admin', '$2y$10$TnahQ54udU8vTeZTmcVmTO5eZoNQxmV5kUWBw/cOaJrEgVvNLyvIK', 'Administrator', 'admin'),
('staff', '$2y$10$eIukyhBt9IChGbhejY3BQe.vAHAh41qdYIKO3YyoRwy10ThT50UWe', 'Staf Gudang',  'staff');

INSERT INTO produk (kode, nama, kategori, harga, stok) VALUES
('BRG-001', 'Kertas A4 80gr (rim)', 'ATK',        52000, 120),
('BRG-002', 'Pulpen Hitam',         'ATK',         3500, 500),
('BRG-003', 'Tinta Printer Hitam',  'Elektronik', 85000,  25),
('BRG-004', 'Mouse Wireless',       'Elektronik', 125000, 40),
('BRG-005', 'Map Plastik',          'ATK',         2500, 300);

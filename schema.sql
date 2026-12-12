CREATE DATABASE IF NOT EXISTS lnbti123 CHARACTER SET utf8mb4;
USE lnbti123;

CREATE TABLE IF NOT EXISTS cashier (
    cashier_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    cashier_name VARCHAR(100) NOT NULL,
    password VARCHAR(255) NOT NULL,
    join_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS products (
    product_id INT NOT NULL PRIMARY KEY,
    product_name VARCHAR(150) NOT NULL,
    price DECIMAL(12,2) NOT NULL,
    quantity INT NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS bill (
    bill_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    bill_date DATE NOT NULL,
    grand_total DECIMAL(14,2) NOT NULL
) ENGINE=InnoDB;

-- Keep historical product details when a product is removed from inventory.
CREATE TABLE IF NOT EXISTS bill_item (
    bill_item_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    bill_id INT NOT NULL,
    product_id INT NOT NULL,
    product_name VARCHAR(150) NOT NULL,
    quantity INT NOT NULL,
    total DECIMAL(14,2) NOT NULL,
    sale_date DATE NOT NULL,
    INDEX ix_bill_item_sale_date (sale_date),
    INDEX ix_bill_item_product_date (product_id, sale_date),
    CONSTRAINT fk_bill_item_bill FOREIGN KEY (bill_id) REFERENCES bill (bill_id)
) ENGINE=InnoDB;

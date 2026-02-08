DROP SCHEMA IF EXISTS e_commerce;
CREATE SCHEMA e_commerce;
USE e_commerce;

DROP TABLE IF EXISTS order_item;
DROP TABLE IF EXISTS orders;
DROP TABLE IF EXISTS product;
DROP TABLE IF EXISTS customer;
DROP TABLE IF EXISTS address;
DROP TABLE IF EXISTS product_category;

-- product_category
CREATE TABLE product_category (
    id BIGINT NOT NULL AUTO_INCREMENT,
    category_name VARCHAR(255) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uk_category_name (category_name)
)ENGINE=InnoDB;

-- product
CREATE TABLE product (
    id BIGINT NOT NULL AUTO_INCREMENT,
    sku VARCHAR(255) NOT NULL,
    name VARCHAR(255) NOT NULL,
    description VARCHAR(255) DEFAULT NULL,
    unit_price DECIMAL(13,2) NOT NULL CHECK (unit_price >= 0),
    image_url VARCHAR(255) DEFAULT NULL,
    active BIT DEFAULT 1,
    units_in_stock INT DEFAULT 0 CHECK (units_in_stock >= 0),
    date_created DATETIME(6) DEFAULT CURRENT_TIMESTAMP(6),
    last_updated DATETIME(6) DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    category_id BIGINT NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_product_sku (sku),
    KEY k_category (category_id),
    CONSTRAINT fk_category 
        FOREIGN KEY (category_id) 
        REFERENCES product_category(id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
)ENGINE=InnoDB;


-- address
CREATE TABLE address (
    id BIGINT NOT NULL AUTO_INCREMENT,
    city VARCHAR(255) NOT NULL,
    country VARCHAR(255) NOT NULL,
    state VARCHAR(255) DEFAULT NULL,
    street VARCHAR(255) NOT NULL,
    zip_code VARCHAR(32) DEFAULT NULL,
    PRIMARY KEY (id),
    KEY k_country (country)
)ENGINE=InnoDB;

-- customer
CREATE TABLE customer (
    id BIGINT NOT NULL AUTO_INCREMENT,
    first_name VARCHAR(255) NOT NULL,
    last_name VARCHAR(255) NOT NULL,
    email VARCHAR(255) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uk_customer_email (email)
) ENGINE=InnoDB;


-- orders
CREATE TABLE orders (
    id BIGINT NOT NULL AUTO_INCREMENT,
    order_tracking_number VARCHAR(255) NOT NULL,
    total_price DECIMAL(19,2) NOT NULL CHECK (total_price >= 0),
    total_quantity INT NOT NULL CHECK (total_quantity >= 0),
    billing_address_id BIGINT NOT NULL,
    customer_id BIGINT NOT NULL,
    shipping_address_id BIGINT NOT NULL,
    status VARCHAR(128) NOT NULL,
    date_created DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    last_updated DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    UNIQUE KEY uk_orders_tracking (order_tracking_number),
    KEY k_orders_customer_id (customer_id),
    KEY k_orders_billing_address_id (billing_address_id),
    KEY k_orders_shipping_address_id (shipping_address_id),
    CONSTRAINT fk_orders_customer
        FOREIGN KEY (customer_id) REFERENCES customer(id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    CONSTRAINT fk_orders_billing_address
        FOREIGN KEY (billing_address_id) REFERENCES address(id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    CONSTRAINT fk_orders_shipping_address
        FOREIGN KEY (shipping_address_id) REFERENCES address(id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB;

-- order_item
CREATE TABLE order_item (
    id BIGINT NOT NULL AUTO_INCREMENT,
    image_url VARCHAR(255) DEFAULT NULL,
    quantity INT NOT NULL CHECK (quantity > 0),
    unit_price DECIMAL(19,2) NOT NULL CHECK (unit_price >= 0),
    order_id BIGINT NOT NULL,
    product_id BIGINT NOT NULL,
    PRIMARY KEY (id),
    KEY k_order_item_order_id (order_id),
    KEY k_order_item_product_id (product_id),
    CONSTRAINT fk_order_item_order
        FOREIGN KEY (order_id) REFERENCES orders(id)
        ON UPDATE RESTRICT ON DELETE CASCADE,
    CONSTRAINT fk_order_item_product
        FOREIGN KEY (product_id) REFERENCES product(id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB;
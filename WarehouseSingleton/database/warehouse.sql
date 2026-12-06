CREATE DATABASE IF NOT EXISTS warehouse CHARACTER SET utf8mb4;
USE warehouse;

CREATE TABLE IF NOT EXISTS products (
    id INT PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    quantity INT NOT NULL,
    CHECK (quantity >= 0)
);

INSERT IGNORE INTO products (id, name, quantity) VALUES
    (1, 'Папір А4', 50),
    (2, 'Картридж', 12),
    (3, 'Коробка пакувальна', 30);

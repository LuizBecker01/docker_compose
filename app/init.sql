CREATE TABLE IF NOT EXISTS usuarios (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    telefone VARCHAR(20)
);

INSERT INTO usuarios (nome, email, telefone) VALUES
    ('Diego Rocha', 'diego@email.com', '(11) 98765-1001'),
    ('Fernanda Lima', 'fernanda@email.com', '(21) 98765-1002'),
    ('Gustavo Nunes', 'gustavo@email.com', '(31) 98765-1003'),
    ('Helena Prado', 'helena@email.com', '(41) 98765-1004'),
    ('Igor Batista', 'igor@email.com', '(51) 98765-1005');
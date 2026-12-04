-- =====================================================================
-- SISTEMA GERENCIADOR DE PAPELARIA - Script do banco de dados (MySQL 8+)
-- Execute este arquivo inteiro no MySQL Workbench (raio / Ctrl+Shift+Enter)
-- =====================================================================

DROP DATABASE IF EXISTS papelaria;
CREATE DATABASE papelaria CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE papelaria;

-- ---------------------------------------------------------------------
-- 1. USUARIOS (login do sistema)
-- ---------------------------------------------------------------------
CREATE TABLE usuarios (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    nome          VARCHAR(100) NOT NULL,
    login         VARCHAR(50)  NOT NULL UNIQUE,
    senha_hash    CHAR(64)     NOT NULL,              -- SHA-256 em hexadecimal
    perfil        ENUM('ADMIN','VENDEDOR','ESTOQUISTA') NOT NULL DEFAULT 'VENDEDOR',
    ativo         BOOLEAN      NOT NULL DEFAULT TRUE,
    criado_em     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 2. CLIENTES
-- ---------------------------------------------------------------------
CREATE TABLE clientes (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    nome          VARCHAR(120) NOT NULL,
    cpf           CHAR(11)     UNIQUE,
    email         VARCHAR(120),
    telefone      VARCHAR(20),
    endereco      VARCHAR(200),
    ativo         BOOLEAN      NOT NULL DEFAULT TRUE,
    criado_em     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 3. CATEGORIAS
-- ---------------------------------------------------------------------
CREATE TABLE categorias (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    nome          VARCHAR(80)  NOT NULL UNIQUE,
    descricao     VARCHAR(200)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 4. FORNECEDORES
-- ---------------------------------------------------------------------
CREATE TABLE fornecedores (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    razao_social  VARCHAR(120) NOT NULL,
    cnpj          CHAR(14)     NOT NULL UNIQUE,
    email         VARCHAR(120),
    telefone      VARCHAR(20),
    endereco      VARCHAR(200),
    ativo         BOOLEAN      NOT NULL DEFAULT TRUE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 5. PRODUTOS (N:1 com categorias)
-- ---------------------------------------------------------------------
CREATE TABLE produtos (
    id             INT AUTO_INCREMENT PRIMARY KEY,
    nome           VARCHAR(120)  NOT NULL,
    descricao      VARCHAR(255),
    codigo_barras  VARCHAR(20)   UNIQUE,
    categoria_id   INT           NOT NULL,
    preco_custo    DECIMAL(10,2) NOT NULL CHECK (preco_custo >= 0),
    preco_venda    DECIMAL(10,2) NOT NULL CHECK (preco_venda >= 0),
    ativo          BOOLEAN       NOT NULL DEFAULT TRUE,
    CONSTRAINT fk_produto_categoria FOREIGN KEY (categoria_id)
        REFERENCES categorias(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 6. ESTOQUE (1:1 com produtos - saldo atual)
-- ---------------------------------------------------------------------
CREATE TABLE estoque (
    produto_id         INT PRIMARY KEY,
    quantidade_atual   INT NOT NULL DEFAULT 0 CHECK (quantidade_atual >= 0),
    quantidade_minima  INT NOT NULL DEFAULT 5 CHECK (quantidade_minima >= 0),
    atualizado_em      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_estoque_produto FOREIGN KEY (produto_id)
        REFERENCES produtos(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 7. VENDAS
-- ---------------------------------------------------------------------
CREATE TABLE vendas (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    cliente_id       INT NULL,                         -- venda pode ser sem cliente
    usuario_id       INT NOT NULL,
    data_venda       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    forma_pagamento  ENUM('DINHEIRO','CARTAO_CREDITO','CARTAO_DEBITO','PIX') NOT NULL,
    valor_total      DECIMAL(10,2) NOT NULL DEFAULT 0,
    status           ENUM('CONCLUIDA','CANCELADA') NOT NULL DEFAULT 'CONCLUIDA',
    CONSTRAINT fk_venda_cliente FOREIGN KEY (cliente_id) REFERENCES clientes(id),
    CONSTRAINT fk_venda_usuario FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 8. ITENS_VENDA  (N:N  Venda <-> Produto)
-- ---------------------------------------------------------------------
CREATE TABLE itens_venda (
    venda_id        INT NOT NULL,
    produto_id      INT NOT NULL,
    quantidade      INT NOT NULL CHECK (quantidade > 0),
    preco_unitario  DECIMAL(10,2) NOT NULL,
    desconto        DECIMAL(10,2) NOT NULL DEFAULT 0,
    subtotal        DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (venda_id, produto_id),
    CONSTRAINT fk_itemvenda_venda   FOREIGN KEY (venda_id)   REFERENCES vendas(id) ON DELETE CASCADE,
    CONSTRAINT fk_itemvenda_produto FOREIGN KEY (produto_id) REFERENCES produtos(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 9. PEDIDOS_COMPRA
-- ---------------------------------------------------------------------
CREATE TABLE pedidos_compra (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    fornecedor_id   INT NOT NULL,
    usuario_id      INT NOT NULL,
    data_pedido     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    status          ENUM('ABERTO','RECEBIDO','CANCELADO') NOT NULL DEFAULT 'ABERTO',
    valor_total     DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_pedido_fornecedor FOREIGN KEY (fornecedor_id) REFERENCES fornecedores(id),
    CONSTRAINT fk_pedido_usuario    FOREIGN KEY (usuario_id)    REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 10. ITENS_PEDIDO_COMPRA  (N:N  PedidoCompra <-> Produto)
-- ---------------------------------------------------------------------
CREATE TABLE itens_pedido_compra (
    pedido_compra_id  INT NOT NULL,
    produto_id        INT NOT NULL,
    quantidade        INT NOT NULL CHECK (quantidade > 0),
    preco_unitario    DECIMAL(10,2) NOT NULL,
    subtotal          DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (pedido_compra_id, produto_id),
    CONSTRAINT fk_itempc_pedido  FOREIGN KEY (pedido_compra_id) REFERENCES pedidos_compra(id) ON DELETE CASCADE,
    CONSTRAINT fk_itempc_produto FOREIGN KEY (produto_id)       REFERENCES produtos(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 11. PRODUTO_FORNECEDOR  (N:N  Fornecedor <-> Produto)
-- ---------------------------------------------------------------------
CREATE TABLE produto_fornecedor (
    produto_id          INT NOT NULL,
    fornecedor_id       INT NOT NULL,
    preco_fornecedor    DECIMAL(10,2) NOT NULL,
    prazo_entrega_dias  INT NOT NULL DEFAULT 7,
    PRIMARY KEY (produto_id, fornecedor_id),
    CONSTRAINT fk_pf_produto    FOREIGN KEY (produto_id)    REFERENCES produtos(id) ON DELETE CASCADE,
    CONSTRAINT fk_pf_fornecedor FOREIGN KEY (fornecedor_id) REFERENCES fornecedores(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 12. PROMOCOES
-- ---------------------------------------------------------------------
CREATE TABLE promocoes (
    id                   INT AUTO_INCREMENT PRIMARY KEY,
    nome                 VARCHAR(100) NOT NULL,
    descricao            VARCHAR(200),
    percentual_desconto  DECIMAL(5,2) NOT NULL CHECK (percentual_desconto BETWEEN 0 AND 100),
    data_inicio          DATE NOT NULL,
    data_fim             DATE NOT NULL,
    ativa                BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 13. PROMOCAO_PRODUTO  (N:N  Promocao <-> Produto)
-- ---------------------------------------------------------------------
CREATE TABLE promocao_produto (
    promocao_id  INT NOT NULL,
    produto_id   INT NOT NULL,
    PRIMARY KEY (promocao_id, produto_id),
    CONSTRAINT fk_pp_promocao FOREIGN KEY (promocao_id) REFERENCES promocoes(id) ON DELETE CASCADE,
    CONSTRAINT fk_pp_produto  FOREIGN KEY (produto_id)  REFERENCES produtos(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 14. MOVIMENTACOES_ESTOQUE (histórico de entradas e saídas)
-- ---------------------------------------------------------------------
CREATE TABLE movimentacoes_estoque (
    id                INT AUTO_INCREMENT PRIMARY KEY,
    produto_id        INT NOT NULL,
    usuario_id        INT NOT NULL,
    tipo              ENUM('ENTRADA','SAIDA') NOT NULL,
    quantidade        INT NOT NULL CHECK (quantidade > 0),
    data_movimento    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    motivo            VARCHAR(150),
    venda_id          INT NULL,
    pedido_compra_id  INT NULL,
    CONSTRAINT fk_mov_produto FOREIGN KEY (produto_id)       REFERENCES produtos(id),
    CONSTRAINT fk_mov_usuario FOREIGN KEY (usuario_id)       REFERENCES usuarios(id),
    CONSTRAINT fk_mov_venda   FOREIGN KEY (venda_id)         REFERENCES vendas(id),
    CONSTRAINT fk_mov_pedido  FOREIGN KEY (pedido_compra_id) REFERENCES pedidos_compra(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- VIEWS úteis para o sistema
-- ---------------------------------------------------------------------
CREATE VIEW vw_estoque_baixo AS
SELECT p.id, p.nome, c.nome AS categoria, e.quantidade_atual, e.quantidade_minima
FROM produtos p
JOIN estoque e    ON e.produto_id = p.id
JOIN categorias c ON c.id = p.categoria_id
WHERE e.quantidade_atual <= e.quantidade_minima AND p.ativo = TRUE;

CREATE VIEW vw_historico_vendas AS
SELECT v.id AS venda_id, v.data_venda, COALESCE(cl.nome, 'Consumidor') AS cliente,
       u.nome AS vendedor, v.forma_pagamento, v.valor_total, v.status
FROM vendas v
LEFT JOIN clientes cl ON cl.id = v.cliente_id
JOIN usuarios u       ON u.id = v.usuario_id;

-- =====================================================================
-- MASSA DE TESTE
-- =====================================================================

-- Usuários (senha do admin: admin123 | vendedor: venda123)
INSERT INTO usuarios (nome, login, senha_hash, perfil) VALUES
('Administrador', 'admin',    SHA2('admin123', 256), 'ADMIN'),
('Maria Vendedora', 'maria',  SHA2('venda123', 256), 'VENDEDOR'),
('João Estoquista', 'joao',   SHA2('estoque123', 256), 'ESTOQUISTA');

INSERT INTO categorias (nome, descricao) VALUES
('Material Escolar', 'Itens para uso escolar em geral'),
('Escritório', 'Materiais para escritório'),
('Informática', 'Periféricos e suprimentos de informática'),
('Livros', 'Livros e paradidáticos'),
('Cadernos', 'Cadernos e agendas'),
('Canetas e Lápis', 'Instrumentos de escrita');

INSERT INTO fornecedores (razao_social, cnpj, email, telefone, endereco) VALUES
('Distribuidora Papel Forte Ltda', '11222333000181', 'contato@papelforte.com.br', '(11) 3000-1000', 'Rua das Indústrias, 100 - São Paulo/SP'),
('TecnoSuprimentos S/A',           '22333444000172', 'vendas@tecnosup.com.br',    '(11) 3000-2000', 'Av. Paulista, 2000 - São Paulo/SP'),
('Editora Saber Ltda',             '33444555000163', 'pedidos@editorasaber.com.br','(11) 3000-3000', 'Rua dos Livros, 50 - São Paulo/SP');

INSERT INTO clientes (nome, cpf, email, telefone, endereco) VALUES
('Ana Souza',     '12345678901', 'ana@email.com',    '(11) 99999-1111', 'Rua A, 10'),
('Bruno Lima',    '23456789012', 'bruno@email.com',  '(11) 99999-2222', 'Rua B, 20'),
('Carla Mendes',  '34567890123', 'carla@email.com',  '(11) 99999-3333', 'Rua C, 30'),
('Diego Alves',   '45678901234', 'diego@email.com',  '(11) 99999-4444', 'Rua D, 40');

INSERT INTO produtos (nome, descricao, codigo_barras, categoria_id, preco_custo, preco_venda) VALUES
('Caderno Universitário 10 matérias', 'Capa dura, 200 folhas', '7890000000011', 5, 12.00, 24.90),
('Caneta Esferográfica Azul',         'Caixa com 1 unidade',   '7890000000028', 6, 0.80, 2.50),
('Lápis Preto HB',                    'Unidade',               '7890000000035', 6, 0.50, 1.80),
('Papel Sulfite A4 (resma 500fls)',   'Resma 75g',             '7890000000042', 2, 18.00, 29.90),
('Impressora Jato de Tinta',          'Multifuncional Wi-Fi',  '7890000000059', 3, 380.00, 599.00),
('Cartucho de Tinta Preto',           'Compatível com a impressora', '7890000000066', 3, 45.00, 89.90),
('Mouse Óptico USB',                  'Mouse com fio',         '7890000000073', 3, 15.00, 34.90),
('Livro Dom Casmurro',                'Machado de Assis',      '7890000000080', 4, 20.00, 39.90),
('Mochila Escolar',                   'Mochila reforçada',     '7890000000097', 1, 60.00, 119.90),
('Grampeador de Mesa',                'Metal, 25 folhas',      '7890000000103', 2, 14.00, 32.00);

-- Estoque inicial (alguns itens com estoque baixo para demonstrar a consulta)
INSERT INTO estoque (produto_id, quantidade_atual, quantidade_minima) VALUES
(1, 50, 10), (2, 200, 50), (3, 150, 50), (4, 40, 10), (5, 4, 5),
(6, 3, 5),   (7, 25, 5),   (8, 12, 5),   (9, 8, 5),   (10, 15, 5);

INSERT INTO produto_fornecedor (produto_id, fornecedor_id, preco_fornecedor, prazo_entrega_dias) VALUES
(1, 1, 12.00, 5), (2, 1, 0.80, 5), (3, 1, 0.50, 5), (4, 1, 18.00, 3), (10, 1, 14.00, 5),
(5, 2, 380.00, 10), (6, 2, 45.00, 7), (7, 2, 15.00, 7), (4, 2, 18.50, 4),
(8, 3, 20.00, 15), (9, 1, 60.00, 10);

INSERT INTO promocoes (nome, descricao, percentual_desconto, data_inicio, data_fim) VALUES
('Volta às Aulas', '10% em itens escolares', 10.00, '2026-01-15', '2026-02-28'),
('Semana da Informática', '15% em periféricos', 15.00, '2026-12-01', '2026-12-31');

INSERT INTO promocao_produto (promocao_id, produto_id) VALUES
(1, 1), (1, 2), (1, 3), (1, 9), (2, 5), (2, 6), (2, 7);

INSERT INTO vendas (cliente_id, usuario_id, data_venda, forma_pagamento, valor_total) VALUES
(2,    2, CURDATE() - INTERVAL 6 DAY + INTERVAL 10 HOUR, 'DINHEIRO',        43.00),
(NULL, 2, CURDATE() - INTERVAL 5 DAY + INTERVAL 15 HOUR, 'CARTAO_DEBITO',   39.90),
(3,    2, CURDATE() - INTERVAL 4 DAY + INTERVAL 11 HOUR, 'CARTAO_CREDITO', 169.70),
(4,    1, CURDATE() - INTERVAL 3 DAY + INTERVAL 16 HOUR, 'PIX',            121.70),
(NULL, 2, CURDATE() - INTERVAL 2 DAY + INTERVAL 9 HOUR,  'DINHEIRO',        34.90),
(1,    2, CURDATE() - INTERVAL 1 DAY + INTERVAL 14 HOUR, 'CARTAO_CREDITO',  79.80),
(1,    2, NOW(),                                         'PIX',             54.80);

INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto, subtotal) VALUES
(1,  2, 10,   2.50, 0,  25.00), (1, 3, 10,  1.80, 0, 18.00),
(2,  8,  1,  39.90, 0,  39.90),
(3,  9,  1, 119.90, 0, 119.90), (3, 1,  2, 24.90, 0, 49.80),
(4,  4,  3,  29.90, 0,  89.70), (4, 10, 1, 32.00, 0, 32.00),
(5,  2,  4,   2.50, 0,  10.00), (5, 1,  1, 24.90, 0, 24.90),
(6,  8,  2,  39.90, 0,  79.80),
(7,  1,  1,  24.90, 0,  24.90), (7, 4,  1, 29.90, 0, 29.90);

INSERT INTO movimentacoes_estoque
    (produto_id, usuario_id, tipo, quantidade, data_movimento, motivo, venda_id)
SELECT i.produto_id, v.usuario_id, 'SAIDA', i.quantidade, v.data_venda,
       CONCAT('Venda #', v.id), v.id
FROM itens_venda i
JOIN vendas v ON v.id = i.venda_id
ORDER BY v.id, i.produto_id;

-- Um pedido de compra de exemplo
INSERT INTO pedidos_compra (fornecedor_id, usuario_id, status, valor_total) VALUES (2, 1, 'ABERTO', 2250.00);
INSERT INTO itens_pedido_compra (pedido_compra_id, produto_id, quantidade, preco_unitario, subtotal) VALUES
(1, 5, 5, 380.00, 1900.00),
(1, 6, 10, 35.00, 350.00);

-- =====================================================================
-- CONSULTAS DE TESTE (rode depois para conferir)
-- =====================================================================
-- SELECT * FROM vw_estoque_baixo;
-- SELECT * FROM vw_historico_vendas;
-- SELECT login, perfil FROM usuarios WHERE login = 'admin' AND senha_hash = SHA2('admin123', 256);

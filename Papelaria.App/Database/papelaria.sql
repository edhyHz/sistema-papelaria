-- =====================================================
-- Sistema de Gerenciamento de Papelaria - MySQL 8+
-- =====================================================
DROP DATABASE IF EXISTS papelaria;
CREATE DATABASE papelaria CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE papelaria;

-- ---------- Usuários ----------
CREATE TABLE usuarios (
    id_usuario   INT AUTO_INCREMENT PRIMARY KEY,
    nome         VARCHAR(100) NOT NULL,
    login        VARCHAR(50)  NOT NULL UNIQUE,
    senha_hash   CHAR(64)     NOT NULL,              -- SHA-256 em hexadecimal
    perfil       ENUM('ADMIN','VENDEDOR','ESTOQUISTA') NOT NULL DEFAULT 'VENDEDOR',
    ativo        BOOLEAN      NOT NULL DEFAULT TRUE,
    criado_em    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ---------- Clientes ----------
CREATE TABLE clientes (
    id_cliente   INT AUTO_INCREMENT PRIMARY KEY,
    nome         VARCHAR(100) NOT NULL,
    cpf          CHAR(11)     UNIQUE,
    email        VARCHAR(100),
    telefone     VARCHAR(20),
    endereco     VARCHAR(200),
    criado_em    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ---------- Categorias ----------
CREATE TABLE categorias (
    id_categoria INT AUTO_INCREMENT PRIMARY KEY,
    nome         VARCHAR(60)  NOT NULL UNIQUE,
    descricao    VARCHAR(200)
) ENGINE=InnoDB;

-- ---------- Fornecedores ----------
CREATE TABLE fornecedores (
    id_fornecedor INT AUTO_INCREMENT PRIMARY KEY,
    razao_social  VARCHAR(120) NOT NULL,
    cnpj          CHAR(14)     NOT NULL UNIQUE,
    email         VARCHAR(100),
    telefone      VARCHAR(20),
    endereco      VARCHAR(200)
) ENGINE=InnoDB;

-- ---------- Produtos ----------
CREATE TABLE produtos (
    id_produto     INT AUTO_INCREMENT PRIMARY KEY,
    nome           VARCHAR(120) NOT NULL,
    descricao      VARCHAR(255),
    codigo_barras  VARCHAR(20)  UNIQUE,
    preco_venda    DECIMAL(10,2) NOT NULL CHECK (preco_venda >= 0),
    preco_custo    DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (preco_custo >= 0),
    id_categoria   INT NOT NULL,
    ativo          BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT fk_produto_categoria FOREIGN KEY (id_categoria)
        REFERENCES categorias(id_categoria)
) ENGINE=InnoDB;

-- ---------- Estoque (1:1 com produto) ----------
CREATE TABLE estoque (
    id_produto      INT PRIMARY KEY,
    quantidade      INT NOT NULL DEFAULT 0 CHECK (quantidade >= 0),
    estoque_minimo  INT NOT NULL DEFAULT 5,
    atualizado_em   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_estoque_produto FOREIGN KEY (id_produto)
        REFERENCES produtos(id_produto) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------- Movimentações de estoque (histórico) ----------
CREATE TABLE movimentacoes_estoque (
    id_movimentacao INT AUTO_INCREMENT PRIMARY KEY,
    id_produto      INT NOT NULL,
    id_usuario      INT NOT NULL,
    tipo            ENUM('ENTRADA','SAIDA') NOT NULL,
    quantidade      INT NOT NULL CHECK (quantidade > 0),
    motivo          VARCHAR(100),                     -- Venda, Compra, Ajuste, Perda...
    data_mov        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_mov_produto FOREIGN KEY (id_produto) REFERENCES produtos(id_produto),
    CONSTRAINT fk_mov_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
) ENGINE=InnoDB;

-- ---------- N:N Fornecedor <-> Produto ----------
CREATE TABLE fornecedor_produto (
    id_fornecedor INT NOT NULL,
    id_produto    INT NOT NULL,
    preco_fornecido DECIMAL(10,2) NOT NULL DEFAULT 0,
    PRIMARY KEY (id_fornecedor, id_produto),
    CONSTRAINT fk_fp_fornecedor FOREIGN KEY (id_fornecedor) REFERENCES fornecedores(id_fornecedor),
    CONSTRAINT fk_fp_produto    FOREIGN KEY (id_produto)    REFERENCES produtos(id_produto)
) ENGINE=InnoDB;

-- ---------- Vendas ----------
CREATE TABLE vendas (
    id_venda        INT AUTO_INCREMENT PRIMARY KEY,
    id_cliente      INT NULL,                         -- venda sem cliente cadastrado
    id_usuario      INT NOT NULL,
    data_venda      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    forma_pagamento ENUM('DINHEIRO','CARTAO_DEBITO','CARTAO_CREDITO','PIX') NOT NULL,
    valor_total     DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_venda_cliente FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente),
    CONSTRAINT fk_venda_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
) ENGINE=InnoDB;

-- ---------- N:N Venda <-> Produto ----------
CREATE TABLE itens_venda (
    id_venda       INT NOT NULL,
    id_produto     INT NOT NULL,
    quantidade     INT NOT NULL CHECK (quantidade > 0),
    preco_unitario DECIMAL(10,2) NOT NULL,            -- preço no momento da venda
    desconto       DECIMAL(10,2) NOT NULL DEFAULT 0,
    PRIMARY KEY (id_venda, id_produto),
    CONSTRAINT fk_iv_venda   FOREIGN KEY (id_venda)   REFERENCES vendas(id_venda) ON DELETE CASCADE,
    CONSTRAINT fk_iv_produto FOREIGN KEY (id_produto) REFERENCES produtos(id_produto)
) ENGINE=InnoDB;

-- ---------- Pedidos de compra ----------
CREATE TABLE pedidos_compra (
    id_pedido     INT AUTO_INCREMENT PRIMARY KEY,
    id_fornecedor INT NOT NULL,
    id_usuario    INT NOT NULL,
    data_pedido   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    status        ENUM('ABERTO','RECEBIDO','CANCELADO') NOT NULL DEFAULT 'ABERTO',
    valor_total   DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_pc_fornecedor FOREIGN KEY (id_fornecedor) REFERENCES fornecedores(id_fornecedor),
    CONSTRAINT fk_pc_usuario    FOREIGN KEY (id_usuario)    REFERENCES usuarios(id_usuario)
) ENGINE=InnoDB;

-- ---------- N:N Pedido de compra <-> Produto ----------
CREATE TABLE itens_pedido_compra (
    id_pedido      INT NOT NULL,
    id_produto     INT NOT NULL,
    quantidade     INT NOT NULL CHECK (quantidade > 0),
    preco_unitario DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (id_pedido, id_produto),
    CONSTRAINT fk_ipc_pedido  FOREIGN KEY (id_pedido)  REFERENCES pedidos_compra(id_pedido) ON DELETE CASCADE,
    CONSTRAINT fk_ipc_produto FOREIGN KEY (id_produto) REFERENCES produtos(id_produto)
) ENGINE=InnoDB;

-- ---------- Promoções ----------
CREATE TABLE promocoes (
    id_promocao     INT AUTO_INCREMENT PRIMARY KEY,
    nome            VARCHAR(80) NOT NULL,
    percentual_desc DECIMAL(5,2) NOT NULL CHECK (percentual_desc > 0 AND percentual_desc <= 100),
    data_inicio     DATE NOT NULL,
    data_fim        DATE NOT NULL,
    ativa           BOOLEAN NOT NULL DEFAULT TRUE,
    CHECK (data_fim >= data_inicio)
) ENGINE=InnoDB;

-- ---------- N:N Promoção <-> Produto ----------
CREATE TABLE promocao_produto (
    id_promocao INT NOT NULL,
    id_produto  INT NOT NULL,
    PRIMARY KEY (id_promocao, id_produto),
    CONSTRAINT fk_pp_promocao FOREIGN KEY (id_promocao) REFERENCES promocoes(id_promocao) ON DELETE CASCADE,
    CONSTRAINT fk_pp_produto  FOREIGN KEY (id_produto)  REFERENCES produtos(id_produto)
) ENGINE=InnoDB;

-- ---------- Auditoria (diferencial) ----------
CREATE TABLE auditoria (
    id_auditoria INT AUTO_INCREMENT PRIMARY KEY,
    id_usuario   INT NOT NULL,
    acao         VARCHAR(50)  NOT NULL,
    tabela       VARCHAR(50)  NOT NULL,
    detalhes     VARCHAR(255),
    data_acao    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_aud_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
) ENGINE=InnoDB;

-- ---------- Índices úteis para pesquisa ----------
CREATE INDEX idx_clientes_nome  ON clientes(nome);
CREATE INDEX idx_produtos_nome  ON produtos(nome);
CREATE INDEX idx_vendas_data    ON vendas(data_venda);

-- ---------- View: produtos com estoque baixo ----------
CREATE VIEW vw_estoque_baixo AS
SELECT p.id_produto, p.nome, c.nome AS categoria, e.quantidade, e.estoque_minimo
FROM produtos p
JOIN estoque e    ON e.id_produto = p.id_produto
JOIN categorias c ON c.id_categoria = p.id_categoria
WHERE e.quantidade <= e.estoque_minimo AND p.ativo = TRUE;

-- =====================================================
-- MASSA DE TESTE
-- Senhas: admin123 / vend123
-- =====================================================
INSERT INTO usuarios (nome, login, senha_hash, perfil) VALUES
('Administrador', 'admin',    SHA2('admin123', 256), 'ADMIN'),
('Maria Vendedora', 'maria',  SHA2('vend123', 256),  'VENDEDOR'),
('João Estoquista', 'joao',   SHA2('vend123', 256),  'ESTOQUISTA');

INSERT INTO categorias (nome, descricao) VALUES
('Material Escolar', 'Lápis, borrachas, réguas, mochilas'),
('Escritório', 'Papéis, grampeadores, pastas'),
('Informática', 'Pen drives, mouses, cabos'),
('Livros', 'Livros didáticos e literatura'),
('Cadernos', 'Cadernos e agendas'),
('Canetas', 'Canetas, marcadores e lapiseiras'),
('Impressoras e Cartuchos', 'Impressoras, tintas e toners');

INSERT INTO fornecedores (razao_social, cnpj, email, telefone) VALUES
('Distribuidora Papel Forte Ltda', '12345678000190', 'contato@papelforte.com', '(11) 3000-1111'),
('Tech Suprimentos S.A.',          '98765432000110', 'vendas@techsup.com',     '(11) 3000-2222'),
('Editora Saber Ltda',             '11222333000144', 'comercial@saber.com',    '(11) 3000-3333');

INSERT INTO clientes (nome, cpf, email, telefone) VALUES
('Ana Souza',   '11111111111', 'ana@email.com',   '(11) 99999-0001'),
('Bruno Lima',  '22222222222', 'bruno@email.com', '(11) 99999-0002'),
('Carla Dias',  '33333333333', 'carla@email.com', '(11) 99999-0003');

INSERT INTO produtos (nome, descricao, codigo_barras, preco_venda, preco_custo, id_categoria) VALUES
('Caderno 10 matérias 200fls', 'Capa dura',            '7890000000011', 24.90, 14.00, 5),
('Caneta Esferográfica Azul',  'Caixa unitária',       '7890000000028',  2.50,  1.00, 6),
('Lápis Preto HB',             'Unidade',              '7890000000035',  1.50,  0.60, 1),
('Resma Papel A4 500fls',      'Papel sulfite 75g',    '7890000000042', 28.00, 19.00, 2),
('Pen Drive 64GB',             'USB 3.0',              '7890000000059', 39.90, 25.00, 3),
('Mouse sem fio',              'USB',                  '7890000000066', 49.90, 30.00, 3),
('Cartucho Preto HP 664',      'Compatível HP',        '7890000000073', 69.90, 45.00, 7),
('Impressora Jato de Tinta',   'Multifuncional',       '7890000000080',499.00,380.00, 7),
('Livro Dom Casmurro',         'Machado de Assis',     '7890000000097', 29.90, 15.00, 4),
('Grampeador Médio',           'Até 20 folhas',        '7890000000103', 18.90, 10.00, 2);

INSERT INTO estoque (id_produto, quantidade, estoque_minimo) VALUES
(1, 50, 10), (2, 200, 50), (3, 150, 50), (4, 40, 10), (5, 3, 5),
(6, 15, 5), (7, 4, 5), (8, 6, 2), (9, 20, 5), (10, 12, 5);

INSERT INTO fornecedor_produto (id_fornecedor, id_produto, preco_fornecido) VALUES
(1, 1, 14.00), (1, 2, 1.00), (1, 3, 0.60), (1, 4, 19.00), (1, 10, 10.00),
(2, 5, 25.00), (2, 6, 30.00), (2, 7, 45.00), (2, 8, 380.00),
(3, 9, 15.00);

INSERT INTO promocoes (nome, percentual_desc, data_inicio, data_fim) VALUES
('Volta às Aulas', 10.00, '2026-01-15', '2026-02-28'),
('Semana Informática', 15.00, '2026-11-20', '2026-12-10');

INSERT INTO promocao_produto (id_promocao, id_produto) VALUES
(1, 1), (1, 2), (1, 3), (2, 5), (2, 6);

-- Uma venda de exemplo
INSERT INTO vendas (id_cliente, id_usuario, forma_pagamento, valor_total) VALUES (1, 2, 'PIX', 52.40);
INSERT INTO itens_venda (id_venda, id_produto, quantidade, preco_unitario) VALUES
(1, 1, 2, 24.90), (1, 2, 1, 2.50);
INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo, quantidade, motivo) VALUES
(1, 2, 'SAIDA', 2, 'Venda #1'), (2, 2, 'SAIDA', 1, 'Venda #1');
UPDATE estoque SET quantidade = quantidade - 2 WHERE id_produto = 1;
UPDATE estoque SET quantidade = quantidade - 1 WHERE id_produto = 2;

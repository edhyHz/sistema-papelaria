# 📒 Sistema de Gerenciamento de Papelaria

Sistema desktop para gerenciar uma papelaria: controle de estoque, vendas, clientes, fornecedores e usuários, desenvolvido em **C# Windows Forms** com banco de dados **MySQL**.

> Trabalho acadêmico da disciplina de Banco de Dados / Programação — aplicação dos conteúdos de modelagem (MER), MySQL, C#, DAO, CRUD, controle de estoque, vendas e GitHub.

---

## 📑 Sumário

1. [Descrição da aplicação](#-descrição-da-aplicação)
2. [Objetivo do sistema](#-objetivo-do-sistema)
3. [Tecnologias utilizadas](#-tecnologias-utilizadas)
4. [Integrantes](#-integrantes)
5. [Funcionalidades](#-funcionalidades)
6. [Modelo do banco de dados](#-modelo-do-banco-de-dados)
7. [Estrutura do projeto](#-estrutura-do-projeto)
8. [Passo a passo para instalação](#-passo-a-passo-para-instalação)
9. [Passo a passo para criação do banco](#-passo-a-passo-para-criação-do-banco)
10. [Passo a passo para execução](#-passo-a-passo-para-execução)
11. [Usuários de teste](#-usuários-de-teste)
12. [Decisões de modelagem](#-decisões-de-modelagem)
13. [Permissões por perfil](#-permissões-por-perfil)

---

## 📝 Descrição da aplicação

A papelaria vende materiais escolares, materiais de escritório, itens de informática, livros, cadernos, canetas, impressoras, cartuchos e produtos relacionados.

O sistema permite gerenciar as operações da empresa: cadastro de clientes, produtos, categorias, fornecedores e usuários, além do **controle de estoque** e do **registro de vendas** com baixa automática no estoque.

## 🎯 Objetivo do sistema

Substituir controles manuais por uma aplicação integrada ao banco de dados, garantindo:

- cadastro organizado de clientes, produtos, categorias e fornecedores;
- registro de vendas com cálculo automático do valor total;
- baixa automática no estoque a cada venda, protegida por **transação**;
- alerta de produtos com estoque baixo;
- histórico e relatório de vendas por período.

## 🛠 Tecnologias utilizadas

| Tecnologia | Uso |
|---|---|
| C# / .NET 10 | Linguagem e plataforma |
| Windows Forms | Interface desktop |
| MySQL 8+ (testado na 9.2) | Banco de dados |
| MySql.Data (Connector/NET) | Integração aplicação ↔ banco |
| Padrão DAO | Camada de acesso a dados |
| Git / GitHub | Versionamento |

## 👥 Integrantes

| Nome | GitHub |
|---|---|
| _Nome completo do integrante 1_ | [@edhyHz](https://github.com/edhyHz) |
| _Nome completo do integrante 2_ | @usuario |
| _Nome completo do integrante 3_ | @usuario |

## ✅ Funcionalidades

- [x] Login de usuário (senha armazenada como hash SHA-256)
- [x] Tela principal com dashboard (indicadores, atalhos e últimas vendas)
- [x] CRUD de clientes
- [x] CRUD de produtos
- [x] CRUD de fornecedores
- [x] CRUD de categorias
- [x] CRUD de usuários
- [x] Pesquisa de clientes (por nome ou CPF)
- [x] Pesquisa de produtos e filtro por categoria
- [x] Registro de venda com carrinho
- [x] Cálculo automático do valor total da venda
- [x] Baixa automática no estoque após a venda (com transação e rollback)
- [x] Movimentação de estoque: saída automática em cada venda e entrada/saída manual
- [x] Consulta de produtos com estoque baixo
- [x] Histórico e relatório de vendas por período
- [x] Controle de permissões por perfil (ADMIN, VENDEDOR e ESTOQUISTA)
- [x] Tema visual personalizado (identidade de papelaria)

## 🗄 Modelo do banco de dados

O banco `papelaria` possui **15 tabelas** e **1 view**, todas em MySQL com `InnoDB` (chaves estrangeiras e transações).

### Diagrama entidade-relacionamento

```mermaid
erDiagram
    CATEGORIAS ||--o{ PRODUTOS : classifica
    PRODUTOS ||--|| ESTOQUE : possui
    PRODUTOS ||--o{ MOVIMENTACOES_ESTOQUE : registra
    USUARIOS ||--o{ MOVIMENTACOES_ESTOQUE : realiza
    CLIENTES |o--o{ VENDAS : compra
    USUARIOS ||--o{ VENDAS : registra
    VENDAS ||--o{ ITENS_VENDA : contem
    PRODUTOS ||--o{ ITENS_VENDA : "vendido em"
    FORNECEDORES ||--o{ FORNECEDOR_PRODUTO : fornece
    PRODUTOS ||--o{ FORNECEDOR_PRODUTO : "fornecido por"
    FORNECEDORES ||--o{ PEDIDOS_COMPRA : recebe
    USUARIOS ||--o{ PEDIDOS_COMPRA : emite
    PEDIDOS_COMPRA ||--o{ ITENS_PEDIDO_COMPRA : contem
    PRODUTOS ||--o{ ITENS_PEDIDO_COMPRA : "pedido em"
    PROMOCOES ||--o{ PROMOCAO_PRODUTO : aplica
    PRODUTOS ||--o{ PROMOCAO_PRODUTO : "participa de"
    USUARIOS ||--o{ AUDITORIA : gera
```

### Tabelas

| Tabela | Descrição |
|---|---|
| `usuarios` | Usuários do sistema (perfil ADMIN, VENDEDOR ou ESTOQUISTA) |
| `clientes` | Clientes da papelaria |
| `categorias` | Categorias de produtos |
| `fornecedores` | Fornecedores |
| `produtos` | Produtos à venda (FK para categoria) |
| `estoque` | Quantidade atual e estoque mínimo (1:1 com produto) |
| `movimentacoes_estoque` | Histórico de entradas e saídas de estoque |
| `vendas` | Cabeçalho da venda (cliente, vendedor, pagamento, total) |
| `pedidos_compra` | Pedidos de compra feitos aos fornecedores |
| `promocoes` | Promoções com percentual e período |
| `auditoria` | Registro de operações dos usuários |
| `fornecedor_produto` | **N:N** Fornecedor ↔ Produto |
| `itens_venda` | **N:N** Venda ↔ Produto |
| `itens_pedido_compra` | **N:N** Pedido de Compra ↔ Produto |
| `promocao_produto` | **N:N** Promoção ↔ Produto |

**View:** `vw_estoque_baixo` — produtos ativos com quantidade menor ou igual ao estoque mínimo.

### Relacionamentos muitos-para-muitos (N:N)

O projeto possui **4 relacionamentos N:N**, resolvidos com tabelas associativas e chave primária composta:

1. **Venda ↔ Produto** → `itens_venda` (quantidade, preço unitário, desconto)
2. **Fornecedor ↔ Produto** → `fornecedor_produto` (preço fornecido)
3. **Pedido de Compra ↔ Produto** → `itens_pedido_compra` (quantidade, preço unitário)
4. **Promoção ↔ Produto** → `promocao_produto`

### Modelagens (PDF)

O MER e o modelo físico completos estão em [`Docs/Modelagem.pdf`](Docs/Modelagem.pdf).

## 📂 Estrutura do projeto

```
Papelaria/
├── Papelaria.sln
├── README.md
├── Docs/                       # PDF das modelagens (MER + modelo físico)
└── Papelaria.App/
    ├── Models/                 # Usuario, Cliente, Produto, Categoria, Fornecedor, ItemVenda
    ├── DAO/                    # UsuarioDAO, ClienteDAO, ProdutoDAO, CategoriaDAO, FornecedorDAO, VendaDAO, MovimentacaoDAO, RelatorioDAO
    ├── Forms/                  # Formulários Windows Forms
    ├── Database/               # Classe de conexão e script SQL (papelaria.sql)
    ├── Utils/                  # Hash, sessão, tema visual e atalhos de interface
    └── Program.cs
```

**Separação em camadas:** os formulários (`Forms`) não executam SQL; todo acesso ao banco passa pelos DAOs (`DAO`), que usam a classe `Conexao` (`Database`) e retornam objetos do `Models`.

## 💻 Passo a passo para instalação

### Pré-requisitos

- Windows 10 ou 11
- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [MySQL Server 8 ou superior](https://dev.mysql.com/downloads/installer/) (e, opcionalmente, o MySQL Workbench)
- [Git](https://git-scm.com/)

Confira as instalações no PowerShell:

```powershell
dotnet --version
git --version
mysql --version
```

> Se `mysql` não for reconhecido, adicione a pasta `bin` do MySQL ao PATH da sessão (ajuste a versão):
> ```powershell
> $env:Path += ";C:\Program Files\MySQL\MySQL Server 9.2\bin"
> ```

### Baixar o projeto

```powershell
git clone https://github.com/edhyHz/sistema-papelaria.git
cd sistema-papelaria
```

## 🗃 Passo a passo para criação do banco

O script `Papelaria.App/Database/papelaria.sql` cria o banco `papelaria`, todas as tabelas, a view e a **massa de teste**.

**Opção A — pelo terminal (PowerShell):**

```powershell
mysql -u root -p -e "source Papelaria.App/Database/papelaria.sql"
```

**Opção B — pelo MySQL Workbench:**

1. Abra a conexão local.
2. Vá em **File → Open SQL Script** e escolha `papelaria.sql`.
3. Clique no raio (**Execute**).

Para conferir:

```powershell
mysql -u root -p -e "USE papelaria; SHOW TABLES;"
```

> ⚠️ O script executa `DROP DATABASE IF EXISTS papelaria`, apagando o banco anterior com esse nome.

### Configurar a conexão

Abra `Papelaria.App/Database/Conexao.cs` e ajuste a string de conexão com o **usuário e a senha do seu MySQL**:

```csharp
"Server=localhost;Port=3306;Database=papelaria;Uid=root;Pwd=SUA_SENHA;CharSet=utf8mb4;"
```

> 🔒 Não envie a sua senha real para o GitHub. Mantenha `SUA_SENHA` no repositório e altere apenas na sua máquina.

## ▶️ Passo a passo para execução

Na pasta do projeto (onde fica o `Papelaria.sln`):

```powershell
dotnet build
dotnet run --project Papelaria.App
```

Ou abra o `Papelaria.sln` no Visual Studio e pressione **F5**.

## 🔑 Usuários de teste

| Usuário | Senha | Perfil |
|---|---|---|
| `admin` | `admin123` | ADMIN |
| `maria` | `vend123` | VENDEDOR |
| `joao` | `vend123` | ESTOQUISTA |

A massa de teste também inclui 7 categorias, 10 produtos, 3 clientes, 3 fornecedores, 2 promoções e 1 venda de exemplo.

## 🧠 Decisões de modelagem

- **Estoque separado de produtos (1:1):** mantém `produtos` com dados cadastrais e isola o saldo, que muda a cada venda e movimentação.
- **`movimentacoes_estoque` como histórico:** toda entrada ou saída é registrada com usuário, data e motivo, permitindo rastrear o saldo.
- **Preço gravado em `itens_venda`:** o `preco_unitario` é copiado no momento da venda, então mudanças futuras de preço não alteram vendas antigas.
- **Tabelas associativas com PK composta** nos relacionamentos N:N, evitando linhas duplicadas.
- **`vendas.id_cliente` opcional (`NULL`):** permite venda de balcão sem cliente cadastrado.
- **Restrições de integridade:** `CHECK` para preços, quantidades e percentuais; `UNIQUE` em CPF, CNPJ, login e código de barras; `ENUM` para perfil, forma de pagamento, tipo de movimentação e status do pedido.
- **`ON DELETE CASCADE` apenas em itens dependentes** (itens da venda, itens do pedido, estoque), preservando o histórico das tabelas principais.
- **Normalização:** modelo em 3ª forma normal, sem dados repetidos entre tabelas (categorias, fornecedores e clientes referenciados por chave estrangeira).
- **Transação na venda:** `VendaDAO.Registrar` grava a venda, os itens, a baixa de estoque e a movimentação em uma única transação, com trava (`SELECT ... FOR UPDATE`) e **rollback** em caso de falha ou estoque insuficiente.
- **Transação na movimentação manual e no cadastro de produto:** `MovimentacaoDAO.Registrar` e `ProdutoDAO.Inserir` também usam transação, mantendo estoque e histórico sempre consistentes.
- **Inativação em vez de exclusão:** produtos e usuários com histórico (vendas ou movimentações) não podem ser excluídos; são desativados, preservando a integridade dos registros.
- **SQL parametrizado** em todas as consultas, evitando SQL Injection.
- **Senhas com hash SHA-256**, sem armazenar texto puro no banco.
- **Escalabilidade e manutenção:** camadas separadas (Model, DAO, Forms, conexão), nomenclatura padronizada e índices nas colunas mais pesquisadas (nome de cliente, nome de produto e data de venda).

## 🔐 Permissões por perfil

O menu do sistema é habilitado de acordo com o perfil do usuário logado. Opções sem permissão ficam acinzentadas.

| Perfil | Acessa |
|---|---|
| ADMIN | Tudo, incluindo o cadastro de usuários |
| VENDEDOR | Clientes, nova venda, histórico de vendas e estoque baixo |
| ESTOQUISTA | Cadastros (exceto usuários), movimentação de estoque, histórico de vendas e estoque baixo |

---

Desenvolvido para fins acadêmicos.

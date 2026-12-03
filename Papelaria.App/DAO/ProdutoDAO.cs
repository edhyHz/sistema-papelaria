using System.Data;
using MySql.Data.MySqlClient;
using Papelaria.App.Database;
using Papelaria.App.Models;

namespace Papelaria.App.DAO;

public class ProdutoDAO
{
    // ---------- Usado pela tela de VENDA (somente produtos ativos) ----------

    /// <summary>Pesquisa produtos por nome/código de barras, com filtro opcional de categoria (0 = todas).</summary>
    public DataTable Listar(string filtro, int idCategoria)
    {
        const string sql = @"SELECT p.id_produto, p.nome, c.nome AS categoria,
                                    p.preco_venda, e.quantidade
                             FROM produtos p
                             JOIN categorias c ON c.id_categoria = p.id_categoria
                             JOIN estoque e    ON e.id_produto   = p.id_produto
                             WHERE p.ativo = TRUE
                               AND (p.nome LIKE @f OR p.codigo_barras LIKE @f)
                               AND (@cat = 0 OR p.id_categoria = @cat)
                             ORDER BY p.nome";

        using var con = Conexao.Criar();
        using var da = new MySqlDataAdapter(sql, con);
        da.SelectCommand!.Parameters.AddWithValue("@f", "%" + filtro + "%");
        da.SelectCommand.Parameters.AddWithValue("@cat", idCategoria);

        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    /// <summary>Categorias para o combo, já com a opção "Todas" (id 0) no topo.</summary>
    public DataTable ListarCategorias()
    {
        using var con = Conexao.Criar();
        using var da = new MySqlDataAdapter("SELECT id_categoria, nome FROM categorias ORDER BY nome", con);
        var dt = new DataTable();
        da.Fill(dt);

        var todas = dt.NewRow();
        todas["id_categoria"] = 0;
        todas["nome"] = "(Todas)";
        dt.Rows.InsertAt(todas, 0);
        return dt;
    }

    // ---------- CRUD de produtos ----------

    /// <summary>Lista todos os produtos (ativos e inativos) com categoria e saldo de estoque.</summary>
    public List<Produto> ListarTodos(string filtro, int idCategoria)
    {
        var lista = new List<Produto>();
        const string sql = @"SELECT p.id_produto, p.nome, p.descricao, p.codigo_barras,
                                    p.preco_venda, p.preco_custo, p.id_categoria,
                                    c.nome AS categoria, e.quantidade, e.estoque_minimo, p.ativo
                             FROM produtos p
                             JOIN categorias c ON c.id_categoria = p.id_categoria
                             LEFT JOIN estoque e ON e.id_produto = p.id_produto
                             WHERE (p.nome LIKE @f OR p.codigo_barras LIKE @f)
                               AND (@cat = 0 OR p.id_categoria = @cat)
                             ORDER BY p.nome";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");
        cmd.Parameters.AddWithValue("@cat", idCategoria);

        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            lista.Add(new Produto
            {
                Id = rd.GetInt32("id_produto"),
                Nome = rd.GetString("nome"),
                Descricao = rd["descricao"] as string,
                CodigoBarras = rd["codigo_barras"] as string,
                PrecoVenda = rd.GetDecimal("preco_venda"),
                PrecoCusto = rd.GetDecimal("preco_custo"),
                IdCategoria = rd.GetInt32("id_categoria"),
                Categoria = rd.GetString("categoria"),
                Quantidade = rd["quantidade"] == DBNull.Value ? 0 : Convert.ToInt32(rd["quantidade"]),
                EstoqueMinimo = rd["estoque_minimo"] == DBNull.Value ? 5 : Convert.ToInt32(rd["estoque_minimo"]),
                Ativo = Convert.ToBoolean(rd["ativo"])
            });
        }
        return lista;
    }

    /// <summary>
    /// Cadastra o produto, cria a linha de estoque e, se houver saldo inicial,
    /// registra a movimentação de ENTRADA. Tudo em uma transação.
    /// </summary>
    public int Inserir(Produto p, int idUsuario)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var tx = con.BeginTransaction();

        try
        {
            int id;
            using (var cmd = new MySqlCommand(
                @"INSERT INTO produtos (nome, descricao, codigo_barras, preco_venda, preco_custo, id_categoria, ativo)
                  VALUES (@nome, @desc, @cod, @venda, @custo, @cat, @ativo);
                  SELECT LAST_INSERT_ID();", con, tx))
            {
                Preencher(cmd, p);
                id = Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (var cmd = new MySqlCommand(
                "INSERT INTO estoque (id_produto, quantidade, estoque_minimo) VALUES (@id, @q, @min)", con, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@q", p.Quantidade);
                cmd.Parameters.AddWithValue("@min", p.EstoqueMinimo);
                cmd.ExecuteNonQuery();
            }

            if (p.Quantidade > 0)
            {
                using var cmd = new MySqlCommand(
                    @"INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo, quantidade, motivo)
                      VALUES (@id, @u, 'ENTRADA', @q, 'Estoque inicial')", con, tx);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@u", idUsuario);
                cmd.Parameters.AddWithValue("@q", p.Quantidade);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return id;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    /// <summary>Atualiza os dados do produto e o estoque mínimo (o saldo só muda por movimentação).</summary>
    public void Atualizar(Produto p)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var tx = con.BeginTransaction();

        try
        {
            using (var cmd = new MySqlCommand(
                @"UPDATE produtos
                  SET nome=@nome, descricao=@desc, codigo_barras=@cod, preco_venda=@venda,
                      preco_custo=@custo, id_categoria=@cat, ativo=@ativo
                  WHERE id_produto=@id", con, tx))
            {
                Preencher(cmd, p);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new MySqlCommand(
                "UPDATE estoque SET estoque_minimo=@min WHERE id_produto=@id", con, tx))
            {
                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.Parameters.AddWithValue("@min", p.EstoqueMinimo);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void Excluir(int id)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand("DELETE FROM produtos WHERE id_produto=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void Preencher(MySqlCommand cmd, Produto p)
    {
        cmd.Parameters.AddWithValue("@id", p.Id);
        cmd.Parameters.AddWithValue("@nome", p.Nome);
        cmd.Parameters.AddWithValue("@desc", (object?)p.Descricao ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cod", (object?)p.CodigoBarras ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@venda", p.PrecoVenda);
        cmd.Parameters.AddWithValue("@custo", p.PrecoCusto);
        cmd.Parameters.AddWithValue("@cat", p.IdCategoria);
        cmd.Parameters.AddWithValue("@ativo", p.Ativo);
    }
}

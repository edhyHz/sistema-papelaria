using System.Data;
using MySql.Data.MySqlClient;
using Papelaria.App.Database;

namespace Papelaria.App.DAO;

public class ProdutoDAO
{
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
}

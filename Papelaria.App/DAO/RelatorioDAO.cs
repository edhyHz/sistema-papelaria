using System.Data;
using MySql.Data.MySqlClient;
using Papelaria.App.Database;

namespace Papelaria.App.DAO;

public class RelatorioDAO
{
    public (int clientes, int produtos, int estoqueBaixo, decimal vendasHoje) Indicadores()
    {
        const string sql = @"SELECT
            (SELECT COUNT(*) FROM clientes),
            (SELECT COUNT(*) FROM produtos WHERE ativo = TRUE),
            (SELECT COUNT(*) FROM vw_estoque_baixo),
            (SELECT IFNULL(SUM(valor_total), 0) FROM vendas WHERE DATE(data_venda) = CURDATE())";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        using var rd = cmd.ExecuteReader();
        rd.Read();
        return (rd.GetInt32(0), rd.GetInt32(1), rd.GetInt32(2), rd.GetDecimal(3));
    }

    public DataTable EstoqueBaixo()
    {
        using var con = Conexao.Criar();
        using var da = new MySqlDataAdapter(
            "SELECT id_produto AS Código, nome AS Produto, categoria AS Categoria, " +
            "quantidade AS Quantidade, estoque_minimo AS Mínimo FROM vw_estoque_baixo ORDER BY quantidade", con);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public DataTable HistoricoVendas(DateTime de, DateTime ate)
    {
        const string sql = @"SELECT v.id_venda AS Venda, v.data_venda AS Data,
                                    IFNULL(c.nome, '(sem cliente)') AS Cliente,
                                    u.nome AS Vendedor, v.forma_pagamento AS Pagamento,
                                    v.valor_total AS Total
                             FROM vendas v
                             LEFT JOIN clientes c ON c.id_cliente = v.id_cliente
                             JOIN usuarios u      ON u.id_usuario = v.id_usuario
                             WHERE v.data_venda >= @de AND v.data_venda < @ate
                             ORDER BY v.data_venda DESC";

        using var con = Conexao.Criar();
        using var da = new MySqlDataAdapter(sql, con);
        da.SelectCommand!.Parameters.AddWithValue("@de", de.Date);
        da.SelectCommand.Parameters.AddWithValue("@ate", ate.Date.AddDays(1));
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    /// <summary>As vendas mais recentes, para o painel principal.</summary>
    public DataTable UltimasVendas(int quantidade = 8)
    {
        const string sql = @"SELECT v.id_venda AS Venda, v.data_venda AS Data,
                                    IFNULL(c.nome, '(sem cliente)') AS Cliente,
                                    u.nome AS Vendedor, v.forma_pagamento AS Pagamento,
                                    v.valor_total AS Total
                             FROM vendas v
                             LEFT JOIN clientes c ON c.id_cliente = v.id_cliente
                             JOIN usuarios u      ON u.id_usuario = v.id_usuario
                             ORDER BY v.data_venda DESC, v.id_venda DESC
                             LIMIT @n";

        using var con = Conexao.Criar();
        using var da = new MySqlDataAdapter(sql, con);
        da.SelectCommand!.Parameters.AddWithValue("@n", quantidade);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }
}

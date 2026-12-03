using System.Data;
using MySql.Data.MySqlClient;
using Papelaria.App.Database;

namespace Papelaria.App.DAO;

public class MovimentacaoDAO
{
    /// <summary>
    /// Registra uma ENTRADA ou SAIDA manual de estoque em uma transação:
    /// confere o saldo (com trava), atualiza o estoque e grava o histórico.
    /// </summary>
    public void Registrar(int idProduto, int idUsuario, string tipo, int quantidade, string motivo)
    {
        if (tipo != "ENTRADA" && tipo != "SAIDA")
            throw new ArgumentException("Tipo de movimentação inválido.");

        using var con = Conexao.Criar();
        con.Open();
        using var tx = con.BeginTransaction();

        try
        {
            int atual;
            using (var cmd = new MySqlCommand(
                "SELECT quantidade FROM estoque WHERE id_produto=@p FOR UPDATE", con, tx))
            {
                cmd.Parameters.AddWithValue("@p", idProduto);
                object? r = cmd.ExecuteScalar();
                if (r == null) throw new InvalidOperationException("Produto sem registro de estoque.");
                atual = Convert.ToInt32(r);
            }

            if (tipo == "SAIDA" && atual < quantidade)
                throw new InvalidOperationException($"Estoque insuficiente (disponível: {atual}).");

            int delta = tipo == "ENTRADA" ? quantidade : -quantidade;

            using (var cmd = new MySqlCommand(
                "UPDATE estoque SET quantidade = quantidade + @d WHERE id_produto=@p", con, tx))
            {
                cmd.Parameters.AddWithValue("@d", delta);
                cmd.Parameters.AddWithValue("@p", idProduto);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new MySqlCommand(
                @"INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo, quantidade, motivo)
                  VALUES (@p, @u, @tipo, @q, @motivo)", con, tx))
            {
                cmd.Parameters.AddWithValue("@p", idProduto);
                cmd.Parameters.AddWithValue("@u", idUsuario);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@q", quantidade);
                cmd.Parameters.AddWithValue("@motivo", motivo);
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

    /// <summary>Últimas 200 movimentações (de um produto, ou de todos se idProduto = 0).</summary>
    public DataTable Historico(int idProduto)
    {
        const string sql = @"SELECT m.data_mov AS Data, p.nome AS Produto, m.tipo AS Tipo,
                                    m.quantidade AS Quantidade, m.motivo AS Motivo, u.nome AS Usuário
                             FROM movimentacoes_estoque m
                             JOIN produtos p ON p.id_produto = m.id_produto
                             JOIN usuarios u ON u.id_usuario = m.id_usuario
                             WHERE (@p = 0 OR m.id_produto = @p)
                             ORDER BY m.data_mov DESC, m.id_movimentacao DESC
                             LIMIT 200";

        using var con = Conexao.Criar();
        using var da = new MySqlDataAdapter(sql, con);
        da.SelectCommand!.Parameters.AddWithValue("@p", idProduto);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }
}

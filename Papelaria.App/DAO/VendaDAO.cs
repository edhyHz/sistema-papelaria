using MySql.Data.MySqlClient;
using Papelaria.App.Database;
using Papelaria.App.Models;

namespace Papelaria.App.DAO;

public class VendaDAO
{
    /// <summary>
    /// Registra a venda inteira em UMA transação:
    /// venda + itens + baixa no estoque + movimentação.
    /// Se qualquer passo falhar, tudo é desfeito (rollback).
    /// </summary>
    public int Registrar(int? idCliente, int idUsuario, string formaPagamento, List<ItemVenda> itens)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var tx = con.BeginTransaction();

        try
        {
            decimal total = itens.Sum(i => i.Subtotal);

            // 1) Cabeçalho da venda
            const string sqlVenda = @"INSERT INTO vendas (id_cliente, id_usuario, forma_pagamento, valor_total)
                                      VALUES (@cli, @usu, @forma, @total);
                                      SELECT LAST_INSERT_ID();";
            int idVenda;
            using (var cmd = new MySqlCommand(sqlVenda, con, tx))
            {
                cmd.Parameters.AddWithValue("@cli", (object?)idCliente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@usu", idUsuario);
                cmd.Parameters.AddWithValue("@forma", formaPagamento);
                cmd.Parameters.AddWithValue("@total", total);
                idVenda = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var item in itens)
            {
                // 2) Trava a linha do estoque e confere se há saldo
                int disponivel;
                using (var cmd = new MySqlCommand(
                    "SELECT quantidade FROM estoque WHERE id_produto=@p FOR UPDATE", con, tx))
                {
                    cmd.Parameters.AddWithValue("@p", item.IdProduto);
                    disponivel = Convert.ToInt32(cmd.ExecuteScalar());
                }
                if (disponivel < item.Quantidade)
                    throw new InvalidOperationException(
                        $"Estoque insuficiente para '{item.Nome}' (disponível: {disponivel}).");

                // 3) Item da venda
                using (var cmd = new MySqlCommand(
                    @"INSERT INTO itens_venda (id_venda, id_produto, quantidade, preco_unitario)
                      VALUES (@v, @p, @q, @preco)", con, tx))
                {
                    cmd.Parameters.AddWithValue("@v", idVenda);
                    cmd.Parameters.AddWithValue("@p", item.IdProduto);
                    cmd.Parameters.AddWithValue("@q", item.Quantidade);
                    cmd.Parameters.AddWithValue("@preco", item.PrecoUnitario);
                    cmd.ExecuteNonQuery();
                }

                // 4) Baixa automática no estoque
                using (var cmd = new MySqlCommand(
                    "UPDATE estoque SET quantidade = quantidade - @q WHERE id_produto = @p", con, tx))
                {
                    cmd.Parameters.AddWithValue("@q", item.Quantidade);
                    cmd.Parameters.AddWithValue("@p", item.IdProduto);
                    cmd.ExecuteNonQuery();
                }

                // 5) Histórico de movimentação (SAÍDA)
                using (var cmd = new MySqlCommand(
                    @"INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo, quantidade, motivo)
                      VALUES (@p, @u, 'SAIDA', @q, @motivo)", con, tx))
                {
                    cmd.Parameters.AddWithValue("@p", item.IdProduto);
                    cmd.Parameters.AddWithValue("@u", idUsuario);
                    cmd.Parameters.AddWithValue("@q", item.Quantidade);
                    cmd.Parameters.AddWithValue("@motivo", $"Venda #{idVenda}");
                    cmd.ExecuteNonQuery();
                }
            }

            tx.Commit();
            return idVenda;
        }
        catch
        {
            tx.Rollback();
            throw; // a tela mostra a mensagem ao usuário
        }
    }
}

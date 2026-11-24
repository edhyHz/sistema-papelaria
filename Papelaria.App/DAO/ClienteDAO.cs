using MySql.Data.MySqlClient;
using Papelaria.App.Database;
using Papelaria.App.Models;

namespace Papelaria.App.DAO;

public class ClienteDAO
{
    // READ + pesquisa por nome ou CPF
    public List<Cliente> Listar(string filtro = "")
    {
        var lista = new List<Cliente>();
        const string sql = @"SELECT id_cliente, nome, cpf, email, telefone, endereco
                             FROM clientes
                             WHERE nome LIKE @f OR cpf LIKE @f
                             ORDER BY nome";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");

        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            lista.Add(new Cliente
            {
                Id = rd.GetInt32("id_cliente"),
                Nome = rd.GetString("nome"),
                Cpf = rd["cpf"] as string,
                Email = rd["email"] as string,
                Telefone = rd["telefone"] as string,
                Endereco = rd["endereco"] as string
            });
        }
        return lista;
    }

    // CREATE
    public void Inserir(Cliente c)
    {
        const string sql = @"INSERT INTO clientes (nome, cpf, email, telefone, endereco)
                             VALUES (@nome, @cpf, @email, @tel, @end)";
        Executar(sql, c);
    }

    // UPDATE
    public void Atualizar(Cliente c)
    {
        const string sql = @"UPDATE clientes
                             SET nome=@nome, cpf=@cpf, email=@email, telefone=@tel, endereco=@end
                             WHERE id_cliente=@id";
        Executar(sql, c);
    }

    // DELETE
    public void Excluir(int id)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand("DELETE FROM clientes WHERE id_cliente=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void Executar(string sql, Cliente c)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@id", c.Id);
        cmd.Parameters.AddWithValue("@nome", c.Nome);
        cmd.Parameters.AddWithValue("@cpf", (object?)c.Cpf ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object?)c.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@tel", (object?)c.Telefone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@end", (object?)c.Endereco ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }
}

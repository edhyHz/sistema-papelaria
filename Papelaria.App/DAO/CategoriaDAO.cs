using MySql.Data.MySqlClient;
using Papelaria.App.Database;
using Papelaria.App.Models;

namespace Papelaria.App.DAO;

public class CategoriaDAO
{
    public List<Categoria> Listar(string filtro = "")
    {
        var lista = new List<Categoria>();
        const string sql = "SELECT id_categoria, nome, descricao FROM categorias WHERE nome LIKE @f ORDER BY nome";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");

        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            lista.Add(new Categoria
            {
                Id = rd.GetInt32("id_categoria"),
                Nome = rd.GetString("nome"),
                Descricao = rd["descricao"] as string
            });
        }
        return lista;
    }

    public void Inserir(Categoria c) =>
        Executar("INSERT INTO categorias (nome, descricao) VALUES (@nome, @desc)", c);

    public void Atualizar(Categoria c) =>
        Executar("UPDATE categorias SET nome=@nome, descricao=@desc WHERE id_categoria=@id", c);

    public void Excluir(int id)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand("DELETE FROM categorias WHERE id_categoria=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void Executar(string sql, Categoria c)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@id", c.Id);
        cmd.Parameters.AddWithValue("@nome", c.Nome);
        cmd.Parameters.AddWithValue("@desc", (object?)c.Descricao ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }
}

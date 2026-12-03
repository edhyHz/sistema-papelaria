using MySql.Data.MySqlClient;
using Papelaria.App.Database;
using Papelaria.App.Models;

namespace Papelaria.App.DAO;

public class FornecedorDAO
{
    public List<Fornecedor> Listar(string filtro = "")
    {
        var lista = new List<Fornecedor>();
        const string sql = @"SELECT id_fornecedor, razao_social, cnpj, email, telefone, endereco
                             FROM fornecedores
                             WHERE razao_social LIKE @f OR cnpj LIKE @f
                             ORDER BY razao_social";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");

        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            lista.Add(new Fornecedor
            {
                Id = rd.GetInt32("id_fornecedor"),
                RazaoSocial = rd.GetString("razao_social"),
                Cnpj = rd.GetString("cnpj"),
                Email = rd["email"] as string,
                Telefone = rd["telefone"] as string,
                Endereco = rd["endereco"] as string
            });
        }
        return lista;
    }

    public void Inserir(Fornecedor f) =>
        Executar(@"INSERT INTO fornecedores (razao_social, cnpj, email, telefone, endereco)
                   VALUES (@razao, @cnpj, @email, @tel, @end)", f);

    public void Atualizar(Fornecedor f) =>
        Executar(@"UPDATE fornecedores
                   SET razao_social=@razao, cnpj=@cnpj, email=@email, telefone=@tel, endereco=@end
                   WHERE id_fornecedor=@id", f);

    public void Excluir(int id)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand("DELETE FROM fornecedores WHERE id_fornecedor=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void Executar(string sql, Fornecedor f)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@id", f.Id);
        cmd.Parameters.AddWithValue("@razao", f.RazaoSocial);
        cmd.Parameters.AddWithValue("@cnpj", f.Cnpj);
        cmd.Parameters.AddWithValue("@email", (object?)f.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@tel", (object?)f.Telefone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@end", (object?)f.Endereco ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }
}

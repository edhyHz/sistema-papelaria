using MySql.Data.MySqlClient;
using Papelaria.App.Database;
using Papelaria.App.Models;
using Papelaria.App.Utils;

namespace Papelaria.App.DAO;

public class UsuarioDAO
{
    /// <summary>Retorna o usuário se login/senha estiverem corretos; senão, null.</summary>
    public Usuario? Autenticar(string login, string senha)
    {
        const string sql = @"SELECT id_usuario, nome, login, perfil
                             FROM usuarios
                             WHERE login = @login AND senha_hash = @senha AND ativo = TRUE";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@login", login);
        cmd.Parameters.AddWithValue("@senha", Hash.Sha256(senha));

        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;

        return new Usuario
        {
            Id = rd.GetInt32("id_usuario"),
            Nome = rd.GetString("nome"),
            Login = rd.GetString("login"),
            Perfil = rd.GetString("perfil")
        };
    }
}

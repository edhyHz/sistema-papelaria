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
        const string sql = @"SELECT id_usuario, nome, login, perfil, ativo
                             FROM usuarios
                             WHERE login = @login AND senha_hash = @senha AND ativo = TRUE";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@login", login);
        cmd.Parameters.AddWithValue("@senha", Hash.Sha256(senha));

        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;

        return Mapear(rd);
    }

    public List<Usuario> Listar(string filtro = "")
    {
        var lista = new List<Usuario>();
        const string sql = @"SELECT id_usuario, nome, login, perfil, ativo
                             FROM usuarios
                             WHERE nome LIKE @f OR login LIKE @f
                             ORDER BY nome";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");

        using var rd = cmd.ExecuteReader();
        while (rd.Read()) lista.Add(Mapear(rd));
        return lista;
    }

    public void Inserir(Usuario u, string senha)
    {
        const string sql = @"INSERT INTO usuarios (nome, login, senha_hash, perfil, ativo)
                             VALUES (@nome, @login, @senha, @perfil, @ativo)";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@nome", u.Nome);
        cmd.Parameters.AddWithValue("@login", u.Login);
        cmd.Parameters.AddWithValue("@senha", Hash.Sha256(senha));
        cmd.Parameters.AddWithValue("@perfil", u.Perfil);
        cmd.Parameters.AddWithValue("@ativo", u.Ativo);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Atualiza o usuário. Se novaSenha for vazia, a senha atual é mantida.</summary>
    public void Atualizar(Usuario u, string novaSenha)
    {
        bool trocaSenha = !string.IsNullOrEmpty(novaSenha);
        string sql = trocaSenha
            ? "UPDATE usuarios SET nome=@nome, login=@login, perfil=@perfil, ativo=@ativo, senha_hash=@senha WHERE id_usuario=@id"
            : "UPDATE usuarios SET nome=@nome, login=@login, perfil=@perfil, ativo=@ativo WHERE id_usuario=@id";

        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@id", u.Id);
        cmd.Parameters.AddWithValue("@nome", u.Nome);
        cmd.Parameters.AddWithValue("@login", u.Login);
        cmd.Parameters.AddWithValue("@perfil", u.Perfil);
        cmd.Parameters.AddWithValue("@ativo", u.Ativo);
        if (trocaSenha) cmd.Parameters.AddWithValue("@senha", Hash.Sha256(novaSenha));
        cmd.ExecuteNonQuery();
    }

    public void Excluir(int id)
    {
        using var con = Conexao.Criar();
        con.Open();
        using var cmd = new MySqlCommand("DELETE FROM usuarios WHERE id_usuario=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static Usuario Mapear(MySqlDataReader rd) => new Usuario
    {
        Id = rd.GetInt32("id_usuario"),
        Nome = rd.GetString("nome"),
        Login = rd.GetString("login"),
        Perfil = rd.GetString("perfil"),
        Ativo = Convert.ToBoolean(rd["ativo"])
    };
}

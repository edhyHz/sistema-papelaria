using MySql.Data.MySqlClient;

namespace Papelaria.App.Database;

/// <summary>Classe de conexão: centraliza a string de conexão com o MySQL.</summary>
public static class Conexao
{
    // >>> TROQUE a senha pela do SEU MySQL <<<
    private const string ConnectionString =
        "Server=localhost;Port=3306;Database=papelaria;Uid=root;Pwd=SUA_SENHA;CharSet=utf8mb4;";

    public static MySqlConnection Criar() => new MySqlConnection(ConnectionString);
}

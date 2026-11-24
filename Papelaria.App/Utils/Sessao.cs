using Papelaria.App.Models;

namespace Papelaria.App.Utils;

/// <summary>Guarda o usuário logado durante a execução.</summary>
public static class Sessao
{
    public static Usuario? UsuarioAtual { get; set; }
}

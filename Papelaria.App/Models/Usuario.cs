namespace Papelaria.App.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Login { get; set; } = "";
    public string Perfil { get; set; } = "VENDEDOR";
    public bool Ativo { get; set; } = true;
}

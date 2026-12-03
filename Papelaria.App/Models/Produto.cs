namespace Papelaria.App.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public string? CodigoBarras { get; set; }
    public decimal PrecoVenda { get; set; }
    public decimal PrecoCusto { get; set; }
    public int IdCategoria { get; set; }
    public string Categoria { get; set; } = "";   // nome da categoria (apenas para exibição)
    public int Quantidade { get; set; }           // saldo atual do estoque
    public int EstoqueMinimo { get; set; } = 5;
    public bool Ativo { get; set; } = true;
}

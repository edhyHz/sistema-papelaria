namespace Papelaria.App.Models;

public class ItemVenda
{
    public int IdProduto { get; set; }
    public string Nome { get; set; } = "";
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }

    // Cálculo automático do subtotal
    public decimal Subtotal => Quantidade * PrecoUnitario;
}

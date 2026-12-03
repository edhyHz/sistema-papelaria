using System.ComponentModel;
using System.Data;
using Papelaria.App.DAO;
using Papelaria.App.Models;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>Registro de venda: pesquisa de produtos, carrinho, total automático e finalização.</summary>
public class FormVenda : Form
{
    private readonly ProdutoDAO produtoDao = new();
    private readonly ClienteDAO clienteDao = new();
    private readonly VendaDAO vendaDao = new();

    private readonly TextBox txtBusca = UI.Campo(60, 10, 200);
    private readonly ComboBox cmbCategoria = new() { Left = 340, Top = 10, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView gridProdutos = new() { Dock = DockStyle.Top, Height = 190 };
    private readonly DataGridView gridCarrinho = new() { Dock = DockStyle.Fill };
    private readonly NumericUpDown numQtd = new() { Left = 115, Top = 9, Width = 80, Minimum = 1, Maximum = 9999, Value = 1, TextAlign = HorizontalAlignment.Center };
    private readonly ComboBox cmbCliente = new() { Left = 70, Top = 10, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cmbPagamento = new() { Left = 440, Top = 10, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label lblTotal = new() { Left = 620, Top = 8, AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), Text = "Total: R$ 0,00" };

    private readonly BindingList<ItemVenda> carrinho = new();

    public FormVenda()
    {
        Text = "Nova Venda";
        Size = new Size(950, 720);
        StartPosition = FormStartPosition.CenterParent;
        UI.ConfigurarGrid(gridProdutos);
        UI.ConfigurarGrid(gridCarrinho);
        gridCarrinho.DataSource = carrinho;
        carrinho.ListChanged += (s, e) => AtualizarTotal();

        // --- filtro de produtos ---
        var btnBuscar = UI.Botao("Pesquisar", 540, 8);
        btnBuscar.Click += (s, e) => CarregarProdutos();
        var pnlFiltro = new Panel { Dock = DockStyle.Top, Height = 45 };
        pnlFiltro.Controls.AddRange(new Control[]
        {
            UI.Rotulo("Buscar:", 10, 10), txtBusca,
            UI.Rotulo("Categoria:", 275, 10), cmbCategoria, btnBuscar
        });

        // --- adicionar/remover item ---
        var btnAdd = UI.Botao("Adicionar", 215, 8);
        var btnRem = UI.Botao("Remover item", 325, 8, 120);
        btnAdd.Click += (s, e) => AdicionarItem();
        btnRem.Click += (s, e) => RemoverItem();
        var pnlAdd = new Panel { Dock = DockStyle.Top, Height = 48 };
        pnlAdd.Controls.AddRange(new Control[] { UI.Rotulo("Quantidade:", 10, 9), numQtd, btnAdd, btnRem });

        // --- rodapé: cliente, pagamento, total, finalizar ---
        cmbPagamento.Items.AddRange(new object[] { "DINHEIRO", "CARTAO_DEBITO", "CARTAO_CREDITO", "PIX" });
        cmbPagamento.SelectedIndex = 0;
        var btnFinalizar = UI.Botao("Finalizar venda", 620, 45, 150);
        btnFinalizar.Height = 32;
        btnFinalizar.Click += (s, e) => Finalizar();
        var pnlRodape = new Panel { Dock = DockStyle.Bottom, Height = 90 };
        pnlRodape.Controls.AddRange(new Control[]
        {
            UI.Rotulo("Cliente:", 10, 10), cmbCliente,
            UI.Rotulo("Pagamento:", 360, 10), cmbPagamento,
            lblTotal, btnFinalizar
        });

        // Ordem: Fill primeiro; depois bordas de baixo pra cima / de cima pra baixo
        Controls.AddRange(new Control[] { gridCarrinho, pnlRodape, pnlAdd, gridProdutos, pnlFiltro, Tema.Cabecalho("Nova Venda") });
        Tema.Aplicar(this);
        lblTotal.ForeColor = Tema.Verde;

        Load += (s, e) => { CarregarTudo(); FormatarCarrinho(); };
    }

    private void CarregarTudo()
    {
        try
        {
            cmbCategoria.DisplayMember = "nome";
            cmbCategoria.ValueMember = "id_categoria";
            cmbCategoria.DataSource = produtoDao.ListarCategorias();

            var clientes = clienteDao.Listar();
            clientes.Insert(0, new Cliente { Id = 0, Nome = "(Sem cliente)" });
            cmbCliente.DisplayMember = "Nome";
            cmbCliente.ValueMember = "Id";
            cmbCliente.DataSource = clientes;

            CarregarProdutos();
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar dados:\n" + ex.Message);
        }
    }

    private void CarregarProdutos()
    {
        try
        {
            int idCat = cmbCategoria.SelectedValue is int v ? v : 0;
            gridProdutos.DataSource = produtoDao.Listar(txtBusca.Text.Trim(), idCat);
            FormatarProdutos();
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao pesquisar produtos:\n" + ex.Message);
        }
    }

    // Títulos amigáveis nas colunas
    private void FormatarProdutos()
    {
        if (gridProdutos.Columns.Count == 0) return;
        gridProdutos.Columns["id_produto"]!.HeaderText = "Código";
        gridProdutos.Columns["nome"]!.HeaderText = "Produto";
        gridProdutos.Columns["categoria"]!.HeaderText = "Categoria";
        gridProdutos.Columns["preco_venda"]!.HeaderText = "Preço";
        gridProdutos.Columns["preco_venda"]!.DefaultCellStyle.Format = "C2";
        gridProdutos.Columns["quantidade"]!.HeaderText = "Estoque";
    }

    private void FormatarCarrinho()
    {
        if (gridCarrinho.Columns.Count == 0) return;
        gridCarrinho.Columns["IdProduto"]!.Visible = false;
        gridCarrinho.Columns["Nome"]!.HeaderText = "Produto";
        gridCarrinho.Columns["PrecoUnitario"]!.HeaderText = "Preço unit.";
        gridCarrinho.Columns["PrecoUnitario"]!.DefaultCellStyle.Format = "C2";
        gridCarrinho.Columns["Subtotal"]!.DefaultCellStyle.Format = "C2";
    }

    private void AdicionarItem()
    {
        if (gridProdutos.CurrentRow?.DataBoundItem is not DataRowView row)
        {
            UI.Aviso("Selecione um produto.");
            return;
        }

        int id = Convert.ToInt32(row["id_produto"]);
        int estoque = Convert.ToInt32(row["quantidade"]);
        int qtd = (int)numQtd.Value;

        var existente = carrinho.FirstOrDefault(i => i.IdProduto == id);
        int totalDesejado = qtd + (existente?.Quantidade ?? 0);
        if (totalDesejado > estoque)
        {
            UI.Aviso($"Estoque insuficiente. Disponível: {estoque}.");
            return;
        }

        if (existente != null)
        {
            existente.Quantidade = totalDesejado;
            carrinho.ResetBindings();
        }
        else
        {
            carrinho.Add(new ItemVenda
            {
                IdProduto = id,
                Nome = row["nome"].ToString() ?? "",
                Quantidade = qtd,
                PrecoUnitario = Convert.ToDecimal(row["preco_venda"])
            });
        }
        numQtd.Value = 1;
    }

    private void RemoverItem()
    {
        if (gridCarrinho.CurrentRow?.DataBoundItem is ItemVenda item)
            carrinho.Remove(item);
    }

    // Cálculo automático do valor total
    private void AtualizarTotal() =>
        lblTotal.Text = $"Total: {carrinho.Sum(i => i.Subtotal):C2}";

    private void Finalizar()
    {
        if (carrinho.Count == 0)
        {
            UI.Aviso("Adicione ao menos um produto.");
            return;
        }

        int idCli = cmbCliente.SelectedValue is int c ? c : 0;

        try
        {
            int idVenda = vendaDao.Registrar(
                idCli == 0 ? null : idCli,
                Sessao.UsuarioAtual!.Id,
                cmbPagamento.SelectedItem!.ToString()!,
                carrinho.ToList());

            MessageBox.Show($"Venda #{idVenda} registrada com sucesso!\nTotal: {carrinho.Sum(i => i.Subtotal):C2}",
                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            carrinho.Clear();
            CarregarProdutos(); // atualiza o estoque na tela
        }
        catch (InvalidOperationException ex) // regra de negócio (estoque insuficiente)
        {
            UI.Aviso(ex.Message);
            CarregarProdutos();
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao registrar a venda (nada foi gravado):\n" + ex.Message);
        }
    }
}

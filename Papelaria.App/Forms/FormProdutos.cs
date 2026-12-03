using MySql.Data.MySqlClient;
using Papelaria.App.DAO;
using Papelaria.App.Models;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>CRUD de produtos (com categoria, preços e estoque inicial/mínimo).</summary>
public class FormProdutos : Form
{
    private readonly ProdutoDAO dao = new();
    private readonly CategoriaDAO categoriaDao = new();

    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };

    // Pesquisa
    private readonly TextBox txtBusca = UI.Campo(70, 10, 220);
    private readonly ComboBox cmbFiltro = new() { Left = 380, Top = 10, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

    // Campos de edição
    private readonly TextBox txtNome = new() { Left = 95, Top = 10, Width = 300, MaxLength = 120 };
    private readonly TextBox txtDescricao = new() { Left = 95, Top = 45, Width = 300, MaxLength = 255 };
    private readonly ComboBox cmbCategoria = new() { Left = 510, Top = 10, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtCodigo = new() { Left = 510, Top = 45, Width = 220, MaxLength = 20 };
    private readonly NumericUpDown numVenda = new() { Left = 110, Top = 80, Width = 90, DecimalPlaces = 2, Maximum = 999999, Minimum = 0 };
    private readonly NumericUpDown numCusto = new() { Left = 320, Top = 80, Width = 90, DecimalPlaces = 2, Maximum = 999999, Minimum = 0 };
    private readonly NumericUpDown numEstoque = new() { Left = 540, Top = 80, Width = 70, Maximum = 999999, Minimum = 0 };
    private readonly NumericUpDown numMinimo = new() { Left = 720, Top = 80, Width = 60, Maximum = 999999, Minimum = 0, Value = 5 };
    private readonly CheckBox chkAtivo = new() { Left = 10, Top = 115, Width = 200, Text = "Produto ativo", Checked = true };

    private int idSelecionado = 0;
    private bool suprimir = false;

    public FormProdutos()
    {
        Text = "Cadastro de Produtos";
        Size = new Size(960, 680);
        StartPosition = FormStartPosition.CenterParent;
        UI.ConfigurarGrid(grid);

        // ---- Pesquisa ----
        var btnBuscar = UI.Botao("Pesquisar", 580, 8);
        btnBuscar.Click += (s, e) => Carregar();
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
        pnlTop.Controls.AddRange(new Control[]
        {
            UI.Rotulo("Buscar:", 10, 10), txtBusca,
            UI.Rotulo("Categoria:", 300, 10), cmbFiltro, btnBuscar
        });

        // ---- Edição ----
        var btnNovo = UI.Botao("Novo", 95, 155);
        var btnSalvar = UI.Botao("Salvar", 195, 155);
        var btnExcluir = UI.Botao("Excluir", 295, 155);
        btnNovo.Click += (s, e) => LimparCampos();
        btnSalvar.Click += (s, e) => Salvar();
        btnExcluir.Click += (s, e) => Excluir();

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 200 };
        pnlBottom.Controls.AddRange(new Control[]
        {
            UI.Rotulo("Nome*:", 10, 10), txtNome,
            UI.Rotulo("Descrição:", 10, 45), txtDescricao,
            UI.Rotulo("Categoria*:", 420, 10), cmbCategoria,
            UI.Rotulo("Cód. barras:", 420, 45), txtCodigo,
            UI.Rotulo("Preço venda*:", 10, 80), numVenda,
            UI.Rotulo("Preço custo:", 225, 80), numCusto,
            UI.Rotulo("Estoque inicial:", 430, 80), numEstoque,
            UI.Rotulo("Estoque mín.:", 625, 80), numMinimo,
            chkAtivo,
            btnNovo, btnSalvar, btnExcluir
        });

        grid.SelectionChanged += (s, e) => SelecionarLinha();
        Controls.AddRange(new Control[] { grid, pnlBottom, pnlTop, Tema.Cabecalho("Cadastro de Produtos") });
        Tema.Aplicar(this);
        Load += (s, e) => { CarregarCombos(); Carregar(); };
    }

    private void CarregarCombos()
    {
        try
        {
            cmbFiltro.DisplayMember = "nome";
            cmbFiltro.ValueMember = "id_categoria";
            cmbFiltro.DataSource = dao.ListarCategorias(); // inclui "(Todas)"

            cmbCategoria.DisplayMember = "Nome";
            cmbCategoria.ValueMember = "Id";
            cmbCategoria.DataSource = categoriaDao.Listar();
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar categorias:\n" + ex.Message);
        }
    }

    private void Carregar()
    {
        suprimir = true;
        try
        {
            int idCat = cmbFiltro.SelectedValue is int v ? v : 0;
            grid.DataSource = dao.ListarTodos(txtBusca.Text.Trim(), idCat);
            FormatarGrid();
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar produtos:\n" + ex.Message);
        }
        finally
        {
            suprimir = false;
        }
        LimparCampos();
    }

    private void Coluna(string nome, string titulo, string? formato = null)
    {
        var c = grid.Columns[nome];
        if (c == null) return;
        c.HeaderText = titulo;
        if (formato != null) c.DefaultCellStyle.Format = formato;
    }

    private void FormatarGrid()
    {
        Coluna("Id", "Cód.");
        Coluna("CodigoBarras", "Cód. barras");
        Coluna("PrecoVenda", "Preço", "C2");
        Coluna("Quantidade", "Estoque");
        Coluna("EstoqueMinimo", "Mín.");

        foreach (var nome in new[] { "Descricao", "PrecoCusto", "IdCategoria" })
            if (grid.Columns[nome] != null) grid.Columns[nome]!.Visible = false;

        // Inativos em cinza; estoque baixo em vermelho
        foreach (DataGridViewRow r in grid.Rows)
        {
            if (r.DataBoundItem is not Produto p) continue;
            if (!p.Ativo) r.DefaultCellStyle.ForeColor = Color.Gray;
            else if (p.Quantidade <= p.EstoqueMinimo) r.DefaultCellStyle.ForeColor = Tema.Vermelho;
        }
    }

    private static decimal Lim(decimal valor, NumericUpDown n) =>
        Math.Max(n.Minimum, Math.Min(valor, n.Maximum));

    private static string? Nulo(string texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private void SelecionarLinha()
    {
        if (suprimir) return;
        if (grid.CurrentRow?.DataBoundItem is not Produto p) return;

        idSelecionado = p.Id;
        txtNome.Text = p.Nome;
        txtDescricao.Text = p.Descricao ?? "";
        txtCodigo.Text = p.CodigoBarras ?? "";
        cmbCategoria.SelectedValue = p.IdCategoria;
        numVenda.Value = Lim(p.PrecoVenda, numVenda);
        numCusto.Value = Lim(p.PrecoCusto, numCusto);
        numMinimo.Value = Lim(p.EstoqueMinimo, numMinimo);
        chkAtivo.Checked = p.Ativo;

        // O saldo só muda por movimentação de estoque (ou venda): aqui fica somente leitura
        numEstoque.Value = Lim(p.Quantidade, numEstoque);
        numEstoque.Enabled = false;
    }

    private void LimparCampos()
    {
        suprimir = true;
        idSelecionado = 0;
        txtNome.Clear(); txtDescricao.Clear(); txtCodigo.Clear();
        numVenda.Value = 0; numCusto.Value = 0; numMinimo.Value = 5;
        numEstoque.Value = 0; numEstoque.Enabled = true;
        chkAtivo.Checked = true;
        if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
        grid.CurrentCell = null;
        grid.ClearSelection();
        suprimir = false;
        txtNome.Focus();
    }

    private void Salvar()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            UI.Aviso("O nome do produto é obrigatório.");
            return;
        }
        if (cmbCategoria.SelectedValue is not int idCategoria)
        {
            UI.Aviso("Selecione uma categoria (cadastre uma antes, se necessário).");
            return;
        }
        if (numVenda.Value <= 0)
        {
            UI.Aviso("Informe o preço de venda.");
            return;
        }

        var p = new Produto
        {
            Id = idSelecionado,
            Nome = txtNome.Text.Trim(),
            Descricao = Nulo(txtDescricao.Text),
            CodigoBarras = Nulo(txtCodigo.Text),
            PrecoVenda = numVenda.Value,
            PrecoCusto = numCusto.Value,
            IdCategoria = idCategoria,
            Quantidade = (int)numEstoque.Value,
            EstoqueMinimo = (int)numMinimo.Value,
            Ativo = chkAtivo.Checked
        };

        try
        {
            if (p.Id == 0) dao.Inserir(p, Sessao.UsuarioAtual!.Id);
            else dao.Atualizar(p);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            UI.Aviso("Já existe um produto com esse código de barras.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao salvar:\n" + ex.Message);
        }
    }

    private void Excluir()
    {
        if (idSelecionado == 0) { UI.Aviso("Selecione um produto."); return; }
        if (MessageBox.Show("Excluir este produto?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            dao.Excluir(idSelecionado);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            UI.Aviso("Este produto possui vendas, pedidos ou movimentações de estoque.\n" +
                     "Para tirá-lo de circulação, desmarque \"Produto ativo\" e salve.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao excluir:\n" + ex.Message);
        }
    }
}

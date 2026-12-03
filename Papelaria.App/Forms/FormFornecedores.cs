using MySql.Data.MySqlClient;
using Papelaria.App.DAO;
using Papelaria.App.Models;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>CRUD de fornecedores.</summary>
public class FormFornecedores : Form
{
    private readonly FornecedorDAO dao = new();
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };

    private readonly TextBox txtBusca = UI.Campo(70, 10, 250);
    private readonly TextBox txtRazao = new() { Left = 110, Top = 10, Width = 300, MaxLength = 120 };
    private readonly TextBox txtCnpj = new() { Left = 110, Top = 45, Width = 150, MaxLength = 14 };
    private readonly TextBox txtEmail = new() { Left = 110, Top = 80, Width = 300, MaxLength = 100 };
    private readonly TextBox txtTelefone = new() { Left = 530, Top = 10, Width = 160, MaxLength = 20 };
    private readonly TextBox txtEndereco = new() { Left = 530, Top = 45, Width = 300, MaxLength = 200 };

    private int idSelecionado = 0;
    private bool suprimir = false;

    public FormFornecedores()
    {
        Text = "Cadastro de Fornecedores";
        Size = new Size(950, 640);
        StartPosition = FormStartPosition.CenterParent;
        UI.ConfigurarGrid(grid);

        var btnBuscar = UI.Botao("Pesquisar", 330, 8);
        btnBuscar.Click += (s, e) => Carregar();
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
        pnlTop.Controls.AddRange(new Control[] { UI.Rotulo("Buscar:", 10, 10), txtBusca, btnBuscar });

        var btnNovo = UI.Botao("Novo", 110, 118);
        var btnSalvar = UI.Botao("Salvar", 210, 118);
        var btnExcluir = UI.Botao("Excluir", 310, 118);
        btnNovo.Click += (s, e) => LimparCampos();
        btnSalvar.Click += (s, e) => Salvar();
        btnExcluir.Click += (s, e) => Excluir();

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 158 };
        pnlBottom.Controls.AddRange(new Control[]
        {
            UI.Rotulo("Razão social*:", 10, 10), txtRazao,
            UI.Rotulo("CNPJ*:", 10, 45), txtCnpj,
            UI.Rotulo("E-mail:", 10, 80), txtEmail,
            UI.Rotulo("Telefone:", 445, 10), txtTelefone,
            UI.Rotulo("Endereço:", 445, 45), txtEndereco,
            btnNovo, btnSalvar, btnExcluir
        });

        grid.SelectionChanged += (s, e) => SelecionarLinha();
        Controls.AddRange(new Control[] { grid, pnlBottom, pnlTop, Tema.Cabecalho("Cadastro de Fornecedores") });
        Tema.Aplicar(this);
        Load += (s, e) => Carregar();
    }

    private void Carregar()
    {
        suprimir = true;
        try
        {
            grid.DataSource = dao.Listar(txtBusca.Text.Trim());
            if (grid.Columns["RazaoSocial"] != null) grid.Columns["RazaoSocial"]!.HeaderText = "Razão social";
            if (grid.Columns["Endereco"] != null) grid.Columns["Endereco"]!.HeaderText = "Endereço";
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar fornecedores:\n" + ex.Message);
        }
        finally
        {
            suprimir = false;
        }
        LimparCampos();
    }

    private void SelecionarLinha()
    {
        if (suprimir) return;
        if (grid.CurrentRow?.DataBoundItem is not Fornecedor f) return;
        idSelecionado = f.Id;
        txtRazao.Text = f.RazaoSocial;
        txtCnpj.Text = f.Cnpj;
        txtEmail.Text = f.Email ?? "";
        txtTelefone.Text = f.Telefone ?? "";
        txtEndereco.Text = f.Endereco ?? "";
    }

    private void LimparCampos()
    {
        suprimir = true;
        idSelecionado = 0;
        txtRazao.Clear(); txtCnpj.Clear(); txtEmail.Clear(); txtTelefone.Clear(); txtEndereco.Clear();
        grid.CurrentCell = null;
        grid.ClearSelection();
        suprimir = false;
        txtRazao.Focus();
    }

    private static string? Nulo(string texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private void Salvar()
    {
        if (string.IsNullOrWhiteSpace(txtRazao.Text))
        {
            UI.Aviso("A razão social é obrigatória.");
            return;
        }
        if (txtCnpj.Text.Length != 14 || !txtCnpj.Text.All(char.IsDigit))
        {
            UI.Aviso("O CNPJ deve ter 14 dígitos numéricos (sem pontos, barra ou traço).");
            return;
        }

        var f = new Fornecedor
        {
            Id = idSelecionado,
            RazaoSocial = txtRazao.Text.Trim(),
            Cnpj = txtCnpj.Text,
            Email = Nulo(txtEmail.Text),
            Telefone = Nulo(txtTelefone.Text),
            Endereco = Nulo(txtEndereco.Text)
        };

        try
        {
            if (f.Id == 0) dao.Inserir(f); else dao.Atualizar(f);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            UI.Aviso("Já existe um fornecedor com esse CNPJ.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao salvar:\n" + ex.Message);
        }
    }

    private void Excluir()
    {
        if (idSelecionado == 0) { UI.Aviso("Selecione um fornecedor."); return; }
        if (MessageBox.Show("Excluir este fornecedor?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            dao.Excluir(idSelecionado);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            UI.Aviso("Não é possível excluir: o fornecedor possui produtos ou pedidos de compra vinculados.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao excluir:\n" + ex.Message);
        }
    }
}

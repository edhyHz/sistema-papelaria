using MySql.Data.MySqlClient;
using Papelaria.App.DAO;
using Papelaria.App.Models;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>CRUD de clientes + pesquisa.</summary>
public class FormClientes : Form
{
    private readonly ClienteDAO dao = new();
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };

    private readonly TextBox txtBusca = UI.Campo(70, 10, 250);
    private readonly TextBox txtNome = UI.Campo(80, 10, 300);
    private readonly TextBox txtCpf = new() { Left = 80, Top = 45, Width = 150, MaxLength = 11 };
    private readonly TextBox txtEmail = UI.Campo(80, 80, 300);
    private readonly TextBox txtTelefone = UI.Campo(500, 10, 150);
    private readonly TextBox txtEndereco = UI.Campo(500, 45, 300);

    private int idSelecionado = 0; // 0 = novo cadastro
    private bool suprimir = false; // evita preencher os campos enquanto a grade é recarregada

    public FormClientes()
    {
        Text = "Cadastro de Clientes";
        Size = new Size(900, 640);
        StartPosition = FormStartPosition.CenterParent;
        UI.ConfigurarGrid(grid);

        // Painel de pesquisa
        var btnBuscar = UI.Botao("Pesquisar", 330, 8);
        btnBuscar.Click += (s, e) => Carregar();
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
        pnlTop.Controls.AddRange(new Control[] { UI.Rotulo("Buscar:", 10, 10), txtBusca, btnBuscar });

        // Painel de edição
        var btnNovo = UI.Botao("Novo", 80, 115);
        var btnSalvar = UI.Botao("Salvar", 180, 115);
        var btnExcluir = UI.Botao("Excluir", 280, 115);
        btnNovo.Click += (s, e) => LimparCampos();
        btnSalvar.Click += (s, e) => Salvar();
        btnExcluir.Click += (s, e) => Excluir();

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 155 };
        pnlBottom.Controls.AddRange(new Control[]
        {
            UI.Rotulo("Nome*:", 10, 10), txtNome,
            UI.Rotulo("CPF:", 10, 45), txtCpf,
            UI.Rotulo("E-mail:", 10, 80), txtEmail,
            UI.Rotulo("Telefone:", 430, 10), txtTelefone,
            UI.Rotulo("Endereço:", 430, 45), txtEndereco,
            btnNovo, btnSalvar, btnExcluir
        });

        grid.SelectionChanged += (s, e) => SelecionarLinha();
        Controls.AddRange(new Control[] { grid, pnlBottom, pnlTop, Tema.Cabecalho("Cadastro de Clientes") });
        Tema.Aplicar(this);
        Load += (s, e) => Carregar();
    }

    private void Carregar()
    {
        suprimir = true;
        try
        {
            grid.DataSource = dao.Listar(txtBusca.Text.Trim());
            if (grid.Columns["Endereco"] != null) grid.Columns["Endereco"]!.HeaderText = "Endereço";
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar clientes:\n" + ex.Message);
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
        if (grid.CurrentRow?.DataBoundItem is not Cliente c) return;
        idSelecionado = c.Id;
        txtNome.Text = c.Nome;
        txtCpf.Text = c.Cpf ?? "";
        txtEmail.Text = c.Email ?? "";
        txtTelefone.Text = c.Telefone ?? "";
        txtEndereco.Text = c.Endereco ?? "";
    }

    private void LimparCampos()
    {
        suprimir = true;
        idSelecionado = 0;
        txtNome.Clear(); txtCpf.Clear(); txtEmail.Clear(); txtTelefone.Clear(); txtEndereco.Clear();
        grid.CurrentCell = null;
        grid.ClearSelection();
        suprimir = false;
        txtNome.Focus();
    }

    private void Salvar()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            UI.Aviso("O nome é obrigatório.");
            return;
        }
        if (txtCpf.Text.Length > 0 && (txtCpf.Text.Length != 11 || !txtCpf.Text.All(char.IsDigit)))
        {
            UI.Aviso("O CPF deve ter 11 dígitos numéricos.");
            return;
        }

        var c = new Cliente
        {
            Id = idSelecionado,
            Nome = txtNome.Text.Trim(),
            Cpf = string.IsNullOrWhiteSpace(txtCpf.Text) ? null : txtCpf.Text,
            Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
            Telefone = string.IsNullOrWhiteSpace(txtTelefone.Text) ? null : txtTelefone.Text.Trim(),
            Endereco = string.IsNullOrWhiteSpace(txtEndereco.Text) ? null : txtEndereco.Text.Trim()
        };

        try
        {
            if (c.Id == 0) dao.Inserir(c); else dao.Atualizar(c);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1062) // chave duplicada
        {
            UI.Aviso("Já existe um cliente com esse CPF.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao salvar:\n" + ex.Message);
        }
    }

    private void Excluir()
    {
        if (idSelecionado == 0) { UI.Aviso("Selecione um cliente."); return; }
        if (MessageBox.Show("Excluir este cliente?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            dao.Excluir(idSelecionado);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1451) // possui vendas vinculadas
        {
            UI.Aviso("Não é possível excluir: o cliente possui vendas registradas.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao excluir:\n" + ex.Message);
        }
    }
}

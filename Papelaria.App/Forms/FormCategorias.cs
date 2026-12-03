using MySql.Data.MySqlClient;
using Papelaria.App.DAO;
using Papelaria.App.Models;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>CRUD de categorias de produtos.</summary>
public class FormCategorias : Form
{
    private readonly CategoriaDAO dao = new();
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };

    private readonly TextBox txtBusca = UI.Campo(70, 10, 250);
    private readonly TextBox txtNome = new() { Left = 95, Top = 10, Width = 300, MaxLength = 60 };
    private readonly TextBox txtDescricao = new() { Left = 95, Top = 45, Width = 500, MaxLength = 200 };

    private int idSelecionado = 0;
    private bool suprimir = false;

    public FormCategorias()
    {
        Text = "Cadastro de Categorias";
        Size = new Size(800, 580);
        StartPosition = FormStartPosition.CenterParent;
        UI.ConfigurarGrid(grid);

        var btnBuscar = UI.Botao("Pesquisar", 330, 8);
        btnBuscar.Click += (s, e) => Carregar();
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
        pnlTop.Controls.AddRange(new Control[] { UI.Rotulo("Buscar:", 10, 10), txtBusca, btnBuscar });

        var btnNovo = UI.Botao("Novo", 95, 90);
        var btnSalvar = UI.Botao("Salvar", 195, 90);
        var btnExcluir = UI.Botao("Excluir", 295, 90);
        btnNovo.Click += (s, e) => LimparCampos();
        btnSalvar.Click += (s, e) => Salvar();
        btnExcluir.Click += (s, e) => Excluir();

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 135 };
        pnlBottom.Controls.AddRange(new Control[]
        {
            UI.Rotulo("Nome*:", 10, 10), txtNome,
            UI.Rotulo("Descrição:", 10, 45), txtDescricao,
            btnNovo, btnSalvar, btnExcluir
        });

        grid.SelectionChanged += (s, e) => SelecionarLinha();
        Controls.AddRange(new Control[] { grid, pnlBottom, pnlTop, Tema.Cabecalho("Cadastro de Categorias") });
        Tema.Aplicar(this);
        Load += (s, e) => Carregar();
    }

    private void Carregar()
    {
        suprimir = true;
        try
        {
            grid.DataSource = dao.Listar(txtBusca.Text.Trim());
            if (grid.Columns["Descricao"] != null) grid.Columns["Descricao"]!.HeaderText = "Descrição";
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar categorias:\n" + ex.Message);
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
        if (grid.CurrentRow?.DataBoundItem is not Categoria c) return;
        idSelecionado = c.Id;
        txtNome.Text = c.Nome;
        txtDescricao.Text = c.Descricao ?? "";
    }

    private void LimparCampos()
    {
        suprimir = true;
        idSelecionado = 0;
        txtNome.Clear();
        txtDescricao.Clear();
        grid.CurrentCell = null;
        grid.ClearSelection();
        suprimir = false;
        txtNome.Focus();
    }

    private void Salvar()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            UI.Aviso("O nome da categoria é obrigatório.");
            return;
        }

        var c = new Categoria
        {
            Id = idSelecionado,
            Nome = txtNome.Text.Trim(),
            Descricao = string.IsNullOrWhiteSpace(txtDescricao.Text) ? null : txtDescricao.Text.Trim()
        };

        try
        {
            if (c.Id == 0) dao.Inserir(c); else dao.Atualizar(c);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            UI.Aviso("Já existe uma categoria com esse nome.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao salvar:\n" + ex.Message);
        }
    }

    private void Excluir()
    {
        if (idSelecionado == 0) { UI.Aviso("Selecione uma categoria."); return; }
        if (MessageBox.Show("Excluir esta categoria?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            dao.Excluir(idSelecionado);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            UI.Aviso("Não é possível excluir: existem produtos nesta categoria.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao excluir:\n" + ex.Message);
        }
    }
}

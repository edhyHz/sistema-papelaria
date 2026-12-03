using MySql.Data.MySqlClient;
using Papelaria.App.DAO;
using Papelaria.App.Models;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>CRUD de usuários (acesso restrito ao perfil ADMIN pelo menu).</summary>
public class FormUsuarios : Form
{
    private readonly UsuarioDAO dao = new();
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };

    private readonly TextBox txtBusca = UI.Campo(70, 10, 250);
    private readonly TextBox txtNome = new() { Left = 95, Top = 10, Width = 300, MaxLength = 100 };
    private readonly TextBox txtLogin = new() { Left = 95, Top = 45, Width = 200, MaxLength = 50 };
    private readonly TextBox txtSenha = new() { Left = 95, Top = 80, Width = 200, UseSystemPasswordChar = true };
    private readonly ComboBox cmbPerfil = new() { Left = 510, Top = 10, Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox chkAtivo = new() { Left = 510, Top = 45, Width = 200, Text = "Usuário ativo", Checked = true };

    private int idSelecionado = 0;
    private bool suprimir = false;

    public FormUsuarios()
    {
        Text = "Cadastro de Usuários";
        Size = new Size(900, 620);
        StartPosition = FormStartPosition.CenterParent;
        UI.ConfigurarGrid(grid);

        cmbPerfil.Items.AddRange(new object[] { "ADMIN", "VENDEDOR", "ESTOQUISTA" });
        cmbPerfil.SelectedIndex = 1;

        var btnBuscar = UI.Botao("Pesquisar", 330, 8);
        btnBuscar.Click += (s, e) => Carregar();
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
        pnlTop.Controls.AddRange(new Control[] { UI.Rotulo("Buscar:", 10, 10), txtBusca, btnBuscar });

        var btnNovo = UI.Botao("Novo", 95, 125);
        var btnSalvar = UI.Botao("Salvar", 195, 125);
        var btnExcluir = UI.Botao("Excluir", 295, 125);
        btnNovo.Click += (s, e) => LimparCampos();
        btnSalvar.Click += (s, e) => Salvar();
        btnExcluir.Click += (s, e) => Excluir();

        var dica = new Label
        {
            Text = "(ao editar, deixe em branco para manter a senha atual)",
            Left = 305, Top = 84, AutoSize = true, ForeColor = Color.Gray
        };

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 170 };
        pnlBottom.Controls.AddRange(new Control[]
        {
            UI.Rotulo("Nome*:", 10, 10), txtNome,
            UI.Rotulo("Login*:", 10, 45), txtLogin,
            UI.Rotulo("Senha:", 10, 80), txtSenha, dica,
            UI.Rotulo("Perfil*:", 440, 10), cmbPerfil,
            chkAtivo,
            btnNovo, btnSalvar, btnExcluir
        });

        grid.SelectionChanged += (s, e) => SelecionarLinha();
        Controls.AddRange(new Control[] { grid, pnlBottom, pnlTop, Tema.Cabecalho("Cadastro de Usuários") });
        Tema.Aplicar(this);
        Load += (s, e) => Carregar();
    }

    private void Carregar()
    {
        suprimir = true;
        try
        {
            grid.DataSource = dao.Listar(txtBusca.Text.Trim());
            if (grid.Columns["Id"] != null) grid.Columns["Id"]!.HeaderText = "Cód.";
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar usuários:\n" + ex.Message);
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
        if (grid.CurrentRow?.DataBoundItem is not Usuario u) return;
        idSelecionado = u.Id;
        txtNome.Text = u.Nome;
        txtLogin.Text = u.Login;
        txtSenha.Clear();
        cmbPerfil.SelectedItem = u.Perfil;
        chkAtivo.Checked = u.Ativo;
    }

    private void LimparCampos()
    {
        suprimir = true;
        idSelecionado = 0;
        txtNome.Clear(); txtLogin.Clear(); txtSenha.Clear();
        cmbPerfil.SelectedIndex = 1;
        chkAtivo.Checked = true;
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

        string login = txtLogin.Text.Trim();
        if (login.Length < 3 || login.Contains(' '))
        {
            UI.Aviso("O login deve ter ao menos 3 caracteres e não pode ter espaços.");
            return;
        }
        if (cmbPerfil.SelectedItem is not string perfil)
        {
            UI.Aviso("Selecione o perfil.");
            return;
        }

        bool novo = idSelecionado == 0;
        if ((novo || txtSenha.Text.Length > 0) && txtSenha.Text.Length < 4)
        {
            UI.Aviso(novo ? "Informe uma senha com ao menos 4 caracteres."
                          : "A nova senha deve ter ao menos 4 caracteres.");
            return;
        }
        if (!novo && idSelecionado == Sessao.UsuarioAtual?.Id && !chkAtivo.Checked)
        {
            UI.Aviso("Você não pode desativar o seu próprio usuário.");
            return;
        }

        var u = new Usuario
        {
            Id = idSelecionado,
            Nome = txtNome.Text.Trim(),
            Login = login,
            Perfil = perfil,
            Ativo = chkAtivo.Checked
        };

        try
        {
            if (novo) dao.Inserir(u, txtSenha.Text);
            else dao.Atualizar(u, txtSenha.Text);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            UI.Aviso("Já existe um usuário com esse login.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao salvar:\n" + ex.Message);
        }
    }

    private void Excluir()
    {
        if (idSelecionado == 0) { UI.Aviso("Selecione um usuário."); return; }
        if (idSelecionado == Sessao.UsuarioAtual?.Id)
        {
            UI.Aviso("Você não pode excluir o seu próprio usuário.");
            return;
        }
        if (MessageBox.Show("Excluir este usuário?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            dao.Excluir(idSelecionado);
            Carregar();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            UI.Aviso("Este usuário possui vendas ou movimentações registradas.\n" +
                     "Para bloquear o acesso, desmarque \"Usuário ativo\" e salve.");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao excluir:\n" + ex.Message);
        }
    }
}

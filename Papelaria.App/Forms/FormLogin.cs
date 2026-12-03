using Papelaria.App.DAO;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

public class FormLogin : Form
{
    private readonly TextBox txtLogin = UI.Campo(250, 70, 200);
    private readonly TextBox txtSenha = UI.Campo(250, 110, 200);
    private readonly Button btnEntrar = UI.Botao("Entrar", 250, 160, 110);
    private readonly Button btnCancelar = UI.Botao("Cancelar", 370, 160, 80);

    public FormLogin()
    {
        Text = "Papelaria - Login";
        ClientSize = new Size(480, 240);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        txtSenha.UseSystemPasswordChar = true;
        AcceptButton = btnEntrar;    // Enter = Entrar
        CancelButton = btnCancelar;  // Esc = Cancelar

        btnEntrar.Click += Entrar;
        btnCancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;

        // Faixa lateral estilo capa de caderno
        var lateral = new Panel { Dock = DockStyle.Left, Width = 170, BackColor = Tema.Tinta };
        lateral.Controls.Add(new Label
        {
            Text = "Gestão de estoque\ne vendas",
            ForeColor = Tema.Marca,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopCenter,
            Padding = new Padding(0, 10, 0, 0)
        });
        lateral.Controls.Add(new Label
        {
            Text = "Papelaria",
            ForeColor = Color.White,
            Font = new Font("Georgia", 22, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 110,
            TextAlign = ContentAlignment.BottomCenter
        });
        lateral.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 6, BackColor = Tema.Marca });

        var titulo = new Label
        {
            Text = "Entrar no sistema",
            Font = new Font("Georgia", 14, FontStyle.Bold),
            ForeColor = Tema.Tinta,
            Left = 190,
            Top = 20,
            AutoSize = true
        };

        Controls.AddRange(new Control[]
        {
            lateral, titulo,
            UI.Rotulo("Usuário:", 185, 70), txtLogin,
            UI.Rotulo("Senha:", 185, 110), txtSenha,
            btnEntrar, btnCancelar
        });

        Tema.Aplicar(this);
    }

    private void Entrar(object? sender, EventArgs e)
    {
        // Validação de campos obrigatórios
        if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
        {
            UI.Aviso("Informe usuário e senha.");
            return;
        }

        try
        {
            var usuario = new UsuarioDAO().Autenticar(txtLogin.Text.Trim(), txtSenha.Text);
            if (usuario == null)
            {
                UI.Aviso("Usuário ou senha inválidos.");
                txtSenha.Clear();
                txtSenha.Focus();
                return;
            }

            Sessao.UsuarioAtual = usuario;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            UI.Erro("Não foi possível conectar ao banco de dados:\n" + ex.Message);
        }
    }
}

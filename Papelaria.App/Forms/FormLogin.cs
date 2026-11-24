using Papelaria.App.DAO;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

public class FormLogin : Form
{
    private readonly TextBox txtLogin = UI.Campo(90, 25, 190);
    private readonly TextBox txtSenha = UI.Campo(90, 65, 190);
    private readonly Button btnEntrar = UI.Botao("Entrar", 90, 110, 100);
    private readonly Button btnCancelar = UI.Botao("Cancelar", 200, 110, 80);

    public FormLogin()
    {
        Text = "Papelaria - Login";
        ClientSize = new Size(320, 170);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        txtSenha.UseSystemPasswordChar = true;
        AcceptButton = btnEntrar;    // Enter = Entrar
        CancelButton = btnCancelar;  // Esc = Cancelar

        btnEntrar.Click += Entrar;
        btnCancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[]
        {
            UI.Rotulo("Usuário:", 20, 25), txtLogin,
            UI.Rotulo("Senha:", 20, 65), txtSenha,
            btnEntrar, btnCancelar
        });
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

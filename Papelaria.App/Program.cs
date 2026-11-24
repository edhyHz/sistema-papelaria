using Papelaria.App.Forms;

namespace Papelaria.App;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Mostra o login; só abre o sistema se a autenticação der certo
        using var login = new FormLogin();
        if (login.ShowDialog() == DialogResult.OK)
            Application.Run(new FormPrincipal());
    }
}

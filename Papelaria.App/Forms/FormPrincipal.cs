using Papelaria.App.DAO;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>Tela principal: menu + dashboard com indicadores.</summary>
public class FormPrincipal : Form
{
    private readonly Label lblClientes = new();
    private readonly Label lblProdutos = new();
    private readonly Label lblBaixo = new();
    private readonly Label lblHoje = new();

    public FormPrincipal()
    {
        Text = $"Papelaria - {Sessao.UsuarioAtual?.Nome} ({Sessao.UsuarioAtual?.Perfil})";
        WindowState = FormWindowState.Maximized;

        // ---- Menu ----
        var menu = new MenuStrip();

        var mCad = new ToolStripMenuItem("Cadastros");
        mCad.DropDownItems.Add("Clientes", null, (s, e) => new FormClientes().ShowDialog());
        // TODO: adicionar Produtos, Fornecedores, Categorias e Usuários (copiar o padrão do FormClientes)

        var mVendas = new ToolStripMenuItem("Vendas");
        mVendas.DropDownItems.Add("Nova venda", null, (s, e) => { new FormVenda().ShowDialog(); AtualizarDashboard(); });
        mVendas.DropDownItems.Add("Histórico / Relatório", null, (s, e) => new FormHistoricoVendas().ShowDialog());

        var mEstoque = new ToolStripMenuItem("Estoque");
        mEstoque.DropDownItems.Add("Produtos com estoque baixo", null, (s, e) =>
            new FormGrade("Estoque baixo", new RelatorioDAO().EstoqueBaixo()).ShowDialog());
        // TODO: Movimentação de estoque (entrada/saída manual)

        var mSair = new ToolStripMenuItem("Sair", null, (s, e) => Close());

        menu.Items.AddRange(new ToolStripItem[] { mCad, mVendas, mEstoque, mSair });
        MainMenuStrip = menu;

        // ---- Dashboard ----
        var painel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        painel.Controls.Add(Card("Clientes", lblClientes));
        painel.Controls.Add(Card("Produtos ativos", lblProdutos));
        painel.Controls.Add(Card("Estoque baixo", lblBaixo));
        painel.Controls.Add(Card("Vendas de hoje", lblHoje));

        Controls.Add(painel);
        Controls.Add(menu);

        Activated += (s, e) => AtualizarDashboard();
    }

    private static Panel Card(string titulo, Label valor)
    {
        var p = new Panel { Width = 220, Height = 110, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(10) };
        var t = new Label { Text = titulo, Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleCenter };
        valor.Dock = DockStyle.Fill;
        valor.TextAlign = ContentAlignment.MiddleCenter;
        valor.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        p.Controls.Add(valor);
        p.Controls.Add(t);
        return p;
    }

    private void AtualizarDashboard()
    {
        try
        {
            var (clientes, produtos, baixo, hoje) = new RelatorioDAO().Indicadores();
            lblClientes.Text = clientes.ToString();
            lblProdutos.Text = produtos.ToString();
            lblBaixo.Text = baixo.ToString();
            lblHoje.Text = hoje.ToString("C2");
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar indicadores:\n" + ex.Message);
        }
    }
}

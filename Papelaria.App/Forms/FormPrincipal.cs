using System.Globalization;
using Papelaria.App.DAO;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>Tela principal em tela cheia: menu, indicadores, atalhos e últimas vendas.</summary>
public class FormPrincipal : Form
{
    private readonly Label lblClientes = new();
    private readonly Label lblProdutos = new();
    private readonly Label lblBaixo = new();
    private readonly Label lblHoje = new();
    private readonly DataGridView gridUltimas = new() { Dock = DockStyle.Fill };

    public FormPrincipal()
    {
        Text = $"Papelaria - {Sessao.UsuarioAtual?.Nome} ({Sessao.UsuarioAtual?.Perfil})";

        // Tela cheia, sem a barra do Windows (sem botões de minimizar/maximizar/fechar)
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;

        // ---- Menu ----
        var menu = new MenuStrip();

        // ---- Permissões por perfil ----
        string perfil = Sessao.UsuarioAtual?.Perfil ?? "";
        bool admin = perfil == "ADMIN";
        bool vendedor = admin || perfil == "VENDEDOR";
        bool estoquista = admin || perfil == "ESTOQUISTA";

        var mCad = new ToolStripMenuItem("Cadastros");
        mCad.DropDownItems.Add("Clientes", null, (s, e) => new FormClientes().ShowDialog());
        var miProdutos = mCad.DropDownItems.Add("Produtos", null, (s, e) => new FormProdutos().ShowDialog());
        var miCategorias = mCad.DropDownItems.Add("Categorias", null, (s, e) => new FormCategorias().ShowDialog());
        var miFornecedores = mCad.DropDownItems.Add("Fornecedores", null, (s, e) => new FormFornecedores().ShowDialog());
        var miUsuarios = mCad.DropDownItems.Add("Usuários", null, (s, e) => new FormUsuarios().ShowDialog());
        miProdutos.Enabled = estoquista;
        miCategorias.Enabled = estoquista;
        miFornecedores.Enabled = estoquista;
        miUsuarios.Enabled = admin;

        var mVendas = new ToolStripMenuItem("Vendas");
        var miNovaVenda = mVendas.DropDownItems.Add("Nova venda", null, (s, e) => AbrirVenda());
        mVendas.DropDownItems.Add("Histórico / Relatório", null, (s, e) => new FormHistoricoVendas().ShowDialog());
        miNovaVenda.Enabled = vendedor;

        var mEstoque = new ToolStripMenuItem("Estoque");
        var miMovimentacao = mEstoque.DropDownItems.Add("Movimentação de estoque", null, (s, e) => new FormMovimentacao().ShowDialog());
        mEstoque.DropDownItems.Add("Produtos com estoque baixo", null, (s, e) => AbrirEstoqueBaixo());
        miMovimentacao.Enabled = estoquista;

        // "Sair" fica no canto direito do menu
        var mSair = new ToolStripMenuItem("Sair") { Alignment = ToolStripItemAlignment.Right };
        mSair.Click += (s, e) => Sair();

        menu.Items.AddRange(new ToolStripItem[] { mCad, mVendas, mEstoque, mSair });
        MainMenuStrip = menu;

        // ---- Corpo: grade de 4 colunas que ocupa a tela toda ----
        var tabela = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30, 20, 30, 20),
            ColumnCount = 4,
            RowCount = 5
        };
        for (int i = 0; i < 4; i++) tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 160)); // cards
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));  // título "Atalhos"
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));  // botões
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));  // título "Últimas vendas"
        tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // tabela de vendas

        // Linha 0: cards estilo post-it
        tabela.Controls.Add(Card("Clientes", lblClientes, Color.FromArgb(255, 243, 160), Color.FromArgb(235, 200, 60)), 0, 0);
        tabela.Controls.Add(Card("Produtos ativos", lblProdutos, Color.FromArgb(197, 225, 250), Color.FromArgb(100, 160, 220)), 1, 0);
        tabela.Controls.Add(Card("Estoque baixo", lblBaixo, Color.FromArgb(255, 205, 210), Color.FromArgb(225, 110, 120)), 2, 0);
        tabela.Controls.Add(Card("Vendas de hoje", lblHoje, Color.FromArgb(207, 238, 200), Color.FromArgb(100, 180, 95)), 3, 0);

        // Linhas 1 e 2: atalhos rápidos
        var tituloAtalhos = Secao("Atalhos rápidos");
        tabela.Controls.Add(tituloAtalhos, 0, 1);
        tabela.SetColumnSpan(tituloAtalhos, 4);

        var atalhos = new[]
        {
            Atalho("Nova venda", () => AbrirVenda()),
            Atalho("Clientes", () => new FormClientes().ShowDialog()),
            Atalho("Estoque baixo", () => AbrirEstoqueBaixo()),
            Atalho("Histórico de vendas", () => new FormHistoricoVendas().ShowDialog())
        };
        for (int i = 0; i < atalhos.Length; i++) tabela.Controls.Add(atalhos[i], i, 2);
        atalhos[0].Enabled = vendedor; // "Nova venda" depende do perfil

        // Linhas 3 e 4: últimas vendas
        var tituloVendas = Secao("Últimas vendas");
        tabela.Controls.Add(tituloVendas, 0, 3);
        tabela.SetColumnSpan(tituloVendas, 4);

        UI.ConfigurarGrid(gridUltimas);
        gridUltimas.Margin = new Padding(10, 0, 10, 0);
        tabela.Controls.Add(gridUltimas, 0, 4);
        tabela.SetColumnSpan(gridUltimas, 4);

        // Ordem do Dock: corpo (Fill) primeiro, cabeçalho depois, menu por último (fica no topo)
        string data = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy", new CultureInfo("pt-BR"));
        Controls.Add(tabela);
        Controls.Add(Tema.Cabecalho($"Olá, {Sessao.UsuarioAtual?.Nome}  •  Painel da Papelaria", data));
        Controls.Add(menu);

        Tema.Aplicar(this);

        // Botões de atalho maiores (depois do tema, que define a fonte padrão)
        foreach (var b in atalhos) b.Font = new Font("Segoe UI", 13f, FontStyle.Bold);

        Activated += (s, e) => AtualizarDashboard();
    }

    private static CardPostIt Card(string titulo, Label valor, Color cor, Color fita)
    {
        // O próprio CardPostIt desenha o fundo, a fita, a sombra e o furo
        var p = new CardPostIt
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10),
            Padding = new Padding(0, 16, 8, 8), // deixa espaço para a fita e a sombra
            Cor = cor,
            CorFita = fita
        };

        var t = new Label
        {
            Text = titulo,
            Dock = DockStyle.Top,
            Height = 44,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Tema.Texto,
            BackColor = Color.Transparent
        };

        valor.Dock = DockStyle.Fill;
        valor.TextAlign = ContentAlignment.MiddleCenter;
        valor.Font = new Font("Georgia", 30, FontStyle.Bold);
        valor.ForeColor = Tema.Tinta;
        valor.BackColor = Color.Transparent;

        p.Controls.Add(valor);
        p.Controls.Add(t);
        return p;
    }

    private static Label Secao(string texto) => new Label
    {
        Text = texto,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Georgia", 14, FontStyle.Bold),
        ForeColor = Tema.Tinta,
        Margin = new Padding(10, 0, 0, 0)
    };

    private static Button Atalho(string texto, Action acao)
    {
        var b = new Button { Text = texto, Dock = DockStyle.Fill, Margin = new Padding(10) };
        b.Click += (s, e) => acao();
        return b;
    }

    private void AbrirVenda()
    {
        new FormVenda().ShowDialog();
        AtualizarDashboard();
    }

    private void AbrirEstoqueBaixo()
    {
        try
        {
            new FormGrade("Estoque baixo", new RelatorioDAO().EstoqueBaixo()).ShowDialog();
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar o estoque:\n" + ex.Message);
        }
    }

    private void Sair()
    {
        if (MessageBox.Show("Deseja realmente sair do sistema?", "Sair",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            Close();
    }

    private void AtualizarDashboard()
    {
        try
        {
            var dao = new RelatorioDAO();
            var (clientes, produtos, baixo, hoje) = dao.Indicadores();
            lblClientes.Text = clientes.ToString();
            lblProdutos.Text = produtos.ToString();
            lblBaixo.Text = baixo.ToString();
            lblHoje.Text = hoje.ToString("C2");

            gridUltimas.DataSource = dao.UltimasVendas(8);
            if (gridUltimas.Columns["Total"] != null)
                gridUltimas.Columns["Total"]!.DefaultCellStyle.Format = "C2";
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar o painel:\n" + ex.Message);
        }
    }
}

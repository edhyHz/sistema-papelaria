namespace Papelaria.App.Utils;

/// <summary>
/// Tema visual "papelaria": papel creme, azul de caneta e marca-texto amarelo.
/// Para mudar o visual do sistema inteiro, altere as cores abaixo.
/// </summary>
public static class Tema
{
    // ---- Paleta ----
    public static readonly Color Papel         = Color.FromArgb(253, 248, 235); // fundo (papel creme)
    public static readonly Color PapelEscuro   = Color.FromArgb(240, 230, 205);
    public static readonly Color PapelListrado = Color.FromArgb(250, 244, 226);
    public static readonly Color Tinta         = Color.FromArgb(31, 58, 95);    // azul de caneta
    public static readonly Color TintaClara    = Color.FromArgb(52, 92, 145);   // destaque do menu
    public static readonly Color Kraft         = Color.FromArgb(166, 124, 82);  // papel kraft
    public static readonly Color Marca         = Color.FromArgb(255, 226, 89);  // marca-texto
    public static readonly Color Vermelho      = Color.FromArgb(190, 65, 55);
    public static readonly Color Verde         = Color.FromArgb(46, 125, 80);
    public static readonly Color Texto         = Color.FromArgb(55, 45, 35);

    // ---- Fontes ----
    public static readonly Font Fonte       = new Font("Segoe UI", 10f);
    public static readonly Font FonteTitulo = new Font("Georgia", 16f, FontStyle.Bold);

    /// <summary>Aplica o tema a um formulário e a todos os controles dentro dele.</summary>
    public static void Aplicar(Form f)
    {
        f.BackColor = Papel;
        f.ForeColor = Texto;
        f.Font = Fonte;
        AplicarFilhos(f);
    }

    /// <summary>Faixa de título azul com listra amarela (como uma capa de caderno).</summary>
    public static Panel Cabecalho(string texto, string? direita = null)
    {
        var p = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Tinta };
        var l = new Label
        {
            Text = texto,
            ForeColor = Color.White,
            Font = FonteTitulo,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0)
        };
        var faixa = new Panel { Dock = DockStyle.Bottom, Height = 4, BackColor = Marca };

        p.Controls.Add(l); // Fill primeiro
        if (!string.IsNullOrEmpty(direita))
        {
            p.Controls.Add(new Label
            {
                Text = direita,
                ForeColor = Marca,
                Font = new Font("Segoe UI", 10.5f),
                Dock = DockStyle.Right,
                Width = 360,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 20, 0)
            });
        }
        p.Controls.Add(faixa); // borda inferior por último (ocupa a largura toda)
        return p;
    }

    private static void AplicarFilhos(Control pai)
    {
        foreach (Control c in pai.Controls)
        {
            switch (c)
            {
                case Button b:
                    EstilizarBotao(b);
                    break;
                case DataGridView g:
                    EstilizarGrid(g);
                    break;
                case TextBox t:
                    t.BackColor = Color.White;
                    t.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ComboBox cb:
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = Color.White;
                    break;
                case MenuStrip m:
                    EstilizarMenu(m);
                    break;
            }

            if (c.HasChildren) AplicarFilhos(c);
        }
    }

    private static void EstilizarBotao(Button b)
    {
        Color cor = b.Text switch
        {
            "Excluir" or "Remover item" or "Estoque baixo" => Vermelho,
            "Salvar" or "Finalizar venda" or "Nova venda" => Verde,
            "Cancelar" or "Clientes" => Kraft,
            _ => Tinta
        };

        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.UseVisualStyleBackColor = false;
        b.BackColor = cor;
        b.ForeColor = Color.White;
        b.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        b.Cursor = Cursors.Hand;

        Color hover = ControlPaint.Light(cor, 0.25f);
        b.MouseEnter += (s, e) => b.BackColor = hover;
        b.MouseLeave += (s, e) => b.BackColor = cor;
    }

    private static void EstilizarGrid(DataGridView g)
    {
        g.EnableHeadersVisualStyles = false;
        g.BorderStyle = BorderStyle.None;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = PapelEscuro;
        g.BackgroundColor = Papel;

        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 34;
        g.ColumnHeadersDefaultCellStyle.BackColor = Tinta;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tinta;

        g.DefaultCellStyle.BackColor = Color.White;
        g.DefaultCellStyle.ForeColor = Texto;
        g.DefaultCellStyle.SelectionBackColor = Marca;   // linha selecionada = marca-texto
        g.DefaultCellStyle.SelectionForeColor = Texto;
        g.AlternatingRowsDefaultCellStyle.BackColor = PapelListrado;
        g.RowTemplate.Height = 28;
    }

    private static void EstilizarMenu(MenuStrip m)
    {
        // Renderer próprio: menu azul, item selecionado azul mais claro, texto SEMPRE branco
        var renderer = new RendererMenu();
        m.Renderer = renderer;
        ToolStripManager.Renderer = renderer; // vale também para as listas que se abrem

        m.BackColor = Tinta;
        m.ForeColor = Color.White;
        m.Font = new Font("Segoe UI", 10.5f);
        m.Padding = new Padding(10, 6, 0, 6);

        foreach (var item in m.Items.OfType<ToolStripMenuItem>())
        {
            item.ForeColor = Color.White;
            item.DropDown.BackColor = Tinta;
            foreach (ToolStripItem sub in item.DropDownItems)
            {
                sub.ForeColor = Color.White;
                sub.BackColor = Tinta;
                sub.Font = new Font("Segoe UI", 10.5f);
            }
        }
    }

    // ---------- Cores do menu ----------
    private class CoresMenu : ProfessionalColorTable
    {
        public override Color MenuItemSelected => TintaClara;
        public override Color MenuItemBorder => Marca;
        public override Color MenuItemSelectedGradientBegin => TintaClara;
        public override Color MenuItemSelectedGradientEnd => TintaClara;
        public override Color MenuItemPressedGradientBegin => TintaClara;
        public override Color MenuItemPressedGradientMiddle => TintaClara;
        public override Color MenuItemPressedGradientEnd => TintaClara;
        public override Color MenuBorder => Marca;
        public override Color ToolStripDropDownBackground => Tinta;
        public override Color ImageMarginGradientBegin => Tinta;
        public override Color ImageMarginGradientMiddle => Tinta;
        public override Color ImageMarginGradientEnd => Tinta;
        public override Color MenuStripGradientBegin => Tinta;
        public override Color MenuStripGradientEnd => Tinta;
        public override Color SeparatorDark => TintaClara;
        public override Color SeparatorLight => TintaClara;
    }

    private class RendererMenu : ToolStripProfessionalRenderer
    {
        public RendererMenu() : base(new CoresMenu()) { RoundedEdges = false; }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Color.White : Color.FromArgb(110, 135, 170);
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Color.White;
            base.OnRenderArrow(e);
        }
    }
}

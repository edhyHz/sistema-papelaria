using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Papelaria.App.Utils;

/// <summary>
/// Card estilo post-it: cantos arredondados, sombra suave, fita colorida no topo
/// e um furo no canto superior direito.
/// </summary>
public class CardPostIt : Panel
{
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Cor { get; set; } = Color.FromArgb(255, 243, 160);     // cor do papel
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color CorFita { get; set; } = Color.FromArgb(235, 200, 60);  // cor da faixa do topo

    private const int Raio = 18;        // arredondamento dos cantos
    private const int DiametroFuro = 20; // tamanho do furo

    public CardPostIt()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 60 || Height < 60)
        {
            base.OnPaint(e);
            return;
        }

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color fundo = Parent?.BackColor ?? Tema.Papel;
        g.Clear(fundo);

        var forma = new Rectangle(0, 0, Width - 7, Height - 7);
        var sombra = new Rectangle(3, 4, Width - 7, Height - 7);

        // Sombra
        using (var pSombra = Arredondado(sombra, Raio))
        using (var bSombra = new SolidBrush(Color.FromArgb(45, 60, 40, 20)))
            g.FillPath(bSombra, pSombra);

        // Papel
        using var pForma = Arredondado(forma, Raio);
        using (var bPapel = new SolidBrush(Cor))
            g.FillPath(bPapel, pForma);

        // Fita no topo (recortada pelo contorno arredondado)
        g.SetClip(pForma);
        using (var bFita = new SolidBrush(CorFita))
            g.FillRectangle(bFita, 0, 0, Width, 14);
        g.ResetClip();

        // Furo no canto superior direito
        var furo = new Rectangle(forma.Right - DiametroFuro - 22, 26, DiametroFuro, DiametroFuro);
        using (var bFuro = new SolidBrush(fundo))
            g.FillEllipse(bFuro, furo);
        using (var pen = new Pen(ControlPaint.Dark(Cor, 0.15f), 2f))
            g.DrawEllipse(pen, furo);

        base.OnPaint(e);
    }

    private static GraphicsPath Arredondado(Rectangle r, int raio)
    {
        int d = raio * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

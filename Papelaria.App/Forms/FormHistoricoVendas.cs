using System.Data;
using Papelaria.App.DAO;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>Histórico e relatório de vendas por período.</summary>
public class FormHistoricoVendas : Form
{
    private readonly DateTimePicker dtpDe = new() { Left = 40, Top = 10, Width = 110, Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker dtpAte = new() { Left = 200, Top = 10, Width = 110, Format = DateTimePickerFormat.Short };
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };
    private readonly Label lblTotal = new() { Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 11, FontStyle.Bold) };

    public FormHistoricoVendas()
    {
        Text = "Histórico de Vendas";
        Size = new Size(900, 500);
        StartPosition = FormStartPosition.CenterParent;

        dtpDe.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); // 1º dia do mês
        dtpAte.Value = DateTime.Today;
        UI.ConfigurarGrid(grid);

        var btn = UI.Botao("Filtrar", 330, 8);
        btn.Click += (s, e) => Carregar();

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
        pnlTop.Controls.AddRange(new Control[] { UI.Rotulo("De:", 10, 10), dtpDe, UI.Rotulo("Até:", 165, 10), dtpAte, btn });

        // grid primeiro, depois os painéis de borda (ordem do Dock)
        Controls.AddRange(new Control[] { grid, lblTotal, pnlTop, Tema.Cabecalho("Histórico de Vendas") });
        lblTotal.ForeColor = Tema.Tinta;
        Tema.Aplicar(this);
        Load += (s, e) => Carregar();
    }

    private void Carregar()
    {
        try
        {
            var dt = new RelatorioDAO().HistoricoVendas(dtpDe.Value, dtpAte.Value);
            grid.DataSource = dt;
            if (grid.Columns["Total"] != null) grid.Columns["Total"]!.DefaultCellStyle.Format = "C2";
            decimal total = dt.AsEnumerable().Sum(r => r.Field<decimal>("Total"));
            lblTotal.Text = $"{dt.Rows.Count} venda(s) - Total: {total:C2}   ";
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar vendas:\n" + ex.Message);
        }
    }
}

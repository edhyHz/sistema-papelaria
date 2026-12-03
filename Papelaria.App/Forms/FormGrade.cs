using System.Data;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>Janela genérica que mostra uma tabela (DataTable) somente leitura.</summary>
public class FormGrade : Form
{
    public FormGrade(string titulo, DataTable dados)
    {
        Text = titulo;
        Size = new Size(800, 450);
        StartPosition = FormStartPosition.CenterParent;

        var grid = new DataGridView { Dock = DockStyle.Fill, DataSource = dados };
        UI.ConfigurarGrid(grid);
        Controls.Add(grid);
        Controls.Add(Tema.Cabecalho(titulo));
        Tema.Aplicar(this);
    }
}

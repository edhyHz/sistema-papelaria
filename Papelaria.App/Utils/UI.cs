namespace Papelaria.App.Utils;

/// <summary>Atalhos para criar controles e padronizar os formulários.</summary>
public static class UI
{
    public static Label Rotulo(string texto, int x, int y) =>
        new Label { Text = texto, Left = x, Top = y + 4, AutoSize = true };

    public static TextBox Campo(int x, int y, int largura) =>
        new TextBox { Left = x, Top = y, Width = largura };

    public static Button Botao(string texto, int x, int y, int largura = 90) =>
        new Button { Text = texto, Left = x, Top = y, Width = largura, Height = 28 };

    public static void ConfigurarGrid(DataGridView g)
    {
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.RowHeadersVisible = false;
        g.BackgroundColor = SystemColors.Window;
    }

    public static void Aviso(string msg) =>
        MessageBox.Show(msg, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Erro(string msg) =>
        MessageBox.Show(msg, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
}

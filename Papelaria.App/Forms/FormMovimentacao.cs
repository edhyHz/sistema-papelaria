using System.Data;
using Papelaria.App.DAO;
using Papelaria.App.Utils;

namespace Papelaria.App.Forms;

/// <summary>Movimentação manual de estoque (entrada e saída) com histórico.</summary>
public class FormMovimentacao : Form
{
    private readonly ProdutoDAO produtoDao = new();
    private readonly MovimentacaoDAO dao = new();

    private readonly ComboBox cmbProduto = new() { Left = 80, Top = 12, Width = 330, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label lblEstoque = new() { Left = 430, Top = 16, AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), Text = "Estoque atual: -" };
    private readonly ComboBox cmbTipo = new() { Left = 80, Top = 55, Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown numQtd = new() { Left = 310, Top = 55, Width = 80, Minimum = 1, Maximum = 999999, Value = 1 };
    private readonly TextBox txtMotivo = new() { Left = 480, Top = 55, Width = 260, MaxLength = 100 };
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };

    public FormMovimentacao()
    {
        Text = "Movimentação de Estoque";
        Size = new Size(950, 650);
        StartPosition = FormStartPosition.CenterParent;
        UI.ConfigurarGrid(grid);

        cmbTipo.Items.AddRange(new object[] { "ENTRADA", "SAIDA" });
        cmbTipo.SelectedIndex = 0;
        cmbProduto.SelectedIndexChanged += (s, e) => AtualizarEstoqueAtual();

        var btnRegistrar = UI.Botao("Registrar", 760, 53, 110);
        btnRegistrar.Click += (s, e) => Registrar();

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 100 };
        pnlTop.Controls.AddRange(new Control[]
        {
            UI.Rotulo("Produto:", 10, 12), cmbProduto, lblEstoque,
            UI.Rotulo("Tipo:", 10, 55), cmbTipo,
            UI.Rotulo("Quantidade:", 210, 55), numQtd,
            UI.Rotulo("Motivo:", 410, 55), txtMotivo,
            btnRegistrar
        });

        Controls.AddRange(new Control[] { grid, pnlTop, Tema.Cabecalho("Movimentação de Estoque") });
        Tema.Aplicar(this);
        Load += (s, e) => { CarregarProdutos(); CarregarHistorico(); };
    }

    private void CarregarProdutos()
    {
        try
        {
            int? selecionado = cmbProduto.SelectedValue is int v ? v : null;

            cmbProduto.DisplayMember = "nome";
            cmbProduto.ValueMember = "id_produto";
            cmbProduto.DataSource = produtoDao.Listar("", 0); // somente produtos ativos

            if (selecionado.HasValue) cmbProduto.SelectedValue = selecionado.Value;
            AtualizarEstoqueAtual();
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar produtos:\n" + ex.Message);
        }
    }

    private void AtualizarEstoqueAtual()
    {
        if (cmbProduto.SelectedItem is DataRowView r)
            lblEstoque.Text = $"Estoque atual: {Convert.ToInt32(r["quantidade"])}";
        else
            lblEstoque.Text = "Estoque atual: -";
    }

    private void CarregarHistorico()
    {
        try
        {
            grid.DataSource = dao.Historico(0);
            if (grid.Columns["Data"] != null) grid.Columns["Data"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            // Entradas em verde, saídas em vermelho
            foreach (DataGridViewRow row in grid.Rows)
            {
                string tipo = row.Cells["Tipo"].Value?.ToString() ?? "";
                row.DefaultCellStyle.ForeColor = tipo == "ENTRADA" ? Tema.Verde : Tema.Vermelho;
            }
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao carregar o histórico:\n" + ex.Message);
        }
    }

    private void Registrar()
    {
        if (cmbProduto.SelectedValue is not int idProduto)
        {
            UI.Aviso("Selecione um produto.");
            return;
        }

        string tipo = cmbTipo.SelectedItem?.ToString() ?? "ENTRADA";
        int quantidade = (int)numQtd.Value;
        string motivo = txtMotivo.Text.Trim();
        if (motivo.Length == 0) motivo = tipo == "ENTRADA" ? "Entrada manual" : "Saída manual";

        try
        {
            dao.Registrar(idProduto, Sessao.UsuarioAtual!.Id, tipo, quantidade, motivo);

            numQtd.Value = 1;
            txtMotivo.Clear();
            CarregarProdutos();   // atualiza o saldo mostrado
            CarregarHistorico();
            MessageBox.Show("Movimentação registrada com sucesso!", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex) // regra de negócio (ex.: estoque insuficiente)
        {
            UI.Aviso(ex.Message);
            CarregarProdutos();
        }
        catch (Exception ex)
        {
            UI.Erro("Erro ao registrar a movimentação (nada foi gravado):\n" + ex.Message);
        }
    }
}

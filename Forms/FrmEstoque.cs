using PapelariaApp.DAO;
using PapelariaApp.Models;

namespace PapelariaApp.Forms;

/// <summary>Consulta de estoque, produtos com estoque baixo e movimentação (entrada/saída).</summary>
public class FrmEstoque : Form
{
    private readonly EstoqueDAO _dao = new();
    private int _produtoSelecionado = 0;

    private readonly TextBox txtBusca = new();
    private readonly CheckBox chkBaixo = new() { Text = "Somente estoque baixo", AutoSize = true };
    private readonly DataGridView gridEstoque = new();
    private readonly Label lblSelecionado = new()
    {
        AutoSize = true,
        Text = "Selecione um produto na lista para movimentar o estoque."
    };
    private readonly ComboBox cmbTipo = new();
    private readonly NumericUpDown numQtd = new();
    private readonly TextBox txtMotivo = new();
    private readonly Button btnRegistrar = new();
    private readonly DataGridView gridHistorico = new();

    public FrmEstoque()
    {
        Text = "Controle de Estoque";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(900, 640);

        txtBusca.SetBounds(90, 14, 250, 27);
        txtBusca.TextChanged += (s, e) => Carregar();

        chkBaixo.Location = new Point(360, 16);
        chkBaixo.CheckedChanged += (s, e) => Carregar();

        ConfigurarGrid(gridEstoque, 15, 50, 870, 220);
        gridEstoque.SelectionChanged += GridEstoque_SelectionChanged;

        lblSelecionado.Location = new Point(15, 288);
        lblSelecionado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        cmbTipo.SetBounds(15, 334, 120, 27);
        cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipo.Items.AddRange(new object[] { "Entrada", "Saída" });
        cmbTipo.SelectedIndex = 0;

        numQtd.SetBounds(150, 334, 100, 27);
        numQtd.Minimum = 1;
        numQtd.Maximum = 100000;
        numQtd.Value = 1;

        txtMotivo.SetBounds(265, 334, 440, 27);
        txtMotivo.MaxLength = 150;

        btnRegistrar.Text = "Registrar movimentação";
        btnRegistrar.SetBounds(720, 331, 165, 34);
        btnRegistrar.Click += BtnRegistrar_Click;

        ConfigurarGrid(gridHistorico, 15, 402, 870, 220);

        Controls.AddRange(new Control[]
        {
            new Label { Text = "Pesquisar:", Left = 15, Top = 18, AutoSize = true }, txtBusca, chkBaixo,
            gridEstoque,
            lblSelecionado,
            new Label { Text = "Tipo:", Left = 15, Top = 312, AutoSize = true }, cmbTipo,
            new Label { Text = "Quantidade:", Left = 150, Top = 312, AutoSize = true }, numQtd,
            new Label { Text = "Motivo (opcional):", Left = 265, Top = 312, AutoSize = true }, txtMotivo,
            btnRegistrar,
            new Label { Text = "Histórico de movimentações do produto (últimas 100):", Left = 15, Top = 380, AutoSize = true },
            gridHistorico
        });

        Load += (s, e) => Carregar();
    }

    private static void ConfigurarGrid(DataGridView g, int x, int y, int w, int h)
    {
        g.SetBounds(x, y, w, h);
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    // selecionarId: produto que deve continuar selecionado depois de recarregar a lista
    private void Carregar(int selecionarId = 0)
    {
        try
        {
            gridEstoque.DataSource = _dao.Listar(txtBusca.Text.Trim(), chkBaixo.Checked);

            foreach (DataGridViewRow linha in gridEstoque.Rows)
            {
                if (linha.DataBoundItem is not EstoqueItem item) continue;

                // Estoque baixo aparece em vermelho
                if (item.Situacao == "BAIXO") linha.DefaultCellStyle.ForeColor = Color.Firebrick;

                if (selecionarId > 0 && item.ProdutoId == selecionarId)
                {
                    linha.Selected = true;
                    gridEstoque.CurrentCell = linha.Cells[0];
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar estoque: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GridEstoque_SelectionChanged(object? sender, EventArgs e)
    {
        if (gridEstoque.CurrentRow?.DataBoundItem is not EstoqueItem item) return;

        _produtoSelecionado = item.ProdutoId;
        lblSelecionado.Text = $"Produto: {item.Produto}   |   Estoque atual: {item.QuantidadeAtual}";
        CarregarHistorico();
    }

    private void CarregarHistorico()
    {
        try
        {
            gridHistorico.DataSource = _dao.ListarMovimentacoes(_produtoSelecionado);
            if (gridHistorico.Columns["Data"] is DataGridViewColumn colData)
                colData.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar histórico: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRegistrar_Click(object? sender, EventArgs e)
    {
        if (_produtoSelecionado == 0)
        {
            MessageBox.Show("Selecione um produto na lista.", "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string tipo = cmbTipo.SelectedIndex == 0 ? "ENTRADA" : "SAIDA";

        try
        {
            _dao.Movimentar(_produtoSelecionado, Sessao.UsuarioLogado!.Id, tipo,
                (int)numQtd.Value, txtMotivo.Text.Trim());

            MessageBox.Show("Movimentação registrada com sucesso!", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtMotivo.Clear();
            numQtd.Value = 1;
            Carregar(_produtoSelecionado);
        }
        catch (InvalidOperationException ex) // ex.: estoque insuficiente
        {
            MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao registrar: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

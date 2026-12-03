using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>Histórico de vendas com filtro por período e cliente, e detalhe dos itens.</summary>
public class FrmHistoricoVendas : Form
{
    private readonly RelatorioVendaDAO _dao = new();
    private bool _carregando = true; // evita consultas durante a montagem da tela

    private readonly DateTimePicker dtpDe = new()
    {
        Format = DateTimePickerFormat.Short,
        Value = DateTime.Today.AddDays(-30)
    };
    private readonly DateTimePicker dtpAte = new()
    {
        Format = DateTimePickerFormat.Short,
        Value = DateTime.Today
    };
    private readonly TextBox txtCliente = new();
    private readonly DataGridView gridVendas = new();
    private readonly DataGridView gridItens = new();
    private readonly Label lblResumo = new() { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

    public FrmHistoricoVendas()
    {
        Text = "Histórico de Vendas";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1000, 580);

        dtpDe.SetBounds(45, 14, 115, 27);
        dtpAte.SetBounds(215, 14, 115, 27);
        txtCliente.SetBounds(400, 14, 250, 27);

        dtpDe.ValueChanged += (s, e) => { if (!_carregando) Carregar(); };
        dtpAte.ValueChanged += (s, e) => { if (!_carregando) Carregar(); };
        txtCliente.TextChanged += (s, e) => { if (!_carregando) Carregar(); };

        var btnExportar = new Button { Text = "Exportar CSV", Left = 840, Top = 11, Width = 145, Height = 32 };
        btnExportar.Click += (s, e) => Exportar();

        Ui.ConfigurarGrid(gridVendas, 15, 50, 970, 250);
        gridVendas.SelectionChanged += GridVendas_SelectionChanged;

        lblResumo.Location = new Point(15, 308);

        Ui.ConfigurarGrid(gridItens, 15, 358, 970, 200);

        Controls.AddRange(new Control[]
        {
            Ui.Rotulo("De:", 15, 18), dtpDe,
            Ui.Rotulo("Até:", 180, 18), dtpAte,
            Ui.Rotulo("Cliente:", 345, 18), txtCliente,
            btnExportar,
            gridVendas, lblResumo,
            Ui.Rotulo("Itens da venda selecionada:", 15, 336),
            gridItens
        });

        Load += (s, e) =>
        {
            _carregando = false;
            Carregar();
        };
    }

    private void Carregar()
    {
        if (dtpDe.Value.Date > dtpAte.Value.Date)
        {
            Ui.Aviso("A data inicial não pode ser maior que a data final.");
            return;
        }

        try
        {
            var vendas = _dao.ListarVendas(dtpDe.Value, dtpAte.Value, txtCliente.Text.Trim());
            gridVendas.DataSource = vendas;

            if (gridVendas.Columns["Data"] is DataGridViewColumn colData)
                colData.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (gridVendas.Columns["ValorTotal"] is DataGridViewColumn colTotal)
                colTotal.DefaultCellStyle.Format = "C2";
            if (gridVendas.Columns["Id"] is DataGridViewColumn colId)
                colId.FillWeight = 40;

            decimal total = vendas.Where(v => v.Status == "Concluída").Sum(v => v.ValorTotal);
            lblResumo.Text = $"{vendas.Count} venda(s) no período   |   Total das concluídas: {total:C2}";

            if (vendas.Count == 0) gridItens.DataSource = null;
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao carregar o histórico: " + ex.Message);
        }
    }

    // Ao selecionar uma venda, mostra os itens dela
    private void GridVendas_SelectionChanged(object? sender, EventArgs e)
    {
        if (gridVendas.CurrentRow?.DataBoundItem is not VendaResumo venda)
        {
            gridItens.DataSource = null;
            return;
        }

        try
        {
            gridItens.DataSource = _dao.ListarItens(venda.Id);
            foreach (var coluna in new[] { "PrecoUnitario", "Desconto", "Subtotal" })
            {
                if (gridItens.Columns[coluna] is DataGridViewColumn col)
                    col.DefaultCellStyle.Format = "C2";
            }
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao carregar os itens da venda: " + ex.Message);
        }
    }

    private void Exportar()
    {
        if (gridVendas.Rows.Count == 0)
        {
            Ui.Aviso("Não há vendas para exportar.");
            return;
        }

        try
        {
            if (Exportador.Salvar(Exportador.GridParaCsv(gridVendas), "historico_vendas.csv"))
                Ui.Sucesso("Arquivo exportado com sucesso!");
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao exportar: " + ex.Message);
        }
    }
}

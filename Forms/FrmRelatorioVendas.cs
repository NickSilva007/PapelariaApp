using System.Text;
using PapelariaApp.DAO;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>Relatório de vendas: indicadores, vendas por pagamento e produtos mais vendidos.</summary>
public class FrmRelatorioVendas : Form
{
    private readonly RelatorioVendaDAO _dao = new();

    private readonly DateTimePicker dtpDe = new()
    {
        Format = DateTimePickerFormat.Short,
        Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
    };
    private readonly DateTimePicker dtpAte = new()
    {
        Format = DateTimePickerFormat.Short,
        Value = DateTime.Today
    };
    private readonly Label lblQuantidade = new();
    private readonly Label lblFaturamento = new();
    private readonly Label lblTicket = new();
    private readonly DataGridView gridPagamento = new();
    private readonly DataGridView gridProdutos = new();

    public FrmRelatorioVendas()
    {
        Text = "Relatório de Vendas";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1000, 610);

        dtpDe.SetBounds(45, 14, 115, 27);
        dtpAte.SetBounds(215, 14, 115, 27);

        var btnGerar = new Button { Text = "Gerar relatório", Left = 350, Top = 11, Width = 140, Height = 32 };
        btnGerar.Click += (s, e) => Gerar();

        var btnExportar = new Button { Text = "Exportar CSV", Left = 500, Top = 11, Width = 140, Height = 32 };
        btnExportar.Click += (s, e) => Exportar();

        var fonteIndicador = new Font("Segoe UI", 13F, FontStyle.Bold);
        foreach (var rotulo in new[] { lblQuantidade, lblFaturamento, lblTicket })
        {
            rotulo.AutoSize = true;
            rotulo.Font = fonteIndicador;
            rotulo.Top = 58;
        }
        lblQuantidade.Left = 15;
        lblFaturamento.Left = 270;
        lblTicket.Left = 600;

        Ui.ConfigurarGrid(gridPagamento, 15, 135, 470, 460);
        Ui.ConfigurarGrid(gridProdutos, 500, 135, 485, 460);

        Controls.AddRange(new Control[]
        {
            Ui.Rotulo("De:", 15, 18), dtpDe,
            Ui.Rotulo("Até:", 180, 18), dtpAte,
            btnGerar, btnExportar,
            lblQuantidade, lblFaturamento, lblTicket,
            Ui.Rotulo("Vendas por forma de pagamento", 15, 112), gridPagamento,
            Ui.Rotulo("Produtos mais vendidos (top 10)", 500, 112), gridProdutos
        });

        Load += (s, e) => Gerar();
    }

    private void Gerar()
    {
        if (dtpDe.Value.Date > dtpAte.Value.Date)
        {
            Ui.Aviso("A data inicial não pode ser maior que a data final.");
            return;
        }

        try
        {
            var resumo = _dao.Resumo(dtpDe.Value, dtpAte.Value);
            lblQuantidade.Text = $"Vendas: {resumo.QuantidadeVendas}";
            lblFaturamento.Text = $"Faturamento: {resumo.ValorTotal:C2}";
            lblTicket.Text = $"Ticket médio: {resumo.TicketMedio:C2}";

            gridPagamento.DataSource = _dao.PorFormaPagamento(dtpDe.Value, dtpAte.Value);
            if (gridPagamento.Columns["Total"] is DataGridViewColumn colTotal)
                colTotal.DefaultCellStyle.Format = "C2";

            gridProdutos.DataSource = _dao.ProdutosMaisVendidos(dtpDe.Value, dtpAte.Value);
            if (gridProdutos.Columns["TotalVendido"] is DataGridViewColumn colVendido)
                colVendido.DefaultCellStyle.Format = "C2";
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao gerar o relatório: " + ex.Message);
        }
    }

    // Exporta tudo em um único CSV: indicadores + as duas tabelas
    private void Exportar()
    {
        try
        {
            var resumo = _dao.Resumo(dtpDe.Value, dtpAte.Value);
            var sb = new StringBuilder();
            sb.AppendLine($"Relatório de vendas;{dtpDe.Value:dd/MM/yyyy} a {dtpAte.Value:dd/MM/yyyy}");
            sb.AppendLine($"Quantidade de vendas;{resumo.QuantidadeVendas}");
            sb.AppendLine($"Faturamento total;{resumo.ValorTotal:0.00}");
            sb.AppendLine($"Ticket médio;{resumo.TicketMedio:0.00}");
            sb.AppendLine();
            sb.AppendLine("Vendas por forma de pagamento");
            sb.Append(Exportador.GridParaCsv(gridPagamento));
            sb.AppendLine();
            sb.AppendLine("Produtos mais vendidos");
            sb.Append(Exportador.GridParaCsv(gridProdutos));

            if (Exportador.Salvar(sb.ToString(), "relatorio_vendas.csv"))
                Ui.Sucesso("Relatório exportado com sucesso!");
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao exportar: " + ex.Message);
        }
    }
}

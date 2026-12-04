using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>Tela principal (menu) do sistema.</summary>
public class FrmPrincipal : Form
{
    private static readonly Color CorFundo = Color.FromArgb(243, 244, 246);
    private static readonly Color CorTitulo = Color.FromArgb(107, 114, 128);
    private static readonly Color CorAlerta = Color.Firebrick;

    private readonly DashboardDAO _dao = new();

    private readonly Label lblVendasHoje = ValorCartao();
    private readonly Label lblFaturamentoHoje = ValorCartao();
    private readonly Label lblFaturamentoMes = ValorCartao();
    private readonly Label lblEstoqueBaixo = ValorCartao();
    private readonly Label lblClientes = ValorCartao();
    private readonly GraficoBarras grafico = new() { Dock = DockStyle.Fill };
    private readonly DataGridView gridEstoqueBaixo = new();

    public FrmPrincipal()
    {
        Text = "Sistema de Papelaria";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1000, 640);
        BackColor = CorFundo;

        var usuario = Sessao.UsuarioLogado;
        var menu = MontarMenu();
        MainMenuStrip = menu;

        var lblBemVindo = new Label
        {
            Text = $"Bem-vindo, {usuario?.Nome} ({usuario?.Perfil})",
            AutoSize = true,
            Font = new Font("Segoe UI", 14F),
            Margin = new Padding(0, 6, 0, 0)
        };
        var btnAtualizar = new Button { Text = "Atualizar", Width = 110, Height = 32, Anchor = AnchorStyles.Right };
        btnAtualizar.Click += (s, e) => AtualizarDashboard();

        var cabecalho = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoSize = true };
        cabecalho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        cabecalho.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        cabecalho.Controls.Add(lblBemVindo, 0, 0);
        cabecalho.Controls.Add(btnAtualizar, 1, 0);

        var cartoes = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        cartoes.Controls.AddRange(new Control[]
        {
            Cartao("Vendas hoje", lblVendasHoje),
            Cartao("Faturamento hoje", lblFaturamentoHoje),
            Cartao("Faturamento do mês", lblFaturamentoMes),
            Cartao("Produtos com estoque baixo", lblEstoqueBaixo),
            Cartao("Clientes ativos", lblClientes)
        });

        Ui.ConfigurarGrid(gridEstoqueBaixo, 0, 0, 0, 0);
        gridEstoqueBaixo.Dock = DockStyle.Fill;
        gridEstoqueBaixo.BackgroundColor = Color.White;
        gridEstoqueBaixo.BorderStyle = BorderStyle.None;
        gridEstoqueBaixo.RowHeadersVisible = false;

        var paineis = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        paineis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        paineis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        paineis.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        paineis.Controls.Add(Secao("Faturamento dos últimos 7 dias", grafico), 0, 0);
        paineis.Controls.Add(Secao("Produtos com estoque baixo", gridEstoqueBaixo), 1, 0);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(16)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(cabecalho, 0, 0);
        layout.Controls.Add(cartoes, 0, 1);
        layout.Controls.Add(paineis, 0, 2);

        Controls.Add(layout);
        Controls.Add(menu);

        Load += (s, e) => AtualizarDashboard();
    }

    private MenuStrip MontarMenu()
    {
        var menu = new MenuStrip();

        // Menu Cadastros
        var mnuCadastros = new ToolStripMenuItem("Cadastros");
        if (Sessao.Pode("ESTOQUISTA"))
        {
            mnuCadastros.DropDownItems.Add(Item("Categorias", () => Abrir(new FrmCategorias())));
            mnuCadastros.DropDownItems.Add(Item("Produtos", () => Abrir(new FrmProdutos())));
            mnuCadastros.DropDownItems.Add(Item("Fornecedores", () => Abrir(new FrmFornecedores())));
        }
        if (Sessao.Pode("VENDEDOR"))
            mnuCadastros.DropDownItems.Add(Item("Clientes", () => Abrir(new FrmClientes())));
        // Cadastro de usuários: somente administrador
        if (Sessao.Pode())
            mnuCadastros.DropDownItems.Add(Item("Usuários", () => Abrir(new FrmUsuarios())));

        // Menu Vendas
        var mnuVendas = new ToolStripMenuItem("Vendas");
        if (Sessao.Pode("VENDEDOR"))
        {
            mnuVendas.DropDownItems.Add(Item("Nova venda", () => Abrir(new FrmVenda())));
            mnuVendas.DropDownItems.Add(Item("Histórico de vendas", () => Abrir(new FrmHistoricoVendas())));
        }
        if (Sessao.Pode())
            mnuVendas.DropDownItems.Add(Item("Relatório de vendas", () => Abrir(new FrmRelatorioVendas())));

        // Menu Estoque
        var mnuEstoque = new ToolStripMenuItem("Estoque");
        if (Sessao.Pode("ESTOQUISTA"))
            mnuEstoque.DropDownItems.Add(Item("Controle de estoque", () => Abrir(new FrmEstoque())));

        foreach (var grupo in new[] { mnuCadastros, mnuVendas, mnuEstoque })
        {
            if (grupo.DropDownItems.Count > 0) menu.Items.Add(grupo);
        }
        menu.Items.Add(Item("Sair", Close));
        return menu;
    }

    private void AtualizarDashboard()
    {
        try
        {
            var ind = _dao.Indicadores();
            lblVendasHoje.Text = ind.VendasHoje.ToString();
            lblFaturamentoHoje.Text = ind.FaturamentoHoje.ToString("C2");
            lblFaturamentoMes.Text = ind.FaturamentoMes.ToString("C2");
            lblEstoqueBaixo.Text = ind.ProdutosEstoqueBaixo.ToString();
            lblEstoqueBaixo.ForeColor = ind.ProdutosEstoqueBaixo > 0 ? CorAlerta : Color.Black;
            lblClientes.Text = ind.ClientesAtivos.ToString();

            grafico.Exibir(_dao.VendasPorDia(7));

            gridEstoqueBaixo.DataSource = _dao.EstoqueBaixo();
            if (gridEstoqueBaixo.Columns["Situacao"] is DataGridViewColumn colSituacao)
                colSituacao.Visible = false;
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao carregar o painel: " + ex.Message);
        }
    }

    private static Label ValorCartao() => new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 18F, FontStyle.Bold),
        Location = new Point(14, 36),
        Text = "-"
    };

    private static Panel Cartao(string titulo, Label valor)
    {
        var cartao = new Panel
        {
            Size = new Size(210, 86),
            BackColor = Color.White,
            Margin = new Padding(0, 8, 12, 8)
        };
        cartao.Controls.Add(new Label
        {
            Text = titulo,
            AutoSize = true,
            ForeColor = CorTitulo,
            Location = new Point(14, 12)
        });
        cartao.Controls.Add(valor);
        return cartao;
    }

    private static Control Secao(string titulo, Control conteudo)
    {
        var painel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12, 36, 12, 12),
            Margin = new Padding(0, 8, 12, 0)
        };
        painel.Controls.Add(conteudo);
        painel.Controls.Add(new Label
        {
            Text = titulo,
            AutoSize = true,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Location = new Point(12, 10)
        });
        return painel;
    }

    private static ToolStripMenuItem Item(string texto, Action acao)
    {
        var item = new ToolStripMenuItem(texto);
        item.Click += (s, e) => acao();
        return item;
    }

    // Abre o formulário como janela modal e libera os recursos ao fechar
    private void Abrir(Form formulario)
    {
        using (formulario)
        {
            formulario.ShowDialog(this);
        }
        AtualizarDashboard();
    }
}

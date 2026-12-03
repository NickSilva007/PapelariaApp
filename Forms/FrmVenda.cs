using System.ComponentModel;
using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>Tela de venda: escolhe cliente, adiciona produtos ao carrinho e finaliza.</summary>
public class FrmVenda : Form
{
    private static readonly string[] FormasTexto = { "Dinheiro", "Cartão de crédito", "Cartão de débito", "PIX" };
    private static readonly string[] FormasValor = { "DINHEIRO", "CARTAO_CREDITO", "CARTAO_DEBITO", "PIX" };

    private readonly VendaDAO _vendaDao = new();
    private readonly ClienteDAO _clienteDao = new();
    private readonly CategoriaDAO _categoriaDao = new();
    private readonly BindingList<ItemVenda> _itens = new(); // carrinho
    private bool _carregando = true;

    private readonly ComboBox cmbCliente = new();
    private readonly ComboBox cmbPagamento = new();
    private readonly TextBox txtBuscaProduto = new();
    private readonly ComboBox cmbCategoria = new();
    private readonly DataGridView gridProdutos = new();
    private readonly NumericUpDown numQtd = new();
    private readonly DataGridView gridItens = new();
    private readonly Label lblTotal = new();

    public FrmVenda()
    {
        Text = "Nova Venda";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1000, 620);

        cmbCliente.SetBounds(75, 14, 300, 27);
        cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;

        cmbPagamento.SetBounds(490, 14, 180, 27);
        cmbPagamento.DropDownStyle = ComboBoxStyle.DropDownList;

        txtBuscaProduto.SetBounds(150, 52, 250, 27);
        txtBuscaProduto.TextChanged += (s, e) => { if (!_carregando) CarregarProdutos(); };

        cmbCategoria.SetBounds(490, 52, 200, 27);
        cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoria.SelectedIndexChanged += (s, e) => { if (!_carregando) CarregarProdutos(); };

        Ui.ConfigurarGrid(gridProdutos, 15, 85, 970, 190);
        gridProdutos.CellDoubleClick += (s, e) => Adicionar(); // duplo clique adiciona

        numQtd.SetBounds(95, 285, 80, 27);
        numQtd.Minimum = 1;
        numQtd.Maximum = 10000;
        numQtd.Value = 1;

        var btnAdicionar = new Button { Text = "Adicionar ao carrinho", Left = 190, Top = 283, Width = 170, Height = 30 };
        btnAdicionar.Click += (s, e) => Adicionar();

        Ui.ConfigurarGrid(gridItens, 15, 347, 970, 190);
        gridItens.DataSource = _itens;

        var btnRemover = Ui.Botao("Remover item", 15, 560);
        btnRemover.Click += (s, e) => RemoverItem();
        var btnLimpar = Ui.Botao("Limpar venda", 145, 560);
        btnLimpar.Click += (s, e) => { if (ConfirmarDescarte()) LimparVenda(); };

        lblTotal.AutoSize = true;
        lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTotal.Location = new Point(560, 562);

        var btnFinalizar = new Button { Text = "Finalizar venda", Left = 820, Top = 553, Width = 165, Height = 44 };
        btnFinalizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnFinalizar.Click += BtnFinalizar_Click;

        Controls.AddRange(new Control[]
        {
            Ui.Rotulo("Cliente:", 15, 18), cmbCliente,
            Ui.Rotulo("Pagamento:", 400, 18), cmbPagamento,
            Ui.Rotulo("Pesquisar produto:", 15, 56), txtBuscaProduto,
            Ui.Rotulo("Categoria:", 420, 56), cmbCategoria,
            gridProdutos,
            Ui.Rotulo("Quantidade:", 15, 289), numQtd, btnAdicionar,
            Ui.Rotulo("Itens da venda (carrinho):", 15, 325),
            gridItens, btnRemover, btnLimpar, lblTotal, btnFinalizar
        });

        Load += (s, e) =>
        {
            CarregarCombos();
            _carregando = false;
            CarregarProdutos();
            FormatarGridItens();
            AtualizarTotal();
        };

        // Avisa antes de fechar com itens no carrinho
        FormClosing += (s, e) =>
        {
            if (!ConfirmarDescarte()) e.Cancel = true;
        };
    }

    private void CarregarCombos()
    {
        try
        {
            var clientes = new List<Cliente> { new() { Id = 0, Nome = "Consumidor final (sem cadastro)" } };
            clientes.AddRange(_clienteDao.Listar().Where(c => c.Ativo));
            cmbCliente.DataSource = clientes;

            var categorias = new List<Categoria> { new() { Id = 0, Nome = "Todas as categorias" } };
            categorias.AddRange(_categoriaDao.Listar());
            cmbCategoria.DataSource = categorias;

            cmbPagamento.DataSource = FormasTexto.ToList();
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao carregar dados da tela: " + ex.Message);
        }
    }

    private void CarregarProdutos()
    {
        try
        {
            int categoriaId = cmbCategoria.SelectedItem is Categoria c ? c.Id : 0;
            gridProdutos.DataSource = _vendaDao.ListarProdutos(txtBuscaProduto.Text.Trim(), categoriaId);

            if (gridProdutos.Columns["PrecoVenda"] is DataGridViewColumn colPreco)
                colPreco.DefaultCellStyle.Format = "C2";
            if (gridProdutos.Columns["DescontoPct"] is DataGridViewColumn colPromo)
                colPromo.DefaultCellStyle.Format = "0.##";
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao carregar produtos: " + ex.Message);
        }
    }

    private void FormatarGridItens()
    {
        foreach (var coluna in new[] { "PrecoUnitario", "Desconto", "Subtotal" })
        {
            if (gridItens.Columns[coluna] is DataGridViewColumn col)
                col.DefaultCellStyle.Format = "C2";
        }
    }

    private void Adicionar()
    {
        if (gridProdutos.CurrentRow?.DataBoundItem is not ProdutoVenda produto)
        {
            Ui.Aviso("Selecione um produto na lista.");
            return;
        }

        int quantidade = (int)numQtd.Value;
        var existente = _itens.FirstOrDefault(i => i.ProdutoId == produto.ProdutoId);
        int jaNoCarrinho = existente?.Quantidade ?? 0;

        // Não deixa vender mais do que existe em estoque
        if (jaNoCarrinho + quantidade > produto.Estoque)
        {
            Ui.Aviso($"Estoque insuficiente para \"{produto.Produto}\".\n" +
                     $"Disponível: {produto.Estoque} | já no carrinho: {jaNoCarrinho}.");
            return;
        }

        if (existente != null)
        {
            existente.AdicionarQuantidade(quantidade);
            _itens.ResetBindings(); // atualiza a grade
        }
        else
        {
            var item = new ItemVenda
            {
                ProdutoId = produto.ProdutoId,
                Produto = produto.Produto,
                Quantidade = quantidade,
                PrecoUnitario = produto.PrecoVenda,
                PercentualPromocao = produto.DescontoPct
            };
            item.RecalcularDesconto();
            _itens.Add(item);
        }

        numQtd.Value = 1;
        AtualizarTotal();
    }

    private void RemoverItem()
    {
        if (gridItens.CurrentRow?.DataBoundItem is not ItemVenda item)
        {
            Ui.Aviso("Selecione um item do carrinho para remover.");
            return;
        }
        _itens.Remove(item);
        AtualizarTotal();
    }

    // Cálculo automático do total da venda
    private void AtualizarTotal() =>
        lblTotal.Text = $"Total: {_itens.Sum(i => i.Subtotal):C2}";

    private bool ConfirmarDescarte() =>
        _itens.Count == 0 || Ui.Confirmar("Há itens no carrinho. Deseja descartar esta venda?");

    private void LimparVenda()
    {
        _itens.Clear();
        if (cmbCliente.Items.Count > 0) cmbCliente.SelectedIndex = 0;
        if (cmbPagamento.Items.Count > 0) cmbPagamento.SelectedIndex = 0;
        numQtd.Value = 1;
        AtualizarTotal();
    }

    private void BtnFinalizar_Click(object? sender, EventArgs e)
    {
        if (_itens.Count == 0)
        {
            Ui.Aviso("Adicione ao menos um produto ao carrinho.");
            return;
        }
        if (cmbPagamento.SelectedIndex < 0)
        {
            Ui.Aviso("Selecione a forma de pagamento.");
            return;
        }

        decimal total = _itens.Sum(i => i.Subtotal);
        if (!Ui.Confirmar($"Confirmar a venda no valor de {total:C2}?")) return;

        int? clienteId = cmbCliente.SelectedItem is Cliente c && c.Id > 0 ? c.Id : null;

        var venda = new Venda
        {
            ClienteId = clienteId,
            UsuarioId = Sessao.UsuarioLogado!.Id,
            FormaPagamento = FormasValor[cmbPagamento.SelectedIndex],
            Itens = _itens.ToList()
        };

        try
        {
            int numero = _vendaDao.Registrar(venda);
            Ui.Sucesso($"Venda #{numero} registrada com sucesso!\nTotal: {venda.ValorTotal:C2}");
            LimparVenda();
            CarregarProdutos(); // atualiza o estoque exibido
        }
        catch (InvalidOperationException ex) // ex.: estoque insuficiente
        {
            Ui.Aviso(ex.Message);
            CarregarProdutos();
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao registrar a venda: " + ex.Message);
        }
    }
}

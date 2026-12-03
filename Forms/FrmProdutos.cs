using PapelariaApp.DAO;
using PapelariaApp.Models;

namespace PapelariaApp.Forms;

/// <summary>CRUD de produtos com pesquisa por nome/código de barras e filtro por categoria.</summary>
public class FrmProdutos : Form
{
    private readonly ProdutoDAO _dao = new();
    private readonly CategoriaDAO _categoriaDao = new();
    private int _idAtual = 0;       // 0 = novo registro; > 0 = editando
    private bool _carregando = true; // evita recarregar a lista durante a montagem da tela

    private readonly TextBox txtBusca = new();
    private readonly ComboBox cmbFiltro = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtNome = new();
    private readonly TextBox txtCodigo = new();
    private readonly ComboBox cmbCategoria = new();
    private readonly NumericUpDown numCusto = Numero(15, 394, 130, 2, 9999999m);
    private readonly NumericUpDown numVenda = Numero(160, 394, 130, 2, 9999999m);
    private readonly NumericUpDown numMinima = Numero(305, 394, 110, 0, 100000m);
    private readonly NumericUpDown numInicial = Numero(430, 394, 110, 0, 100000m);
    private readonly CheckBox chkAtivo = new() { Text = "Produto ativo", Checked = true };
    private readonly TextBox txtDescricao = new();
    private readonly Button btnNovo = new();
    private readonly Button btnSalvar = new();
    private readonly Button btnExcluir = new();

    public FrmProdutos()
    {
        Text = "Cadastro de Produtos";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(900, 550);

        // --- Pesquisa e filtro ---
        txtBusca.SetBounds(90, 14, 280, 27);
        txtBusca.TextChanged += (s, e) => { if (!_carregando) Carregar(); };

        cmbFiltro.SetBounds(465, 14, 250, 27);
        cmbFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFiltro.SelectedIndexChanged += (s, e) => { if (!_carregando) Carregar(); };

        // --- Lista ---
        grid.SetBounds(15, 50, 870, 250);
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionChanged += Grid_SelectionChanged;

        // --- Campos de edição ---
        txtNome.SetBounds(15, 334, 360, 27);
        txtNome.MaxLength = 120;
        txtCodigo.SetBounds(390, 334, 200, 27);
        txtCodigo.MaxLength = 20;
        cmbCategoria.SetBounds(605, 334, 280, 27);
        cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        chkAtivo.SetBounds(560, 396, 140, 24);
        txtDescricao.SetBounds(15, 454, 870, 27);
        txtDescricao.MaxLength = 255;

        // --- Botões ---
        btnNovo.Text = "Novo";
        btnNovo.SetBounds(15, 500, 120, 34);
        btnNovo.Click += (s, e) => LimparCampos();

        btnSalvar.Text = "Salvar";
        btnSalvar.SetBounds(145, 500, 120, 34);
        btnSalvar.Click += BtnSalvar_Click;

        btnExcluir.Text = "Excluir";
        btnExcluir.SetBounds(275, 500, 120, 34);
        btnExcluir.Click += BtnExcluir_Click;

        Controls.AddRange(new Control[]
        {
            Rotulo("Pesquisar:", 15, 18), txtBusca,
            Rotulo("Categoria:", 390, 18), cmbFiltro,
            grid,
            Rotulo("Nome (obrigatório):", 15, 312), txtNome,
            Rotulo("Código de barras:", 390, 312), txtCodigo,
            Rotulo("Categoria (obrigatória):", 605, 312), cmbCategoria,
            Rotulo("Preço de custo:", 15, 372), numCusto,
            Rotulo("Preço de venda:", 160, 372), numVenda,
            Rotulo("Qtd. mínima:", 305, 372), numMinima,
            Rotulo("Qtd. inicial:", 430, 372), numInicial,
            chkAtivo,
            Rotulo("Descrição:", 15, 432), txtDescricao,
            btnNovo, btnSalvar, btnExcluir
        });

        Load += (s, e) =>
        {
            CarregarCategorias();
            _carregando = false;
            Carregar();
        };
    }

    private static Label Rotulo(string texto, int x, int y) =>
        new() { Text = texto, Left = x, Top = y, AutoSize = true };

    private static NumericUpDown Numero(int x, int y, int largura, int casas, decimal maximo) =>
        new() { Left = x, Top = y, Width = largura, DecimalPlaces = casas, Minimum = 0, Maximum = maximo };

    private static void Definir(NumericUpDown campo, decimal valor) =>
        campo.Value = Math.Max(campo.Minimum, Math.Min(campo.Maximum, valor));

    private void CarregarCategorias()
    {
        try
        {
            var categorias = _categoriaDao.Listar();
            cmbCategoria.DataSource = new List<Categoria>(categorias);

            var filtro = new List<Categoria> { new() { Id = 0, Nome = "Todas as categorias" } };
            filtro.AddRange(categorias);
            cmbFiltro.DataSource = filtro;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar categorias: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Carregar()
    {
        try
        {
            int categoriaId = cmbFiltro.SelectedItem is Categoria f ? f.Id : 0;
            grid.DataSource = _dao.Listar(txtBusca.Text.Trim(), categoriaId);

            if (grid.Columns["Id"] is DataGridViewColumn colId) colId.FillWeight = 20;
            if (grid.Columns["PrecoCusto"] is DataGridViewColumn colCusto) colCusto.DefaultCellStyle.Format = "C2";
            if (grid.Columns["PrecoVenda"] is DataGridViewColumn colVenda) colVenda.DefaultCellStyle.Format = "C2";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar produtos: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.DataBoundItem is not Produto p) return;

        _idAtual = p.Id;
        txtNome.Text = p.Nome;
        txtCodigo.Text = p.CodigoBarras;
        txtDescricao.Text = p.Descricao;
        Definir(numCusto, p.PrecoCusto);
        Definir(numVenda, p.PrecoVenda);
        Definir(numMinima, p.QuantidadeMinima);
        chkAtivo.Checked = p.Ativo;

        foreach (Categoria c in cmbCategoria.Items)
        {
            if (c.Id == p.CategoriaId) { cmbCategoria.SelectedItem = c; break; }
        }

        // A quantidade em estoque só é alterada na tela de Estoque (movimentações)
        numInicial.Value = 0;
        numInicial.Enabled = false;
    }

    private void LimparCampos()
    {
        _idAtual = 0;
        txtNome.Clear();
        txtCodigo.Clear();
        txtDescricao.Clear();
        numCusto.Value = 0;
        numVenda.Value = 0;
        numMinima.Value = 0;
        numInicial.Value = 0;
        numInicial.Enabled = true;
        chkAtivo.Checked = true;
        if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
        grid.ClearSelection();
        txtNome.Focus();
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        // Validação de campos obrigatórios
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            Aviso("O nome do produto é obrigatório.");
            txtNome.Focus();
            return;
        }
        if (cmbCategoria.SelectedItem is not Categoria categoria)
        {
            Aviso("Selecione uma categoria. Se não houver nenhuma, cadastre em Cadastros > Categorias.");
            return;
        }
        if (numVenda.Value <= 0)
        {
            Aviso("Informe um preço de venda maior que zero.");
            numVenda.Focus();
            return;
        }

        var produto = new Produto
        {
            Id = _idAtual,
            Nome = txtNome.Text.Trim(),
            Descricao = txtDescricao.Text.Trim(),
            CodigoBarras = txtCodigo.Text.Trim(),
            CategoriaId = categoria.Id,
            PrecoCusto = numCusto.Value,
            PrecoVenda = numVenda.Value,
            Ativo = chkAtivo.Checked,
            QuantidadeMinima = (int)numMinima.Value,
            QuantidadeInicial = (int)numInicial.Value
        };

        try
        {
            if (_idAtual == 0) _dao.Inserir(produto, Sessao.UsuarioLogado!.Id);
            else _dao.Atualizar(produto);

            MessageBox.Show("Produto salvo com sucesso!", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Carregar();
            LimparCampos();
        }
        catch (InvalidOperationException ex)
        {
            Aviso(ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (_idAtual == 0)
        {
            Aviso("Selecione um produto para excluir.");
            return;
        }

        var resposta = MessageBox.Show("Deseja realmente excluir este produto?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (resposta != DialogResult.Yes) return;

        try
        {
            _dao.Excluir(_idAtual);
            Carregar();
            LimparCampos();
        }
        catch (InvalidOperationException ex)
        {
            Aviso(ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void Aviso(string mensagem) =>
        MessageBox.Show(mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}

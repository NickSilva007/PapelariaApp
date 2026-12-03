using PapelariaApp.DAO;
using PapelariaApp.Models;

namespace PapelariaApp.Forms;

/// <summary>CRUD de categorias: pesquisar, incluir, alterar e excluir.</summary>
public class FrmCategorias : Form
{
    private readonly CategoriaDAO _dao = new();
    private int _idAtual = 0; // 0 = novo registro; > 0 = editando

    private readonly TextBox txtBusca = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtNome = new();
    private readonly TextBox txtDescricao = new();
    private readonly Button btnNovo = new();
    private readonly Button btnSalvar = new();
    private readonly Button btnExcluir = new();

    public FrmCategorias()
    {
        Text = "Cadastro de Categorias";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(640, 480);

        var lblBusca = new Label { Text = "Pesquisar:", Left = 15, Top = 18, AutoSize = true };
        txtBusca.SetBounds(90, 14, 300, 27);
        txtBusca.TextChanged += (s, e) => Carregar();

        grid.SetBounds(15, 50, 610, 250);
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionChanged += Grid_SelectionChanged;

        var lblNome = new Label { Text = "Nome (obrigatório):", Left = 15, Top = 312, AutoSize = true };
        txtNome.SetBounds(15, 334, 610, 27);
        txtNome.MaxLength = 80;

        var lblDescricao = new Label { Text = "Descrição:", Left = 15, Top = 370, AutoSize = true };
        txtDescricao.SetBounds(15, 392, 610, 27);
        txtDescricao.MaxLength = 200;

        btnNovo.Text = "Novo";
        btnNovo.SetBounds(15, 432, 120, 34);
        btnNovo.Click += (s, e) => LimparCampos();

        btnSalvar.Text = "Salvar";
        btnSalvar.SetBounds(145, 432, 120, 34);
        btnSalvar.Click += BtnSalvar_Click;

        btnExcluir.Text = "Excluir";
        btnExcluir.SetBounds(275, 432, 120, 34);
        btnExcluir.Click += BtnExcluir_Click;

        Controls.AddRange(new Control[]
        {
            lblBusca, txtBusca, grid, lblNome, txtNome,
            lblDescricao, txtDescricao, btnNovo, btnSalvar, btnExcluir
        });

        Load += (s, e) => Carregar();
    }

    private void Carregar()
    {
        try
        {
            grid.DataSource = _dao.Listar(txtBusca.Text.Trim());
            if (grid.Columns["Id"] is DataGridViewColumn colId) colId.FillWeight = 15;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar categorias: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Ao selecionar uma linha, os dados vão para os campos de edição
    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.DataBoundItem is Categoria c)
        {
            _idAtual = c.Id;
            txtNome.Text = c.Nome;
            txtDescricao.Text = c.Descricao;
        }
    }

    private void LimparCampos()
    {
        _idAtual = 0;
        txtNome.Clear();
        txtDescricao.Clear();
        grid.ClearSelection();
        txtNome.Focus();
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            MessageBox.Show("O nome da categoria é obrigatório.", "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtNome.Focus();
            return;
        }

        var categoria = new Categoria
        {
            Id = _idAtual,
            Nome = txtNome.Text.Trim(),
            Descricao = txtDescricao.Text.Trim()
        };

        try
        {
            if (_idAtual == 0) _dao.Inserir(categoria);
            else _dao.Atualizar(categoria);

            MessageBox.Show("Categoria salva com sucesso!", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Carregar();
            LimparCampos();
        }
        catch (InvalidOperationException ex) // regras tratadas no DAO
        {
            MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            MessageBox.Show("Selecione uma categoria para excluir.", "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var resposta = MessageBox.Show("Deseja realmente excluir esta categoria?", "Confirmação",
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
            MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

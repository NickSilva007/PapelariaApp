using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>CRUD de fornecedores com pesquisa por razão social ou CNPJ.</summary>
public class FrmFornecedores : Form
{
    private readonly FornecedorDAO _dao = new();
    private int _idAtual = 0; // 0 = novo registro; > 0 = editando

    private readonly TextBox txtBusca = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtRazao = new();
    private readonly TextBox txtCnpj = new();
    private readonly TextBox txtTelefone = new();
    private readonly TextBox txtEmail = new();
    private readonly TextBox txtEndereco = new();
    private readonly CheckBox chkAtivo = new() { Text = "Fornecedor ativo", Checked = true, AutoSize = true };

    public FrmFornecedores()
    {
        Text = "Cadastro de Fornecedores";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(900, 520);

        txtBusca.SetBounds(200, 14, 300, 27);
        txtBusca.TextChanged += (s, e) => Carregar();

        Ui.ConfigurarGrid(grid, 15, 50, 870, 250);
        grid.SelectionChanged += Grid_SelectionChanged;

        txtRazao.SetBounds(15, 334, 400, 27);     txtRazao.MaxLength = 120;
        txtCnpj.SetBounds(430, 334, 180, 27);     txtCnpj.MaxLength = 18;
        txtTelefone.SetBounds(625, 334, 260, 27); txtTelefone.MaxLength = 20;
        txtEmail.SetBounds(15, 394, 400, 27);     txtEmail.MaxLength = 120;
        txtEndereco.SetBounds(430, 394, 455, 27); txtEndereco.MaxLength = 200;
        chkAtivo.Location = new Point(15, 436);

        var btnNovo = Ui.Botao("Novo", 15, 474);
        btnNovo.Click += (s, e) => LimparCampos();
        var btnSalvar = Ui.Botao("Salvar", 145, 474);
        btnSalvar.Click += BtnSalvar_Click;
        var btnExcluir = Ui.Botao("Excluir", 275, 474);
        btnExcluir.Click += BtnExcluir_Click;

        Controls.AddRange(new Control[]
        {
            Ui.Rotulo("Pesquisar (razão social ou CNPJ):", 15, 18), txtBusca,
            grid,
            Ui.Rotulo("Razão social (obrigatória):", 15, 312), txtRazao,
            Ui.Rotulo("CNPJ (14 dígitos, obrigatório):", 430, 312), txtCnpj,
            Ui.Rotulo("Telefone:", 625, 312), txtTelefone,
            Ui.Rotulo("E-mail:", 15, 372), txtEmail,
            Ui.Rotulo("Endereço:", 430, 372), txtEndereco,
            chkAtivo, btnNovo, btnSalvar, btnExcluir
        });

        Load += (s, e) => Carregar();
    }

    private void Carregar()
    {
        try
        {
            grid.DataSource = _dao.Listar(txtBusca.Text.Trim());
            if (grid.Columns["Id"] is DataGridViewColumn colId) colId.FillWeight = 20;
        }
        catch (Exception ex)
        {
            Ui.Erro("Erro ao carregar fornecedores: " + ex.Message);
        }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.DataBoundItem is not Fornecedor f) return;

        _idAtual = f.Id;
        txtRazao.Text = f.RazaoSocial;
        txtCnpj.Text = f.Cnpj;
        txtTelefone.Text = f.Telefone;
        txtEmail.Text = f.Email;
        txtEndereco.Text = f.Endereco;
        chkAtivo.Checked = f.Ativo;
    }

    private void LimparCampos()
    {
        _idAtual = 0;
        txtRazao.Clear();
        txtCnpj.Clear();
        txtTelefone.Clear();
        txtEmail.Clear();
        txtEndereco.Clear();
        chkAtivo.Checked = true;
        grid.ClearSelection();
        txtRazao.Focus();
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        string cnpj = Validador.SomenteDigitos(txtCnpj.Text);
        string email = txtEmail.Text.Trim();

        if (string.IsNullOrWhiteSpace(txtRazao.Text))
        {
            Ui.Aviso("A razão social é obrigatória.");
            txtRazao.Focus();
            return;
        }
        if (cnpj.Length != 14)
        {
            Ui.Aviso("O CNPJ é obrigatório e deve ter 14 dígitos.");
            txtCnpj.Focus();
            return;
        }
        if (email.Length != 0 && !Validador.EmailValido(email))
        {
            Ui.Aviso("O e-mail informado não é válido.");
            txtEmail.Focus();
            return;
        }

        var fornecedor = new Fornecedor
        {
            Id = _idAtual,
            RazaoSocial = txtRazao.Text.Trim(),
            Cnpj = cnpj,
            Telefone = txtTelefone.Text.Trim(),
            Email = email,
            Endereco = txtEndereco.Text.Trim(),
            Ativo = chkAtivo.Checked
        };

        try
        {
            if (_idAtual == 0) _dao.Inserir(fornecedor);
            else _dao.Atualizar(fornecedor);

            Ui.Sucesso("Fornecedor salvo com sucesso!");
            Carregar();
            LimparCampos();
        }
        catch (InvalidOperationException ex) { Ui.Aviso(ex.Message); }
        catch (Exception ex) { Ui.Erro("Erro ao salvar: " + ex.Message); }
    }

    private void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (_idAtual == 0)
        {
            Ui.Aviso("Selecione um fornecedor para excluir.");
            return;
        }
        if (!Ui.Confirmar("Deseja realmente excluir este fornecedor?")) return;

        try
        {
            _dao.Excluir(_idAtual);
            Carregar();
            LimparCampos();
        }
        catch (InvalidOperationException ex) { Ui.Aviso(ex.Message); }
        catch (Exception ex) { Ui.Erro("Erro ao excluir: " + ex.Message); }
    }
}

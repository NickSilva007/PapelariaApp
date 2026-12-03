using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>CRUD de clientes com pesquisa por nome ou CPF.</summary>
public class FrmClientes : Form
{
    private readonly ClienteDAO _dao = new();
    private int _idAtual = 0; // 0 = novo registro; > 0 = editando

    private readonly TextBox txtBusca = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtNome = new();
    private readonly TextBox txtCpf = new();
    private readonly TextBox txtTelefone = new();
    private readonly TextBox txtEmail = new();
    private readonly TextBox txtEndereco = new();
    private readonly CheckBox chkAtivo = new() { Text = "Cliente ativo", Checked = true, AutoSize = true };

    public FrmClientes()
    {
        Text = "Cadastro de Clientes";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(900, 520);

        txtBusca.SetBounds(160, 14, 300, 27);
        txtBusca.TextChanged += (s, e) => Carregar();

        Ui.ConfigurarGrid(grid, 15, 50, 870, 250);
        grid.SelectionChanged += Grid_SelectionChanged;

        txtNome.SetBounds(15, 334, 400, 27);      txtNome.MaxLength = 120;
        txtCpf.SetBounds(430, 334, 160, 27);      txtCpf.MaxLength = 14;
        txtTelefone.SetBounds(605, 334, 280, 27); txtTelefone.MaxLength = 20;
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
            Ui.Rotulo("Pesquisar (nome ou CPF):", 15, 18), txtBusca,
            grid,
            Ui.Rotulo("Nome (obrigatório):", 15, 312), txtNome,
            Ui.Rotulo("CPF (11 dígitos):", 430, 312), txtCpf,
            Ui.Rotulo("Telefone:", 605, 312), txtTelefone,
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
            Ui.Erro("Erro ao carregar clientes: " + ex.Message);
        }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.DataBoundItem is not Cliente c) return;

        _idAtual = c.Id;
        txtNome.Text = c.Nome;
        txtCpf.Text = c.Cpf;
        txtTelefone.Text = c.Telefone;
        txtEmail.Text = c.Email;
        txtEndereco.Text = c.Endereco;
        chkAtivo.Checked = c.Ativo;
    }

    private void LimparCampos()
    {
        _idAtual = 0;
        txtNome.Clear();
        txtCpf.Clear();
        txtTelefone.Clear();
        txtEmail.Clear();
        txtEndereco.Clear();
        chkAtivo.Checked = true;
        grid.ClearSelection();
        txtNome.Focus();
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        string cpf = Validador.SomenteDigitos(txtCpf.Text);
        string email = txtEmail.Text.Trim();

        // Validação de campos
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            Ui.Aviso("O nome do cliente é obrigatório.");
            txtNome.Focus();
            return;
        }
        if (cpf.Length != 0 && cpf.Length != 11)
        {
            Ui.Aviso("O CPF deve ter 11 dígitos (ou ficar em branco).");
            txtCpf.Focus();
            return;
        }
        if (email.Length != 0 && !Validador.EmailValido(email))
        {
            Ui.Aviso("O e-mail informado não é válido.");
            txtEmail.Focus();
            return;
        }

        var cliente = new Cliente
        {
            Id = _idAtual,
            Nome = txtNome.Text.Trim(),
            Cpf = cpf,
            Telefone = txtTelefone.Text.Trim(),
            Email = email,
            Endereco = txtEndereco.Text.Trim(),
            Ativo = chkAtivo.Checked
        };

        try
        {
            if (_idAtual == 0) _dao.Inserir(cliente);
            else _dao.Atualizar(cliente);

            Ui.Sucesso("Cliente salvo com sucesso!");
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
            Ui.Aviso("Selecione um cliente para excluir.");
            return;
        }
        if (!Ui.Confirmar("Deseja realmente excluir este cliente?")) return;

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

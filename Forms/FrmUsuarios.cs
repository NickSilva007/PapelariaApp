using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>CRUD de usuários (acessível apenas ao perfil ADMIN).</summary>
public class FrmUsuarios : Form
{
    private readonly UsuarioDAO _dao = new();
    private int _idAtual = 0; // 0 = novo registro; > 0 = editando

    private readonly TextBox txtBusca = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtNome = new();
    private readonly TextBox txtLogin = new();
    private readonly TextBox txtSenha = new();
    private readonly ComboBox cmbPerfil = new();
    private readonly CheckBox chkAtivo = new() { Text = "Usuário ativo", Checked = true, AutoSize = true };
    private readonly Label lblDicaSenha = new() { AutoSize = true, ForeColor = Color.DimGray };

    public FrmUsuarios()
    {
        Text = "Cadastro de Usuários";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(900, 500);

        txtBusca.SetBounds(180, 14, 300, 27);
        txtBusca.TextChanged += (s, e) => Carregar();

        Ui.ConfigurarGrid(grid, 15, 50, 870, 250);
        grid.SelectionChanged += Grid_SelectionChanged;

        txtNome.SetBounds(15, 334, 300, 27);   txtNome.MaxLength = 100;
        txtLogin.SetBounds(330, 334, 180, 27); txtLogin.MaxLength = 50;
        txtSenha.SetBounds(525, 334, 180, 27);
        txtSenha.UseSystemPasswordChar = true;
        txtSenha.MaxLength = 50;
        cmbPerfil.SetBounds(720, 334, 165, 27);
        cmbPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPerfil.Items.AddRange(new object[] { "ADMIN", "VENDEDOR", "ESTOQUISTA" });
        cmbPerfil.SelectedIndex = 1;
        chkAtivo.Location = new Point(15, 380);
        lblDicaSenha.Location = new Point(525, 366);

        var btnNovo = Ui.Botao("Novo", 15, 440);
        btnNovo.Click += (s, e) => LimparCampos();
        var btnSalvar = Ui.Botao("Salvar", 145, 440);
        btnSalvar.Click += BtnSalvar_Click;
        var btnExcluir = Ui.Botao("Excluir", 275, 440);
        btnExcluir.Click += BtnExcluir_Click;

        Controls.AddRange(new Control[]
        {
            Ui.Rotulo("Pesquisar (nome ou login):", 15, 18), txtBusca,
            grid,
            Ui.Rotulo("Nome (obrigatório):", 15, 312), txtNome,
            Ui.Rotulo("Login (obrigatório):", 330, 312), txtLogin,
            Ui.Rotulo("Senha:", 525, 312), txtSenha,
            Ui.Rotulo("Perfil:", 720, 312), cmbPerfil,
            lblDicaSenha, chkAtivo, btnNovo, btnSalvar, btnExcluir
        });

        lblDicaSenha.Text = "Mínimo de 6 caracteres.";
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
            Ui.Erro("Erro ao carregar usuários: " + ex.Message);
        }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.DataBoundItem is not Usuario u) return;

        _idAtual = u.Id;
        txtNome.Text = u.Nome;
        txtLogin.Text = u.Login;
        txtSenha.Clear(); // a senha nunca é exibida
        cmbPerfil.SelectedItem = u.Perfil;
        chkAtivo.Checked = u.Ativo;
        lblDicaSenha.Text = "Deixe em branco para manter a senha atual.";
    }

    private void LimparCampos()
    {
        _idAtual = 0;
        txtNome.Clear();
        txtLogin.Clear();
        txtSenha.Clear();
        cmbPerfil.SelectedIndex = 1; // VENDEDOR
        chkAtivo.Checked = true;
        lblDicaSenha.Text = "Mínimo de 6 caracteres.";
        grid.ClearSelection();
        txtNome.Focus();
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        string login = txtLogin.Text.Trim();
        string senha = txtSenha.Text;

        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            Ui.Aviso("O nome é obrigatório.");
            txtNome.Focus();
            return;
        }
        if (login.Length == 0 || login.Contains(' '))
        {
            Ui.Aviso("Informe um login sem espaços.");
            txtLogin.Focus();
            return;
        }
        if (_idAtual == 0 && senha.Length == 0)
        {
            Ui.Aviso("Informe a senha do novo usuário.");
            txtSenha.Focus();
            return;
        }
        if (senha.Length != 0 && senha.Length < 6)
        {
            Ui.Aviso("A senha deve ter pelo menos 6 caracteres.");
            txtSenha.Focus();
            return;
        }
        if (_idAtual == Sessao.UsuarioLogado!.Id && !chkAtivo.Checked)
        {
            Ui.Aviso("Você não pode inativar o próprio usuário.");
            return;
        }
        if (_idAtual == Sessao.UsuarioLogado.Id
            && cmbPerfil.SelectedItem?.ToString() != Sessao.UsuarioLogado.Perfil)
        {
            Ui.Aviso("Você não pode alterar o perfil do próprio usuário.");
            return;
        }

        var usuario = new Usuario
        {
            Id = _idAtual,
            Nome = txtNome.Text.Trim(),
            Login = login,
            Perfil = cmbPerfil.SelectedItem?.ToString() ?? "VENDEDOR",
            Ativo = chkAtivo.Checked
        };

        try
        {
            if (_idAtual == 0) _dao.Inserir(usuario, senha);
            else _dao.Atualizar(usuario, senha);

            Ui.Sucesso("Usuário salvo com sucesso!");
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
            Ui.Aviso("Selecione um usuário para excluir.");
            return;
        }
        if (_idAtual == Sessao.UsuarioLogado!.Id)
        {
            Ui.Aviso("Você não pode excluir o próprio usuário.");
            return;
        }
        if (!Ui.Confirmar("Deseja realmente excluir este usuário?")) return;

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

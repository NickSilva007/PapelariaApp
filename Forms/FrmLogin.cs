using PapelariaApp.DAO;
using PapelariaApp.Models;

namespace PapelariaApp.Forms;

/// <summary>Tela de login do sistema.</summary>
public class FrmLogin : Form
{
    private readonly TextBox txtLogin = new();
    private readonly TextBox txtSenha = new();
    private readonly Button btnEntrar = new();

    public FrmLogin()
    {
        Text = "Papelaria - Login";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(320, 200);

        var lblLogin = new Label { Text = "Usuário:", Left = 20, Top = 20, AutoSize = true };
        txtLogin.SetBounds(20, 42, 280, 27);

        var lblSenha = new Label { Text = "Senha:", Left = 20, Top = 80, AutoSize = true };
        txtSenha.SetBounds(20, 102, 280, 27);
        txtSenha.UseSystemPasswordChar = true;

        btnEntrar.Text = "Entrar";
        btnEntrar.SetBounds(20, 145, 280, 34);
        btnEntrar.Click += BtnEntrar_Click;
        AcceptButton = btnEntrar; // Enter aciona o botão

        Controls.AddRange(new Control[] { lblLogin, txtLogin, lblSenha, txtSenha, btnEntrar });
    }

    private void BtnEntrar_Click(object? sender, EventArgs e)
    {
        // Validação de campos obrigatórios
        if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
        {
            MessageBox.Show("Informe usuário e senha.", "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var usuario = new UsuarioDAO().Autenticar(txtLogin.Text.Trim(), txtSenha.Text);
            if (usuario == null)
            {
                MessageBox.Show("Usuário ou senha inválidos.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSenha.Clear();
                txtSenha.Focus();
                return;
            }

            Sessao.UsuarioLogado = usuario;
            DialogResult = DialogResult.OK; // fecha o login e libera o menu principal
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao acessar o banco de dados: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

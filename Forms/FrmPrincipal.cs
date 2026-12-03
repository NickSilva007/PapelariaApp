using PapelariaApp.Models;

namespace PapelariaApp.Forms;

/// <summary>Tela principal (menu) do sistema.</summary>
public class FrmPrincipal : Form
{
    public FrmPrincipal()
    {
        Text = "Sistema de Papelaria";
        WindowState = FormWindowState.Maximized;

        var menu = new MenuStrip();

        var mnuCadastros = new ToolStripMenuItem("Cadastros");
        var mnuCategorias = new ToolStripMenuItem("Categorias");
        mnuCategorias.Click += (s, e) =>
        {
            using var f = new FrmCategorias();
            f.ShowDialog(this);
        };
        mnuCadastros.DropDownItems.Add(mnuCategorias);

        var mnuSair = new ToolStripMenuItem("Sair");
        mnuSair.Click += (s, e) => Close();

        menu.Items.Add(mnuCadastros);
        menu.Items.Add(mnuSair);
        MainMenuStrip = menu;

        var u = Sessao.UsuarioLogado;
        var lblBemVindo = new Label
        {
            Text = $"Bem-vindo, {u?.Nome} ({u?.Perfil})",
            AutoSize = true,
            Left = 20,
            Top = 50,
            Font = new Font("Segoe UI", 14F)
        };

        Controls.Add(lblBemVindo);
        Controls.Add(menu);
    }
}

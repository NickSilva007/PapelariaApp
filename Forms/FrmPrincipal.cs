using PapelariaApp.Models;

namespace PapelariaApp.Forms;

/// <summary>Tela principal (menu) do sistema.</summary>
public class FrmPrincipal : Form
{
    public FrmPrincipal()
    {
        Text = "Sistema de Papelaria";
        WindowState = FormWindowState.Maximized;

        var usuario = Sessao.UsuarioLogado;
        var menu = new MenuStrip();

        // Menu Cadastros
        var mnuCadastros = new ToolStripMenuItem("Cadastros");
        mnuCadastros.DropDownItems.Add(Item("Categorias", () => Abrir(new FrmCategorias())));
        mnuCadastros.DropDownItems.Add(Item("Produtos", () => Abrir(new FrmProdutos())));
        mnuCadastros.DropDownItems.Add(Item("Clientes", () => Abrir(new FrmClientes())));
        mnuCadastros.DropDownItems.Add(Item("Fornecedores", () => Abrir(new FrmFornecedores())));

        // Cadastro de usuários: somente administrador
        if (usuario?.Perfil == "ADMIN")
            mnuCadastros.DropDownItems.Add(Item("Usuários", () => Abrir(new FrmUsuarios())));

        // Menu Vendas
        var mnuVendas = new ToolStripMenuItem("Vendas");
        mnuVendas.DropDownItems.Add(Item("Nova venda", () => Abrir(new FrmVenda())));
        mnuVendas.DropDownItems.Add(Item("Histórico de vendas", () => Abrir(new FrmHistoricoVendas())));
        mnuVendas.DropDownItems.Add(Item("Relatório de vendas", () => Abrir(new FrmRelatorioVendas())));

        // Menu Estoque
        var mnuEstoque = new ToolStripMenuItem("Estoque");
        mnuEstoque.DropDownItems.Add(Item("Controle de estoque", () => Abrir(new FrmEstoque())));

        menu.Items.Add(mnuCadastros);
        menu.Items.Add(mnuVendas);
        menu.Items.Add(mnuEstoque);
        menu.Items.Add(Item("Sair", Close));
        MainMenuStrip = menu;

        var lblBemVindo = new Label
        {
            Text = $"Bem-vindo, {usuario?.Nome} ({usuario?.Perfil})",
            AutoSize = true,
            Left = 20,
            Top = 50,
            Font = new Font("Segoe UI", 14F)
        };

        Controls.Add(lblBemVindo);
        Controls.Add(menu);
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
    }
}

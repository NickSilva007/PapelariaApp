namespace PapelariaApp.Util;

/// <summary>Métodos de apoio para montar telas e exibir mensagens padronizadas.</summary>
public static class Ui
{
    public static Label Rotulo(string texto, int x, int y) =>
        new() { Text = texto, Left = x, Top = y, AutoSize = true };

    public static Button Botao(string texto, int x, int y) =>
        new() { Text = texto, Left = x, Top = y, Width = 120, Height = 34 };

    public static void ConfigurarGrid(DataGridView g, int x, int y, int largura, int altura)
    {
        g.SetBounds(x, y, largura, altura);
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static void Aviso(string mensagem) =>
        MessageBox.Show(mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Erro(string mensagem) =>
        MessageBox.Show(mensagem, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void Sucesso(string mensagem) =>
        MessageBox.Show(mensagem, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirmar(string mensagem) =>
        MessageBox.Show(mensagem, "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            == DialogResult.Yes;
}

using System.Text;

namespace PapelariaApp.Util;

/// <summary>Exporta dados das grades para CSV (abre direto no Excel).</summary>
public static class Exportador
{
    /// <summary>Converte as colunas visíveis de uma grade em texto CSV (separador ponto e vírgula).</summary>
    public static string GridParaCsv(DataGridView grid)
    {
        var colunas = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
        var sb = new StringBuilder();

        sb.AppendLine(string.Join(";", colunas.Select(c => Escapar(c.HeaderText))));
        foreach (DataGridViewRow linha in grid.Rows)
        {
            if (linha.IsNewRow) continue;
            sb.AppendLine(string.Join(";",
                colunas.Select(c => Escapar(Formatar(linha.Cells[c.Index].Value)))));
        }
        return sb.ToString();
    }

    /// <summary>Pede ao usuário onde salvar e grava o arquivo. Retorna false se ele cancelar.</summary>
    public static bool Salvar(string conteudo, string nomeSugerido)
    {
        using var dialogo = new SaveFileDialog
        {
            Filter = "Planilha CSV (*.csv)|*.csv",
            FileName = nomeSugerido,
            DefaultExt = "csv"
        };
        if (dialogo.ShowDialog() != DialogResult.OK) return false;

        // UTF-8 com BOM para o Excel reconhecer os acentos
        File.WriteAllText(dialogo.FileName, conteudo, new UTF8Encoding(true));
        return true;
    }

    private static string Formatar(object? valor) => valor switch
    {
        null => string.Empty,
        DateTime data => data.ToString("dd/MM/yyyy HH:mm"),
        decimal numero => numero.ToString("0.00"),
        bool sim => sim ? "Sim" : "Não",
        _ => valor.ToString() ?? string.Empty
    };

    private static string Escapar(string texto) =>
        texto.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0
            ? "\"" + texto.Replace("\"", "\"\"") + "\""
            : texto;
}

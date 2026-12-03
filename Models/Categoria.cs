namespace PapelariaApp.Models;

/// <summary>Representa uma categoria de produtos (tabela categorias).</summary>
public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;

    // Útil para exibir a categoria em ComboBox
    public override string ToString() => Nome;
}

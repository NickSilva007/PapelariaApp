using MySql.Data.MySqlClient;

namespace PapelariaApp.Util;

public static class LeitorExtensions
{
    /// <summary>Lê uma coluna de texto; se for NULL no banco, devolve string vazia.</summary>
    public static string Texto(this MySqlDataReader reader, string coluna)
    {
        int i = reader.GetOrdinal(coluna);
        return reader.IsDBNull(i) ? string.Empty : reader.GetString(i);
    }
}

using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

/// <summary>Acesso a dados da tabela usuarios.</summary>
public class UsuarioDAO
{
    /// <summary>
    /// Valida login e senha. A senha é comparada pelo hash SHA-256,
    /// o mesmo usado no script do banco. Retorna null se for inválido.
    /// </summary>
    public Usuario? Autenticar(string login, string senha)
    {
        const string sql = @"SELECT id, nome, login, perfil, ativo
                             FROM usuarios
                             WHERE login = @login
                               AND senha_hash = SHA2(@senha, 256)
                               AND ativo = TRUE";

        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@login", login);
        cmd.Parameters.AddWithValue("@senha", senha);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new Usuario
        {
            Id = reader.GetInt32("id"),
            Nome = reader.GetString("nome"),
            Login = reader.GetString("login"),
            Perfil = reader.GetString("perfil"),
            Ativo = reader.GetBoolean("ativo")
        };
    }
}

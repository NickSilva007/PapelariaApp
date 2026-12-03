using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

/// <summary>Acesso a dados da tabela usuarios: login e CRUD.</summary>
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
        return Ler(reader);
    }

    public List<Usuario> Listar(string busca = "")
    {
        const string sql = @"SELECT id, nome, login, perfil, ativo
                             FROM usuarios
                             WHERE nome LIKE @busca OR login LIKE @busca
                             ORDER BY nome";

        var lista = new List<Usuario>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@busca", "%" + busca + "%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read()) lista.Add(Ler(reader));
        return lista;
    }

    public void Inserir(Usuario u, string senha)
    {
        const string sql = @"INSERT INTO usuarios (nome, login, senha_hash, perfil, ativo)
                             VALUES (@nome, @login, SHA2(@senha, 256), @perfil, @ativo)";
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", u.Nome);
            cmd.Parameters.AddWithValue("@login", u.Login);
            cmd.Parameters.AddWithValue("@senha", senha);
            cmd.Parameters.AddWithValue("@perfil", u.Perfil);
            cmd.Parameters.AddWithValue("@ativo", u.Ativo);
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new InvalidOperationException("Já existe um usuário com este login.");
        }
    }

    /// <summary>Atualiza o usuário. Se novaSenha for vazia, a senha atual é mantida.</summary>
    public void Atualizar(Usuario u, string novaSenha)
    {
        bool trocarSenha = !string.IsNullOrEmpty(novaSenha);
        string sql = trocarSenha
            ? @"UPDATE usuarios SET nome = @nome, login = @login, perfil = @perfil,
                ativo = @ativo, senha_hash = SHA2(@senha, 256) WHERE id = @id"
            : @"UPDATE usuarios SET nome = @nome, login = @login, perfil = @perfil,
                ativo = @ativo WHERE id = @id";
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", u.Id);
            cmd.Parameters.AddWithValue("@nome", u.Nome);
            cmd.Parameters.AddWithValue("@login", u.Login);
            cmd.Parameters.AddWithValue("@perfil", u.Perfil);
            cmd.Parameters.AddWithValue("@ativo", u.Ativo);
            if (trocarSenha) cmd.Parameters.AddWithValue("@senha", novaSenha);
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new InvalidOperationException("Já existe um usuário com este login.");
        }
    }

    public void Excluir(int id)
    {
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM usuarios WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1451) // usuário com vendas/movimentações
        {
            throw new InvalidOperationException(
                "Este usuário possui vendas ou movimentações registradas e não pode ser excluído.\n" +
                "Desmarque a opção \"Usuário ativo\" para impedir o acesso dele.");
        }
    }

    private static Usuario Ler(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Nome = reader.GetString("nome"),
        Login = reader.GetString("login"),
        Perfil = reader.GetString("perfil"),
        Ativo = reader.GetBoolean("ativo")
    };
}

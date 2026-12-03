using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

/// <summary>CRUD da tabela categorias (todos os comandos são parametrizados).</summary>
public class CategoriaDAO
{
    public List<Categoria> Listar(string filtro = "")
    {
        const string sql = @"SELECT id, nome, descricao
                             FROM categorias
                             WHERE nome LIKE @filtro
                             ORDER BY nome";

        var lista = new List<Categoria>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Categoria
            {
                Id = reader.GetInt32("id"),
                Nome = reader.GetString("nome"),
                Descricao = reader.IsDBNull(reader.GetOrdinal("descricao"))
                    ? string.Empty
                    : reader.GetString("descricao")
            });
        }
        return lista;
    }

    public void Inserir(Categoria c)
    {
        const string sql = "INSERT INTO categorias (nome, descricao) VALUES (@nome, @descricao)";
        Executar(sql, c);
    }

    public void Atualizar(Categoria c)
    {
        const string sql = "UPDATE categorias SET nome = @nome, descricao = @descricao WHERE id = @id";
        Executar(sql, c);
    }

    public void Excluir(int id)
    {
        const string sql = "DELETE FROM categorias WHERE id = @id";
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1451) // violação de chave estrangeira
        {
            throw new InvalidOperationException(
                "Não é possível excluir: existem produtos usando esta categoria.");
        }
    }

    // Método auxiliar usado por Inserir e Atualizar
    private static void Executar(string sql, Categoria c)
    {
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", c.Id);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@descricao",
                string.IsNullOrWhiteSpace(c.Descricao) ? DBNull.Value : c.Descricao);
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1062) // nome duplicado (UNIQUE)
        {
            throw new InvalidOperationException("Já existe uma categoria com esse nome.");
        }
    }
}

using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.DAO;

/// <summary>CRUD da tabela clientes (comandos parametrizados).</summary>
public class ClienteDAO
{
    public List<Cliente> Listar(string busca = "")
    {
        const string sql = @"SELECT id, nome, cpf, email, telefone, endereco, ativo
                             FROM clientes
                             WHERE nome LIKE @busca OR cpf LIKE @busca
                             ORDER BY nome";

        var lista = new List<Cliente>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@busca", "%" + busca + "%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Cliente
            {
                Id = reader.GetInt32("id"),
                Nome = reader.GetString("nome"),
                Cpf = reader.Texto("cpf"),
                Email = reader.Texto("email"),
                Telefone = reader.Texto("telefone"),
                Endereco = reader.Texto("endereco"),
                Ativo = reader.GetBoolean("ativo")
            });
        }
        return lista;
    }

    public void Inserir(Cliente c) => Executar(
        @"INSERT INTO clientes (nome, cpf, email, telefone, endereco, ativo)
          VALUES (@nome, @cpf, @email, @telefone, @endereco, @ativo)", c);

    public void Atualizar(Cliente c) => Executar(
        @"UPDATE clientes SET nome = @nome, cpf = @cpf, email = @email,
          telefone = @telefone, endereco = @endereco, ativo = @ativo
          WHERE id = @id", c);

    public void Excluir(int id)
    {
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM clientes WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1451) // cliente com vendas
        {
            throw new InvalidOperationException(
                "Este cliente possui vendas registradas e não pode ser excluído.\n" +
                "Desmarque a opção \"Cliente ativo\" para inativá-lo.");
        }
    }

    private static void Executar(string sql, Cliente c)
    {
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", c.Id);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@cpf", Nulo(c.Cpf)); // CPF vazio vira NULL (coluna UNIQUE)
            cmd.Parameters.AddWithValue("@email", Nulo(c.Email));
            cmd.Parameters.AddWithValue("@telefone", Nulo(c.Telefone));
            cmd.Parameters.AddWithValue("@endereco", Nulo(c.Endereco));
            cmd.Parameters.AddWithValue("@ativo", c.Ativo);
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new InvalidOperationException("Já existe um cliente com este CPF.");
        }
    }

    private static object Nulo(string valor) =>
        string.IsNullOrWhiteSpace(valor) ? DBNull.Value : valor;
}

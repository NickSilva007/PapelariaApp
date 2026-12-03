using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.DAO;

/// <summary>CRUD da tabela fornecedores (comandos parametrizados).</summary>
public class FornecedorDAO
{
    public List<Fornecedor> Listar(string busca = "")
    {
        const string sql = @"SELECT id, razao_social, cnpj, email, telefone, endereco, ativo
                             FROM fornecedores
                             WHERE razao_social LIKE @busca OR cnpj LIKE @busca
                             ORDER BY razao_social";

        var lista = new List<Fornecedor>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@busca", "%" + busca + "%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Fornecedor
            {
                Id = reader.GetInt32("id"),
                RazaoSocial = reader.GetString("razao_social"),
                Cnpj = reader.GetString("cnpj"),
                Email = reader.Texto("email"),
                Telefone = reader.Texto("telefone"),
                Endereco = reader.Texto("endereco"),
                Ativo = reader.GetBoolean("ativo")
            });
        }
        return lista;
    }

    public void Inserir(Fornecedor f) => Executar(
        @"INSERT INTO fornecedores (razao_social, cnpj, email, telefone, endereco, ativo)
          VALUES (@razao, @cnpj, @email, @telefone, @endereco, @ativo)", f);

    public void Atualizar(Fornecedor f) => Executar(
        @"UPDATE fornecedores SET razao_social = @razao, cnpj = @cnpj, email = @email,
          telefone = @telefone, endereco = @endereco, ativo = @ativo
          WHERE id = @id", f);

    public void Excluir(int id)
    {
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM fornecedores WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1451) // fornecedor com pedidos de compra
        {
            throw new InvalidOperationException(
                "Este fornecedor possui pedidos de compra e não pode ser excluído.\n" +
                "Desmarque a opção \"Fornecedor ativo\" para inativá-lo.");
        }
    }

    private static void Executar(string sql, Fornecedor f)
    {
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", f.Id);
            cmd.Parameters.AddWithValue("@razao", f.RazaoSocial);
            cmd.Parameters.AddWithValue("@cnpj", f.Cnpj);
            cmd.Parameters.AddWithValue("@email", Nulo(f.Email));
            cmd.Parameters.AddWithValue("@telefone", Nulo(f.Telefone));
            cmd.Parameters.AddWithValue("@endereco", Nulo(f.Endereco));
            cmd.Parameters.AddWithValue("@ativo", f.Ativo);
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new InvalidOperationException("Já existe um fornecedor com este CNPJ.");
        }
    }

    private static object Nulo(string valor) =>
        string.IsNullOrWhiteSpace(valor) ? DBNull.Value : valor;
}

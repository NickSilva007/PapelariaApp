using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

/// <summary>CRUD de produtos. Cadastro e alteração mexem em produtos + estoque (transação).</summary>
public class ProdutoDAO
{
    public List<Produto> Listar(string busca = "", int categoriaId = 0)
    {
        const string sql = @"
            SELECT p.id, p.nome, p.descricao, p.codigo_barras, p.categoria_id,
                   c.nome AS categoria, p.preco_custo, p.preco_venda, p.ativo,
                   COALESCE(e.quantidade_atual, 0) AS qtd_atual,
                   COALESCE(e.quantidade_minima, 0) AS qtd_minima
            FROM produtos p
            JOIN categorias c ON c.id = p.categoria_id
            LEFT JOIN estoque e ON e.produto_id = p.id
            WHERE (p.nome LIKE @busca OR p.codigo_barras LIKE @busca)
              AND (@categoriaId = 0 OR p.categoria_id = @categoriaId)
            ORDER BY p.nome";

        var lista = new List<Produto>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@busca", "%" + busca + "%");
        cmd.Parameters.AddWithValue("@categoriaId", categoriaId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Produto
            {
                Id = reader.GetInt32("id"),
                Nome = reader.GetString("nome"),
                Descricao = TextoOuVazio(reader, "descricao"),
                CodigoBarras = TextoOuVazio(reader, "codigo_barras"),
                CategoriaId = reader.GetInt32("categoria_id"),
                CategoriaNome = reader.GetString("categoria"),
                PrecoCusto = reader.GetDecimal("preco_custo"),
                PrecoVenda = reader.GetDecimal("preco_venda"),
                Ativo = reader.GetBoolean("ativo"),
                QuantidadeAtual = reader.GetInt32("qtd_atual"),
                QuantidadeMinima = reader.GetInt32("qtd_minima")
            });
        }
        return lista;
    }

    /// <summary>Insere o produto, cria a linha de estoque e registra a entrada inicial.</summary>
    public void Inserir(Produto p, int usuarioId)
    {
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var tx = conn.BeginTransaction(); // se algo falhar, nada é gravado

            const string sqlProduto = @"INSERT INTO produtos
                (nome, descricao, codigo_barras, categoria_id, preco_custo, preco_venda, ativo)
                VALUES (@nome, @descricao, @codigo, @categoria, @custo, @venda, @ativo)";
            using var cmd = new MySqlCommand(sqlProduto, conn, tx);
            PreencherParametros(cmd, p);
            cmd.ExecuteNonQuery();
            long novoId = cmd.LastInsertedId;

            const string sqlEstoque = @"INSERT INTO estoque (produto_id, quantidade_atual, quantidade_minima)
                                        VALUES (@id, @qtd, @minima)";
            using var cmdEstoque = new MySqlCommand(sqlEstoque, conn, tx);
            cmdEstoque.Parameters.AddWithValue("@id", novoId);
            cmdEstoque.Parameters.AddWithValue("@qtd", p.QuantidadeInicial);
            cmdEstoque.Parameters.AddWithValue("@minima", p.QuantidadeMinima);
            cmdEstoque.ExecuteNonQuery();

            if (p.QuantidadeInicial > 0)
            {
                const string sqlMov = @"INSERT INTO movimentacoes_estoque
                    (produto_id, usuario_id, tipo, quantidade, motivo)
                    VALUES (@id, @usuario, 'ENTRADA', @qtd, 'Estoque inicial')";
                using var cmdMov = new MySqlCommand(sqlMov, conn, tx);
                cmdMov.Parameters.AddWithValue("@id", novoId);
                cmdMov.Parameters.AddWithValue("@usuario", usuarioId);
                cmdMov.Parameters.AddWithValue("@qtd", p.QuantidadeInicial);
                cmdMov.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new InvalidOperationException("Já existe um produto com este código de barras.");
        }
    }

    /// <summary>Atualiza os dados do produto e o estoque mínimo (a quantidade só muda por movimentação).</summary>
    public void Atualizar(Produto p)
    {
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var tx = conn.BeginTransaction();

            const string sql = @"UPDATE produtos SET nome = @nome, descricao = @descricao,
                codigo_barras = @codigo, categoria_id = @categoria, preco_custo = @custo,
                preco_venda = @venda, ativo = @ativo WHERE id = @id";
            using var cmd = new MySqlCommand(sql, conn, tx);
            PreencherParametros(cmd, p);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();

            const string sqlEstoque = "UPDATE estoque SET quantidade_minima = @minima WHERE produto_id = @id";
            using var cmdEstoque = new MySqlCommand(sqlEstoque, conn, tx);
            cmdEstoque.Parameters.AddWithValue("@minima", p.QuantidadeMinima);
            cmdEstoque.Parameters.AddWithValue("@id", p.Id);
            cmdEstoque.ExecuteNonQuery();

            tx.Commit();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new InvalidOperationException("Já existe um produto com este código de barras.");
        }
    }

    /// <summary>
    /// Exclui o produto. Produtos que já tiveram venda ou pedido de compra não podem ser
    /// excluídos (o histórico precisa ser mantido): nesse caso, deve-se inativá-los.
    /// </summary>
    public void Excluir(int id)
    {
        try
        {
            using var conn = Conexao.Criar();
            conn.Open();
            using var tx = conn.BeginTransaction();

            // Remove só as movimentações manuais (ex.: estoque inicial); as de venda/compra ficam
            const string sqlMov = @"DELETE FROM movimentacoes_estoque
                                    WHERE produto_id = @id AND venda_id IS NULL AND pedido_compra_id IS NULL";
            using var cmdMov = new MySqlCommand(sqlMov, conn, tx);
            cmdMov.Parameters.AddWithValue("@id", id);
            cmdMov.ExecuteNonQuery();

            using var cmd = new MySqlCommand("DELETE FROM produtos WHERE id = @id", conn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            tx.Commit();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            throw new InvalidOperationException(
                "Este produto já possui vendas ou pedidos de compra e não pode ser excluído.\n" +
                "Desmarque a opção \"Produto ativo\" para inativá-lo.");
        }
    }

    private static void PreencherParametros(MySqlCommand cmd, Produto p)
    {
        cmd.Parameters.AddWithValue("@nome", p.Nome);
        cmd.Parameters.AddWithValue("@descricao",
            string.IsNullOrWhiteSpace(p.Descricao) ? DBNull.Value : p.Descricao);
        // código de barras vazio vira NULL (a coluna é UNIQUE)
        cmd.Parameters.AddWithValue("@codigo",
            string.IsNullOrWhiteSpace(p.CodigoBarras) ? DBNull.Value : p.CodigoBarras);
        cmd.Parameters.AddWithValue("@categoria", p.CategoriaId);
        cmd.Parameters.AddWithValue("@custo", p.PrecoCusto);
        cmd.Parameters.AddWithValue("@venda", p.PrecoVenda);
        cmd.Parameters.AddWithValue("@ativo", p.Ativo);
    }

    private static string TextoOuVazio(MySqlDataReader reader, string coluna)
    {
        int i = reader.GetOrdinal(coluna);
        return reader.IsDBNull(i) ? string.Empty : reader.GetString(i);
    }
}

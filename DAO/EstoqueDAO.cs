using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

/// <summary>Consulta de estoque e movimentações (entrada e saída).</summary>
public class EstoqueDAO
{
    public List<EstoqueItem> Listar(string busca = "", bool somenteBaixo = false)
    {
        const string sql = @"
            SELECT p.id, p.nome AS produto, c.nome AS categoria,
                   e.quantidade_atual, e.quantidade_minima
            FROM estoque e
            JOIN produtos p   ON p.id = e.produto_id
            JOIN categorias c ON c.id = p.categoria_id
            WHERE p.ativo = TRUE
              AND p.nome LIKE @busca
              AND (@baixo = 0 OR e.quantidade_atual <= e.quantidade_minima)
            ORDER BY p.nome";

        var lista = new List<EstoqueItem>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@busca", "%" + busca + "%");
        cmd.Parameters.AddWithValue("@baixo", somenteBaixo ? 1 : 0);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new EstoqueItem
            {
                ProdutoId = reader.GetInt32("id"),
                Produto = reader.GetString("produto"),
                Categoria = reader.GetString("categoria"),
                QuantidadeAtual = reader.GetInt32("quantidade_atual"),
                QuantidadeMinima = reader.GetInt32("quantidade_minima")
            });
        }
        return lista;
    }

    /// <summary>
    /// Registra uma entrada ou saída: atualiza o saldo e grava o histórico na mesma transação.
    /// tipo deve ser "ENTRADA" ou "SAIDA". A saída é bloqueada se o saldo for insuficiente.
    /// </summary>
    public void Movimentar(int produtoId, int usuarioId, string tipo, int quantidade, string motivo)
    {
        using var conn = Conexao.Criar();
        conn.Open();
        using var tx = conn.BeginTransaction();

        string sqlSaldo = tipo == "ENTRADA"
            ? "UPDATE estoque SET quantidade_atual = quantidade_atual + @q WHERE produto_id = @p"
            : "UPDATE estoque SET quantidade_atual = quantidade_atual - @q WHERE produto_id = @p AND quantidade_atual >= @q";

        using var cmdSaldo = new MySqlCommand(sqlSaldo, conn, tx);
        cmdSaldo.Parameters.AddWithValue("@q", quantidade);
        cmdSaldo.Parameters.AddWithValue("@p", produtoId);
        if (cmdSaldo.ExecuteNonQuery() == 0)
        {
            throw new InvalidOperationException(tipo == "SAIDA"
                ? "Estoque insuficiente para esta saída."
                : "Produto não encontrado no estoque.");
        }

        const string sqlMov = @"INSERT INTO movimentacoes_estoque
            (produto_id, usuario_id, tipo, quantidade, motivo)
            VALUES (@p, @u, @tipo, @q, @motivo)";
        using var cmdMov = new MySqlCommand(sqlMov, conn, tx);
        cmdMov.Parameters.AddWithValue("@p", produtoId);
        cmdMov.Parameters.AddWithValue("@u", usuarioId);
        cmdMov.Parameters.AddWithValue("@tipo", tipo);
        cmdMov.Parameters.AddWithValue("@q", quantidade);
        cmdMov.Parameters.AddWithValue("@motivo",
            string.IsNullOrWhiteSpace(motivo) ? DBNull.Value : motivo);
        cmdMov.ExecuteNonQuery();

        tx.Commit();
    }

    public List<Movimentacao> ListarMovimentacoes(int produtoId)
    {
        const string sql = @"
            SELECT m.id, m.data_movimento, m.tipo, m.quantidade, m.motivo, u.nome AS usuario
            FROM movimentacoes_estoque m
            JOIN usuarios u ON u.id = m.usuario_id
            WHERE m.produto_id = @p
            ORDER BY m.data_movimento DESC, m.id DESC
            LIMIT 100";

        var lista = new List<Movimentacao>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@p", produtoId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int iMotivo = reader.GetOrdinal("motivo");
            lista.Add(new Movimentacao
            {
                Id = reader.GetInt32("id"),
                Data = reader.GetDateTime("data_movimento"),
                Tipo = reader.GetString("tipo"),
                Quantidade = reader.GetInt32("quantidade"),
                Motivo = reader.IsDBNull(iMotivo) ? string.Empty : reader.GetString(iMotivo),
                Usuario = reader.GetString("usuario")
            });
        }
        return lista;
    }
}

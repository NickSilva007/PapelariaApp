using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

/// <summary>Registro de vendas. A venda inteira é gravada em uma única transação.</summary>
public class VendaDAO
{
    /// <summary>Lista produtos ativos para a venda, com estoque e promoção vigente (se houver).</summary>
    public List<ProdutoVenda> ListarProdutos(string busca = "", int categoriaId = 0)
    {
        const string sql = @"
            SELECT p.id, p.nome AS produto, c.nome AS categoria, p.preco_venda,
                   e.quantidade_atual AS estoque,
                   COALESCE((SELECT MAX(pr.percentual_desconto)
                             FROM promocoes pr
                             JOIN promocao_produto pp ON pp.promocao_id = pr.id
                             WHERE pp.produto_id = p.id
                               AND pr.ativa = TRUE
                               AND CURDATE() BETWEEN pr.data_inicio AND pr.data_fim), 0) AS desconto_pct
            FROM produtos p
            JOIN categorias c ON c.id = p.categoria_id
            JOIN estoque e    ON e.produto_id = p.id
            WHERE p.ativo = TRUE
              AND (p.nome LIKE @busca OR p.codigo_barras LIKE @busca)
              AND (@categoriaId = 0 OR p.categoria_id = @categoriaId)
            ORDER BY p.nome";

        var lista = new List<ProdutoVenda>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@busca", "%" + busca + "%");
        cmd.Parameters.AddWithValue("@categoriaId", categoriaId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new ProdutoVenda
            {
                ProdutoId = reader.GetInt32("id"),
                Produto = reader.GetString("produto"),
                Categoria = reader.GetString("categoria"),
                PrecoVenda = reader.GetDecimal("preco_venda"),
                Estoque = reader.GetInt32("estoque"),
                DescontoPct = Convert.ToDecimal(reader["desconto_pct"])
            });
        }
        return lista;
    }

    /// <summary>
    /// Grava a venda, os itens, a baixa no estoque e as movimentações de saída.
    /// Tudo na mesma transação: se qualquer item falhar (ex.: estoque insuficiente),
    /// nada é gravado. Retorna o número da venda.
    /// </summary>
    public int Registrar(Venda venda)
    {
        if (venda.Itens.Count == 0)
            throw new InvalidOperationException("A venda precisa ter ao menos um item.");

        // O total é sempre recalculado a partir dos itens
        venda.ValorTotal = venda.Itens.Sum(i => i.Subtotal);

        using var conn = Conexao.Criar();
        conn.Open();
        using var tx = conn.BeginTransaction();

        const string sqlVenda = @"INSERT INTO vendas (cliente_id, usuario_id, forma_pagamento, valor_total)
                                  VALUES (@cliente, @usuario, @pagamento, @total)";
        using var cmdVenda = new MySqlCommand(sqlVenda, conn, tx);
        cmdVenda.Parameters.AddWithValue("@cliente", (object?)venda.ClienteId ?? DBNull.Value);
        cmdVenda.Parameters.AddWithValue("@usuario", venda.UsuarioId);
        cmdVenda.Parameters.AddWithValue("@pagamento", venda.FormaPagamento);
        cmdVenda.Parameters.AddWithValue("@total", venda.ValorTotal);
        cmdVenda.ExecuteNonQuery();
        int vendaId = (int)cmdVenda.LastInsertedId;

        foreach (var item in venda.Itens)
        {
            // Baixa no estoque: só acontece se houver saldo suficiente
            const string sqlBaixa = @"UPDATE estoque
                                      SET quantidade_atual = quantidade_atual - @q
                                      WHERE produto_id = @p AND quantidade_atual >= @q";
            using var cmdBaixa = new MySqlCommand(sqlBaixa, conn, tx);
            cmdBaixa.Parameters.AddWithValue("@q", item.Quantidade);
            cmdBaixa.Parameters.AddWithValue("@p", item.ProdutoId);
            if (cmdBaixa.ExecuteNonQuery() == 0)
                throw new InvalidOperationException(
                    $"Estoque insuficiente para \"{item.Produto}\". A venda não foi registrada.");

            const string sqlItem = @"INSERT INTO itens_venda
                (venda_id, produto_id, quantidade, preco_unitario, desconto, subtotal)
                VALUES (@venda, @produto, @q, @preco, @desconto, @subtotal)";
            using var cmdItem = new MySqlCommand(sqlItem, conn, tx);
            cmdItem.Parameters.AddWithValue("@venda", vendaId);
            cmdItem.Parameters.AddWithValue("@produto", item.ProdutoId);
            cmdItem.Parameters.AddWithValue("@q", item.Quantidade);
            cmdItem.Parameters.AddWithValue("@preco", item.PrecoUnitario);
            cmdItem.Parameters.AddWithValue("@desconto", item.Desconto);
            cmdItem.Parameters.AddWithValue("@subtotal", item.Subtotal);
            cmdItem.ExecuteNonQuery();

            const string sqlMov = @"INSERT INTO movimentacoes_estoque
                (produto_id, usuario_id, tipo, quantidade, motivo, venda_id)
                VALUES (@produto, @usuario, 'SAIDA', @q, @motivo, @venda)";
            using var cmdMov = new MySqlCommand(sqlMov, conn, tx);
            cmdMov.Parameters.AddWithValue("@produto", item.ProdutoId);
            cmdMov.Parameters.AddWithValue("@usuario", venda.UsuarioId);
            cmdMov.Parameters.AddWithValue("@q", item.Quantidade);
            cmdMov.Parameters.AddWithValue("@motivo", "Venda #" + vendaId);
            cmdMov.Parameters.AddWithValue("@venda", vendaId);
            cmdMov.ExecuteNonQuery();
        }

        tx.Commit(); // só aqui tudo é gravado de fato
        return vendaId;
    }
}

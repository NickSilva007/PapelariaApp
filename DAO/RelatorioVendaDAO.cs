using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.DAO;

/// <summary>Consultas de histórico e relatórios de vendas (somente leitura).</summary>
public class RelatorioVendaDAO
{
    // O período é do início do dia "de" até o fim do dia "ate" (fim exclusivo = dia seguinte)
    private static MySqlCommand ComPeriodo(string sql, MySqlConnection conn, DateTime de, DateTime ate)
    {
        var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ini", de.Date);
        cmd.Parameters.AddWithValue("@fim", ate.Date.AddDays(1));
        return cmd;
    }

    /// <summary>Histórico de vendas do período, usando a view vw_historico_vendas.</summary>
    public List<VendaResumo> ListarVendas(DateTime de, DateTime ate, string cliente = "")
    {
        const string sql = @"SELECT venda_id, data_venda, cliente, vendedor,
                                    forma_pagamento, valor_total, status
                             FROM vw_historico_vendas
                             WHERE data_venda >= @ini AND data_venda < @fim
                               AND cliente LIKE @cliente
                             ORDER BY data_venda DESC, venda_id DESC";

        var lista = new List<VendaResumo>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = ComPeriodo(sql, conn, de, ate);
        cmd.Parameters.AddWithValue("@cliente", "%" + cliente + "%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new VendaResumo
            {
                Id = reader.GetInt32("venda_id"),
                Data = reader.GetDateTime("data_venda"),
                Cliente = reader.GetString("cliente"),
                Vendedor = reader.GetString("vendedor"),
                FormaPagamento = Formatadores.FormaPagamento(reader.GetString("forma_pagamento")),
                ValorTotal = reader.GetDecimal("valor_total"),
                Status = Formatadores.Status(reader.GetString("status"))
            });
        }
        return lista;
    }

    /// <summary>Itens de uma venda (para o detalhe do histórico).</summary>
    public List<ItemVenda> ListarItens(int vendaId)
    {
        const string sql = @"SELECT i.produto_id, p.nome, i.quantidade,
                                    i.preco_unitario, i.desconto
                             FROM itens_venda i
                             JOIN produtos p ON p.id = i.produto_id
                             WHERE i.venda_id = @venda
                             ORDER BY p.nome";

        var lista = new List<ItemVenda>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@venda", vendaId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new ItemVenda
            {
                ProdutoId = reader.GetInt32("produto_id"),
                Produto = reader.GetString("nome"),
                Quantidade = reader.GetInt32("quantidade"),
                PrecoUnitario = reader.GetDecimal("preco_unitario"),
                Desconto = reader.GetDecimal("desconto")
            });
        }
        return lista;
    }

    /// <summary>Quantidade de vendas e faturamento do período (vendas concluídas).</summary>
    public ResumoVendas Resumo(DateTime de, DateTime ate)
    {
        const string sql = @"SELECT COUNT(*) AS qtd, COALESCE(SUM(valor_total), 0) AS total
                             FROM vendas
                             WHERE status = 'CONCLUIDA'
                               AND data_venda >= @ini AND data_venda < @fim";

        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = ComPeriodo(sql, conn, de, ate);
        using var reader = cmd.ExecuteReader();
        reader.Read();
        return new ResumoVendas
        {
            QuantidadeVendas = Convert.ToInt32(reader["qtd"]),
            ValorTotal = Convert.ToDecimal(reader["total"])
        };
    }

    public List<VendaPorPagamento> PorFormaPagamento(DateTime de, DateTime ate)
    {
        const string sql = @"SELECT forma_pagamento, COUNT(*) AS qtd, SUM(valor_total) AS total
                             FROM vendas
                             WHERE status = 'CONCLUIDA'
                               AND data_venda >= @ini AND data_venda < @fim
                             GROUP BY forma_pagamento
                             ORDER BY total DESC";

        var lista = new List<VendaPorPagamento>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = ComPeriodo(sql, conn, de, ate);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new VendaPorPagamento
            {
                FormaPagamento = Formatadores.FormaPagamento(reader.GetString("forma_pagamento")),
                Quantidade = Convert.ToInt32(reader["qtd"]),
                Total = Convert.ToDecimal(reader["total"])
            });
        }
        return lista;
    }

    public List<ProdutoVendido> ProdutosMaisVendidos(DateTime de, DateTime ate, int limite = 10)
    {
        const string sql = @"SELECT p.nome AS produto, c.nome AS categoria,
                                    SUM(i.quantidade) AS qtd, SUM(i.subtotal) AS total
                             FROM itens_venda i
                             JOIN vendas v     ON v.id = i.venda_id
                             JOIN produtos p   ON p.id = i.produto_id
                             JOIN categorias c ON c.id = p.categoria_id
                             WHERE v.status = 'CONCLUIDA'
                               AND v.data_venda >= @ini AND v.data_venda < @fim
                             GROUP BY p.id, p.nome, c.nome
                             ORDER BY qtd DESC, total DESC
                             LIMIT @limite";

        var lista = new List<ProdutoVendido>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = ComPeriodo(sql, conn, de, ate);
        cmd.Parameters.AddWithValue("@limite", limite);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new ProdutoVendido
            {
                Produto = reader.GetString("produto"),
                Categoria = reader.GetString("categoria"),
                QuantidadeVendida = Convert.ToInt32(reader["qtd"]),
                TotalVendido = Convert.ToDecimal(reader["total"])
            });
        }
        return lista;
    }
}

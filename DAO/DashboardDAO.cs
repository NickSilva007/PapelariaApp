using MySql.Data.MySqlClient;
using PapelariaApp.Database;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

public class DashboardDAO
{
    public IndicadoresDashboard Indicadores()
    {
        const string sql = @"
            SELECT
              (SELECT COUNT(*) FROM vendas
                WHERE status = 'CONCLUIDA' AND data_venda >= @hoje) AS vendas_hoje,
              (SELECT COALESCE(SUM(valor_total), 0) FROM vendas
                WHERE status = 'CONCLUIDA' AND data_venda >= @hoje) AS total_hoje,
              (SELECT COALESCE(SUM(valor_total), 0) FROM vendas
                WHERE status = 'CONCLUIDA' AND data_venda >= @inicioMes) AS total_mes,
              (SELECT COUNT(*) FROM vw_estoque_baixo) AS estoque_baixo,
              (SELECT COUNT(*) FROM clientes WHERE ativo = TRUE) AS clientes_ativos";

        DateTime hoje = DateTime.Today;
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@hoje", hoje);
        cmd.Parameters.AddWithValue("@inicioMes", new DateTime(hoje.Year, hoje.Month, 1));
        using var reader = cmd.ExecuteReader();
        reader.Read();
        return new IndicadoresDashboard
        {
            VendasHoje = Convert.ToInt32(reader["vendas_hoje"]),
            FaturamentoHoje = Convert.ToDecimal(reader["total_hoje"]),
            FaturamentoMes = Convert.ToDecimal(reader["total_mes"]),
            ProdutosEstoqueBaixo = Convert.ToInt32(reader["estoque_baixo"]),
            ClientesAtivos = Convert.ToInt32(reader["clientes_ativos"])
        };
    }

    public List<VendaDiaria> VendasPorDia(int dias = 7)
    {
        const string sql = @"SELECT DATE(data_venda) AS dia, SUM(valor_total) AS total
                             FROM vendas
                             WHERE status = 'CONCLUIDA' AND data_venda >= @inicio
                             GROUP BY DATE(data_venda)";

        DateTime inicio = DateTime.Today.AddDays(-(dias - 1));
        var totais = new Dictionary<DateTime, decimal>();

        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@inicio", inicio);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            totais[reader.GetDateTime("dia").Date] = Convert.ToDecimal(reader["total"]);

        return Enumerable.Range(0, dias)
            .Select(i => inicio.AddDays(i))
            .Select(d => new VendaDiaria { Dia = d, Total = totais.GetValueOrDefault(d) })
            .ToList();
    }

    public List<EstoqueItem> EstoqueBaixo()
    {
        const string sql = @"SELECT id, nome, categoria, quantidade_atual, quantidade_minima
                             FROM vw_estoque_baixo
                             ORDER BY quantidade_atual - quantidade_minima, nome";

        var lista = new List<EstoqueItem>();
        using var conn = Conexao.Criar();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new EstoqueItem
            {
                ProdutoId = reader.GetInt32("id"),
                Produto = reader.GetString("nome"),
                Categoria = reader.GetString("categoria"),
                QuantidadeAtual = reader.GetInt32("quantidade_atual"),
                QuantidadeMinima = reader.GetInt32("quantidade_minima")
            });
        }
        return lista;
    }
}

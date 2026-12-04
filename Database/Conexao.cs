using System.Configuration;
using MySql.Data.MySqlClient;

namespace PapelariaApp.Database
{
    public static class Conexao
    {
        private static string? _connectionString;

        // Retorna uma conexão nova; quem chama deve abrir e fechar (using).
        public static MySqlConnection Criar()
        {
            return new MySqlConnection(StringDeConexao());
        }

        private static string StringDeConexao()
        {
            if (_connectionString != null) return _connectionString;

            var config = ConfigurationManager.ConnectionStrings["Papelaria"];
            if (config == null || string.IsNullOrWhiteSpace(config.ConnectionString))
            {
                throw new InvalidOperationException(
                    "String de conexão \"Papelaria\" não encontrada.\n" +
                    "Copie o arquivo App.config.example para App.config, informe a senha do MySQL " +
                    "e compile o projeto novamente.");
            }

            _connectionString = config.ConnectionString;
            return _connectionString;
        }
    }
}

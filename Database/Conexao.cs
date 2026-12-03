using System.Configuration;
using MySql.Data.MySqlClient;

namespace PapelariaApp.Database
{
    public static class Conexao
    {
        private static readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["Papelaria"].ConnectionString;

        // Retorna uma conexão nova; quem chama deve abrir e fechar (using).
        public static MySqlConnection Criar()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
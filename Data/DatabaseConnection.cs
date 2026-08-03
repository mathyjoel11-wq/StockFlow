using Microsoft.Extensions.Configuration;
using Npgsql;

namespace StockFlow.Data;

public static class DatabaseConnection
{
    private static readonly string connectionString;

    static DatabaseConnection()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new Exception("No se encontró la cadena de conexión.");
    }

    public static NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
}
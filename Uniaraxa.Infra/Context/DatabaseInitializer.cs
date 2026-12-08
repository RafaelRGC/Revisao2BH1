using Microsoft.Data.Sqlite;

namespace Uniaraxa.Infra.Context;

public class DatabaseInitializer
{
    private readonly string _connectionString;

    public DatabaseInitializer(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        const string sql = @"
            CREATE TABLE IF NOT EXISTS Jogo (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Titulo TEXT NOT NULL,
                Genero TEXT NOT NULL,
                AnoLancamento INTEGER NOT NULL,
                Desenvolvedora TEXT NOT NULL,
                Preco NUMERIC NOT NULL,
                Ativo INTEGER NOT NULL
            );

            CREATE UNIQUE INDEX IF NOT EXISTS IX_Jogo_Titulo
            ON Jogo (Titulo COLLATE NOCASE);
        ";

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}

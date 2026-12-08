using Dapper;
using Microsoft.Data.Sqlite;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories;

public class JogoRepository : IJogoRepository
{
    private readonly string _connectionString;

    public JogoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private SqliteConnection CriarConexao() => new(_connectionString);

    public List<Jogo> ListarTodos()
    {
        using var connection = CriarConexao();
        return connection.Query<Jogo>("SELECT * FROM Jogo ORDER BY Id;").ToList();
    }

    public Jogo? BuscarPorId(int id)
    {
        using var connection = CriarConexao();
        return connection.QueryFirstOrDefault<Jogo>(
            "SELECT * FROM Jogo WHERE Id = @Id;", new { Id = id });
    }

    public List<Jogo> BuscarPorGenero(string genero)
    {
        using var connection = CriarConexao();
        return connection.Query<Jogo>(
            "SELECT * FROM Jogo WHERE Genero = @Genero COLLATE NOCASE ORDER BY Titulo;",
            new { Genero = genero }).ToList();
    }

    public List<Jogo> ListarAtivos()
    {
        using var connection = CriarConexao();
        return connection.Query<Jogo>(
            "SELECT * FROM Jogo WHERE Ativo = 1 ORDER BY Titulo;").ToList();
    }

    public List<Jogo> BuscarPorFaixaDePreco(decimal minimo, decimal maximo)
    {
        using var connection = CriarConexao();
        return connection.Query<Jogo>(
            "SELECT * FROM Jogo WHERE Preco BETWEEN @Minimo AND @Maximo ORDER BY Preco;",
            new { Minimo = minimo, Maximo = maximo }).ToList();
    }

    public bool ExisteTitulo(string titulo, int? ignorarId = null)
    {
        using var connection = CriarConexao();
        const string sql = @"
            SELECT COUNT(1) FROM Jogo
            WHERE Titulo = @Titulo COLLATE NOCASE
              AND (@IgnorarId IS NULL OR Id <> @IgnorarId);";
        return connection.ExecuteScalar<int>(sql, new { Titulo = titulo, IgnorarId = ignorarId }) > 0;
    }

    public int Inserir(Jogo jogo)
    {
        using var connection = CriarConexao();
        const string sql = @"
            INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
            VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo);
            SELECT last_insert_rowid();";
        return connection.ExecuteScalar<int>(sql, jogo);
    }

    public bool Atualizar(Jogo jogo)
    {
        using var connection = CriarConexao();
        const string sql = @"
            UPDATE Jogo
            SET Titulo = @Titulo, Genero = @Genero, AnoLancamento = @AnoLancamento,
                Desenvolvedora = @Desenvolvedora, Preco = @Preco, Ativo = @Ativo
            WHERE Id = @Id;";
        return connection.Execute(sql, jogo) > 0;
    }

    public bool Excluir(int id)
    {
        using var connection = CriarConexao();
        return connection.Execute("DELETE FROM Jogo WHERE Id = @Id;", new { Id = id }) > 0;
    }
}

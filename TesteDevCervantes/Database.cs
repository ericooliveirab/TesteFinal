using Npgsql;
using Dapper;

namespace TesteDevCervantes; 

public class Database
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=cadastrodb;Username=postgres;Password=postgres";

    /// <summary>
    /// Cria um novo cadastro no banco
    /// </summary>
    public async Task<int> Criar(Cadastro cadastro)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        var novoId = await conn.ExecuteScalarAsync<int>(
            "INSERT INTO cadastro (texto, numero) VALUES (@Texto, @Numero) RETURNING id",cadastro);
        cadastro.Id = novoId;
        return novoId;
    }

    /// <summary>
    /// Atualiza um cadastro existente (texto e numero)
    /// </summary>
    public async Task Atualizar(Cadastro cadastro)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        var linhasAfetadas = await conn.ExecuteAsync(
            "UPDATE cadastro SET texto = @Texto, numero = @Numero WHERE id = @Id",
            cadastro);

        if (linhasAfetadas == 0)
            throw new Exception($"Cadastro com ID {cadastro.Id} não encontrado!");
    }

    /// <summary>
    /// Deleta um cadastro pelo ID
    /// </summary>
    public async Task Deletar(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var linhasAfetadas = await conn.ExecuteAsync(
            "DELETE FROM cadastro WHERE id = @Id",
            new { Id = id });

        if (linhasAfetadas == 0)
            throw new Exception($"Cadastro com ID {id} não encontrado!");
    }

    /// <summary>
    /// Lista todos os cadastros ordenados por ID
    /// </summary>
    public async Task<List<Cadastro>> ListarTodos()
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var cadastros = await conn.QueryAsync<Cadastro>(
            "SELECT id, texto, numero FROM cadastro ORDER BY id");

        return cadastros.ToList();
    }
}
using Npgsql;
using Dapper;

namespace TesteDevCervantes;

/// <summary>
/// Responsável por acessar o banco de dados PostgreSQL
/// </summary>
public class CadastroRepository
{
    private readonly string _connectionString =
    "Host=localhost;Port=5432;Database=cadastrodb;Username=postgres;Password=postgres";

    /// <summary>
    /// Cria um novo cadastro no banco
    /// </summary>
    public async Task Criar(CadastroCoisa cadastro)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        try
        {
            await conn.ExecuteAsync(
                "INSERT INTO cadastro (id, texto) VALUES (@Id, @Texto)",
                cadastro);
        }
        catch (PostgresException ex)
        {
            // Tratamento de erros do PostgreSQL
            if (ex.SqlState == "23505") // UNIQUE violation
                throw new Exception("Já existe um cadastro com este ID!");

            if (ex.SqlState == "23514") // CHECK violation
                throw new Exception("O ID deve ser maior que zero!");

            if (ex.SqlState == "23502") // NOT NULL violation
                throw new Exception("Todos os campos são obrigatórios!");

            throw; // Relança outros erros
        }
    }

    /// <summary>
    /// Atualiza um cadastro existente
    /// </summary>
    public async Task Atualizar(CadastroCoisa cadastro)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        var linhasAfetadas = await conn.ExecuteAsync(
            "UPDATE cadastro SET texto = @Texto WHERE id = @Id",
            cadastro);

        if (linhasAfetadas == 0)
            throw new Exception("Cadastro não encontrado!");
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
            throw new Exception("Cadastro não encontrado!");
    }

    /// <summary>
    /// Lista todos os cadastros ordenados por ID
    /// </summary>
    public async Task<List<CadastroCoisa>> ListarTodos()
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        var cadastros = await conn.QueryAsync<CadastroCoisa>(
            "SELECT id, texto FROM cadastro ORDER BY id");

        return cadastros.ToList();
    }

    /// <summary>
    /// Busca um cadastro específico por ID
    /// </summary>
    public async Task<CadastroCoisa?> BuscarPorId(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        var cadastro = await conn.QueryFirstOrDefaultAsync<CadastroCoisa>(
            "SELECT id, texto FROM cadastro WHERE id = @Id",
            new { Id = id });

        return cadastro;
    }
}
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
    /// O ID é gerado automaticamente pelo banco
    /// </summary>
    public async Task<int> Criar(CadastroCoisa cadastro)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        try
        {
            // Não passa o ID - o banco gera automaticamente
            var novoId = await conn.ExecuteScalarAsync<int>(
                "INSERT INTO cadastro (texto, numero) VALUES (@Texto, @Numero) RETURNING id",
                new { cadastro.Texto, cadastro.Numero });

            cadastro.Id = novoId; // Atualiza o objeto com o ID gerado
            return novoId;
        }
        catch (PostgresException ex)
        {
            if (ex.SqlState == "23502")
                throw new Exception("Todos os campos são obrigatórios!");
            throw;
        }
    }

    /// <summary>
    /// Atualiza um cadastro existente (texto e numero)
    /// O ID NÃO pode ser alterado
    /// </summary>
    public async Task Atualizar(CadastroCoisa cadastro)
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
    public async Task<List<CadastroCoisa>> ListarTodos()
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var cadastros = await conn.QueryAsync<CadastroCoisa>(
            "SELECT id, texto, numero FROM cadastro ORDER BY id");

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
            "SELECT id, texto, numero FROM cadastro WHERE id = @Id",
            new { Id = id });

        return cadastro;
    }

    /// <summary>
    /// Verifica se um cadastro existe
    /// </summary>
    public async Task<bool> Existe(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        return await conn.ExecuteScalarAsync<bool>(
            "SELECT EXISTS(SELECT 1 FROM cadastro WHERE id = @Id)",
            new { Id = id });
    }
}
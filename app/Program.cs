using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string BuildConnectionString()
{
    var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "db";
    var user = Environment.GetEnvironmentVariable("DB_USER") ?? "root";
    var password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "root";
    var database = Environment.GetEnvironmentVariable("DB_NAME") ?? "usuarios_db";

    return $"Server={host};User ID={user};Password={password};Database={database};";
}

app.MapGet("/", () => Results.Ok(new
{
    status = "ok",
    mensagem = "API rodando com MySQL"
}));

app.MapGet("/usuarios", async () =>
{
    try
    {
        var usuarios = new List<UsuarioResponse>();

        await using var conn = new MySqlConnection(BuildConnectionString());
        await conn.OpenAsync();

        await using var cmd = new MySqlCommand("SELECT id, nome, email, telefone FROM usuarios", conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        var idOrdinal = reader.GetOrdinal("id");
        var nomeOrdinal = reader.GetOrdinal("nome");
        var emailOrdinal = reader.GetOrdinal("email");
        var telefoneOrdinal = reader.GetOrdinal("telefone");

        while (await reader.ReadAsync())
        {
            usuarios.Add(new UsuarioResponse(
                Id: reader.GetInt32(idOrdinal),
                Nome: reader.GetString(nomeOrdinal),
                Email: reader.GetString(emailOrdinal),
                Telefone: reader.IsDBNull(telefoneOrdinal) ? null : reader.GetString(telefoneOrdinal)
            ));
        }

        return Results.Ok(usuarios);
    }
    catch (MySqlException)
    {
        return Results.Problem(
            title: "Banco de dados indisponivel",
            detail: "Nao foi possivel conectar ao MySQL.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }
});

app.MapGet("/usuarios/{usuarioId:int}", async (int usuarioId) =>
{
    try
    {
        await using var conn = new MySqlConnection(BuildConnectionString());
        await conn.OpenAsync();

        await using var cmd = new MySqlCommand(
            "SELECT id, nome, email, telefone FROM usuarios WHERE id = @id",
            conn
        );
        cmd.Parameters.AddWithValue("@id", usuarioId);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return Results.NotFound(new { detail = "Usuario nao encontrado" });
        }

        var idOrdinal = reader.GetOrdinal("id");
        var nomeOrdinal = reader.GetOrdinal("nome");
        var emailOrdinal = reader.GetOrdinal("email");
        var telefoneOrdinal = reader.GetOrdinal("telefone");

        var usuario = new UsuarioResponse(
            Id: reader.GetInt32(idOrdinal),
            Nome: reader.GetString(nomeOrdinal),
            Email: reader.GetString(emailOrdinal),
            Telefone: reader.IsDBNull(telefoneOrdinal) ? null : reader.GetString(telefoneOrdinal)
        );

        return Results.Ok(usuario);
    }
    catch (MySqlException)
    {
        return Results.Problem(
            title: "Banco de dados indisponivel",
            detail: "Nao foi possivel conectar ao MySQL.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }
});

app.Run();

public record UsuarioResponse(int Id, string Nome, string Email, string? Telefone);

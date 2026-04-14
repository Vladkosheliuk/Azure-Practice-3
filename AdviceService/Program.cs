using Microsoft.Data.SqlClient;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

app.MapGet("/", () => "AdviceService is running");

app.MapGet("/advice", async () =>
{
    using var connection = new SqlConnection(connectionString);

    var sql = @"
        SELECT 
            AdviceID,
            UserID,
            ExpertID,
            Description,
            ImageURL,
            Status,
            CreatedAt,
            UpdatedAt
        FROM VladyslavKosheliuk.Advice";

    var result = await connection.QueryAsync(sql);
    return Results.Ok(result);
});

app.MapGet("/advice-responses", async () =>
{
    using var connection = new SqlConnection(connectionString);

    var sql = @"
        SELECT
            ResponseID,
            AdviceID,
            ExpertID,
            ResponseText,
            CreatedAt
        FROM VladyslavKosheliuk.AdviceResponse";

    var result = await connection.QueryAsync(sql);
    return Results.Ok(result);
});

app.Run();
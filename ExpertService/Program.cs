using Microsoft.Data.SqlClient;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

app.MapGet("/", () => "ExpertService is running");

app.MapGet("/experts", async () =>
{
    using var connection = new SqlConnection(connectionString);

    var sql = @"
        SELECT 
            ExpertID,
            Name,
            Expertise,
            ExperienceYears,
            AvailabilityStatus,
            Rating
        FROM VladyslavKosheliuk.Expert";

    var result = await connection.QueryAsync(sql);

    return Results.Ok(result);
});

app.Run();
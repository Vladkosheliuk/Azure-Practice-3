using Microsoft.Data.SqlClient;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHostedService<QueueListenerService>();

var app = builder.Build();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

app.MapGet("/", () => "FeedbackService is running");

app.MapGet("/feedback", async () =>
{
    using var connection = new SqlConnection(connectionString);

    var sql = @"
        SELECT 
            FeedbackID,
            AdviceID,
            ExpertID,
            UserID,
            Rating,
            Comment,
            CreatedAt
        FROM VladyslavKosheliuk.Feedback";

    var result = await connection.QueryAsync(sql);

    return Results.Ok(result);
});

app.Run();
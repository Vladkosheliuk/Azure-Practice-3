using Microsoft.Data.SqlClient;
using Dapper;
using Azure.Messaging.ServiceBus;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

var serviceBusSendConnection = builder.Configuration["ServiceBus:SendConnection"];

var app = builder.Build();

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


app.MapGet("/advice/complete/{id}", async (int id) =>
{
    var messageObject = new
    {
        adviceId = id,
        expertId = 1,
        userId = 1,
        status = "completed",
        completedAt = DateTime.UtcNow
    };

    var jsonMessage = JsonSerializer.Serialize(messageObject);

    await using var client = new ServiceBusClient(serviceBusSendConnection);
    ServiceBusSender sender = client.CreateSender("vladyslavkosheliuk");

    await sender.SendMessageAsync(new ServiceBusMessage(jsonMessage));

    return Results.Ok(new
    {
        message = "Message sent to Service Bus",
        payload = messageObject
    });
});

app.Run();
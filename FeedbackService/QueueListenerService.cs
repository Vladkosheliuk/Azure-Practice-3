using Azure.Messaging.ServiceBus;

public class QueueListenerService : BackgroundService
{
    private readonly IConfiguration _configuration;

    public QueueListenerService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connectionString = _configuration["ServiceBus:ListenConnection"];

        await using var client = new ServiceBusClient(connectionString);
        ServiceBusReceiver receiver = client.CreateReceiver("vladyslavkosheliuk");

        while (!stoppingToken.IsCancellationRequested)
        {
            var message = await receiver.ReceiveMessageAsync(
                TimeSpan.FromSeconds(5),
                stoppingToken
            );

            if (message != null)
            {
                string body = message.Body.ToString();

                Console.WriteLine("MESSAGE RECEIVED:");
                Console.WriteLine(body);

                await receiver.CompleteMessageAsync(message, stoppingToken);
            }

            await Task.Delay(5000, stoppingToken);
        }
    }
}
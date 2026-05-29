using Discord;
using Discord.WebSocket;
using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    private DiscordSocketClient _client;

    private const string FilePath = "fazan_amount.txt";

    static void Main(string[] args)
    {
        new Program().MainAsync().GetAwaiter().GetResult();
    }

    public async Task MainAsync()
    {
        _client = new DiscordSocketClient(new DiscordSocketConfig
        {
            LogLevel = LogSeverity.Info,
            GatewayIntents =
                GatewayIntents.Guilds |
                GatewayIntents.GuildMessages |
                GatewayIntents.MessageContent
        });

        _client.Log += LogAsync;
        _client.MessageReceived += MessageReceivedAsync;

        string token = "Insert your bot token here";

        await _client.LoginAsync(TokenType.Bot, token);
        await _client.StartAsync();

        await Task.Delay(-1);
    }

    private Task LogAsync(LogMessage log)
    {
        Console.WriteLine(log.ToString());
        return Task.CompletedTask;
    }

    private async Task MessageReceivedAsync(SocketMessage message)
    {
        if (message.Author.IsBot) return;

        Console.WriteLine($"Poruka: {message.Content} | Autor: {message.Author.Username}");

        if (message.Content.IndexOf("fazan", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            int amount = LoadAmount();
            amount += 10;
            SaveAmount(amount);

            await message.Channel.SendMessageAsync($"+{amount}e za jermeniju");
        }
    }

    private int LoadAmount()
    {
        if (!File.Exists(FilePath))
            return 0;

        return int.Parse(File.ReadAllText(FilePath));
    }

    private void SaveAmount(int amount)
    {
        File.WriteAllText(FilePath, amount.ToString());
    }
}

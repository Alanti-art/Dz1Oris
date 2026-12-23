using DotAndGame.Shared;
using System.Net.Sockets;
using System.Text.Json;

class ClientObject
{
    protected internal string Id { get; } = Guid.NewGuid().ToString();
    protected internal StreamWriter Writer { get; }
    protected internal StreamReader Reader { get; }

    TcpClient client;
    ServerObject server; // объект сервера

    public ClientObject(TcpClient tcpClient, ServerObject serverObject)
    {
        client = tcpClient;
        server = serverObject;
        // получаем NetworkStream для взаимодействия с сервером
        var stream = client.GetStream();
        // создаем StreamReader для чтения данных
        Reader = new StreamReader(stream);
        // создаем StreamWriter для отправки данных
        Writer = new StreamWriter(stream);
    }

    public async Task ProcessAsync()
    {
        string? messange = null;
        Player? player = null;

        try
        {
            messange = await Reader.ReadLineAsync();
            GameMessage? gameMessage = JsonSerializer.Deserialize<GameMessage>(messange);

            if (gameMessage.Type == "Join")
            {
                player = new Player
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = gameMessage.Name!
                };

                var currentPlayers = server.AddPlayer(player);

               
                if (currentPlayers == null)
                {
                    var error = new GameMessage { Type = "Error", Error = "Достигнут лимит игроков." };
                    await Writer.WriteLineAsync(JsonSerializer.Serialize(error));
                    await Writer.FlushAsync();
                    return;   
                }

                Console.WriteLine($"{player.Name} вошел");

                var response = new GameMessage
                {
                    Type = "Players",
                    Players = currentPlayers.ToList()
                };

                await server.BroadcastMessageAsync(JsonSerializer.Serialize(response));

                var currentPoints = server.GetPoints();
                var gameStateMessange = new GameMessage
                {
                    Type = "GameState",
                    Players = currentPlayers.ToList(),
                    Points = currentPoints
                };

                await Writer.WriteLineAsync(JsonSerializer.Serialize(gameStateMessange));
                await Writer.FlushAsync();
            }

            while (true)
            {
                try
                {
                    messange = await Reader.ReadLineAsync();
                    gameMessage = JsonSerializer.Deserialize<GameMessage>(messange);
                    if (messange == null) break;

                    if (gameMessage.Type == "PlacePoint")
                    {
                        if (!GameState.IsValidPoint(gameMessage.X, gameMessage.Y))
                        {
                            continue;
                        }

                        var point = new GamePoint
                        {
                            X = gameMessage.X,
                            Y = gameMessage.Y,
                            PlayerId = player.Id,
                            Color = player.Color
                        };

                        server.AddPoint(point);

                        var pointAdded = new GameMessage
                        {
                            Type = "PointAdded",
                            PlayerId = point.PlayerId,
                            X = point.X,
                            Y = point.Y,
                            Color = point.Color
                        };

                        await server.BroadcastMessageAsync(JsonSerializer.Serialize(pointAdded));
                    }
                }
                catch
                {
                    break;
                }
            }

            messange = $"{player?.Name} покинул чат";
            Console.WriteLine(messange);
            await server.BroadcastMessageAsync(messange, Id);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        finally
        {
            server.RemoveConnection(Id);

            if (player != null)
            {
                var left = server.RemovePlayer(player.Id);
                var update = new GameMessage { Type = "Players", Players = left };
                await server.BroadcastMessageAsync(JsonSerializer.Serialize(update));
            }
        }
    }

    protected internal void Close()
    {
        Writer.Close();
        Reader.Close();
        client.Close();
    }
}
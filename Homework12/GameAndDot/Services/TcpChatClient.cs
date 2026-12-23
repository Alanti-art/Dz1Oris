using System.Net.Sockets;
using System.Text.Json;
using DotAndGame.Shared;


namespace DotAndGame.Services;

/// <summary>
/// Предоставляет методы подключения к TCP-серверу,
/// отправки и получения текстовых сообщений.
/// </summary>
/// 
public sealed class TcpChatClient : IDisposable
{
    private TcpClient? _client;
    private StreamReader? _reader;
    private StreamWriter? _writer;

    /// <summary>
    /// Возникает при получении сообщения от сервера.
    /// </summary>
    public event Action<string>? MessageReceived;

    /// <summary>
    /// Подключается к серверу и передаёт имя пользователя.
    /// </summary>
    /// <param name="host">Адрес сервера.</param>
    /// <param name="port">TCP-порт сервера.</param>
    /// <param name="userName">Имя пользователя.</param>
    public async Task ConnectAsync(string host, int port, string userName)
    {
        if (_client is not null)
        {
            throw new InvalidOperationException( "Клиент уже подключён.");
        }

        var client = new TcpClient();

        try
        {
            await client.ConnectAsync(host, port);

            NetworkStream stream = client.GetStream();

            var reader = new StreamReader(stream);
            var writer = new StreamWriter(stream)
            {
                AutoFlush = true
            };

            _client = client;
            _reader = reader;
            _writer = writer;



            var joinMessage = new GameMessage
            {
                Type = "Join",
                Name = userName
            };

            await writer.WriteLineAsync(JsonSerializer.Serialize(joinMessage));
  
            _ = ReceiveMessagesAsync();
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Отправляет текстовое сообщение серверу.
    /// </summary>
    public async Task SendMessageAsync(string message)
    {
        if (_writer is null)
        {
            throw new InvalidOperationException(
                "Нет подключения к серверу.");
        }

        await _writer.WriteLineAsync(message);
    }
    public async Task SendPointAsync(float x, float y)
    {
        var message = new GameMessage
        {
            Type = "PlacePoint",
            X = x,
            Y = y
        };

        string json = JsonSerializer.Serialize(message);

        await _writer!.WriteLineAsync(json);
    }

    /// <summary>
    /// Непрерывно получает сообщения от сервера.
    /// </summary>
    private async Task ReceiveMessagesAsync()
    {
        StreamReader? reader = _reader;
        try
        {
           
            while (_reader is not null)
            {
                string? message =
                    await _reader.ReadLineAsync();

                if (message is null)
                {
                    break;
                }

                MessageReceived?.Invoke(message);
            }
        }
        catch (IOException)
        {
            if (reader is not null && ReferenceEquals(reader, _reader))
            {
                MessageReceived?.Invoke("Соединение с сервером прервано");
            }
        }
        catch (ObjectDisposedException)
        {
          
        }
        catch (SocketException)
        {
            if (reader is not null && ReferenceEquals(reader, _reader))
            {
                MessageReceived?.Invoke("Cервер оборвал соединение");
            }
        }
        

    }

    /// <summary>
    /// Закрывает TCP-соединение.
    /// </summary>
    public void Dispose()
    {
        _reader?.Dispose();
        _writer?.Dispose();
        _client?.Dispose();

        _reader = null;
        _writer = null;
        _client = null;

    }
   
}
using DotAndGame.Services;
using DotAndGame.Shared;
using GameAndDot.Graphics;
using System.Net.Sockets;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace GameAndDot
{
    public partial class MainPage : ContentPage
    {
        private readonly TcpChatClient _chatClient = new();

        public ObservableCollection<Player> Players { get; } = new();

        private readonly GameFieldDrawable _gameField = new();

        public MainPage()
        {
            InitializeComponent();
            GameGraphicsView.Drawable = _gameField;
            PlayersCollectionView.ItemsSource = Players;
            _chatClient.MessageReceived += OnMessageReceived;
        }

        private async void ConnectButton_Clicked(object? sender, EventArgs e)
        {
            string userName = UserNameEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(userName))
            {
                await DisplayAlert("Ошибка", "Введите имя пользователя.", "OK");
                return;
            }

            try
            {
                await _chatClient.ConnectAsync("127.0.0.1", 8888, userName);

                UserNameLabel.Text = userName;
                LoginLayout.IsVisible = false;
                ChatLayout.IsVisible = true;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка подключения", ex.Message, "OK");
            }
        }

        private async void DisconnectButton_Clicked(object? sender, EventArgs e)
        {
            _chatClient.Dispose();

            Players.Clear();
            UserNameLabel.Text = string.Empty;
            UserNameEntry.Text = string.Empty;

            ChatLayout.IsVisible = false;
            LoginLayout.IsVisible = true;
        }


        private async void GameGraphicsView_StartInteraction(object? sender, TouchEventArgs e)
        {
            if (e.Touches.Length == 0)
            {
                return;
            }

            PointF touch = e.Touches[0];

            if (GameGraphicsView.Width <= 0 || GameGraphicsView.Height <= 0)
            {
                return;
            }

            float x = (float)(touch.X / GameGraphicsView.Width);
            float y = (float)(touch.Y / GameGraphicsView.Height);

            if (x < 0 || x > 1 || y < 0 || y > 1)
            {
                return;
            }

            try
            {
                await _chatClient.SendPointAsync(x, y);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Соединение с сервером потеряно: {ex.Message}", "OK");
                DisconnectButton_Clicked(null, EventArgs.Empty);
            }



        }
       
    
        private void OnMessageReceived(string json)
        {
            GameMessage? message;

            try
            {
                message = JsonSerializer.Deserialize<GameMessage>(json);
            }
            catch (JsonException)
            {
                return; 
            }

            if (message?.Type == "Players")
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Players.Clear();

                    foreach (Player player in message.Players ?? [])
                    {
                        Players.Add(player);
                    }
                });
            }
            if (message?.Type == "PointAdded")
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    _gameField.Points.Add(new GamePoint
                    {
                        X = message.X,
                        Y = message.Y,
                        PlayerId = message.PlayerId!,

                        Color = message.Color ?? string.Empty


                    });


                    GameGraphicsView.Invalidate();
                });
            }
            if (message?.Type == "GameState")
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Players.Clear();
                    foreach (Player player in message.Players ?? [])
                    {
                        Players.Add(player);
                    }

                    _gameField.Points.Clear();
                    foreach (GamePoint point in message.Points ?? [])
                    {
                        _gameField.Points.Add(point);
                    }

                    GameGraphicsView.Invalidate();
                });

            }

            if (message?.Type == "Error")
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("Ошибка", message.Error ?? "Подключение отклонено.", "OK");

                    
                    DisconnectButton_Clicked(null, EventArgs.Empty);
                });
            }

        }
    }
}
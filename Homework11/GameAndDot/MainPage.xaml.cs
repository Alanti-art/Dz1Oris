using System.Collections.ObjectModel;
using DotAndGame.Services;

namespace GameAndDot
{
    public partial class MainPage : ContentPage
    {
        private readonly TcpChatClient _chatClient = new();
        private readonly ObservableCollection<string> _messages = new();

        public MainPage()
        {
            InitializeComponent();

            MessagesCollectionView.ItemsSource = _messages;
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

        private async void SendButton_Clicked(object? sender, EventArgs e)
        {
            string message = MessageEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            try
            {
                await _chatClient.SendMessageAsync(message);

                _messages.Add($"Вы: {message}");
                MessageEntry.Text = string.Empty;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка отправки", ex.Message, "OK");
            }
        }

        private async void DisconnectButton_Clicked(object? sender, EventArgs e)
        {
            string userName = UserNameEntry.Text?.Trim() ?? string.Empty;
            _chatClient.Dispose();

          
            _messages.Clear();
            MessageEntry.Text = string.Empty;
            UserNameLabel.Text = string.Empty;
            UserNameEntry.Text = string.Empty;

            
            ChatLayout.IsVisible = false;
            LoginLayout.IsVisible = true;
        }
        

        private void OnMessageReceived(string message)
        {
            MainThread.BeginInvokeOnMainThread(() => _messages.Add(message));
        }
    }
}

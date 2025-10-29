using System;
using System.ComponentModel;
using System.Threading.Tasks;
using ChatBy.Models;
using ChatBy.ViewModels;
using Microsoft.Maui.ApplicationModel;

namespace ChatBy
{
    public partial class ChatPage : ContentPage
    {
        private readonly API _api = new();
        private readonly ChatPageViewModel _viewModel;
        private bool _hasShownSettingsReminder;

        public ChatPage()
        {
            InitializeComponent();
            _viewModel = new ChatPageViewModel();
            BindingContext = _viewModel;
            CheckApiSettings();
        }

        private void CheckApiSettings()
        {
            API.BaseUrl = Preferences.Get("BaseUrl", "");
            API.ApiKey = Preferences.Get("ApiKey", "");
            API.Model = Preferences.Get("Model", "");

            bool hasMissingSettings = string.IsNullOrEmpty(API.BaseUrl) || string.IsNullOrEmpty(API.ApiKey) || string.IsNullOrEmpty(API.Model);
            if (hasMissingSettings && !_hasShownSettingsReminder)
            {
                AddMessage("⚠️ 请前往设置页面配置 API 信息", false);
                _hasShownSettingsReminder = true;
            }

            if (!hasMissingSettings)
            {
                _hasShownSettingsReminder = false;
            }
        }

        private async void OnSendClicked(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private async void OnMessageCompleted(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private async Task SendMessageAsync()
        {
            if (_viewModel.IsBusy)
                return;

            string? message = MessageEntry.Text?.Trim();
            if (string.IsNullOrEmpty(message))
                return;

            string userMessage = message;
            MessageEntry.Text = string.Empty;

            AddMessage(userMessage, true);
            await ScrollToBottom();

            _viewModel.IsBusy = true;
            MessageEntry.IsEnabled = false;
            SendButton.IsEnabled = false;

            try
            {
                string response = await _api.SendMessageAsync(userMessage);
                if (string.IsNullOrWhiteSpace(response))
                {
                    response = "抱歉，暂时没有收到回复，请稍后再试。";
                }

                AddMessage(response, false);
                await ScrollToBottom();
            }
            finally
            {
                _viewModel.IsBusy = false;
                MessageEntry.IsEnabled = true;
                SendButton.IsEnabled = true;
            }
        }

        private void AddMessage(string message, bool isUser)
        {
            var chatMessage = new ChatMessage
            {
                Text = (message ?? string.Empty).Trim(),
                IsUser = isUser,
                Timestamp = DateTime.Now
            };

            _viewModel.Messages.Add(chatMessage);
        }

        private async Task ScrollToBottom()
        {
            if (_viewModel.Messages.Count == 0)
            {
                return;
            }

            var lastMessage = _viewModel.Messages[^1];
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                ChatCollectionView.ScrollTo(lastMessage, position: ScrollToPosition.End, animate: true);
            });
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CheckApiSettings();
        }


    }
}
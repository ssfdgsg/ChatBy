using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.Maui.Graphics;

namespace ChatBy
{
    public partial class SettingsPage : ContentPage, INotifyPropertyChanged
    {
        private string _baseUrl = string.Empty;
        private string _apiKey = string.Empty;
        private string _model = string.Empty;

        public string BaseUrl
        {
            get => _baseUrl;
            set
            {
                if (_baseUrl != value)
                {
                    _baseUrl = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ApiKey
        {
            get => _apiKey;
            set
            {
                if (_apiKey != value)
                {
                    _apiKey = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Model
        {
            get => _model;
            set
            {
                if (_model != value)
                {
                    _model = value;
                    OnPropertyChanged();
                }
            }
        }

        public SettingsPage()
        {
            InitializeComponent();
            LoadSettings();
            BindingContext = this;
        }

        private void LoadSettings()
        {
            BaseUrl = Preferences.Get("BaseUrl", API.BaseUrl ?? string.Empty);
            ApiKey = Preferences.Get("ApiKey", API.ApiKey ?? string.Empty);
            Model = Preferences.Get("Model", API.Model ?? string.Empty);

            BaseUrlEntry.Text = BaseUrl;
            ApiKeyEntry.Text = ApiKey;
            ModelEntry.Text = Model;
        }

        private void OnSaveClicked(object sender, EventArgs e)
        {
            BaseUrl = BaseUrlEntry.Text?.Trim() ?? string.Empty;
            ApiKey = ApiKeyEntry.Text?.Trim() ?? string.Empty;
            Model = ModelEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(BaseUrl) || string.IsNullOrWhiteSpace(ApiKey) || string.IsNullOrWhiteSpace(Model))
            {
                ShowStatus("⚠️ 请填写所有必填字段", StatusType.Warning);
                return;
            }

            API.BaseUrl = BaseUrl;
            API.ApiKey = ApiKey;
            API.Model = Model;

            Preferences.Set("BaseUrl", BaseUrl);
            Preferences.Set("ApiKey", ApiKey);
            Preferences.Set("Model", Model);

            ShowStatus("✅ 设置已成功保存！", StatusType.Success);
        }

        private async void OnTestConnectionClicked(object sender, EventArgs e)
        {
            string testBaseUrl = BaseUrlEntry.Text?.Trim() ?? string.Empty;
            string testApiKey = ApiKeyEntry.Text?.Trim() ?? string.Empty;
            string testModel = ModelEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(testBaseUrl) || string.IsNullOrWhiteSpace(testApiKey) || string.IsNullOrWhiteSpace(testModel))
            {
                ShowStatus("⚠️ 请先填写所有配置信息", StatusType.Warning);
                return;
            }

            ShowStatus("🔄 正在测试连接...", StatusType.Info);
            await Task.Delay(100);

            try
            {
                API api = new API();
                string result = api.getRespone(testBaseUrl, testApiKey, testModel);

                if (result.Contains("Error:", StringComparison.OrdinalIgnoreCase))
                {
                    ShowStatus($"❌ 连接失败：{result}", StatusType.Error);
                }
                else
                {
                    ShowStatus("✅ 连接测试成功！", StatusType.Success);
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ 测试失败：{ex.Message}", StatusType.Error);
            }
        }

        private void ShowStatus(string message, StatusType type)
        {
            StatusLabel.Text = message;
            StatusContainer.IsVisible = true;

            switch (type)
            {
                case StatusType.Success:
                    StatusContainer.BackgroundColor = Color.FromArgb("#D1FAE5");
                    StatusLabel.TextColor = Color.FromArgb("#065F46");
                    break;
                case StatusType.Error:
                    StatusContainer.BackgroundColor = Color.FromArgb("#FEE2E2");
                    StatusLabel.TextColor = Color.FromArgb("#991B1B");
                    break;
                case StatusType.Warning:
                    StatusContainer.BackgroundColor = Color.FromArgb("#FEF3C7");
                    StatusLabel.TextColor = Color.FromArgb("#92400E");
                    break;
                case StatusType.Info:
                    StatusContainer.BackgroundColor = Color.FromArgb("#DBEAFE");
                    StatusLabel.TextColor = Color.FromArgb("#1E3A8A");
                    break;
            }
        }

        private enum StatusType
        {
            Success,
            Error,
            Warning,
            Info
        }
    }
}
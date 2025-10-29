using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ChatBy.Models
{
    public class ChatMessage : INotifyPropertyChanged
    {
        private string _text = string.Empty;
        private bool _isUser;
        private DateTime _timestamp;

        public string Text
        {
            get => _text;
            set
            {
                _text = value;
                OnPropertyChanged();
            }
        }

        public bool IsUser
        {
            get => _isUser;
            set
            {
                _isUser = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BubbleColor));
                OnPropertyChanged(nameof(TextColor));
                OnPropertyChanged(nameof(SubtitleColor));
                OnPropertyChanged(nameof(BubbleAlignment));
                OnPropertyChanged(nameof(MetadataAlignment));
                OnPropertyChanged(nameof(BubbleMargin));
                OnPropertyChanged(nameof(SenderName));
            }
        }

        public DateTime Timestamp
        {
            get => _timestamp;
            set
            {
                _timestamp = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TimeText));
            }
        }

        public string SenderName => IsUser ? "你" : "AI 助手";

        public string TimeText => Timestamp.ToString("HH:mm");

        public Color BubbleColor => IsUser
            ? Color.FromArgb("#4F46E5")
            : Color.FromArgb("#FFFFFF");

        public Color TextColor => IsUser
            ? Color.FromArgb("#FFFFFF")
            : Color.FromArgb("#1F2937");

        public Color SubtitleColor => IsUser
            ? Color.FromArgb("#C7D2FE")
            : Color.FromArgb("#94A3B8");

        public LayoutOptions BubbleAlignment => IsUser
            ? LayoutOptions.End
            : LayoutOptions.Start;

        public LayoutOptions MetadataAlignment => IsUser
            ? LayoutOptions.End
            : LayoutOptions.Start;

        public Thickness BubbleMargin => IsUser
            ? new Thickness(60, 0, 0, 0)
            : new Thickness(0, 0, 60, 0);

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

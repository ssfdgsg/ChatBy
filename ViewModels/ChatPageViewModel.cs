using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ChatBy.Models;

namespace ChatBy.ViewModels
{
    public class ChatPageViewModel : INotifyPropertyChanged
    {
        private bool _isBusy;

        public ChatPageViewModel()
        {
            Messages = new ObservableCollection<ChatMessage>();
        }

        public ObservableCollection<ChatMessage> Messages { get; }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

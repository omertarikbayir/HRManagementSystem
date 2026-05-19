using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HR.WPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _welcomeMessage = "İK Sistemine Hoşgeldiniz / Welcome to HR System";
        public string WelcomeMessage
        {
            get => _welcomeMessage;
            set { _welcomeMessage = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
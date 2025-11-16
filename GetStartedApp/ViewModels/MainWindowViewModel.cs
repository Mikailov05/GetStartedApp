using ReactiveUI;

namespace GetStartedApp.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _greeting = "Welcome to Avalonia!";

        public string Greeting
        {
            get => _greeting;
            set => this.RaiseAndSetIfChanged(ref _greeting, value);
        }
    }
}

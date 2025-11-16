using Avalonia.Controls;
using Avalonia.Interactivity;

namespace GetStartedApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_OnClick(object? sender, RoutedEventArgs e)
        {
            if (double.TryParse(CelsiusBox.Text, out double c))
            {
                double f = c * 9.0 / 5.0 + 32;
                FahrenheitBox.Text = f.ToString("F1");
            }
            else
            {
                CelsiusBox.Text = "0";
                FahrenheitBox.Text = "0";
            }
        }
    }
}

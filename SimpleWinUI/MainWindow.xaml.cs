using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SimpleWinUI
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
            this.Title = "Simple WinUI 3 App";
            this.Activated += MainWindow_Activated;
        }

        private async void MainWindow_Activated(object sender, WindowActivatedEventArgs args)
        {
            this.Activated -= MainWindow_Activated; // Run once
            
            bool updateStarted = await UpdateManager.CheckForUpdatesAsync(
                msg => { UpdateStatusText.Text = msg; }
            );

            if (!updateStarted && UpdateStatusText.Text == "Checking for updates...")
            {
                UpdateStatusText.Text = "You are on the latest version.";
            }
        }

        private void myButton_Click(object sender, RoutedEventArgs e)
        {
            myButton.Content = "Clicked!";
        }
    }
}

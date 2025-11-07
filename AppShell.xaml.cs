namespace lab8
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }

        private async void OnAboutClicked(object sender, EventArgs e)
        {
            await Shell.Current.DisplayAlert("Про застосунок", "Це демонстраційний MAUI-застосунок із меню Flyout.", "OK");
        }

        private void OnExitClicked(object sender, EventArgs e)
        {
            Application.Current.Quit();
        }
    }
}

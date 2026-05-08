namespace MauiApp2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }

        private async void MenuItem_Clicked(object sender, EventArgs e)
        {
            await Browser.Default.OpenAsync("https://csharp.webdelphi.ru");
        }
    }
}

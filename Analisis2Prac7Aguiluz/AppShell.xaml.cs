namespace Analisis2Prac7Aguiluz
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(TareasPage), typeof(TareasPage));
        }
    }
}

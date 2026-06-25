namespace Analisis2Prac7Aguiluz
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        
        private async void OnIrATareasClicked(object sender, EventArgs e)
        {
            // Navegación animada hacia la página de tareas
            await Shell.Current.GoToAsync(nameof(TareasPage));
        }
    }
}

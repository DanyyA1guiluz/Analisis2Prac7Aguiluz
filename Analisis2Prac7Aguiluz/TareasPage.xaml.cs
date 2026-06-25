using System;

namespace Analisis2Prac7Aguiluz;

public partial class TareasPage : ContentPage
{
	public TareasPage()
	{
		InitializeComponent();
	}

	private async void OnVolverClicked(object sender, EventArgs e)
	{
        // Navegar al inicio (MainPage) usando la ruta de Shell
        await Shell.Current.GoToAsync("///MainPage");
    }
}

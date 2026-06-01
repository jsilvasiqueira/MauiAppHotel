namespace MauiAppHotel;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnContratarClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ContratacaoHospedagem");
    }
    private async void OnEventosClicado(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.CadastroEvento());
    }
}
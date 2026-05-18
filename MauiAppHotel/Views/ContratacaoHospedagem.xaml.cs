namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    public ContratacaoHospedagem()
    {
        InitializeComponent();

        pck_quartos.Items.Add("Standard (1 cama casal)");
        pck_quartos.Items.Add("Luxo (2 camas solteiro)");
        pck_quartos.Items.Add("Master Suite (cama king)");
        pck_quartos.Items.Add("Família (2 quartos)");
    }

    private async void OnSobreClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Sobre");
    }
}
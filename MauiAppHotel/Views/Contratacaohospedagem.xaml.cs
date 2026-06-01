using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    public ContratacaoHospedagem()
    {
        InitializeComponent();

        // Preencher o Picker
        pck_quarto.ItemsSource = App.lista_quartos;
        pck_quarto.ItemDisplayBinding = new Binding("Descricao");

        // Configurar datas - CORRIGIDO
        dtpck_checkin.MinimumDate = DateTime.Now;
        dtpck_checkin.MaximumDate = DateTime.Now.AddMonths(1);  // ✅ AddMonths em vez de new DateTime

        dtpck_checkout.MinimumDate = dtpck_checkin.Date?.AddDays(1) ?? DateTime.Now.AddDays(1);
        dtpck_checkout.MaximumDate = dtpck_checkin.Date?.AddMonths(2) ?? DateTime.Now.AddMonths(2);
    }

    private void dtpck_checkin_DateSelected(object? sender, DateChangedEventArgs e)
    {
        dtpck_checkout.MinimumDate = e.NewDate?.AddDays(1) ?? DateTime.Now.AddDays(1);
        dtpck_checkout.MaximumDate = e.NewDate?.AddMonths(2) ?? DateTime.Now.AddMonths(2);
    }

    private async void Button_Clicked(object? sender, EventArgs e)
    {
        try
        {
            Hospedagem h = new()
            {
                QntAdultos = Convert.ToInt32(stp_adultos.Value),
                QntCriancas = Convert.ToInt32(stp_criancas.Value),
                QuartoSelecionado = (Quarto) pck_quarto.SelectedItem,
                DataCheckIn = Convert.ToDateTime(dtpck_checkin.Date),
                DataCheckOut = Convert.ToDateTime(dtpck_checkout.Date)
            };

            await Navigation.PushAsync(new HospedagemContratada()
            {
                BindingContext = h
            });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    private async void OnSobreClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }
}
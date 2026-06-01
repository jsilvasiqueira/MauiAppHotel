using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class CadastroEvento : ContentPage
{
    private Evento _evento;

    public CadastroEvento()
    {
        InitializeComponent();
        _evento = new Evento();
        BindingContext = _evento;
    }

    private async void OnCadastrarClicado(object sender, EventArgs e)
    {
       
        _evento.NomeEvento = entNome.Text ?? string.Empty;
        _evento.DataInicio = (DateTime)dpInicio.Date;
        _evento.DataTermino = (DateTime)dpTermino.Date;
        _evento.Local = entLocal.Text ?? string.Empty;

        if (int.TryParse(entParticipantes.Text, out int part))
            _evento.NumParticipantes = part;

        if (decimal.TryParse(entCusto.Text, out decimal custo))
            _evento.CustoPorParticipante = custo;

       
        if (!_evento.IsValido(out string msg))
        {
            await DisplayAlertAsync("Atenção", msg, "OK");
            return;
        }

        // Navega para o resumo passando o evento
        await Navigation.PushAsync(new ResumoEvento(_evento));
    }

    private void OnLimparClicado(object sender, EventArgs e)
    {
        _evento = new Evento();
        BindingContext = _evento;

        entNome.Text = string.Empty;
        entParticipantes.Text = string.Empty;
        entLocal.Text = string.Empty;
        entCusto.Text = string.Empty;
        dpInicio.Date = DateTime.Today;
        dpTermino.Date = DateTime.Today.AddDays(1);
    }
}
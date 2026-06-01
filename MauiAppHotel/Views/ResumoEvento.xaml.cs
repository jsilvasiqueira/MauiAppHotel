using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ResumoEvento : ContentPage
{
    public ResumoEvento(Evento evento)
    {
        InitializeComponent();
        PreencherResumo(evento);
    }

    private void PreencherResumo(Evento ev)
    {
        // Informações gerais
        lblNome.Text = ev.NomeEvento;
        lblLocal.Text = ev.Local;

        // Datas
        lblDataInicio.Text = ev.DataInicio.ToString("dd/MM/yyyy");
        lblDataTermino.Text = ev.DataTermino.ToString("dd/MM/yyyy");

        // Duração 
        string duracao = ev.DuracaoEmDias switch
        {
            0 => "Mesmo dia",
            1 => "1 dia",
            _ => $"{ev.DuracaoEmDias} dias"
        };
        lblDuracao.Text = duracao;

        // Financeiro
        lblParticipantes.Text = ev.NumParticipantes.ToString();
        lblCustoPorPessoa.Text = ev.CustoPorParticipante.ToString("C2",
                                     new System.Globalization.CultureInfo("pt-BR"));
        lblCustoTotal.Text = ev.CustoTotal.ToString("C2",
                                     new System.Globalization.CultureInfo("pt-BR"));
    }

    private async void OnNovoEventoClicado(object sender, EventArgs e)
    {
        // Volta para a tela de cadastro 
        await Navigation.PopAsync();
    }

    private async void OnVoltarClicado(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
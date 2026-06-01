namespace MauiAppHotel;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("cadastroevento", typeof(Views.CadastroEvento));
        Routing.RegisterRoute("resumoevento", typeof(Views.ResumoEvento));
    }
}
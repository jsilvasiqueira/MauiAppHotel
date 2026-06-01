namespace MauiAppHotel.Models;

public class Evento
{
    // ── Propriedades básicas ──────────────────────────────────
    public string NomeEvento { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; } = DateTime.Today;
    public DateTime DataTermino { get; set; } = DateTime.Today.AddDays(1);
    public int NumParticipantes { get; set; }
    public string Local { get; set; } = string.Empty;
    public decimal CustoPorParticipante { get; set; }

    // ── Propriedades calculadas ───────────────────────────────

    /// <summary>Duração usando TimeSpan</summary>
    public TimeSpan Duracao => DataTermino - DataInicio;

    /// <summary>Dias de duração formatado</summary>
    public int DuracaoEmDias => Duracao.Days;

    /// <summary>Custo total = participantes × custo por participante</summary>
    public decimal CustoTotal => NumParticipantes * CustoPorParticipante;

    /// <summary>Validação básica antes de salvar</summary>
    public bool IsValido(out string mensagem)
    {
        if (string.IsNullOrWhiteSpace(NomeEvento))
        { mensagem = "Informe o nome do evento."; return false; }

        if (DataTermino < DataInicio)
        { mensagem = "A data de término não pode ser anterior à data de início."; return false; }

        if (NumParticipantes <= 0)
        { mensagem = "O número de participantes deve ser maior que zero."; return false; }

        if (string.IsNullOrWhiteSpace(Local))
        { mensagem = "Informe o local do evento."; return false; }

        if (CustoPorParticipante < 0)
        { mensagem = "O custo por participante não pode ser negativo."; return false; }

        mensagem = string.Empty;
        return true;
    }
}
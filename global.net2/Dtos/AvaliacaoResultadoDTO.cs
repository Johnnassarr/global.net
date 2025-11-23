namespace GlobalNet2.DTOs;

public class AvaliacaoResultadoDTO
{
    public string Mensagem { get; set; } = string.Empty;
    public int NotaRecebida { get; set; }
    public int EstrelasGanhas { get; set; }
    public int TotalEstrelasAtual { get; set; }
    public string Habito { get; set; } = string.Empty;
}

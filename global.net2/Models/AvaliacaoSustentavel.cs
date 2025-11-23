namespace GlobalNet2.Models;

public class AvaliacaoSustentavel
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int Nota { get; set; }
    public string TipoHabito { get; set; } = string.Empty;
    public DateTime DataRegistro { get; set; }
}

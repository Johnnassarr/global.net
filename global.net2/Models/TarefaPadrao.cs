namespace GlobalNet2.Models
{
    public class TarefaPadrao
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Pontos { get; set; }
        public decimal ImpactoKwh { get; set; }
        public decimal ImpactoCo2 { get; set; }
        public decimal ImpactoReciclagem { get; set; }
    }
}

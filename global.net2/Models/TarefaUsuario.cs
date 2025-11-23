namespace GlobalNet2.Models
{
    public class TarefaUsuario
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public int IdTarefaPadrao { get; set; }
        public DateTime DataGeracao { get; set; }
        public string Status { get; set; }
    }
}

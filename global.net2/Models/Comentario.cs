namespace GlobalNet2.Models
{
    public class Comentario
    {
        public int Id { get; set; }
        public int IdPost { get; set; }
        public int IdUsuario { get; set; }
        public string Texto { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}

namespace GlobalNet2.Models
{
    public class Post
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public string Conteudo { get; set; }
        public DateTime DataCriacao { get; set; }
        public int Curtidas { get; set; }
    }
}

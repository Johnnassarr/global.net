using GlobalNet2.DTOs;
using GlobalNet2.Models;
using GlobalNet2.Repositories;

namespace GlobalNet2.Services
{
    public class PostService
    {
        private readonly PostRepository _repository;

        public PostService(PostRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> Criar(CriarPostDTO dto)
        {
            var post = new Post
            {
                IdUsuario = dto.IdUsuario,
                Conteudo = dto.Conteudo
            };

            return await _repository.CriarPost(post);
        }

        public async Task<IEnumerable<Post>> ListarFeed()
        {
            return await _repository.ListarFeed();
        }
    }
}

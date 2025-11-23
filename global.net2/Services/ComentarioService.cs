using GlobalNet2.DTOs;
using GlobalNet2.Models;
using GlobalNet2.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GlobalNet2.Services
{
    public class ComentarioService
    {
        private readonly ComentarioRepository _repository;

        public ComentarioService(ComentarioRepository repository)
        {
            _repository = repository;
        }

        // Criar comentário
        public async Task<int> CriarComentario(int idPost, CriarComentarioDTO dto)
        {
            var comentario = new Comentario
            {
                IdPost = idPost,
                IdUsuario = dto.IdUsuario,
                Texto = dto.Texto
            };

            return await _repository.CriarComentario(comentario);
        }

        // Listar comentários por post
        public async Task<IEnumerable<Comentario>> Listar(int idPost)
        {
            return await _repository.ListarPorPost(idPost);
        }
    }
}

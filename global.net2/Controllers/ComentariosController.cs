using GlobalNet2.DTOs;
using GlobalNet2.Services;
using GlobalNet2.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GlobalNet2.Controllers
{
    [ApiController]
    [ApiKeyAuth]
    [Route("api/posts/{idPost}/comentarios")]
    public class ComentariosController : ControllerBase
    {
        private readonly ComentarioService _service;

        public ComentariosController(ComentarioService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CriarComentario(int idPost, [FromBody] CriarComentarioDTO dto)
        {
            var id = await _service.CriarComentario(idPost, dto);
            return Ok(new { mensagem = "Comentário criado!", id });
        }

        [HttpGet]
        public async Task<IActionResult> Listar(int idPost)
        {
            var comentarios = await _service.Listar(idPost);
            return Ok(comentarios);
        }
    }
}

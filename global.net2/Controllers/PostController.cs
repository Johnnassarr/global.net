using GlobalNet2.DTOs;
using GlobalNet2.Models;
using GlobalNet2.Services;
using GlobalNet2.Utils;
using Microsoft.AspNetCore.Mvc;

namespace GlobalNet2.Controllers
{
    [ApiController]
    [ApiKeyAuth]
    [Route("api/posts")]
    public class PostController : ControllerBase
    {
        private readonly PostService _service;

        public PostController(PostService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarPostDTO dto)
        {
            var id = await _service.Criar(dto);
            return Ok(new { mensagem = "Post criado!", id });
        }

        [HttpGet("feed")]
        public async Task<IActionResult> Feed()
        {
            var feed = await _service.ListarFeed();
            return Ok(feed);
        }
    }
}

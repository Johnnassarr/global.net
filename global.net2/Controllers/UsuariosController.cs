using GlobalNet2.DTOs;
using GlobalNet2.Services;
using GlobalNet2.Utils;
using Microsoft.AspNetCore.Mvc;

namespace GlobalNet2.Controllers
{
    [ApiController]
    [ApiKeyAuth]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioService _service;

        public UsuariosController(UsuarioService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarUsuarioDTO dto)
        {
            var id = await _service.CriarAsync(dto);
            return Ok(new { mensagem = "Usuario cadastrado com sucesso!", id });
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var usuarios = await _service.ListarAsync();
            return Ok(usuarios);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var deletado = await _service.DeletarAsync(id);
            if (!deletado)
                return NotFound(new { mensagem = $"Usuario {id} nao encontrado." });

            return Ok(new { mensagem = "Usuario removido com sucesso." });
        }
    }
}

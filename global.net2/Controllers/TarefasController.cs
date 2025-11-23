using GlobalNet2.Services;
using GlobalNet2.Utils;
using Microsoft.AspNetCore.Mvc;

namespace GlobalNet2.Controllers
{
    [ApiController]
    [ApiKeyAuth]
    [Route("api/tarefas")]
    public class TarefasController : ControllerBase
    {
        private readonly TarefasService _service;

        public TarefasController(TarefasService service)
        {
            _service = service;
        }

        [HttpGet("diarias/{idUsuario}")]
        public async Task<IActionResult> GetDiarias(int idUsuario)
        {
            var res = await _service.GerarTarefasDiarias(idUsuario);
            return Ok(res);
        }

        [HttpPost("concluir/{idTarefaUsuario}")]
        public async Task<IActionResult> Concluir(int idTarefaUsuario)
        {
            var msg = await _service.ConcluirTarefa(idTarefaUsuario);
            return Ok(new { mensagem = msg });
        }
    }
}

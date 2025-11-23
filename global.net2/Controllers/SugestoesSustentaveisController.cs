using GlobalNet2.Services;
using Microsoft.AspNetCore.Mvc;

namespace GlobalNet2.Controllers;

[ApiController]
[Route("api/tarefas-sustentaveis")]
public class SugestoesSustentaveisController : ControllerBase
{
    private readonly SugestoesSustentaveisService _service;

    public SugestoesSustentaveisController(SugestoesSustentaveisService service)
    {
        _service = service;
    }

    [HttpGet("sugestao")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public IActionResult ObterSugestao()
    {
        var sugestao = _service.GerarSugestao();
        return Ok(new
        {
            mensagem = sugestao.Mensagem,
            tarefa = sugestao.Tarefa,
            incentivo = sugestao.Incentivo
        });
    }
}

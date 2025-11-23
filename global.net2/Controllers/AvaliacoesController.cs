using GlobalNet2.DTOs;
using GlobalNet2.Services;
using GlobalNet2.Utils;
using Microsoft.AspNetCore.Mvc;

namespace GlobalNet2.Controllers;

[ApiController]
[ApiKeyAuth]
[Route("api/avaliacoes")]
public class AvaliacoesController : ControllerBase
{
    private readonly AvaliacaoSustentavelService _service;

    public AvaliacoesController(AvaliacaoSustentavelService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Avaliar([FromBody] AvaliarHabitoDTO dto)
    {
        try
        {
            var resultado = await _service.AvaliarHabitoAsync(dto);
            return Ok(resultado);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }
}

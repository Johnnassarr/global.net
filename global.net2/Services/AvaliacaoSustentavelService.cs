using GlobalNet2.DTOs;
using GlobalNet2.Models;
using GlobalNet2.Repositories;

namespace GlobalNet2.Services;

public class AvaliacaoSustentavelService
{
    private static readonly Dictionary<int, string> Mensagens = new()
    {
        { 1, "Você pode melhorar! Cada esforço importa." },
        { 2, "Bom começo! Continue evoluindo." },
        { 3, "Muito bem! Continue praticando esse hábito." },
        { 4, "Excelente! Você está contribuindo bastante!" },
        { 5, "Incrível! Seu esforço está fazendo diferença no planeta!" }
    };

    private readonly AvaliacaoSustentavelRepository _repository;

    public AvaliacaoSustentavelService(AvaliacaoSustentavelRepository repository)
    {
        _repository = repository;
    }

    public async Task<AvaliacaoResultadoDTO> AvaliarHabitoAsync(AvaliarHabitoDTO dto)
    {
        if (dto.Nota < 1 || dto.Nota > 5)
        {
            throw new ArgumentOutOfRangeException(nameof(dto.Nota), "A nota deve estar entre 1 e 5.");
        }

        if (string.IsNullOrWhiteSpace(dto.TipoHabito))
        {
            throw new ArgumentException("O tipo de hábito é obrigatório.", nameof(dto.TipoHabito));
        }

        var avaliacao = new AvaliacaoSustentavel
        {
            UserId = dto.UserId,
            Nota = dto.Nota,
            TipoHabito = dto.TipoHabito
        };

        await _repository.RegistrarAvaliacaoAsync(avaliacao);
        var totalEstrelas = await _repository.SomarEstrelasAsync(dto.UserId, dto.Nota);

        return new AvaliacaoResultadoDTO
        {
            Mensagem = Mensagens[dto.Nota],
            NotaRecebida = dto.Nota,
            EstrelasGanhas = dto.Nota,
            TotalEstrelasAtual = totalEstrelas,
            Habito = dto.TipoHabito
        };
    }
}

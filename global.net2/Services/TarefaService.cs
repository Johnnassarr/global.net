using GlobalNet2.Models;
using GlobalNet2.Repositories;

namespace GlobalNet2.Services
{
    public class TarefasService
    {
        private readonly TarefasRepository _repo;

        public TarefasService(TarefasRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<TarefaUsuario>> GerarTarefasDiarias(int idUsuario)
        {
            var hoje = await _repo.BuscarTarefasDoDia(idUsuario);
            if (hoje.Any())
                return hoje;

            var padroes = await _repo.BuscarTarefasPadrao();
            // pegar até 3 (ou menos se tiver menos)
            foreach (var p in padroes.Take(3))
            {
                await _repo.CriarTarefaUsuario(idUsuario, p.Id);
            }

            return await _repo.BuscarTarefasDoDia(idUsuario);
        }

        public async Task<string> ConcluirTarefa(int idTarefaUsuario)
        {
            var tarefaUsuario = await _repo.BuscarTarefaUsuarioPorId(idTarefaUsuario);
            if (tarefaUsuario == null)
                return "Tarefa não encontrada";

            var padrao = await _repo.BuscarTarefaPadraoPorId(tarefaUsuario.IdTarefaPadrao);
            if (padrao == null)
                return "Tarefa padrão não encontrada";

            await _repo.ConcluirTarefaUsuario(idTarefaUsuario);

            // atualizar impacto
            await _repo.AtualizarImpactoUsuario(
                tarefaUsuario.IdUsuario,
                padrao.ImpactoKwh,
                padrao.ImpactoCo2,
                padrao.ImpactoReciclagem
            );

            return $"Tarefa {idTarefaUsuario} concluída. Impacto aplicado.";
        }
    }
}

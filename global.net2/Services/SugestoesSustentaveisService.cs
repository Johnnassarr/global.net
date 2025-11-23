using GlobalNet2.DTOs;

namespace GlobalNet2.Services;

public class SugestoesSustentaveisService
{
    private static readonly string[] Tarefas =
    [
        "Desligar as luzes ao sair de um ambiente",
        "Reduzir o tempo de banho em 1 minuto",
        "Reutilizar a água da chuva para regar plantas",
        "Separar papel, plástico e vidro para reciclagem",
        "Evitar plásticos descartáveis durante o dia",
        "Usar garrafa reutilizável em vez de copos descartáveis",
        "Desligar aparelhos da tomada quando não estiver usando",
        "Usar sacolas retornáveis durante as compras",
        "Planejar refeições para evitar desperdício de alimentos",
        "Optar por meios de transporte sustentáveis (caminhar, pedalar ou transporte público)"
    ];

    private static readonly string[] MensagensMotivacionais =
    [
        "Pequenas atitudes transformam o mundo!",
        "Sua ação sustentável inspira outras pessoas.",
        "Hoje é um ótimo dia para cuidar do planeta.",
        "Cada gesto conta. Vamos juntos!",
        "Você faz parte da mudança que quer ver no mundo."
    ];

    private static readonly string[] Incentivos =
    [
        "Complete esta tarefa e celebre a sua contribuição verde!",
        "Compartilhe esse hábito com alguém e multiplique o impacto.",
        "Volte amanhã para receber uma nova sugestão sustentável.",
        "Mantenha o ritmo: uma rotina sustentável começa com um passo.",
        "Continue firme, o planeta agradece cada atitude."
    ];

    public SugestaoTarefaSustentavelDTO GerarSugestao()
    {
        var tarefa = ObterAleatorio(Tarefas);
        return new SugestaoTarefaSustentavelDTO
        {
            Mensagem = ObterAleatorio(MensagensMotivacionais),
            Tarefa = tarefa,
            Incentivo = ObterAleatorio(Incentivos)
        };
    }

    private static string ObterAleatorio(string[] entradas) =>
        entradas.Length == 0
            ? string.Empty
            : entradas[Random.Shared.Next(0, entradas.Length)];
}

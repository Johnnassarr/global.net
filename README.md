# GlobalNet 2 API

 Pro eu to com problema pra subir o codigo sem as pastas para o git quando eu do cd ele não vai e nem mostar nada foi o unico jeito que subio o codgo foi mal

GlobalNet 2 e a API que alimenta a nossa rede social de sustentabilidade: combinamos missoes diarias, feed colaborativo e avaliacoes gamificadas para incentivar habitos que geram impacto real no planeta. Este repositorio concentra todo o backend em .NET 8, integrado ao Oracle da FIAP via Dapper.

## Nossa solucao

- Rede social verde: usuarios publicam conquistas e aprendizados sustentaveis e enriquecem as discussoes com comentarios moderados por API Key.
- Desafios diarias: o motor de tarefas gera ate 3 missoes por dia com base em `TAREFAS_PADRAO` e controla o status em `TAREFAS_USUARIO`.
- Avaliacoes sustentaveis: cada habito avaliado entrega estrelas, acumula pontos no perfil e retorna mensagens motivacionais.
- Sugestoes instantaneas: quem precisa de inspiracao recebe tarefas aleatorias e incentivos positivos em `/api/tarefas-sustentaveis/sugestao`.
- Camada de seguranca simples e eficaz: toda rota (exceto sugestoes) exige a chave configurada no cabecalho `X-API-Key`.

## Stack e arquitetura

- ASP.NET Core 8 com Controllers + Program.cs minimalista.
- Dapper + Oracle.ManagedDataAccess.Core para lidar com o banco Oracle (connections escopadas por repository).
- Swagger (Swashbuckle) habilitado automaticamente em ambiente Development.
- Padrao Controller -> Service -> Repository -> Oracle, DTOs para trafegar pelas camadas e Utils para cross cutting concerns.

### Camadas principais

- `Controllers`: expoem as rotas REST e tratam validacoes triviais.
- `Services`: concentram regras de negocio (gerar tarefas, validar notas, montar DTO de resposta).
- `Repositories`: executam SQL puro no Oracle com Dapper e comandos nativos.
- `Utils`: filtro e atributo que aplicam autenticacao via API Key.

## Como executar localmente

1. Caso ainda nao tenha o codigo, clone a base principal:

```bash
git clone https://github.com/Johnnassarr/.netglobal.git
cd .netglobal/global.net2
```

2. Restaure dependencias e compile:

```bash
dotnet restore
dotnet build
```

3. Configure suas variaveis antes de subir (veja a secao a seguir).
4. Rode a API:

```bash
dotnet run --project global.net2/global.net2.csproj
# ou para hot reload
dotnet watch run --project global.net2/global.net2.csproj
```

5. Acesse `https://localhost:5001/swagger` (em Development) e envie o cabecalho `X-API-Key` antes de testar as rotas protegidas.

### Configuracao local

Defina a connection string e a API Key em `appsettings.Development.json` ou em variaveis de ambiente:

```json
{
  "ConnectionStrings": {
    "OracleDb": "User Id=rmXXXXXX;Password=senha;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=oracle.fiap.com.br)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=orcl)))"
  },
  "ApiKey": {
    "Key": "coloque-sua-chave-secreta",
    "HeaderName": "X-API-Key"
  }
}
```

Tambem aceitamos variaveis como `ConnectionStrings__OracleDb` e `ApiKey__Key` para rodar em ambientes hospedados.

## Seguranca por API Key

O filtro `ApiKeyAuthFilter` injeta o valor de `ApiKey:HeaderName` (padrao `X-API-Key`) e valida o conteudo recebido. Se a configuracao estiver vazia, a API retorna HTTP 500 para evitar exposicao sem protecao. Adicione o cabecalho em todas as requisicoes:

```
X-API-Key: sua-chave
```

A rota de sugestoes sustentaveis permanece aberta para facilitar o acesso publico.

## Endpoints principais

### Usuarios (`/api/usuarios`)

- `POST /api/usuarios`  
  Corpo:

```json
{
  "nome": "Ana Silva",
  "totalEstrelas": 0
}
```

Resposta: `{ "mensagem":"Usuario cadastrado com sucesso!","id":12 }`.

- `GET /api/usuarios` retorna a lista ordenada por nome.
- `DELETE /api/usuarios/{id}` remove e retorna 404 caso o registro nao exista.

### Posts e comentarios

- `POST /api/posts` cria um novo post para o feed.

```json
{
  "idUsuario": 12,
  "conteudo": "Hoje reduzi o tempo de banho em 2 minutos."
}
```

- `GET /api/posts/feed` lista os posts ordenados por `DATA_CRIACAO`.
- `POST /api/posts/{idPost}/comentarios` adiciona um comentario.
- `GET /api/posts/{idPost}/comentarios` retorna comentarios daquele post.

### Tarefas diarias

- `GET /api/tarefas/diarias/{idUsuario}` gera tarefas se ainda nao houver registros no dia e devolve a lista:

```json
[
  {
    "id": 88,
    "idUsuario": 12,
    "idTarefaPadrao": 1,
    "dataGeracao": "2025-11-23T10:15:00Z",
    "status": "pendente"
  }
]
```

- `POST /api/tarefas/concluir/{idTarefaUsuario}` marca a tarefa como concluida e atualiza os acumulados em `IMPACTO_USUARIO`.

### Avaliacoes sustentaveis

- `POST /api/avaliacoes` recebe `{ "userId": 12, "tipoHabito": "energia", "nota": 4 }`, grava em `AVALIACOES_SUSTENTAVEIS`, soma estrelas no usuario e retorna:

```json
{
  "mensagem": "Excelente! Voce esta contribuindo bastante!",
  "notaRecebida": 4,
  "estrelasGanhas": 4,
  "totalEstrelasAtual": 27,
  "habito": "energia"
}
```

### Sugestoes sustentaveis

- `GET /api/tarefas-sustentaveis/sugestao` (sem API Key) gera mensagens combinando tarefa, incentivo e call-to-action:

```json
{
  "mensagem": "Pequenas atitudes transformam o mundo!",
  "tarefa": "Planejar refeicoes para evitar desperdicio de alimentos",
  "incentivo": "Complete esta tarefa e celebre a sua contribuicao verde!"
}
```

## Banco de dados Oracle

A API espera as seguintes tabelas (todas em maiusculas):

- `USUARIOS`: cadastro e total de estrelas.
- `POSTS` e `COMENTARIOS`: feed social e discussao.
- `TAREFAS_PADRAO`: catalogo mestre com pontos e impacto (Kwh, CO2, Reciclagem).
- `TAREFAS_USUARIO`: atribuicoes diarias.
- `IMPACTO_USUARIO`: acumulado por usuario (atualizado via MERGE).
- `AVALIACOES_SUSTENTAVEIS`: historico de notas e habitos.

Os repositorios encapsulam os SQLs necessarios; ajuste os scripts conforme o schema da sua instancia FIAP.

## Testes manuais recomendados

- Criar um usuario, gerar tarefas, conclui-las e validar no banco se o impacto foi acumulado.
- Percorrer o fluxo de post + comentario para validar o cabecalho `X-API-Key`.
- Avaliar um habito com notas de 1 a 5 para garantir que as mensagens retornam corretamente.
- Usar o endpoint de sugestoes sem chave para validar disponibilidade publica.

## Links uteis

- Repositorio base do projeto: https://github.com/Johnnassarr/.netglobal.git
- Pitch em video (YouTube): https://www.youtube.com/watch?v=xB1Kt7QkG1A

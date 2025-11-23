using Dapper;
using Oracle.ManagedDataAccess.Client;
using GlobalNet2.Models;

namespace GlobalNet2.Repositories
{
    public class TarefasRepository
    {
        private readonly string _conn;

        public TarefasRepository(string connectionString)
        {
            _conn = connectionString;
        }

        private OracleConnection GetConnection() => new OracleConnection(_conn);

        public async Task<IEnumerable<TarefaPadrao>> BuscarTarefasPadrao()
        {
            using var conn = GetConnection();
            const string sql = "SELECT ID, NOME, PONTOS, IMPACTO_KWH AS ImpactoKwh, IMPACTO_CO2 AS ImpactoCo2, IMPACTO_RECICLAGEM AS ImpactoReciclagem FROM TAREFAS_PADRAO";
            return await conn.QueryAsync<TarefaPadrao>(sql);
        }

        public async Task<IEnumerable<TarefaUsuario>> BuscarTarefasDoDia(int idUsuario)
        {
            using var conn = GetConnection();
            const string sql = @"
                SELECT ID, ID_USUARIO AS IdUsuario, ID_TAREFA_PADRAO AS IdTarefaPadrao, DATA_GERACAO AS DataGeracao, STATUS
                FROM TAREFAS_USUARIO
                WHERE ID_USUARIO = :idUsuario
                  AND TRUNC(DATA_GERACAO) = TRUNC(SYSDATE)";
            return await conn.QueryAsync<TarefaUsuario>(sql, new { idUsuario });
        }

        // cria uma tarefa (não retorna id)
        public async Task CriarTarefaUsuario(int idUsuario, int idTarefaPadrao)
        {
            using var conn = GetConnection();
            const string sql = @"
                INSERT INTO TAREFAS_USUARIO (ID_USUARIO, ID_TAREFA_PADRAO, DATA_GERACAO, STATUS)
                VALUES (:idUsuario, :idTarefaPadrao, SYSDATE, 'pendente')";
            await conn.ExecuteAsync(sql, new { idUsuario, idTarefaPadrao });
        }

        public async Task<TarefaUsuario?> BuscarTarefaUsuarioPorId(int id)
        {
            using var conn = GetConnection();
            const string sql = @"
                SELECT ID, ID_USUARIO AS IdUsuario, ID_TAREFA_PADRAO AS IdTarefaPadrao, DATA_GERACAO AS DataGeracao, STATUS
                FROM TAREFAS_USUARIO
                WHERE ID = :id";
            return await conn.QueryFirstOrDefaultAsync<TarefaUsuario>(sql, new { id });
        }

        public async Task<TarefaPadrao?> BuscarTarefaPadraoPorId(int id)
        {
            using var conn = GetConnection();
            const string sql = @"
                SELECT ID, NOME, PONTOS, IMPACTO_KWH AS ImpactoKwh, IMPACTO_CO2 AS ImpactoCo2, IMPACTO_RECICLAGEM AS ImpactoReciclagem
                FROM TAREFAS_PADRAO
                WHERE ID = :id";
            return await conn.QueryFirstOrDefaultAsync<TarefaPadrao>(sql, new { id });
        }

        public async Task ConcluirTarefaUsuario(int idTarefaUsuario)
        {
            using var conn = GetConnection();
            const string sql = "UPDATE TAREFAS_USUARIO SET STATUS = 'concluida' WHERE ID = :id";
            await conn.ExecuteAsync(sql, new { id = idTarefaUsuario });
        }

        public async Task AtualizarImpactoUsuario(int idUsuario, decimal kwh, decimal co2, decimal rec)
        {
            using var conn = GetConnection();
            // usa MERGE para inserir se não existir
            const string sql = @"
                MERGE INTO IMPACTO_USUARIO iu
                USING (SELECT :idUsuario AS ID_USUARIO FROM dual) src
                    ON (iu.ID_USUARIO = src.ID_USUARIO)
                WHEN MATCHED THEN
                    UPDATE SET
                        KWH_ECONOMIZADOS = NVL(iu.KWH_ECONOMIZADOS,0) + :kwh,
                        CO2_ECONOMIZADO = NVL(iu.CO2_ECONOMIZADO,0) + :co2,
                        ITENS_RECICLADOS = NVL(iu.ITENS_RECICLADOS,0) + :rec
                WHEN NOT MATCHED THEN
                    INSERT (ID_USUARIO, KWH_ECONOMIZADOS, CO2_ECONOMIZADO, ITENS_RECICLADOS)
                    VALUES (:idUsuario, :kwh, :co2, :rec)";
            await conn.ExecuteAsync(sql, new { idUsuario, kwh, co2, rec });
        }
    }
}

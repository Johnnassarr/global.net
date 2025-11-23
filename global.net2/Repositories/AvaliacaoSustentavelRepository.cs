using Dapper;
using Dapper.Oracle;
using GlobalNet2.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace GlobalNet2.Repositories;

public class AvaliacaoSustentavelRepository
{
    private readonly string _connectionString;

    public AvaliacaoSustentavelRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private OracleConnection GetConnection() => new OracleConnection(_connectionString);

    public async Task<int> RegistrarAvaliacaoAsync(AvaliacaoSustentavel avaliacao)
    {
        using var db = GetConnection();
        var sql = @"
            INSERT INTO AVALIACOES_SUSTENTAVEIS (USER_ID, NOTA, TIPO_HABITO)
            VALUES (:UserId, :Nota, :TipoHabito)
            RETURNING ID INTO :Id";

        var parameters = new OracleDynamicParameters();
        parameters.Add("UserId", avaliacao.UserId);
        parameters.Add("Nota", avaliacao.Nota);
        parameters.Add("TipoHabito", avaliacao.TipoHabito);
        parameters.Add("Id", dbType: OracleMappingType.Int32, direction: ParameterDirection.Output);

        await db.ExecuteAsync(sql, parameters);
        return parameters.Get<int>("Id");
    }

    public async Task<int> SomarEstrelasAsync(int userId, int estrelas)
    {
        using var db = GetConnection();
        var sql = @"
            UPDATE USUARIOS
            SET TOTAL_ESTRELAS = NVL(TOTAL_ESTRELAS, 0) + :Estrelas
            WHERE ID = :UserId
            RETURNING TOTAL_ESTRELAS INTO :Total";

        var parameters = new OracleDynamicParameters();
        parameters.Add("Estrelas", estrelas);
        parameters.Add("UserId", userId);
        parameters.Add("Total", dbType: OracleMappingType.Int32, direction: ParameterDirection.Output);

        var rows = await db.ExecuteAsync(sql, parameters);

        if (rows == 0)
        {
            throw new InvalidOperationException("Usuário não encontrado para atualizar as estrelas.");
        }

        return parameters.Get<int>("Total");
    }
}

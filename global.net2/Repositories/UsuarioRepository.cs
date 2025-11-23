using Dapper;
using Dapper.Oracle;
using GlobalNet2.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace GlobalNet2.Repositories
{
    public class UsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private OracleConnection GetConnection() => new OracleConnection(_connectionString);

        public async Task<int> CriarUsuario(Usuario usuario)
        {
            using var connection = GetConnection();
            var sql = @"
                INSERT INTO USUARIOS (NOME, TOTAL_ESTRELAS)
                VALUES (:Nome, :TotalEstrelas)
                RETURNING ID INTO :Id";

            var parameters = new OracleDynamicParameters();
            parameters.Add("Nome", usuario.Nome);
            parameters.Add("TotalEstrelas", usuario.TotalEstrelas);
            parameters.Add("Id", dbType: OracleMappingType.Int32, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(sql, parameters);
            return parameters.Get<int>("Id");
        }

        public async Task<IEnumerable<Usuario>> ListarUsuarios()
        {
            using var connection = GetConnection();
            var sql = "SELECT ID, NOME, TOTAL_ESTRELAS FROM USUARIOS ORDER BY NOME";
            return await connection.QueryAsync<Usuario>(sql);
        }

        public async Task<bool> DeletarUsuario(int id)
        {
            using var connection = GetConnection();
            var sql = "DELETE FROM USUARIOS WHERE ID = :Id";
            var linhasAfetadas = await connection.ExecuteAsync(sql, new { Id = id });
            return linhasAfetadas > 0;
        }
    }
}

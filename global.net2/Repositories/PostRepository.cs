using Dapper;
using Dapper.Oracle;
using GlobalNet2.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace GlobalNet2.Repositories
{
    public class PostRepository
    {
        private readonly string _connectionString;

        public PostRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private OracleConnection GetConnection() => new OracleConnection(_connectionString);

        public async Task<int> CriarPost(Post post)
        {
            using var db = GetConnection();
            var sql = @"
                INSERT INTO POSTS (ID_USUARIO, CONTEUDO)
                VALUES (:IdUsuario, :Conteudo)
                RETURNING ID INTO :Id";

            var parameters = new OracleDynamicParameters();
            parameters.Add("IdUsuario", post.IdUsuario);
            parameters.Add("Conteudo", post.Conteudo);
            parameters.Add("Id", dbType: OracleMappingType.Int32, direction: ParameterDirection.Output);

            await db.ExecuteAsync(sql, parameters);
            return parameters.Get<int>("Id");
        }

        public async Task<IEnumerable<Post>> ListarFeed()
        {
            using var db = GetConnection();
            var sql = "SELECT ID, ID_USUARIO, CONTEUDO, DATA_CRIACAO, CURTIDAS FROM POSTS ORDER BY DATA_CRIACAO DESC";
            return await db.QueryAsync<Post>(sql);
        }
    }
}

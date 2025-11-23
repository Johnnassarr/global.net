using Dapper;
using GlobalNet2.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace GlobalNet2.Repositories
{
    public class ComentarioRepository
    {
        private readonly string _connectionString;

        public ComentarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private OracleConnection GetConnection() => new OracleConnection(_connectionString);

        public async Task<int> CriarComentario(Comentario comentario)
        {
            using var db = GetConnection();

            // Abrir a conexão antes de executar
            await db.OpenAsync();

            // Comando para inserir e retornar o ID
            using var cmd = db.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO COMENTARIOS (ID_POST, ID_USUARIO, TEXTO)
                VALUES (:IdPost, :IdUsuario, :Texto)
                RETURNING ID INTO :Id";

            cmd.Parameters.Add(new OracleParameter("IdPost", comentario.IdPost));
            cmd.Parameters.Add(new OracleParameter("IdUsuario", comentario.IdUsuario));
            cmd.Parameters.Add(new OracleParameter("Texto", comentario.Texto));

            var idParam = new OracleParameter("Id", OracleDbType.Int32, ParameterDirection.Output);
            cmd.Parameters.Add(idParam);

            await cmd.ExecuteNonQueryAsync();

            return Convert.ToInt32(idParam.Value.ToString());
        }

        public async Task<IEnumerable<Comentario>> ListarPorPost(int idPost)
        {
            using var db = GetConnection();
            var sql = @"
                SELECT ID, ID_POST, ID_USUARIO, TEXTO, DATA_CRIACAO 
                FROM COMENTARIOS 
                WHERE ID_POST = :IdPost 
                ORDER BY DATA_CRIACAO";

            return await db.QueryAsync<Comentario>(sql, new { IdPost = idPost });
        }
    }
}

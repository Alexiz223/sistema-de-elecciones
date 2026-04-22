using System;
using System.Data.SqlClient;

namespace SistemaVotaciones.DAL
{
    public class VotosDAL
    {
        private readonly string _connectionString;

        public VotosDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Registrar un voto
        public bool RegistrarVoto(int usuarioId, int? planchaId, string tipoVoto)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Votos (UsuarioID, PlanchaID, TipoVoto, FechaVoto) 
                                 VALUES (@UsuarioID, @PlanchaID, @TipoVoto, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UsuarioID", usuarioId);
                    cmd.Parameters.AddWithValue("@PlanchaID", (object)planchaId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TipoVoto", tipoVoto);

                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        // Contar votos por plancha
        public int ContarVotosPorPlancha(int planchaId)
        {
            int total = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT COUNT(*) FROM Votos WHERE PlanchaID = @PlanchaID AND TipoVoto = 'Plancha'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PlanchaID", planchaId);
                    total = (int)cmd.ExecuteScalar();
                }
            }
            return total;
        }

        // Contar votos nulos
        public int ContarVotosNulos()
        {
            int total = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT COUNT(*) FROM Votos WHERE TipoVoto = 'Nulo'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    total = (int)cmd.ExecuteScalar();
                }
            }
            return total;
        }

        // Contar votos emitidos por usuario (para validar que no vote más de dos veces)
        public int ContarVotosPorUsuario(int usuarioId)
        {
            int total = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT COUNT(*) FROM Votos WHERE UsuarioID = @UsuarioID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UsuarioID", usuarioId);
                    total = (int)cmd.ExecuteScalar();
                }
            }
            return total;
        }

        // Total de votos emitidos
        public int ContarTotalVotos()
        {
            int total = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT COUNT(*) FROM Votos";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    total = (int)cmd.ExecuteScalar();
                }
            }
            return total;
        }
    }
}


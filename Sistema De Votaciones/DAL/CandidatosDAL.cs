using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Sistema_De_Votaciones.DAL
{
    public class CandidatosDAL
    {
        private readonly string connectionString;

        public CandidatosDAL(string connString)
        {
            connectionString = connString;
        }

        // 🔹 Insertar nuevo candidato
        public void InsertarCandidato(string nombre, string puesto, string cargo, byte[] foto, int planchaID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Candidatos (Nombre, Puesto, Cargo, Foto, PlanchaID)
                                 VALUES (@Nombre, @Puesto, @Cargo, @Foto, @PlanchaID)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Puesto", puesto);
                cmd.Parameters.AddWithValue("@Cargo", cargo);
                cmd.Parameters.AddWithValue("@Foto", foto ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PlanchaID", planchaID);
                cmd.ExecuteNonQuery();
            }
        }

        // 🔹 Obtener todos los candidatos
        public DataTable ObtenerCandidatos()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT C.CandidatoID, C.Nombre, C.Puesto, C.Cargo, P.Nombre AS Plancha
                                 FROM Candidatos C
                                 INNER JOIN Planchas P ON C.PlanchaID = P.PlanchaID";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // 🔹 Obtener foto por ID
        public byte[] ObtenerFoto(int candidatoID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Foto FROM Candidatos WHERE CandidatoID = @CandidatoID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CandidatoID", candidatoID);
                object result = cmd.ExecuteScalar();
                return result != DBNull.Value ? (byte[])result : null;
            }
        }

        // 🔹 Actualizar candidato
        public void ActualizarCandidato(int candidatoID, string nombre, string puesto, string cargo, byte[] foto, int planchaID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Candidatos 
                                 SET Nombre = @Nombre, Puesto = @Puesto, Cargo = @Cargo, Foto = @Foto, PlanchaID = @PlanchaID
                                 WHERE CandidatoID = @CandidatoID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CandidatoID", candidatoID);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Puesto", puesto);
                cmd.Parameters.AddWithValue("@Cargo", cargo);
                cmd.Parameters.AddWithValue("@Foto", foto ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PlanchaID", planchaID);
                cmd.ExecuteNonQuery();
            }
        }

        // 🔹 Eliminar candidato
        public void EliminarCandidato(int candidatoID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Candidatos WHERE CandidatoID = @CandidatoID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CandidatoID", candidatoID);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

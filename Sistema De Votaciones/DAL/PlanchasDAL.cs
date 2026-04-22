using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Sistema_De_Votaciones.DAL
{
    public class PlanchasDAL
    {
        private readonly string connectionString;

        public PlanchasDAL(string connString)
        {
            connectionString = connString;
        }

        // Insertar nueva plancha
        public void InsertarPlancha(string nombre, byte[] logo, string descripcion)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Planchas (Nombre, Logo, Descripcion)
                                 VALUES (@Nombre, @Logo, @Descripcion)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Logo", logo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                cmd.ExecuteNonQuery();
            }
        }

        // Obtener todas las planchas
        public DataTable ObtenerPlanchas()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT PlanchaID, Nombre, Descripcion FROM Planchas";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Obtener logo por ID
        public byte[] ObtenerLogo(int planchaID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Logo FROM Planchas WHERE PlanchaID = @PlanchaID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PlanchaID", planchaID);
                object result = cmd.ExecuteScalar();
                return result != DBNull.Value ? (byte[])result : null;
            }
        }

        // Actualizar plancha
        public void ActualizarPlancha(int planchaID, string nombre, byte[] logo, string descripcion)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Planchas 
                                 SET Nombre = @Nombre, Logo = @Logo, Descripcion = @Descripcion
                                 WHERE PlanchaID = @PlanchaID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PlanchaID", planchaID);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Logo", logo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                cmd.ExecuteNonQuery();
            }
        }

        // Eliminar plancha
        public void EliminarPlancha(int planchaID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Planchas WHERE PlanchaID = @PlanchaID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PlanchaID", planchaID);
                cmd.ExecuteNonQuery();
            }
        }
    }

    // 🔹 Clase separada (ya no anidada)
    public class Plancha
    {
        public int PlanchaID { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public byte[] Logo { get; set; }
    }
}

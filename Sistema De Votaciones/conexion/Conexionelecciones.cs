using System.Data.SqlClient;

namespace SistemaVotaciones.DAL
{
    public class ConexionBD
    {
        private readonly string _connectionString;

        public ConexionBD()
        {
            // Aquí defines directamente la cadena de conexión
            _connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=EleccionesCafam;Integrated Security=True;TrustServerCertificate=True;";
        }

        public SqlConnection Conectar()
        {
            SqlConnection cn = new SqlConnection(_connectionString);
            cn.Open();
            return cn;
        }
    }
}

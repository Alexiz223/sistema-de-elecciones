using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaDeVotaciones.DAL
{
    public class ReportesDAL
    {
        private readonly string connectionString;

        public ReportesDAL(string connString)
        {
            connectionString = connString;
        }

        // Reporte: total de votos por plancha
        public DataTable ObtenerVotosPorPlanchas()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT p.PlanchaID, p.Nombre, COUNT(v.VotoID) AS TotalVotos
                    FROM Planchas p
                    LEFT JOIN Votos v ON p.PlanchaID = v.PlanchaID
                    GROUP BY p.PlanchaID, p.Nombre
                    ORDER BY TotalVotos DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Reporte: total de votos por candidato
        public DataTable ObtenerVotosPorCandidatos()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT c.CandidatoID, c.Nombre, c.Puesto, COUNT(v.VotoID) AS TotalVotos
                    FROM Candidatos c
                    LEFT JOIN Votos v ON c.CandidatoID = v.UsuarioID -- Ajustar si tu modelo guarda candidatoID en Votos
                    GROUP BY c.CandidatoID, c.Nombre, c.Puesto
                    ORDER BY TotalVotos DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Reporte: total de votos por tipo (Plancha, Candidato, Nulo)
        public DataTable ObtenerVotosPorTipo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT TipoVoto, COUNT(*) AS Total
                    FROM Votos
                    GROUP BY TipoVoto";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Reporte: votos por fecha
        public DataTable ObtenerVotosPorFecha()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT CAST(FechaVoto AS DATE) AS Fecha, COUNT(*) AS Total
                    FROM Votos
                    GROUP BY CAST(FechaVoto AS DATE)
                    ORDER BY Fecha";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}

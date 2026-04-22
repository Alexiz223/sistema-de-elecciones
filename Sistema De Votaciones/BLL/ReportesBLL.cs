using System;
using System.Data;
using SistemaDeVotaciones.DAL;

namespace SistemaDeVotaciones.BLL
{
    public class ReportesBLL
    {
        private readonly ReportesDAL reportesDAL;

        public ReportesBLL(string connectionString)
        {
            reportesDAL = new ReportesDAL(connectionString);
        }

        // Votos por planchas
        public DataTable ObtenerVotosPorPlanchas()
        {
            return reportesDAL.ObtenerVotosPorPlanchas();
        }

        // Votos por candidatos
        public DataTable ObtenerVotosPorCandidatos()
        {
            return reportesDAL.ObtenerVotosPorCandidatos();
        }

        // Votos por tipo (Plancha, Candidato, Nulo)
        public DataTable ObtenerVotosPorTipo()
        {
            return reportesDAL.ObtenerVotosPorTipo();
        }

        // Votos por fecha
        public DataTable ObtenerVotosPorFecha()
        {
            return reportesDAL.ObtenerVotosPorFecha();
        }
    }
}

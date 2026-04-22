using SistemaVotaciones.DAL;
using System;

namespace SistemaVotaciones.BLL
{
    public class VotosBLL
    {
        private readonly VotosDAL _votosDAL;

        public VotosBLL(string connectionString)
        {
            _votosDAL = new VotosDAL(connectionString);
        }

        // Registrar voto con validaciones de negocio
        public string RegistrarVoto(int usuarioId, int? planchaId, string tipoVoto)
        {
            // Validar que el usuario no haya votado más de dos veces
            int votosUsuario = _votosDAL.ContarVotosPorUsuario(usuarioId);
            if (votosUsuario >= 2)
                return "Error: El usuario ya ha emitido el máximo de votos permitidos.";

            // Validar tipo de voto
            if (tipoVoto != "Plancha" && tipoVoto != "Candidato" && tipoVoto != "Nulo")
                return "Error: Tipo de voto inválido.";

            bool registrado = _votosDAL.RegistrarVoto(usuarioId, planchaId, tipoVoto);
            return registrado ? "Voto registrado correctamente." : "Error al registrar el voto.";
        }

        // Obtener estadísticas generales
        public string ObtenerEstadisticas()
        {
            int totalVotos = _votosDAL.ContarTotalVotos();
            int votosNulos = _votosDAL.ContarVotosNulos();

            double porcentajeNulos = totalVotos > 0 ? (votosNulos * 100.0) / totalVotos : 0;

            return $"Total de votos: {totalVotos}, Votos nulos: {votosNulos} ({porcentajeNulos:F2}%).";
        }

        // Obtener votos por plancha
        public int ObtenerVotosPorPlancha(int planchaId)
        {
            return _votosDAL.ContarVotosPorPlancha(planchaId);
        }

        // Determinar plancha ganadora
        public int ObtenerPlanchaGanadora(int[] planchasIds)
        {
            int ganadoraId = -1;
            int maxVotos = -1;

            foreach (int id in planchasIds)
            {
                int votos = _votosDAL.ContarVotosPorPlancha(id);
                if (votos > maxVotos)
                {
                    maxVotos = votos;
                    ganadoraId = id;
                }
            }

            return ganadoraId; // Devuelve el ID de la plancha ganadora
        }
    }
}

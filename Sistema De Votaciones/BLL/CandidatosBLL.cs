using System;
using System.Data;
using Sistema_De_Votaciones.DAL;

namespace Sistema_De_Votaciones.BLL
{
    public class CandidatosBLL
    {
        private readonly CandidatosDAL candidatosDAL;

        public CandidatosBLL(string connectionString)
        {
            candidatosDAL = new CandidatosDAL(connectionString);
        }

        // 🔹 Insertar candidato
        public void InsertarCandidato(string nombre, string puesto, string cargo, byte[] foto, int planchaID)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del candidato es obligatorio.");

            if (planchaID <= 0)
                throw new ArgumentException("Debe seleccionar una plancha válida.");

            candidatosDAL.InsertarCandidato(nombre, puesto, cargo, foto, planchaID);
        }

        // 🔹 Obtener lista de candidatos
        public DataTable ObtenerCandidatos()
        {
            return candidatosDAL.ObtenerCandidatos();
        }

        // 🔹 Obtener foto por ID
        public byte[] ObtenerFoto(int candidatoID)
        {
            return candidatosDAL.ObtenerFoto(candidatoID);
        }

        // 🔹 Actualizar candidato
        public void ActualizarCandidato(int candidatoID, string nombre, string puesto, string cargo, byte[] foto, int planchaID)
        {
            if (candidatoID <= 0)
                throw new ArgumentException("El ID del candidato no es válido.");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del candidato es obligatorio.");

            candidatosDAL.ActualizarCandidato(candidatoID, nombre, puesto, cargo, foto, planchaID);
        }

        // 🔹 Eliminar candidato
        public void EliminarCandidato(int candidatoID)
        {
            if (candidatoID <= 0)
                throw new ArgumentException("El ID del candidato no es válido.");

            candidatosDAL.EliminarCandidato(candidatoID);
        }
    }
}

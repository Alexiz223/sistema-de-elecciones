using System;
using System.Data;
using Sistema_De_Votaciones.DAL;

namespace Sistema_De_Votaciones.BLL
{
    public class PlanchasBLL
    {
        private readonly PlanchasDAL planchasDAL;

        public PlanchasBLL(string connectionString)
        {
            planchasDAL = new PlanchasDAL(connectionString);
        }

        // Insertar nueva plancha
        public void AgregarPlancha(string nombre, byte[] logo, string descripcion)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la plancha es obligatorio.");

            planchasDAL.InsertarPlancha(nombre, logo, descripcion);
        }

        // Obtener todas las planchas
        public DataTable ObtenerPlanchas()
        {
            return planchasDAL.ObtenerPlanchas();
        }

        // Obtener logo por ID
        public byte[] ObtenerLogo(int planchaID)
        {
            if (planchaID <= 0)
                throw new ArgumentException("El ID de la plancha no es válido.");

            return planchasDAL.ObtenerLogo(planchaID);
        }

        // Actualizar plancha
        public void ActualizarPlancha(int planchaID, string nombre, byte[] logo, string descripcion)
        {
            if (planchaID <= 0)
                throw new ArgumentException("El ID de la plancha no es válido.");
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la plancha es obligatorio.");

            planchasDAL.ActualizarPlancha(planchaID, nombre, logo, descripcion);
        }

        // Eliminar plancha
        public void EliminarPlancha(int planchaID)
        {
            if (planchaID <= 0)
                throw new ArgumentException("El ID de la plancha no es válido.");

            planchasDAL.EliminarPlancha(planchaID);
        }
    }
}

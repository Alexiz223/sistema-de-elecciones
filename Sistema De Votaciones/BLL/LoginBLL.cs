using SistemaVotaciones.DAL;
using System;

namespace SistemaVotaciones.BLL
{
    public class UsuarioBLL
    {
        private readonly UsuarioDAL _usuarioDAL;

        public UsuarioBLL(string connectionString)
        {
            _usuarioDAL = new UsuarioDAL(connectionString);
        }

        // Generar matrícula automáticamente
        private string GenerarMatricula()
        {
            string año = DateTime.Now.Year.ToString();
            string numero = new Random().Next(1000, 9999).ToString();
            return $"{año}-{numero}";
        }

        // Registrar usuario con matrícula automática
        public string RegistrarUsuario(string nombre, string curso, string seccion, string rol)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return "Error: El nombre es obligatorio.";

            if (rol != "Votante" && rol != "Administrador")
                return "Error: Rol inválido.";

            string matricula = GenerarMatricula();

            bool registrado = _usuarioDAL.RegistrarUsuario(nombre, curso, seccion, matricula, rol);
            return registrado ? $"Usuario registrado correctamente. Matrícula asignada: {matricula}"
                              : "Error al registrar usuario.";
        }

        // Login
        public Usuario Login(string matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula))
                throw new Exception("La matrícula es obligatoria.");

            Usuario usuario = _usuarioDAL.Login(matricula);

            if (usuario == null)
                throw new Exception("Credenciales inválidas o usuario no registrado.");

            return usuario;
        }
    }
}

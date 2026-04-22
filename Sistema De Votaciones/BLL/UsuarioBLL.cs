using Sistema_De_Votaciones.DAL;
using System;
using System.Collections.Generic;

namespace Sistema_De_Votaciones.BLL
{
    public class UsuariosBLL
    {
        private readonly UsuariosDAL _usuariosDAL;

        public UsuariosBLL(string connectionString)
        {
            _usuariosDAL = new UsuariosDAL(connectionString);
        }

        // Registrar un nuevo usuario
        public bool RegistrarUsuario(string nombre, string curso, string seccion, string matricula, string rol)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(rol))
                throw new Exception("Debe especificar el rol.");
            if (string.IsNullOrWhiteSpace(matricula))
                throw new Exception("La matrícula es obligatoria.");

            return _usuariosDAL.RegistrarUsuario(nombre, curso, seccion, matricula, rol);
        }

        // Eliminar usuario por matrícula
        public bool EliminarUsuario(string matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula))
                throw new Exception("Debe ingresar la matrícula.");

            return _usuariosDAL.EliminarUsuario(matricula);
        }

        // Actualizar usuario por matrícula
        public bool ActualizarUsuario(Usuario usuario)
        {
            if (usuario == null)
                throw new Exception("El objeto usuario no puede ser nulo.");
            if (string.IsNullOrWhiteSpace(usuario.Matricula))
                throw new Exception("La matrícula es obligatoria para actualizar.");

            return _usuariosDAL.ActualizarUsuario(usuario);
        }

        // Listar todos los usuarios
        public List<Usuario> ListarUsuarios()
        {
            return _usuariosDAL.ListarUsuarios();
        }

        // Buscar usuario por matrícula
        public Usuario BuscarPorMatricula(string matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula))
                throw new Exception("Debe ingresar la matrícula.");

            return _usuariosDAL.BuscarPorMatricula(matricula);
        }
    }
}
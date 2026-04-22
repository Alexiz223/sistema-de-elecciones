using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Sistema_De_Votaciones.DAL
{
    public class UsuariosDAL
    {
        private readonly string _connectionString;

        public UsuariosDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Registrar un nuevo usuario
        public bool RegistrarUsuario(string nombre, string curso, string seccion, string matricula, string rol)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Usuarios (Nombre, Curso, Seccion, Matricula, Rol)
                                 VALUES (@Nombre, @Curso, @Seccion, @Matricula, @Rol)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Curso", curso);
                cmd.Parameters.AddWithValue("@Seccion", seccion);
                cmd.Parameters.AddWithValue("@Matricula", matricula);
                cmd.Parameters.AddWithValue("@Rol", rol);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Eliminar usuario por matrícula
        public bool EliminarUsuario(string matricula)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Usuarios WHERE Matricula = @Matricula";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Matricula", matricula);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Actualizar usuario por matrícula
        public bool ActualizarUsuario(Usuario usuario)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"UPDATE Usuarios 
                         SET Nombre = @Nombre, 
                             Curso = @Curso, 
                             Seccion = @Seccion, 
                             Rol = @Rol
                         WHERE Matricula = @Matricula";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@Curso", usuario.Curso);
                cmd.Parameters.AddWithValue("@Seccion", usuario.Seccion);
                cmd.Parameters.AddWithValue("@Rol", usuario.Rol);
                cmd.Parameters.AddWithValue("@Matricula", usuario.Matricula);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Listar todos los usuarios
        public List<Usuario> ListarUsuarios()
        {
            List<Usuario> usuarios = new List<Usuario>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT UsuarioID, Nombre, Curso, Seccion, Matricula, Rol FROM Usuarios";
                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    usuarios.Add(new Usuario
                    {
                        UsuarioID = Convert.ToInt32(reader["UsuarioID"]),
                        Nombre = reader["Nombre"].ToString(),
                        Curso = reader["Curso"].ToString(),
                        Seccion = reader["Seccion"].ToString(),
                        Matricula = reader["Matricula"].ToString(),
                        Rol = reader["Rol"].ToString()
                    });
                }
            }

            return usuarios;
        }

        // Buscar usuario por matrícula
        public Usuario BuscarPorMatricula(string matricula)
        {
            Usuario usuario = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT UsuarioID, Nombre, Curso, Seccion, Matricula, Rol 
                                 FROM Usuarios WHERE Matricula = @Matricula";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Matricula", matricula);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    usuario = new Usuario
                    {
                        UsuarioID = Convert.ToInt32(reader["UsuarioID"]),
                        Nombre = reader["Nombre"].ToString(),
                        Curso = reader["Curso"].ToString(),
                        Seccion = reader["Seccion"].ToString(),
                        Matricula = reader["Matricula"].ToString(),
                        Rol = reader["Rol"].ToString()
                    };
                }
            }

            return usuario;
        }
    }

    // Entidad Usuario
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string Curso { get; set; }
        public string Seccion { get; set; }
        public string Matricula { get; set; }
        public string Rol { get; set; }
    }
}
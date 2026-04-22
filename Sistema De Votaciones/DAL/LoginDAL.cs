using System;
using System.Data.SqlClient;

namespace SistemaVotaciones.DAL
{
    public class UsuarioDAL
    {
        private readonly string _connectionString;

        public UsuarioDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Registrar usuario en la BD
        public bool RegistrarUsuario(string nombre, string curso, string seccion, string matricula, string rol)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Usuarios (Nombre, Curso, Seccion, Matricula, Rol)
                                 VALUES (@Nombre, @Curso, @Seccion, @Matricula, @Rol)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Curso", string.IsNullOrEmpty(curso) ? (object)DBNull.Value : curso);
                    cmd.Parameters.AddWithValue("@Seccion", string.IsNullOrEmpty(seccion) ? (object)DBNull.Value : seccion);
                    cmd.Parameters.AddWithValue("@Matricula", matricula);
                    cmd.Parameters.AddWithValue("@Rol", rol);

                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        // Login: obtener usuario por matrícula
        public Usuario Login(string matricula)
        {
            Usuario usuario = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT UsuarioID, Nombre, Curso, Seccion, Matricula, Rol 
                                 FROM Usuarios WHERE Matricula = @Matricula";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Matricula", matricula);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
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
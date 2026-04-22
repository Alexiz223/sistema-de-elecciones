using Sistema_De_Votaciones.Forms;
using SistemaVotaciones.BLL;
using SistemaVotaciones.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Sistema_De_Votaciones;

namespace Sistemas_de_Prestamos.Forms
{

    public partial class FrmLogin : Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=EleccionesCafam;Integrated Security=True;TrustServerCertificate=True;";
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void limpiarcampos()
        {

            matriculatxt.Clear();

        }

        // Botón 7: Ingresar (Login)
        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(matriculatxt.Text))
                {
                    MessageBox.Show("Debe ingresar la matrícula.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    limpiarcampos();
                    return;
                }

                using (SqlConnection conexion = new SqlConnection(connectionString))
                {
                    conexion.Open();

                    SqlCommand cmd = new SqlCommand("SELECT Nombre, Rol FROM Usuarios WHERE Matricula = @Matricula", conexion);
                    cmd.Parameters.AddWithValue("@Matricula", matriculatxt.Text.Trim());

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string nombre = reader["Nombre"].ToString();
                        string rol = reader["Rol"].ToString();

                        MessageBox.Show($"Bienvenido {nombre} ({rol})", "Login Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (rol == "Administrador")
                        {
                            MenuADMIN frm = new MenuADMIN(); // usa el constructor vacío
                            frm.Show();
                            this.Hide();
                        }
                        else if (rol == "Votante")
                        {
                            MenuVotante frm = new MenuVotante();
                            frm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show($"Acceso denegado. El rol '{rol}' no tiene permisos.",
                                            "Error de permisos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            limpiarcampos();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Matrícula incorrecta o no registrada.",
                                        "Error de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        limpiarcampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        private void button1_Click_1(object sender, EventArgs e)
        {
            // Crear instancia del formulario de registro
            FrmRegistrar frm = new FrmRegistrar();

            // Mostrar el formulario de registro
            frm.Show();

            // Opcional: ocultar el login mientras tanto
            this.Hide();

        }


        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}

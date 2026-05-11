using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using SistemaVotaciones.BLL;


namespace Sistemas_de_Prestamos.Forms
{
    public partial class FrmRegistrar : Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=EleccionesCafam;Integrated Security=True;TrustServerCertificate=True;";
        public FrmRegistrar()
        {
            InitializeComponent();
        }

        private void limpiarcampos()
        {
            txtNombre.Clear();
            txtCurso.Clear();
            Seccion.SelectedIndex = -1; // Si es un ComboBox
            Rol.SelectedIndex = -1; // Si es un ComboBox
        }

        private void btnregistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string curso = txtCurso.Text.Trim();
            string seccion = Seccion.SelectedItem?.ToString(); // ComboBox de Sección
            string rol = Rol.SelectedItem?.ToString(); // ComboBox de Rol: "Votante" o "Administrador"

            UsuarioBLL usuarioBLL = new UsuarioBLL(connectionString);

            // Ahora solo 4 parámetros
            string resultado = usuarioBLL.RegistrarUsuario(nombre, curso, seccion, rol);

            MessageBox.Show(resultado, "Registro de Usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (resultado.Contains("correctamente"))
            {
                limpiarcampos();
            }
        }



        private void button1_Click_1(object sender, EventArgs e)
        {
            // Crear instancia del formulario de registro
            FrmLogin frm = new FrmLogin();

            // Mostrar el formulario de registro
            frm.Show();

            // Opcional: ocultar el login mientras tanto
            this.Hide();

        }


        private void FrmRegistrar_Load(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.ImageLocation = "https://cafam.edu.do/media/jmgdo3mh/logo-cafam.png";
        }

        private void txtNombre_Enter(object sender, EventArgs e)
        {
            if (txtNombre.Text == "Nombre")
            {
                txtNombre.Text = "";

            }
        }

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                txtNombre.Text = "Nombre";

            }
        }

        private void txtCurso_Leave(object sender, EventArgs e)
        {
            if (txtCurso.Text == "")
            {
                txtCurso.Text = "Curso";

            }
        }

        private void txtCurso_Enter(object sender, EventArgs e)
        {
            if (txtCurso.Text == "Curso")
            {
                txtCurso.Text = "";

            }
        }

        private void Seccion_Enter(object sender, EventArgs e)
        {

        }
    }
    }


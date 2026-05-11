using Sistema_De_Votaciones.BLL;
using Sistemas_de_Prestamos.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_De_Votaciones.DAL;

namespace Sistema_De_Votaciones.Forms
{
    public partial class frmUsuario : Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=EleccionesCafam;Integrated Security=True;TrustServerCertificate=True;";
        public frmUsuario()
        {
            InitializeComponent();
        }

        private void Usuario_Load(object sender, EventArgs e)
        {
            UsuariosBLL usuariosService = new UsuariosBLL(connectionString);
            // Generar matrícula automática
            string matriculaGenerada = GenerarMatricula();

            // Mostrarla en el TextBox
            txtMatricula.Text = matriculaGenerada;

            dataGridView1.DataSource = usuariosService.ListarUsuarios();

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.ImageLocation = "https://cafam.edu.do/media/jmgdo3mh/logo-cafam.png";
        }
        private string GenerarMatricula()
        {
            string año = DateTime.Now.Year.ToString();
            string numero = new Random().Next(1000, 9999).ToString();
            return $"{año}-{numero}";
        }

       private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtCurso.Clear();
            cbSeccion.SelectedIndex = -1;
            cbRol.SelectedIndex = -1;
            txtMatricula.Text = GenerarMatricula(); 
        }
        private void button6_Click(object sender, EventArgs e)
        {
            // Crear instancia del formulario de registro
            MenuADMIN frm = new MenuADMIN();

            // Mostrar el formulario de registro
            frm.Show();

            // Opcional: ocultar el login mientras tanto
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Instancia del servicio (BLL)
                UsuariosBLL usuariosService = new UsuariosBLL(connectionString);

                // Registrar usuario con matrícula generada automáticamente
                usuariosService.RegistrarUsuario(
                    txtNombre.Text,       // Nombre
                    txtCurso.Text,        // Curso
                    cbSeccion.Text,      // Sección
                    txtMatricula.Text,     // Matrícula generada automáticamente
                    cbRol.Text          // Rol (Votante / Administrador)
                    
                );

                // Refrescar el DataGridView (si lo tienes en el formulario)
                dataGridView1.DataSource = usuariosService.ListarUsuarios();

                MessageBox.Show("Usuario registrado correctamente.", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                txtMatricula.Text = fila.Cells["Matricula"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtCurso.Text = fila.Cells["Curso"].Value.ToString();
                cbSeccion.Text = fila.Cells["Seccion"].Value.ToString();
                cbRol.Text = fila.Cells["Rol"].Value.ToString();
            }
        }
        private void button2_Click(object sender, EventArgs e)
            {
                try
                {
                    UsuariosBLL usuariosService = new UsuariosBLL(connectionString);

                    Sistema_De_Votaciones.DAL.Usuario usuarioEditado = new Sistema_De_Votaciones.DAL.Usuario
                    {
                        Matricula = txtMatricula.Text,
                        Nombre = txtNombre.Text,
                        Curso = txtCurso.Text,
                        Seccion = cbSeccion.Text,
                        Rol = cbRol.Text
                    };

                    usuariosService.ActualizarUsuario(usuarioEditado);

                    dataGridView1.DataSource = usuariosService.ListarUsuarios();

                    MessageBox.Show("Usuario actualizado correctamente.", "Edición exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al editar el usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        private void button3_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void Eliminarbtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Instancia del servicio (BLL)
                UsuariosBLL usuariosService = new UsuariosBLL(connectionString);

                // Obtener la matrícula del usuario seleccionado
                string matricula = txtMatricula.Text;

                if (string.IsNullOrWhiteSpace(matricula))
                {
                    MessageBox.Show("Debe seleccionar un usuario para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirmar eliminación
                DialogResult confirmacion = MessageBox.Show(
                    "¿Está seguro de que desea eliminar este usuario?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacion == DialogResult.Yes)
                {
                    // Eliminar usuario
                    usuariosService.EliminarUsuario(matricula);

                    // Refrescar el DataGridView
                    dataGridView1.DataSource = usuariosService.ListarUsuarios();

                    MessageBox.Show("Usuario eliminado correctamente.", "Eliminación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtCurso_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbSeccion_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_Enter(object sender, EventArgs e)
        {

        }
    }
}

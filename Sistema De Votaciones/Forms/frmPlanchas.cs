using Sistema_De_Votaciones.BLL;
using Sistema_De_Votaciones.conexion;
using Sistema_De_Votaciones.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_De_Votaciones.Forms
{
    public partial class frmPlanchas : Form
    {
        private byte[] logoBytes;
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=EleccionesCafam;Integrated Security=True;TrustServerCertificate=True;";
        public frmPlanchas()
        {
            InitializeComponent();
        }

        private void Planchas_Load(object sender, EventArgs e)
        {
            PlanchasBLL planchasService = new PlanchasBLL(connectionString);
            dataGridView1.DataSource = planchasService.ObtenerPlanchas();
            pictureBox1.BackColor = Color.Black;

            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.ImageLocation = "https://cafam.edu.do/media/jmgdo3mh/logo-cafam.png";
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtdescripcion.Clear();
            pictureBox1.Image = null;
            logoBytes = null;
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

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);

                using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                {
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        logoBytes = br.ReadBytes((int)fs.Length);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Instancia del servicio (BLL)
                PlanchasBLL planchasService = new PlanchasBLL(connectionString);

                // Registrar plancha con nombre, descripción y logo
                planchasService.AgregarPlancha(
                    txtNombre.Text,       // Nombre
                    logoBytes,            // Imagen convertida a bytes
                    txtdescripcion.Text   // Descripción
                );

                // Refrescar el DataGridView
                dataGridView1.DataSource = planchasService.ObtenerPlanchas();

                MessageBox.Show("Plancha registrada correctamente.",
                                "Registro exitoso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la plancha: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                PlanchasBLL planchasService = new PlanchasBLL(connectionString);

                int planchaID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PlanchaID"].Value);

                planchasService.ActualizarPlancha(
                    planchaID,
                    txtNombre.Text,
                    logoBytes,
                    txtdescripcion.Text
                );

                dataGridView1.DataSource = planchasService.ObtenerPlanchas();

                MessageBox.Show("Plancha actualizada correctamente.", "Edición exitosa",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar la plancha: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtdescripcion.Text = fila.Cells["Descripcion"].Value.ToString();

                int planchaID = Convert.ToInt32(fila.Cells["PlanchaID"].Value);

                PlanchasBLL planchasBLL = new PlanchasBLL(connectionString);
                byte[] logo = planchasBLL.ObtenerLogo(planchaID);

                if (logo != null)
                {
                    using (MemoryStream ms = new MemoryStream(logo))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                        logoBytes = logo;
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                    logoBytes = null;
                }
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
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione una plancha para eliminar.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                // Confirmar eliminación
                DialogResult confirm = MessageBox.Show("¿Está seguro de eliminar esta plancha?",
                                                       "Confirmar eliminación",
                                                       MessageBoxButtons.YesNo,
                                                       MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    int planchaID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PlanchaID"].Value);

                    PlanchasBLL planchasService = new PlanchasBLL(connectionString);
                    planchasService.EliminarPlancha(planchaID);

                    // Refrescar el DataGridView
                    dataGridView1.DataSource = planchasService.ObtenerPlanchas();

                    MessageBox.Show("Plancha eliminada correctamente.",
                                    "Eliminación exitosa",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la plancha: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}
    


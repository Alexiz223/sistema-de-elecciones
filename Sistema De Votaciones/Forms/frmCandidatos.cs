using Sistema_De_Votaciones.BLL;
using Sistema_De_Votaciones.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_De_Votaciones.Forms
{
    public partial class frmCandidatos : Form
    {
        private byte[] fotoBytes;
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=EleccionesCafam;Integrated Security=True;TrustServerCertificate=True;";
        public frmCandidatos()
        {
            InitializeComponent();
        }

        private void Candidatos_Load(object sender, EventArgs e)
        {
            CandidatosBLL candidatosService = new CandidatosBLL(connectionString);
            dataGridView1.DataSource = candidatosService.ObtenerCandidatos();
            pictureBox1.BackColor = Color.Black;

            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.ImageLocation = "https://cafam.edu.do/media/jmgdo3mh/logo-cafam.png";
        }

     private void LimpiarCampos()
            {
                txtNombre.Clear();
                txtPuesto.Clear();
                txtCargo.Clear();
                txtPlanchaID.Clear();
                pictureBox1.Image = null;
                fotoBytes = null;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Mostrar la imagen en el PictureBox
                pictureBox1.Image = Image.FromFile(ofd.FileName);

                // Convertir la imagen a byte[] para guardar en la BD
                using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                {
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        fotoBytes = br.ReadBytes((int)fs.Length);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Instancia del servicio BLL
                CandidatosBLL candidatosService = new CandidatosBLL(connectionString);

                // Convertir el PlanchaID desde el TextBox
                int planchaID = Convert.ToInt32(txtPlanchaID.Text);

                // Registrar candidato
                candidatosService.InsertarCandidato(
                    txtNombre.Text,
                    txtPuesto.Text,
                    txtCargo.Text,
                    fotoBytes,   // la imagen cargada previamente con btnCargarFoto
                    planchaID
                );

                // Refrescar el DataGridView
                dataGridView1.DataSource = candidatosService.ObtenerCandidatos();

                MessageBox.Show("Candidato registrado correctamente.",
                                "Registro exitoso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el candidato: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // asegurarse de que no sea el encabezado
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                // Cargar datos en los TextBox
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtPuesto.Text = fila.Cells["Puesto"].Value.ToString();
                txtCargo.Text = fila.Cells["Cargo"].Value.ToString();
                txtPlanchaID.Text = fila.Cells["Plancha"].Value.ToString();

                // 🔹 Tomar directamente el CandidatoID de la fila seleccionada
                int candidatoID = Convert.ToInt32(fila.Cells["CandidatoID"].Value);

                // Llamar al BLL para traer la foto
                CandidatosBLL candidatosBLL = new CandidatosBLL(connectionString);
                byte[] foto = candidatosBLL.ObtenerFoto(candidatoID);

                if (foto != null)
                {
                    using (MemoryStream ms = new MemoryStream(foto))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                        fotoBytes = foto; // guardar en variable para editar/actualizar
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                    fotoBytes = null;
                }
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {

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

        private void Eliminarbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    // Tomar el CandidatoID directamente de la fila seleccionada
                    int candidatoID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CandidatoID"].Value);

                    // Instancia del servicio BLL
                    CandidatosBLL candidatosService = new CandidatosBLL(connectionString);

                    // Eliminar candidato
                    candidatosService.EliminarCandidato(candidatoID);

                    // Refrescar el DataGridView
                    dataGridView1.DataSource = candidatosService.ObtenerCandidatos();

                    MessageBox.Show("Candidato eliminado correctamente.",
                                    "Eliminación exitosa",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Debe seleccionar un candidato para eliminar.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el candidato: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
            }


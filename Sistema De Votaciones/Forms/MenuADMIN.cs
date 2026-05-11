using Sistema_De_Votaciones.conexion;
using Sistemas_de_Prestamos.Forms;
using SistemaVotaciones.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_De_Votaciones.Forms
{
    public partial class MenuADMIN : Form
    {
        public MenuADMIN(frmUsuario usuario)
        {
            InitializeComponent();
        }

        public MenuADMIN()
        {
            InitializeComponent();
        }

        private void MenuADMIN_Load(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.ImageLocation = "https://cafam.edu.do/media/jmgdo3mh/logo-cafam.png";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Crear instancia del formulario de registro
            FrmLogin frm = new FrmLogin();

            // Mostrar el formulario de registro
            frm.Show();

            // Opcional: ocultar el login mientras tanto
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Crear instancia del formulario de registro
            frmUsuario frm = new frmUsuario();

            // Mostrar el formulario de registro
            frm.Show();

            // Opcional: ocultar el login mientras tanto
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Crear instancia del formulario de registro
            frmPlanchas frm = new frmPlanchas();

            // Mostrar el formulario de registro
            frm.Show();

            // Opcional: ocultar el login mientras tanto
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Crear instancia del formulario de registro
            frmCandidatos frm = new frmCandidatos();

            // Mostrar el formulario de registro
            frm.Show();

            // Opcional: ocultar el login mientras tanto
            this.Hide();
        }
    }
}

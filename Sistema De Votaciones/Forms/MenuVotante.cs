using Sistema_De_Votaciones.Forms;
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

namespace Sistema_De_Votaciones
{
    public partial class MenuVotante : Form
    {
        public MenuVotante()
        {
            InitializeComponent();
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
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

        }
    }
}

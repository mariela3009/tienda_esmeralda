using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TiendasEsmeralda
{
    public partial class Form2: Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close(); // Cierra Form2
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            frmAgregarProducto formAgregar = new frmAgregarProducto();
            formAgregar.ShowDialog();
        }
    }
}

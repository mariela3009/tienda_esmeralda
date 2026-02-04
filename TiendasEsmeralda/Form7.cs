using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace TiendasEsmeralda
{
    public partial class frmAgregarProducto: Form
    {
        private string connectionString = 
            @"Server=localhost\SQLEXPRESS;
            Database=SistemaInventario;
            Integrated Security=True;";
        public frmAgregarProducto()
        {

            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}

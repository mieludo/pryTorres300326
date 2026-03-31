using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTorres300326
{
    public partial class frmCafe : Form
    {
        public frmCafe()
        {
            InitializeComponent();
        }

        private void frmCafe_Load(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToString();

            


        }
    }
}

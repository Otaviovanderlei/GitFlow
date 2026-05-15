using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PacienteView
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }
        private void LoadControl(UserControl control)
        {
            panelConteudo.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelConteudo.Controls.Add(control);
        }
    }
}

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
    public partial class admin : Form
    {
        public admin()
        {
            InitializeComponent();
            ConfigurarLayout();
            AplicarTema();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBoxSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelLogin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            ConfigurarHover(btnConfirmar);

        }
        private void ConfigurarHover(Button btn)
        {
            btn.MouseEnter += (s, e) =>
                btn.BackColor = Color.FromArgb(0, 150, 255);

            btn.MouseLeave += (s, e) =>
                btn.BackColor = Color.FromArgb(0, 120, 215);
        }

        private void buttonEntrar_Click(object sender, EventArgs e)
        {

        }
    

        private Panel panelMain;

        private void ConfigurarLayout()
        {
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            panel1.BackColor = Color.FromArgb(220, 53, 69);

            panel2.BackColor = Color.FromArgb(24, 30, 54);

            panelLogin.BackColor = Color.White;
            panelLogin.BorderStyle = BorderStyle.FixedSingle;
        }

        private void EstiloBotao(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.BackColor = Color.FromArgb(24, 30, 54);
            btn.ForeColor = Color.White;

            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            btn.Height = 45;
            btn.Width = 190;

            btn.Cursor = Cursors.Hand;

            btn.TextAlign = ContentAlignment.MiddleLeft;

            btn.Padding = new Padding(15, 0, 0, 0);
        }

        private void HoverEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(220, 53, 69);
        }

        private void HoverLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(24, 30, 54);
        }

        private void AplicarTema()
        {
            EstiloBotao(btnDashboard);
            EstiloBotao(btnPaciente);
            EstiloBotao(btnMedicos);
            EstiloBotao(btnEspecialidade);
            EstiloBotao(btnHorarios);
            EstiloBotao(btnConsultas);
            EstiloBotao(btnFila);
            EstiloBotao(btnRelatorios);
            EstiloBotao(btnLogout);

            btnDashboard.MouseEnter += HoverEnter;
            btnDashboard.MouseLeave += HoverLeave;

            btnPaciente.MouseEnter += HoverEnter;
            btnPaciente.MouseLeave += HoverLeave;

            btnMedicos.MouseEnter += HoverEnter;
            btnMedicos.MouseLeave += HoverLeave;

            btnEspecialidade.MouseEnter += HoverEnter;
            btnEspecialidade.MouseLeave += HoverLeave;

            btnHorarios.MouseEnter += HoverEnter;
            btnHorarios.MouseLeave += HoverLeave;

            btnConsultas.MouseEnter += HoverEnter;
            btnConsultas.MouseLeave += HoverLeave;

            btnFila.MouseEnter += HoverEnter;
            btnFila.MouseLeave += HoverLeave;

            btnRelatorios.MouseEnter += HoverEnter;
            btnRelatorios.MouseLeave += HoverLeave;

            btnLogout.MouseEnter += HoverEnter;
            btnLogout.MouseLeave += HoverLeave;
        }
        private void ListarMedicos()
        {
            medicoRep repository = new medicoRep();

            DataTable dt = repository.ListarMedicos();

            dgvMedicos.DataSource = dt;

            dgvMedicos.BringToFront();
        }
        private void admin_Load(object sender, EventArgs e)
        {
            dgvMedicos.BorderStyle = BorderStyle.None;

            dgvMedicos.BackgroundColor = Color.White;

            dgvMedicos.DefaultCellStyle.SelectionBackColor =
                Color.IndianRed;

            dgvMedicos.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvMedicos.EnableHeadersVisualStyles = false;

            dgvMedicos.ColumnHeadersDefaultCellStyle.BackColor =
                Color.IndianRed;

            dgvMedicos.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvMedicos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvMedicos.RowTemplate.Height = 35;
            ListarMedicos();
        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
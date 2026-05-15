using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MinhaBiblioteca;

namespace PacienteView
{
    public partial class Form1 : Form
    {
        Paciente pacienteAtual;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            panelConvenio.Visible = true;
            panelLogin.Visible = false;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            panelLogin.Visible = true;
            panelCadastro.Visible = false;
            panelLogin.BringToFront();
            
        }

        //panel-cadastro

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            PacienteBLL.ValidarNome(txtNome.Text);
            if (Erro.getErro())
            {
                txtErro.Text = $"{Erro.getMsg()}";
                label15.Text = "*";
            }
            else
            {
                label15.Text = "";
                txtErro.Text = "";
            }
        }

        private void txtDataNascimento_TextChanged(object sender, EventArgs e)
        {
            PacienteBLL.ValidarData(txtDataNascimento.Text);
            if (Erro.getErro())
            {
                txtErro.Text = $"{Erro.getMsg()}";
                label18.Text = "*";
            }
            else
            {
                label18.Text = "";
                txtErro.Text = "";
            }
        }

        private void txtTelefone_TextChanged(object sender, EventArgs e)
        {
            PacienteBLL.ValidarTelefone(txtTelefone.Text);
            if (Erro.getErro())
            {
                txtErro.Text = $"{Erro.getMsg()}";
                label20.Text = "*";
            }
            else
            {
                label20.Text = "";
                txtErro.Text = "";
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            PacienteBLL.ValidarEmail(txtEmail.Text);
            if (Erro.getErro())
            {
                txtErro.Text = $"{Erro.getMsg()}";
                label21.Text = "*";
            }
            else
            {
                label21.Text = "";
                txtErro.Text = "";
            }
        }

        private void txtCpf_TextChanged(object sender, EventArgs e)
        {
            PacienteBLL.ValidarCPF(txtCpf.Text);
            if (Erro.getErro())
            {
                txtErro.Text = $"{Erro.getMsg()}";
                label16.Text = "*";
            }
            else
            {
                label16.Text = "";
                txtErro.Text = "";
            }
        }

        private void txtCEP_TextChanged(object sender, EventArgs e)
        {
            PacienteBLL.ValidarCep(txtCEP.Text);
            if (Erro.getErro())
            {
                txtErro.Text = $"{Erro.getMsg()}";
                label17.Text = "*";
            }
            else
            {
                label17.Text = "";
                txtErro.Text = "";
            }
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {
            PacienteBLL.ValidarSenha(txtSenha.Text, txtConfirmaSenha.Text);
            if (Erro.getErro())
            {
                txtErro.Text = $"{Erro.getMsg()}";
                label19.Text = "*";
            }
            else
            {
                label19.Text = "";
                txtErro.Text = "";
            }
        }

        private void txtConfirmaSenha_TextChanged(object sender, EventArgs e)
        {

        }
        private void button4_Click(object sender, EventArgs e)
        {
            panelCadastro.Visible = false;
            panelCarteirinha.Visible = true;
        }
        private void button3_Click(object sender, EventArgs e)
        {


            pacienteAtual.setnome(txtNome.Text);
            pacienteAtual.setcpf(txtCpf.Text);
            pacienteAtual.settelefone(txtTelefone.Text);
            pacienteAtual.setemail(txtEmail.Text);
            pacienteAtual.setcep(txtCEP.Text);
            pacienteAtual.setsenha(txtSenha.Text);

            string confirmarSenha = txtConfirmaSenha.Text;

            PacienteBLL.ValidarPaciente(pacienteAtual, confirmarSenha);

            if (Erro.getErro())
            {
                MessageBox.Show(
                    Erro.getMsg(),
                    "Erro no cadastro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }
            txtCEP2.Text = pacienteAtual.getcep();
            txtRua.Text = pacienteAtual.getrua();
            txtBairro.Text = pacienteAtual.getbairro();
            txtCidade.Text = pacienteAtual.getcidade();
            txtEstado.Text = pacienteAtual.getestado();

            panelCadastro.Visible = false;
            panel1.Visible = true;
            panel1.BringToFront();


        }

        //panel-login
        private void button5_Click(object sender, EventArgs e)
        {
            panelLogin.Visible = false;
        }
        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            pacienteAtual = new Paciente();

            pacienteAtual.setconvenio("Multimed");
            panelConvenio.Visible = false;
            panelCarteirinha.Visible = true;
            panelCarteirinha.BringToFront();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            panelConvenio.Visible=false;
        }

        private void btnConfirmarCep_Click(object sender, EventArgs e)
        {
            pacienteAtual.setcep(txtCEP2.Text);
            pacienteAtual.setrua(txtRua.Text);
            pacienteAtual.setbairro(txtBairro.Text);
            pacienteAtual.setcidade(txtCidade.Text);
            pacienteAtual.setestado(txtEstado.Text);

            pacienteAtual.setnumero(textNumero.Text);
            pacienteAtual.settipoResidencia(cmbTipoResidencia.Text);
            pacienteAtual.setcomplemento(txtComplemento.Text);

            PacienteBLL.ConfirmarEnderecoECadastrar(pacienteAtual);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Paciente cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            panelConvenio.Visible = false;
            panelLogin.Visible = true;
            panelLogin.BringToFront();

        }

        private void btnVoltarCep_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panelCadastro.Visible = true;

        }

        private void txtCEP2_TextChanged_1(object sender, EventArgs e)
        {
            txtRua.Text = "";
            txtBairro.Text = "";
            txtCidade.Text = "";
            txtEstado.Text = "";

            txtErroCep.Text = "";

            if (!txtCEP2.MaskCompleted)
            {
                return;
            }

            pacienteAtual.setcep(txtCEP2.Text);

            PacienteBLL.BuscarEnderecoViaCep(pacienteAtual);

            if (Erro.getErro())
            {
                txtErroCep.Text = Erro.getMsg();
                return;
            }

            txtRua.Text = pacienteAtual.getrua();
            txtBairro.Text = pacienteAtual.getbairro();
            txtCidade.Text = pacienteAtual.getcidade();
            txtEstado.Text = pacienteAtual.getestado();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            panelCarteirinha.Visible = false;
            panelConvenio.Visible = true;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            pacienteAtual.setcarteirinha(txtCarteirinha.Text);

            panelCarteirinha.Visible = false;
            panelCadastro.Visible = true;
        }
    }
}

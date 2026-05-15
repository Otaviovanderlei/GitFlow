using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacienteView
{
    public class Paciente
    {
        private string nome;
        private string data_nascimento;
        private string telefone;
        private string email;
        private string cpf;
        private string cep;
        private string rua;
        private string bairro;
        private string cidade;
        private string estado;
        private string usuario;
        private string senha;
        private string numero;
        private string tipoResidencia;
        private string complemento;
        private string convenio;
        private string carteirinha;

        public void setnome(String _nome) { nome = _nome; }
        public void setdata_nascimento(String _data_nascimento) { data_nascimento = _data_nascimento; }
        public void settelefone(String _telefone) { telefone = _telefone; }
        public void setemail(String _email) { email = _email; }
        public void setcpf(String _cpf) { cpf = _cpf; }
        public void setcep(String _cep) { cep = _cep; }
        public void setrua(String _rua) { rua = _rua; }
        public void setbairro(String _bairro) { bairro = _bairro; }
        public void setcidade(String _cidade) { cidade = _cidade; }
        public void setestado(String _estado) { estado = _estado; }
        public void setnumero(String _numero) { numero = _numero; }
        public void settipoResidencia(String _tipoResidencia) { tipoResidencia = _tipoResidencia; }
        public void setcomplemento(String _complemento) { complemento = _complemento; }
        public void setconvenio(String _convenio) { convenio = _convenio; }
        public void setcarteirinha(String _carteirinha) { carteirinha = _carteirinha; }
        public void setusuario(String _usuario) { usuario = _usuario; }
        public void setsenha(String _senha) { senha = _senha; }

        public String getnome() { return nome; }
        public String getdata_nascimento() { return data_nascimento; }
        public String gettelefone() { return telefone; }
        public String getemail() { return email; }
        public String getcpf() { return cpf; }
        public String getcep() { return cep; }
        public String getrua() { return rua; }
        public String getbairro() { return bairro; }
        public String getcidade() { return cidade; }
        public String getestado() { return estado; }
        public String getnumero() { return numero; }
        public String gettipoResidencia() { return tipoResidencia; }
        public String getcomplemento() { return complemento; }
        public String getconvenio() { return convenio; }
        public String getcarteirinha() { return carteirinha; }
        public String getusuario() { return usuario; }
        public String getsenha() { return senha; }
    }


}

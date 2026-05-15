using MinhaBiblioteca;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace PacienteView
{
    public class PacienteBLL
    {
        public static void ValidaPreenchimento(string _dados)
        {
            if (string.IsNullOrWhiteSpace(_dados))
            {
                Erro.setMsg("Os campos devem ser preenchidos obrigatoriamente");
                return;
            }
        }
        public static void ValidarCPF(string cpf)
        {
            Erro.setErro(false);

            string cpfLimpo = cpf.Replace(".", "").Replace("-", "");

            if (cpfLimpo.Length == 0)
            {
                Erro.setMsg("O CPF é obrigatório");
                return;
            }

            if (!Regex.IsMatch(cpf, @"^\d{3}\.\d{3}\.\d{3}-\d{2}$"))
            {
                Erro.setMsg("Digite um CPF válido");
                return;
            }

            bool todosIguais = true;

            for (int i = 1; i < cpfLimpo.Length; i++)
            {
                if (cpfLimpo[i] != cpfLimpo[0])
                {
                    todosIguais = false;
                    break;
                }
            }

            if (todosIguais)
            {
                Erro.setMsg("CPF inválido");
                return;
            }

            int soma = 0;

            for (int i = 0; i < 9; i++)
            {
                soma += int.Parse(cpfLimpo[i].ToString()) * (10 - i);
            }

            int resto = soma % 11;
            int primeiroDigito = resto < 2 ? 0 : 11 - resto;

            if (primeiroDigito != int.Parse(cpfLimpo[9].ToString()))
            {
                Erro.setMsg("CPF inválido");
                return;
            }

            soma = 0;

            for (int i = 0; i < 10; i++)
            {
                soma += int.Parse(cpfLimpo[i].ToString()) * (11 - i);
            }

            resto = soma % 11;
            int segundoDigito = resto < 2 ? 0 : 11 - resto;

            if (segundoDigito != int.Parse(cpfLimpo[10].ToString()))
            {
                Erro.setMsg("CPF inválido");
                return;
            }
        }
        
        public static void ValidarData(string data)
        {
            Erro.setErro(false);
            string soNumeros = Regex.Replace(data, @"\D", "");
            if (soNumeros.Length==0)
            {
                Erro.setMsg("A Data de nascimento é obrigatoria!");
                return;
            }
            if (!Regex.IsMatch(data, @"^\d{2}/\d{2}/\d{4}$")) 
            {
                Erro.setMsg("Digite uma Data valida");
                return;            
            }
            DateTime dataConvertida;
            bool datValida = DateTime.TryParseExact(data, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dataConvertida);
            if (!datValida) 
            {
                Erro.setMsg("Digite uma Data existente");
                return;
            }
        }
        public static void ValidarNome(string nome)
        {
            Erro.setErro(false);

            if (string.IsNullOrWhiteSpace(nome))
            {
                Erro.setMsg("O Nome é obrigatorio!");
                return;
            }
            bool temNumero = false;
            for (int i = 0; i < nome.Length; i++)
            {
                if (char.IsDigit(nome[i])) { temNumero = true; break;}
            }
            if (temNumero == true)
            {
                Erro.setMsg("O Nome nao deve conter numeros!");
            }
        }
        public static void ValidarEmail(string email)
        {
            Erro.setErro(false);

            if (string.IsNullOrWhiteSpace(email))
            {
                Erro.setMsg("O CEP é obrigatorio!");
                return;
            }
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Erro.setMsg("Digite um e-mail válido");
                return;
            }
        }

        public static void ValidarTelefone(string telefone)
        {
            Erro.setErro(false);

            if (string.IsNullOrWhiteSpace(telefone))
            {
                Erro.setMsg("O telefone é obrigatorio!");
                return;
            }
            if (!Regex.IsMatch(telefone, @"^\(\d{2}\) \d{5}-\d{4}$"))
            {
                Erro.setMsg("Digite um telefone válido");
                return;
            }
        }

        public static void ValidarCep(string cep)
        {
            Erro.setErro(false);

            if (string.IsNullOrWhiteSpace(cep))
            {
                Erro.setMsg("O CEP é obrigatorio!");
                return;
            }
            if (!Regex.IsMatch(cep, "^\\d{5}-\\d{3}$"))
            {
                Erro.setMsg("Digite um CEP válido");
                return;
            }

        }

        public static void ValidarSenha(string senha, string confirmarSenha)
        {
            Erro.setErro(false);

            if (senha.Length < 6)
            {
                Erro.setMsg("A senha deve ter no mínimo 6 caracteres");
                return;
            }

            if (senha != confirmarSenha)
            {
                Erro.setMsg("As senhas não conferem");
                return;
            }
            
        }

        public static void BuscarEnderecoViaCep(Paciente paciente)
        {
            Erro.setErro(false);

            ValidarCep(paciente.getcep());

            if (Erro.getErro())
            {
                return;
            }

            try
            {
                EnderecoViaCep endereco = ServicoViaCep.BuscarEndereco(paciente.getcep());

                if (endereco == null || endereco.Erro)
                {
                    Erro.setMsg("CEP não encontrado");
                    return;
                }

                paciente.setrua(endereco.Rua);
                paciente.setbairro(endereco.Bairro);
                paciente.setcidade(endereco.Cidade);
                paciente.setestado(endereco.Estado);
            }
            catch
            {
                Erro.setMsg("Erro ao consultar o CEP");
                return;
            }
        }

        public static void ValidarPaciente(Paciente paciente, string confirmarSenha)
        {
            Erro.setErro(false);

            ValidaPreenchimento(paciente.getnome());
            ValidaPreenchimento(paciente.getcpf());
            ValidaPreenchimento(paciente.gettelefone());
            ValidaPreenchimento(paciente.getemail());
            ValidaPreenchimento(paciente.getcep());
            
            ValidaPreenchimento(paciente.getsenha());
            ValidaPreenchimento(confirmarSenha);

            if (Erro.getErro()) return;

            ValidarEmail(paciente.getemail());
            ValidarTelefone(paciente.gettelefone());
            ValidarCep(paciente.getcep());
            ValidarSenha(paciente.getsenha(), confirmarSenha);

            if (Erro.getErro()) return;

            BuscarEnderecoViaCep(paciente);

            if (Erro.getErro()) return;
        }
        public static void ConfirmarEnderecoECadastrar(Paciente paciente)
        {
            Erro.setErro(false);

            ValidaPreenchimento(paciente.getcep());
            ValidaPreenchimento(paciente.getrua());
            ValidaPreenchimento(paciente.getbairro());
            ValidaPreenchimento(paciente.getcidade());
            ValidaPreenchimento(paciente.getestado());
            ValidaPreenchimento(paciente.getnumero());
            ValidaPreenchimento(paciente.gettipoResidencia());

            if (Erro.getErro())
            {
                return;
            }

            // Aqui futuramente você pode criptografar a senha antes de salvar
            // paciente.setsenha(Criptografia.GerarHash(paciente.getsenha()));

            //PacienteDAL.InserirPaciente(paciente);
        }
    }
}

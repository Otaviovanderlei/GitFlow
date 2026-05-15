using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MinhaBiblioteca;
using System.Data.SqlClient;
using System.Globalization;
using System.Data;

namespace PacienteView
{
    internal class PacienteDAL
    {
        public static void InserirPaciente(Paciente paciente)
        {
            SqlConnection conexao = Conexao.GetConexao();

            conexao.Open();

            SqlTransaction transacao = conexao.BeginTransaction();

            try
            {
                int cdCadastro = InserirCadastro(paciente, conexao, transacao);

                InserirPacienteDados(paciente, cdCadastro, conexao, transacao);

                InserirEndereco(paciente, cdCadastro, conexao, transacao);

                transacao.Commit();

                Erro.setErro(false);
            }
            catch (Exception ex)
            {
                transacao.Rollback();

                Erro.setMsg("Erro ao cadastrar paciente: " + ex.Message);
            }
            finally
            {
                conexao.Close();
            }
        }

        private static int InserirCadastro(Paciente paciente, SqlConnection conexao, SqlTransaction transacao)
        {
            string sql = @"
                INSERT INTO Cadastro
                (
                    nm_Usuario,
                    cd_Email,
                    cd_Telefone,
                    cd_Senha,
                    nm_TipoUsuario,
                    status,
                    dt_Cadastro
                )
                VALUES
                (
                    @nm_Usuario,
                    @cd_Email,
                    @cd_Telefone,
                    @cd_Senha,
                    @nm_TipoUsuario,
                    @status,
                    GETDATE()
                );

                SELECT SCOPE_IDENTITY();
            ";

            SqlCommand comando = new SqlCommand(sql, conexao, transacao);

            comando.Parameters.Add("@nm_Usuario", SqlDbType.VarChar, 150).Value = paciente.getnome();
            comando.Parameters.Add("@cd_Email", SqlDbType.VarChar, 150).Value = paciente.getemail();
            comando.Parameters.Add("@cd_Telefone", SqlDbType.VarChar, 20).Value = paciente.gettelefone();
            comando.Parameters.Add("@cd_Senha", SqlDbType.VarChar, 255).Value = paciente.getsenha();
            comando.Parameters.Add("@nm_TipoUsuario", SqlDbType.VarChar, 20).Value = "PACIENTE";
            comando.Parameters.Add("@status", SqlDbType.Bit).Value = true;

            int cdCadastro = Convert.ToInt32(comando.ExecuteScalar());

            return cdCadastro;
        }

        private static void InserirPacienteDados(Paciente paciente, int cdCadastro, SqlConnection conexao, SqlTransaction transacao)
        {
            string sql = @"
                INSERT INTO Paciente
                (
                    cd_Cadastro,
                    cd_Cpf,
                    dt_Nascimento,
                    nm_Convenio,
                    cd_Carteirinha,
                    status
                )
                VALUES
                (
                    @cd_Cadastro,
                    @cd_Cpf,
                    @dt_Nascimento,
                    @nm_Convenio,
                    @cd_Carteirinha,
                    @status
                );
            ";

            SqlCommand comando = new SqlCommand(sql, conexao, transacao);

            DateTime dataNascimento = DateTime.ParseExact(
                paciente.getdata_nascimento(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture
            );

            comando.Parameters.Add("@cd_Cadastro", SqlDbType.Int).Value = cdCadastro;
            comando.Parameters.Add("@cd_Cpf", SqlDbType.VarChar, 14).Value = paciente.getcpf();
            comando.Parameters.Add("@dt_Nascimento", SqlDbType.Date).Value = dataNascimento;

            if (string.IsNullOrWhiteSpace(paciente.getconvenio()))
            {
                comando.Parameters.Add("@nm_Convenio", SqlDbType.VarChar, 100).Value = DBNull.Value;
            }
            else
            {
                comando.Parameters.Add("@nm_Convenio", SqlDbType.VarChar, 100).Value = paciente.getconvenio();
            }

            if (string.IsNullOrWhiteSpace(paciente.getcarteirinha()))
            {
                comando.Parameters.Add("@cd_Carteirinha", SqlDbType.VarChar, 50).Value = DBNull.Value;
            }
            else
            {
                comando.Parameters.Add("@cd_Carteirinha", SqlDbType.VarChar, 50).Value = paciente.getcarteirinha();
            }

            comando.Parameters.Add("@status", SqlDbType.Bit).Value = true;

            comando.ExecuteNonQuery();
        }

        private static void InserirEndereco(Paciente paciente, int cdCadastro, SqlConnection conexao, SqlTransaction transacao)
        {
            string sql = @"
                INSERT INTO Endereco
                (
                    cd_Cadastro,
                    cd_Cep,
                    nm_Rua,
                    cd_Numero,
                    ds_Complemento,
                    nm_Bairro,
                    nm_Cidade,
                    sg_Estado
                )
                VALUES
                (
                    @cd_Cadastro,
                    @cd_Cep,
                    @nm_Rua,
                    @cd_Numero,
                    @ds_Complemento,
                    @nm_Bairro,
                    @nm_Cidade,
                    @sg_Estado
                );
            ";

            SqlCommand comando = new SqlCommand(sql, conexao, transacao);

            comando.Parameters.Add("@cd_Cadastro", SqlDbType.Int).Value = cdCadastro;
            comando.Parameters.Add("@cd_Cep", SqlDbType.VarChar, 9).Value = paciente.getcep();
            comando.Parameters.Add("@nm_Rua", SqlDbType.VarChar, 150).Value = paciente.getrua();
            comando.Parameters.Add("@cd_Numero", SqlDbType.VarChar, 10).Value = paciente.getnumero();

            if (string.IsNullOrWhiteSpace(paciente.getcomplemento()))
            {
                comando.Parameters.Add("@ds_Complemento", SqlDbType.VarChar, 200).Value = DBNull.Value;
            }
            else
            {
                comando.Parameters.Add("@ds_Complemento", SqlDbType.VarChar, 200).Value = paciente.getcomplemento();
            }

            comando.Parameters.Add("@nm_Bairro", SqlDbType.VarChar, 100).Value = paciente.getbairro();
            comando.Parameters.Add("@nm_Cidade", SqlDbType.VarChar, 100).Value = paciente.getcidade();
            comando.Parameters.Add("@sg_Estado", SqlDbType.VarChar, 2).Value = paciente.getestado();

            comando.ExecuteNonQuery();
        }
    }
}

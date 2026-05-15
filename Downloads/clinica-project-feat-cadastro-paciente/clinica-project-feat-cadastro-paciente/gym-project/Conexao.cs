using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacienteView
{
    class Conexao
    {
        private static string stringConexao = @"Data Source=localhost;Initial Catalog=ClinicaBD;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConexao()
        {
            return new SqlConnection(stringConexao);
        }
    }
}

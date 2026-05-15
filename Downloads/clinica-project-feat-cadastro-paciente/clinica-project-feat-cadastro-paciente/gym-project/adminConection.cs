using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacienteView
{
    internal class adminConection
    {
        private string conexao =
        @"Server=localhost\SQLEXPRESS;
              Database=ClinicaBD;
              Trusted_Connection=True;";

        public SqlConnection Conectar()
        {
            return new SqlConnection(conexao);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacienteView
{
   class medicoRep
    {
        public DataTable ListarMedicos()
        {
            string sql = @"
        SELECT
            m.cd_Medico,
            c.nm_Usuario,
            m.cd_Crm,
            e.nm_Especialidade,
            m.ic_MedicoAtivo
        FROM Medico m

        INNER JOIN Cadastro c
            ON m.cd_Cadastro = c.cd_Cadastro

        INNER JOIN Especialidade e
            ON m.cd_Especialidade = e.cd_Especialidade";

            SqlConnection conn =
                new adminConection().Conectar();

            SqlDataAdapter da =
                new SqlDataAdapter(sql, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacienteView
{
    internal class medico
    {
        public class Medico
        {
            public int CdMedico { get; set; }

            public string Nome { get; set; }

            public string CRM { get; set; }

            public string Especialidade { get; set; }

            public bool Ativo { get; set; }
        }
    }
}

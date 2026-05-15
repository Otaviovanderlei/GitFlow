using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PacienteView
{
    internal class ServicoViaCep
    {
        public static EnderecoViaCep BuscarEndereco(string cep)
        {
            cep = cep.Replace("-", "").Trim();

            string url = "https://viacep.com.br/ws/" + cep + "/json/";

            using (WebClient client = new WebClient())
            {
                string json = client.DownloadString(url);

                EnderecoViaCep endereco = JsonConvert.DeserializeObject<EnderecoViaCep>(json);

                return endereco;
            }
        }
    }
}


using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Proyecto_prestamo
{
    public class CedulaService
    {
        public async Task<JObject> ConsultarAsync(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                throw new Exception("Escribe una cédula.");

            cedula = cedula.Replace("-", "").Trim();

            if (cedula.Length != 11)
                throw new Exception("La cédula debe tener 11 dígitos.");

            using (HttpClient cliente = new HttpClient())
            {
                string url = "https://api.digital.gob.do/v3/cedulas/"
                           + Uri.EscapeDataString(cedula)
                           + "/validate";

                cliente.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json")
                );

                HttpResponseMessage respuesta =
                    await cliente.GetAsync(url);

                string contenido =
                    await respuesta.Content.ReadAsStringAsync();

                if (!respuesta.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "HTTP: " + (int)respuesta.StatusCode +
                        "\n" + contenido
                    );
                }

                return JObject.Parse(contenido);
            }
        }
    }
}

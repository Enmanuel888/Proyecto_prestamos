
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Proyecto_prestamo
{
    public class RncService
    {
        private readonly HttpClient _httpClient;

        public RncService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ConsultaRncResponse> ConsultarAsync(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
                throw new ArgumentException("Debe indicar una cédula o RNC.");

            string identificacion = numero
                .Replace("-", "")
                .Replace(" ", "")
                .Trim();

            if (!identificacion.All(char.IsDigit))
                throw new ArgumentException("Solo se permiten números.");

            if (identificacion.Length != 9 &&
                identificacion.Length != 11)
                throw new ArgumentException(
                    "El RNC debe tener 9 dígitos o la cédula 11 dígitos.");

            // Consulta mediante GET
            string url = "api/consulta?rnc=" + identificacion;

            using (var respuesta = await _httpClient.GetAsync(url))
            {
                string respuestaJson =
                    await respuesta.Content.ReadAsStringAsync();

                if (!respuesta.IsSuccessStatusCode)
                    throw new Exception(
                        "Error HTTP: " + respuesta.StatusCode +
                        ". " + respuestaJson);

                var resultado =
                    JsonConvert.DeserializeObject<ConsultaRncResponse>(
                        respuestaJson);

                if (resultado == null)
                    throw new Exception("Respuesta inválida de MegaPlus.");

                if (resultado.Error)
                    throw new Exception(resultado.Mensaje);

                return resultado;
            }
        }
    }
}

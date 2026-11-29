
using Newtonsoft.Json;

namespace Proyecto_prestamo
{
    public class ConsultaRncResponse
    {
        [JsonProperty("error")]
        public bool Error { get; set; }

        [JsonProperty("codigo_http")]
        public int CodigoHttp { get; set; }

        [JsonProperty("mensaje")]
        public string Mensaje { get; set; }

        [JsonProperty("cedula_rnc")]
        public string CedulaRnc { get; set; }

        [JsonProperty("nombre_razon_social")]
        public string NombreRazonSocial { get; set; }

        [JsonProperty("nombre_comercial")]
        public string NombreComercial { get; set; }

        [JsonProperty("categoria")]
        public string Categoria { get; set; }

        [JsonProperty("regimen_de_pagos")]
        public string RegimenDePagos { get; set; }

        [JsonProperty("estado")]
        public string Estado { get; set; }

        [JsonProperty("actividad_economica")]
        public string ActividadEconomica { get; set; }

        [JsonProperty("administracion_local")]
        public string AdministracionLocal { get; set; }

        [JsonProperty("facturador_electronico")]
        public string FacturadorElectronico { get; set; }

        [JsonProperty("licencias_de_comercializacion_de_vhm")]
        public string LicenciasComercializacion { get; set; }

        [JsonProperty("rnc_consultado")]
        public string RncConsultado { get; set; }
    }
}

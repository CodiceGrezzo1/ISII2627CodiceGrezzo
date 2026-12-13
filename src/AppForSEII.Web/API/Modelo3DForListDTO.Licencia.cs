namespace AppForSEII.Web.API
{
    
    public partial class Modelo3DForListDTO
    {
        [Newtonsoft.Json.JsonProperty("licenciaNombre", Required = Newtonsoft.Json.Required.Default, NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
        public string? LicenciaNombre { get; set; }

        [Newtonsoft.Json.JsonProperty("licenciaFechaExpiracion", Required = Newtonsoft.Json.Required.Default, NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
        public System.DateTimeOffset? LicenciaFechaExpiracion { get; set; }
    }
}
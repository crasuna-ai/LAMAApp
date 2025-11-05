using System.Text.Json.Serialization;

namespace LAMAApp.Shared
{
    public class Miembro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string Celular { get; set; } = null!;
        public string CorreoElectronico { get; set; } = null!;
        public DateTime FechaIngreso { get; set; }
        public string Direccion { get; set; } = null!;

        [JsonPropertyName("member")]
        public int Member { get; set; }

        public string Cargo { get; set; } = null!;
        public string Rango { get; set; } = null!;
        public string Estatus { get; set; } = null!;
        public DateTime FechaNacimiento { get; set; }
        public string Cedula { get; set; } = null!;
        public string RH { get; set; } = null!;
        public string EPS { get; set; } = null!;
        public string Padrino { get; set; } = null!;
        public string Foto { get; set; } = null!;
        public string ContactoEmergencia { get; set; } = null!;
        public string Ciudad { get; set; } = null!;
        public string Moto { get; set; } = null!;

        [JsonPropertyName("anoModelo")]
        public int? AnoModelo { get; set; }

        public string Marca { get; set; } = null!;
        public int? CilindrajeCC { get; set; }
        public string PlacaMatricula { get; set; } = null!;
        public DateTime? FechaExpedicionLicenciaConduccion { get; set; }
        public DateTime? FechaExpedicionSOAT { get; set; }
    }
}

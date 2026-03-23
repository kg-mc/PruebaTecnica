using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.web.ViewModels
{
    public class UserProfileModel
    {
     
        public string NombreCompleto => $"{Nombres} {ApellidoPaterno} {ApellidoMaterno}";
        public string Cargo { get; set; } = "Administrador de Recursos";
        public string Institucion { get; set; } = "011 Ministerio de Salud";
        public bool EstaActivo { get; set; } = true;

        public string Nombres { get; set; } = "July Camila";
        public string ApellidoPaterno { get; set; } = "Mendoza";
        public string ApellidoMaterno { get; set; } = "Quispe";

        public string TipoDocumento { get; set; } = "DNI";
        public string NumeroDocumento { get; set; } = "07079879";

        [DisplayFormat(DataFormatString = "{0:dd / MM / yyyy}")]
        public DateTime FechaNacimiento { get; set; } = new DateTime(1944, 4, 15);

        public string Nacionalidad { get; set; } = "Peruana";
        public string Sexo { get; set; } = "Femenino";

        [EmailAddress]
        public string CorreoPrincipal { get; set; } = "test@minsa.gob.pe";
        public string? CorreoSecundario { get; set; }

        public string TelefonoMovil { get; set; } = "+51 999 999 999";
        public string? TelefonoSecundario { get; set; }

        public string TipoContratacion { get; set; } = "CAS";

        [DisplayFormat(DataFormatString = "{0:dd / MM / yyyy}")]
        public DateTime FechaContratacion { get; set; } = new DateTime(2015, 3, 9);
    }
}

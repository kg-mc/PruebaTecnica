namespace PruebaTecnica.web.Entities
{using System.ComponentModel.DataAnnotations;
    public class User
    {
        public int UserId { get; set; }

        public required string Username { get; set; }

        public required string NombreCompleto { get; set; }
        public required string Email { get; set; }

        public required string PasswordHash { get; set; }
        public int CVF { get; set; } = 0;
        public DateTime? BloqueadoHasta { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.web.ViewModels
{
    public class RegisterViewModel : IValidatableObject
    {
        [Display(Name = "Tipo de documento")]
        [Required(ErrorMessage ="Seleccione el tipo de documento")]
        public required string TipoDocumento { get; set; }

        [Required(ErrorMessage ="El numero de documento es obligatorio")]
        [Display(Name ="Número de documento")]
        public required string NumeroDocumento { get; set; }

        [Display(Name = "Nombre Completo")]
        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        public required string NombreCompleto { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
        [Display(Name = "Correo electrónico")]
        [Required(ErrorMessage = "El correo electronico es obligatorio")]
        public required string Email { get; set; }
            
        [Display(Name = "Contraseña")]
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public required string Password { get; set; }

        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar Contraseña")]
        [Required(ErrorMessage ="Debe confirmar su contraseña")]
        public required string ConfirmPassword { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (NumeroDocumento != null && !NumeroDocumento.All(char.IsDigit))
                {
                yield return new ValidationResult("El documento solo debe contener números", new[] { nameof(NumeroDocumento) });
                }
                if (TipoDocumento == "DNI" && NumeroDocumento?.Length != 8)
            {
                yield return new ValidationResult("El DNI debe tener 8 dígitos", new[] { nameof(NumeroDocumento) }
                );
            }

            if (TipoDocumento == "CE" && NumeroDocumento?.Length != 9)
            {
                yield return new ValidationResult("El Carnet de Extranjería debe tener 9 dígitos", new[] { nameof(NumeroDocumento) }
                );
            }
        }
}
}

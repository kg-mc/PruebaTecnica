using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.web.ViewModels
{
    public class LoginViewModel : IValidatableObject
    {
        public required string TipoDocumento { get; set; }

        [Required(ErrorMessage = "El numero de documento es obligatorio")]
        [Display(Name = "Número de documento")]
        public required string NumeroDocumento { get; set; }

        [Display(Name = "Contraseña")]
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public required string Password { get; set; }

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

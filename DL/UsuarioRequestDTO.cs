using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL
{
    public class UsuarioRequestDTO
    {
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "El teléfono es requerido")]
        [AndresFormat]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "El RFC es requerido")]
        [RegularExpression(
            @"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$",
            ErrorMessage = "El RFC debe tener formato válido (ej. AARR990101XXX)")]
        public string? RFC { get; set; }

        public List<DireccionRequestDTO> Direcciones { get; set; } = new();
    }
}

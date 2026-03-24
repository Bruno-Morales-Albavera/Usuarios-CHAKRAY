using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL
{
    public class UsuarioPatchRequestDTO
    {
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string? Email { get; set; }

        public string? Nombre { get; set; }

        [AndresFormat(PermitirNulo = true)]
        public string? Telefono { get; set; }

        public string? Password { get; set; }

        [RegularExpression(
            @"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$",
            ErrorMessage = "El RFC debe tener formato válido")]
        public string? RFC { get; set; }
    }
}

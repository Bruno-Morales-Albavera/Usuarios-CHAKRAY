using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL
{
    public class DireccionRequestDTO
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La calle es requerida")]
        public string Calle { get; set; } = string.Empty;

        [Required(ErrorMessage = "El código de país es requerido")]
        public string CodigoPais { get; set; } = string.Empty;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Usuario
    {
        public Guid IdUsuario { get; set; }
        public string? Email { get; set; }
        public string? Nombre { get; set; }
        public string? Telefono { get; set; }
        public string? Password { get; set; }
        public string? RFC { get; set; }
        public string? FechaCreacion { get; set; }
        public List<Direccion>? Direcciones { get; set; }
    }
}

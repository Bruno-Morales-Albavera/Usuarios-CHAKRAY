using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DL
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class AndresFormatAttribute : ValidationAttribute
    {
        public bool PermitirNulo { get; set; } = false;

        private static readonly Regex RegexTelefono = new(@"^(\+\d{1,3}[\s\-]?)?[\d\s\-]{10,}$",RegexOptions.Compiled);

        protected override ValidationResult? IsValid(
            object? value, ValidationContext contexto)
        {
            string? telefono = value as string;

            if (string.IsNullOrEmpty(telefono))
                return PermitirNulo
                    ? ValidationResult.Success
                    : new ValidationResult("El teléfono es requerido");

            string soloDigitos = Regex.Replace(telefono, @"\D", "");
            string digitosLocales = soloDigitos.Length > 10 ? soloDigitos[^10..]: soloDigitos;

            if (digitosLocales.Length != 10)
                return new ValidationResult(
                    "El teléfono debe tener exactamente 10 dígitos locales (AndresFormat)");

            if (!RegexTelefono.IsMatch(telefono))
                return new ValidationResult(
                    "Formato de teléfono inválido (AndresFormat). Ejemplo: +1 5512345678");

            return ValidationResult.Success;
        }
    }
}

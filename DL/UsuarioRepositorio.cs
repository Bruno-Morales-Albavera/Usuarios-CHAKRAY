using ML;
using System.Security.Cryptography;
using System.Text;

namespace DL
{
    public class UsuarioRepositorio
    {
        public static readonly List<Usuario> Usuarios = new();

        static UsuarioRepositorio()
        {
            Seed();
        }

        private static void Seed()
        {
            var zonaHoraria = TimeZoneInfo.FindSystemTimeZoneById("Indian/Antananarivo");

            Usuario Crear(string email, string nombre, string telefono, string rfc) => new()
            {
                IdUsuario = Guid.NewGuid(),
                Email = email,
                Nombre = nombre,
                Telefono = telefono,
                Password = Encriptacion.Encriptar("pass@word1"),
                RFC = rfc,
                FechaCreacion = TimeZoneInfo
                                    .ConvertTimeFromUtc(DateTime.UtcNow, zonaHoraria)
                                    .ToString("dd-MM-yyyy HH:mm"),
                Direcciones = new List<Direccion>
            {
                new() { IdDireccion = 1, Nombre = "trabajo",
                        Calle = "Calle No. 1", CodigoPais = "UK" },
                new() { IdDireccion = 2, Nombre = "casa",
                        Calle = "Calle No. 2", CodigoPais = "AU" }
            }
            };

            Usuarios.Add(Crear("user1@mail.com", "user1", "+1 5555555555", "AARR990101XXX"));
            Usuarios.Add(Crear("user2@mail.com", "user2", "+1 5555555556", "BBRR990202YYY"));
            Usuarios.Add(Crear("user3@mail.com", "user3", "+1 5555555557", "CCRR990303ZZZ"));
        }        
    }
}


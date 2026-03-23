using ML;
using System.Security.Cryptography;
using System.Text;

namespace DL
{
    public class UsuarioRepositorio
    {
        private static readonly List<Usuario> _usuarios = new();
        private static int _contadorId = 1;

        static UsuarioRepositorio()
        {
            Seed();
        }

        private static void Seed()
        {
            var zonaHoraria = TimeZoneInfo.FindSystemTimeZoneById("Indian/Antananarivo");

            Usuario Crear(string email, string nombre, string telefono, string rfc) => new()
            {
                IdUsuario = _contadorId++,
                Email = email,
                Nombre = nombre,
                Telefono = telefono,
                Password = Encriptar("7c4a8d09ca3762af61e59520943dc26494f8941b"),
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

            _usuarios.Add(Crear("user1@mail.com", "user1", "+1 5555555555", "AARR990101XXX"));
            _usuarios.Add(Crear("user2@mail.com", "user2", "+1 5555555556", "BBRR990202YYY"));
            _usuarios.Add(Crear("user3@mail.com", "user3", "+1 5555555557", "CCRR990303ZZZ"));
        }

        public static List<Usuario> ObtenerTodos() => _usuarios.ToList();

        public static Usuario? ObtenerPorId(int id) =>
            _usuarios.FirstOrDefault(u => u.IdUsuario == id);

        public static Usuario? ObtenerPorRFC(string rfc) =>
            _usuarios.FirstOrDefault(u => u.RFC == rfc);

        public static bool ExisteRFC(string rfc) =>
            _usuarios.Any(u => u.RFC == rfc);

        public static bool ExisteRFC(string rfc, int excluirId) =>
            _usuarios.Any(u => u.RFC == rfc && u.IdUsuario != excluirId);

        public static int SiguienteId() => _contadorId++;

        public static void Agregar(Usuario usuario) => _usuarios.Add(usuario);

        public static void Eliminar(Usuario usuario) => _usuarios.Remove(usuario);

        public static string Encriptar(string texto)
        {
            byte[] clave = Encoding.UTF8.GetBytes("ChakraySecretKey1234567890ABCDEF");
            byte[] iv = new byte[16];

            using var aes = Aes.Create();
            aes.Key = clave;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var encriptador = aes.CreateEncryptor();
            var bytes = Encoding.UTF8.GetBytes(texto);
            var resultado = encriptador.TransformFinalBlock(bytes, 0, bytes.Length);
            return Convert.ToBase64String(resultado);
        }

        public static string Desencriptar(string textoCifrado)
        {
            byte[] clave = Encoding.UTF8.GetBytes("ChakraySecretKey1234567890ABCDEF");
            byte[] iv = new byte[16];

            using var aes = Aes.Create();
            aes.Key = clave;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var desencriptador = aes.CreateDecryptor();
            var bytes = Convert.FromBase64String(textoCifrado);
            var resultado = desencriptador.TransformFinalBlock(bytes, 0, bytes.Length);
            return Encoding.UTF8.GetString(resultado);
        }
    }
}


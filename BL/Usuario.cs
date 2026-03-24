using DL;
using ML;
using System.Security.Cryptography;
using System.Text;

namespace BL
{
    public class Usuario
    {

        public static List<ML.Usuario> ObtenerTodos() =>
            DL.UsuarioRepositorio.Usuarios.ToList();

        public static ML.Usuario? ObtenerPorId(Guid id) =>
            DL.UsuarioRepositorio.Usuarios.FirstOrDefault(u => u.IdUsuario == id);

        public static ML.Usuario? ObtenerPorRFC(string rfc) =>
            DL.UsuarioRepositorio.Usuarios.FirstOrDefault(u => u.RFC == rfc);

        public static bool ExisteRFC(string rfc) =>
            DL.UsuarioRepositorio.Usuarios.Any(u => u.RFC == rfc);

        public static bool ExisteRFC(string rfc, Guid excluirId) =>
            DL.UsuarioRepositorio.Usuarios.Any(u => u.RFC == rfc && u.IdUsuario != excluirId);     

        public static void Agregar(ML.Usuario usuario) =>
            DL.UsuarioRepositorio.Usuarios.Add(usuario);

        public static void Eliminar(ML.Usuario usuario) =>
            DL.UsuarioRepositorio.Usuarios.Remove(usuario);
        public static string Encriptar(string texto) =>
            ML.Encriptacion.Encriptar(texto);

        public static string Desencriptar(string textoCifrado) =>
            ML.Encriptacion.Desencriptar(textoCifrado);

        public static ML.Result GetAll(string? ordenarPor, string? filtro)
        {
            ML.Result result = new ML.Result();

            try
            {
                List<ML.Usuario> usuarios = ObtenerTodos();

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    ML.Result resultadoFiltro = AplicarFiltro(usuarios, filtro);
                    if (!resultadoFiltro.Correct)
                        return resultadoFiltro;

                    usuarios = (List<ML.Usuario>)resultadoFiltro.Object!;
                }

                if (!string.IsNullOrWhiteSpace(ordenarPor))
                {
                    ML.Result resultadoOrden = AplicarOrden(usuarios, ordenarPor);
                    if (!resultadoOrden.Correct)
                        return resultadoOrden;

                    usuarios = (List<ML.Usuario>)resultadoOrden.Object!;
                }

                result.Objects = usuarios
                    .Select(u => (object)QuitarPassword(u))
                    .ToList();

                result.Correct = result.Objects.Count > 0;

                if (!result.Correct)
                    result.ErrorMessage = "Sin registros encontrados";
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result Add(UsuarioRequestDTO dto)
        {
            ML.Result result = new ML.Result();

            try
            {
                if (ExisteRFC(dto.RFC))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El RFC ya existe";
                    return result;
                }

                TimeZoneInfo zonaHoraria = TimeZoneInfo.FindSystemTimeZoneById("Indian/Antananarivo");

                ML.Usuario usuario = new ML.Usuario
                {
                    IdUsuario = Guid.NewGuid(),
                    Email = dto.Email,
                    Nombre = dto.Nombre,
                    Telefono = dto.Telefono,
                    Password = Encriptar(dto.Password),
                    RFC = dto.RFC,
                    FechaCreacion = TimeZoneInfo
                                       .ConvertTimeFromUtc(DateTime.UtcNow, zonaHoraria)
                                       .ToString("dd-MM-yyyy HH:mm"),
                    Direcciones = dto.Direcciones.Select((d, i) => new ML.Direccion
                    {
                        IdDireccion = i + 1,
                        Nombre = d.Nombre,
                        Calle = d.Calle,
                        CodigoPais = d.CodigoPais
                    }).ToList()
                };

                Agregar(usuario);

                result.Object = QuitarPassword(usuario);
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result Update(Guid idUsuario, UsuarioPatchRequestDTO dto)
        {
            ML.Result result = new ML.Result();

            try
            {
                ML.Usuario? usuario = ObtenerPorId(idUsuario);

                if (usuario == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Usuario no encontrado";
                    return result;
                }

                if (dto.RFC != null && ExisteRFC(dto.RFC, idUsuario))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El RFC ya existe";
                    return result;
                }

                if (dto.Email != null) usuario.Email = dto.Email;
                if (dto.Nombre != null) usuario.Nombre = dto.Nombre;
                if (dto.Telefono != null) usuario.Telefono = dto.Telefono;
                if (dto.RFC != null) usuario.RFC = dto.RFC;
                if (dto.Password != null) usuario.Password = Encriptar(dto.Password);

                result.Object = QuitarPassword(usuario);
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result Delete(Guid idUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                ML.Usuario? usuario = ObtenerPorId(idUsuario);

                if (usuario == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Usuario no encontrado";
                    return result;
                }

                Eliminar(usuario);

                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }              

        // Helpres
        private static ML.Result AplicarFiltro(List<ML.Usuario> usuarios, string filtro)
        {
            ML.Result result = new ML.Result();

            try
            {
                string[] partes = filtro.Split('+', 3);

                if (partes.Length != 3)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Formato de filtro inválido. Ejemplo: nombre+co+user";
                    return result;
                }

                string campo = partes[0];
                string operador = partes[1];
                string valor = partes[2];

                List<ML.Usuario> filtrados = usuarios.Where(u =>
                {
                    string campovalor = campo switch
                    {
                        "email" => u.Email,
                        "nombre" => u.Nombre,
                        "telefono" => u.Telefono,
                        "rfc" => u.RFC,
                        "fecha_creacion" => u.FechaCreacion,
                        _ => string.Empty
                    };

                    return operador switch
                    {
                        "co" => campovalor.Contains(valor, StringComparison.OrdinalIgnoreCase),
                        "eq" => campovalor.Equals(valor, StringComparison.OrdinalIgnoreCase),
                        "sw" => campovalor.StartsWith(valor, StringComparison.OrdinalIgnoreCase),
                        "ew" => campovalor.EndsWith(valor, StringComparison.OrdinalIgnoreCase),
                        _ => false
                    };
                }).ToList();

                result.Object = filtrados;
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        private static ML.Result AplicarOrden(List<ML.Usuario> usuarios, string ordenarPor)
        {
            ML.Result result = new ML.Result();

            try
            {
                List<ML.Usuario> ordenados = ordenarPor switch
                {
                    "email" => usuarios.OrderBy(u => u.Email).ToList(),
                    "nombre" => usuarios.OrderBy(u => u.Nombre).ToList(),
                    "telefono" => usuarios.OrderBy(u => u.Telefono).ToList(),
                    "rfc" => usuarios.OrderBy(u => u.RFC).ToList(),
                    "fecha_creacion" => usuarios.OrderBy(u => u.FechaCreacion).ToList(),
                    _ => usuarios.OrderBy(u => u.IdUsuario).ToList()
                };

                result.Object = ordenados;
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        internal static ML.Usuario QuitarPassword(ML.Usuario u) => new()
        {
            IdUsuario = u.IdUsuario,
            Email = u.Email,
            Nombre = u.Nombre,
            Telefono = u.Telefono,
            Password = null,
            RFC = u.RFC,
            FechaCreacion = u.FechaCreacion,
            Direcciones = u.Direcciones
        };
    }
}
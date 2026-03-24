using DL;
using ML;
using System.Security.Cryptography;
using System.Text;

namespace BL
{
    public class Usuario
    {
        public static string Encriptar(string texto) =>
            Encriptacion.Encriptar(texto);

        public static string Desencriptar(string textoCifrado) =>
            Encriptacion.Desencriptar(textoCifrado);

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

        public static ML.Result GetAll(string? ordenarPor, string? filtro)
        {
            ML.Result result = new ML.Result();

            try
            {
                List<ML.Usuario> usuarios = DL.UsuarioRepositorio.Usuarios.ToList();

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

        public static ML.Result Add(UsuarioRequestDTO usuarioRequestdto)
        {
            ML.Result result = new ML.Result();

            try
            {
                if (DL.UsuarioRepositorio.Usuarios.Any(u => u.RFC == usuarioRequestdto.RFC))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El RFC ya existe";
                    return result;
                }

                TimeZoneInfo zonaHoraria = TimeZoneInfo.FindSystemTimeZoneById("Indian/Antananarivo");

                ML.Usuario usuario = new ML.Usuario
                {
                    IdUsuario = Guid.NewGuid(),
                    Email = usuarioRequestdto.Email,
                    Nombre = usuarioRequestdto.Nombre,
                    Telefono = usuarioRequestdto.Telefono,
                    Password = Encriptar(usuarioRequestdto.Password),
                    RFC = usuarioRequestdto.RFC,
                    FechaCreacion = TimeZoneInfo
                                       .ConvertTimeFromUtc(DateTime.UtcNow, zonaHoraria)
                                       .ToString("dd-MM-yyyy HH:mm"),
                    Direcciones = usuarioRequestdto.Direcciones.Select((d, i) => new ML.Direccion
                    {
                        IdDireccion = i + 1,
                        Nombre = d.Nombre,
                        Calle = d.Calle,
                        CodigoPais = d.CodigoPais
                    }).ToList()
                };

                DL.UsuarioRepositorio.Usuarios.Add(usuario);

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

        public static ML.Result Update(Guid idUsuario, UsuarioPatchRequestDTO usuarioPatchdto)
        {
            ML.Result result = new ML.Result();

            try
            {
                ML.Usuario? usuario = DL.UsuarioRepositorio.Usuarios
                                        .FirstOrDefault(u => u.IdUsuario == idUsuario);

                if (usuario == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Usuario no encontrado";
                    return result;
                }

                if (usuarioPatchdto.RFC != null && DL.UsuarioRepositorio.Usuarios
                                         .Any(u => u.RFC == usuarioPatchdto.RFC && u.IdUsuario != idUsuario))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El RFC ya existe";
                    return result;
                }

                if (usuarioPatchdto.Email != null) usuario.Email = usuarioPatchdto.Email;
                if (usuarioPatchdto.Nombre != null) usuario.Nombre = usuarioPatchdto.Nombre;
                if (usuarioPatchdto.Telefono != null) usuario.Telefono = usuarioPatchdto.Telefono;
                if (usuarioPatchdto.RFC != null) usuario.RFC = usuarioPatchdto.RFC;
                if (usuarioPatchdto.Password != null) usuario.Password = Encriptar(usuarioPatchdto.Password);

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
                ML.Usuario? usuario = DL.UsuarioRepositorio.Usuarios
                                        .FirstOrDefault(u => u.IdUsuario == idUsuario);

                if (usuario == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Usuario no encontrado";
                    return result;
                }

                DL.UsuarioRepositorio.Usuarios.Remove(usuario);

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

    }
}
using ML;

namespace BL
{
    public class Usuario
    {
        public static ML.Result GetAll(string? ordenarPor, string? filtro)
        {
            ML.Result result = new ML.Result();

            try
            {
                var usuarios = DL.UsuarioRepositorio.ObtenerTodos();

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    ML.Result? resultadoFiltro = AplicarFiltro(usuarios, filtro);
                    if (!resultadoFiltro.Correct)
                        return resultadoFiltro;

                    usuarios = (List<ML.Usuario>)resultadoFiltro.Object!;
                }

                if (!string.IsNullOrWhiteSpace(ordenarPor))
                {
                    ML.Result? resultadoOrden = AplicarOrden(usuarios, ordenarPor);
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
                if (DL.UsuarioRepositorio.ExisteRFC(dto.RFC))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El RFC ya existe";
                    return result;
                }

                var zonaHoraria = TimeZoneInfo.FindSystemTimeZoneById("Indian/Antananarivo");

                ML.Usuario usuario = new ML.Usuario
                {
                    IdUsuario = DL.UsuarioRepositorio.SiguienteId(),
                    Email = dto.Email,
                    Nombre = dto.Nombre,
                    Telefono = dto.Telefono,
                    Password = DL.UsuarioRepositorio.Encriptar(dto.Password),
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

                DL.UsuarioRepositorio.Agregar(usuario);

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

        public static ML.Result Update(int idUsuario, UsuarioPatchRequestDTO dto)
        {
            ML.Result result = new ML.Result();

            try
            {
                ML.Usuario? usuario = DL.UsuarioRepositorio.ObtenerPorId(idUsuario);

                if (usuario == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Usuario no encontrado";
                    return result;
                }

                if (dto.RFC != null && DL.UsuarioRepositorio.ExisteRFC(dto.RFC, idUsuario))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El RFC ya existe";
                    return result;
                }

                if (dto.Email != null) usuario.Email = dto.Email;
                if (dto.Nombre != null) usuario.Nombre = dto.Nombre;
                if (dto.Telefono != null) usuario.Telefono = dto.Telefono;
                if (dto.RFC != null) usuario.RFC = dto.RFC;
                if (dto.Password != null) usuario.Password = DL.UsuarioRepositorio
                                                                 .Encriptar(dto.Password);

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

        public static ML.Result Delete(int idUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                ML.Usuario? usuario = DL.UsuarioRepositorio.ObtenerPorId(idUsuario);

                if (usuario == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Usuario no encontrado";
                    return result;
                }

                DL.UsuarioRepositorio.Eliminar(usuario);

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

        public static ML.Result Login(string rfc, string password)
        {
            ML.Result result = new ML.Result();

            try
            {
                ML.Usuario? usuario = DL.UsuarioRepositorio.ObtenerPorRFC(rfc);

                if (usuario == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Credenciales inválidas";
                    return result;
                }

                string? passwordDesencriptada = DL.UsuarioRepositorio.Desencriptar(usuario.Password!);

                if (passwordDesencriptada != password)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Credenciales inválidas";
                    return result;
                }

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

                List<ML.Usuario>? filtrados = usuarios.Where(u =>
                {
                    string? campovalor = campo switch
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
                var ordenados = ordenarPor switch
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

        private static ML.Usuario QuitarPassword(ML.Usuario u) => new()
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
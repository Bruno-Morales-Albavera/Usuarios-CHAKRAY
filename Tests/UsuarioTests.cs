using ML;
using DL;

namespace Tests
{
    public class UsuarioTests
    {
        [Fact]
        public void ObtenerTodos_SinParametros_RegresaTresUsuarios()
        {
            ML.Result result = BL.Usuario.GetAll(null, null);

            Assert.True(result.Correct);
            Assert.NotNull(result.Objects);
            Assert.Equal(3, result.Objects.Count);
        }

        [Fact]
        public void ObtenerTodos_OrdenadoPorNombre_RegresaOrdenAscendente()
        {
            ML.Result result = BL.Usuario.GetAll("nombre", null);

            Assert.True(result.Correct);

            List<ML.Usuario> usuarios = result.Objects!
                .Select(o => (ML.Usuario)o)
                .ToList();

            List<string> nombres = usuarios.Select(u => u.Nombre).ToList();
            List<string> nombresOrdenados = nombres.OrderBy(n => n).ToList();

            Assert.Equal(nombresOrdenados, nombres);
        }

        [Fact]
        public void ObtenerTodos_FiltroNombreContiene_RegresaCoincidencias()
        {
            ML.Result result = BL.Usuario.GetAll(null, "nombre+co+user1");

            Assert.True(result.Correct);
            Assert.Single(result.Objects!);

            ML.Usuario usuario = (ML.Usuario)result.Objects![0];
            Assert.Equal("user1", usuario.Nombre);
        }

        [Fact]
        public void ObtenerTodos_FiltroEmailTerminaEn_RegresaCoincidencias()
        {
            ML.Result result = BL.Usuario.GetAll(null, "email+ew+mail.com");

            Assert.True(result.Correct);
            Assert.Equal(3, result.Objects!.Count);
        }

        [Fact]
        public void ObtenerTodos_FiltroRFCIgualA_RegresaUnUsuario()
        {
            ML.Result result = BL.Usuario.GetAll(null, "rfc+eq+AARR990101XXX");

            Assert.True(result.Correct);
            Assert.Single(result.Objects!);
        }

        [Fact]
        public void ObtenerTodos_PasswordNula_EnRespuesta()
        {
            ML.Result result = BL.Usuario.GetAll(null, null);

            Assert.True(result.Correct);

            List<ML.Usuario> usuarios = result.Objects!
                .Select(o => (ML.Usuario)o)
                .ToList();

            Assert.All(usuarios, u => Assert.Null(u.Password));
        }

        [Fact]
        public void ObtenerTodos_FiltroFormatoInvalido_RegresaError()
        {
            ML.Result result = BL.Usuario.GetAll(null, "formatoinvalido");

            Assert.False(result.Correct);
            Assert.NotNull(result.ErrorMessage);
        }

        [Fact]
        public void Agregar_UsuarioValido_RegresaCorrecto()
        {
            UsuarioRequestDTO dto = new UsuarioRequestDTO
            {
                Email = "user99@mail.com",
                Nombre = "user99",
                Telefono = "+1 5555555599",
                Password = "password123",
                RFC = "ZZZR990199AAA",
                Direcciones = new List<DireccionRequestDTO>()
            };

            ML.Result result = BL.Usuario.Add(dto);

            Assert.True(result.Correct);
            Assert.NotNull(result.Object);

            ML.Usuario usuario = (ML.Usuario)result.Object!;
            Assert.Null(usuario.Password);
            Assert.Equal("user99", usuario.Nombre);
        }

        [Fact]
        public void Agregar_RFCDuplicado_RegresaError()
        {
            UsuarioRequestDTO dto = new UsuarioRequestDTO
            {
                Email = "duplicado@mail.com",
                Nombre = "duplicado",
                Telefono = "+1 5555555500",
                Password = "password123",
                RFC = "AARR990101XXX"
            };

            ML.Result result = BL.Usuario.Add(dto);

            Assert.False(result.Correct);
            Assert.Contains("RFC", result.ErrorMessage);
        }

        [Fact]
        public void Actualizar_UsuarioExistente_RegresaCorrecto()
        {
            ML.Result resultTodos = BL.Usuario.GetAll(null, null);
            ML.Usuario primero = (ML.Usuario)resultTodos.Objects![0];

            UsuarioPatchRequestDTO dto = new UsuarioPatchRequestDTO
            {
                Nombre = "nombre actualizado"
            };

            ML.Result result = BL.Usuario.Update(primero.IdUsuario, dto);

            Assert.True(result.Correct);

            ML.Usuario actualizado = (ML.Usuario)result.Object!;
            Assert.Equal("nombre actualizado", actualizado.Nombre);
        }

        [Fact]
        public void Actualizar_IdInexistente_RegresaError()
        {
            Guid idUsuario = Guid.NewGuid();
            UsuarioPatchRequestDTO dto = new UsuarioPatchRequestDTO
            {
                Nombre = "no existe"
            };

            ML.Result result = BL.Usuario.Update(idUsuario, dto);

            Assert.False(result.Correct);
            Assert.Contains("no encontrado", result.ErrorMessage);
        }

        [Fact]
        public void Eliminar_UsuarioExistente_RegresaCorrecto()
        {
            ML.Result resultTodos = BL.Usuario.GetAll(null, null);
            int total = resultTodos.Objects!.Count;
            ML.Usuario ultimo = (ML.Usuario)resultTodos.Objects![total - 1];

            ML.Result result = BL.Usuario.Delete(ultimo.IdUsuario);

            Assert.True(result.Correct);

            ML.Result resultDespues = BL.Usuario.GetAll(null, null);
            Assert.Equal(total - 1, resultDespues.Objects!.Count);
        }

        [Fact]
        public void Eliminar_IdInexistente_RegresaError()
        {
            Guid idUsuario = Guid.NewGuid();
            ML.Result result = BL.Usuario.Delete(idUsuario);

            Assert.False(result.Correct);
            Assert.Contains("no encontrado", result.ErrorMessage);
        }

        [Fact]
        public void Login_CredencialesValidas_RegresaUsuario()
        {
            ML.Result result = BL.Auth.Login("AARR990101XXX","pass@word1");

            Assert.True(result.Correct);
            Assert.NotNull(result.Object);

            ML.Usuario usuario = (ML.Usuario)result.Object!;
            Assert.Null(usuario.Password);
            Assert.Equal("AARR990101XXX", usuario.RFC);
        }

        [Fact]
        public void Login_PasswordIncorrecta_RegresaError()
        {
            ML.Result result = BL.Auth.Login("AARR990101XXX", "passwordincorrecta");

            Assert.False(result.Correct);
            Assert.Contains("inválidas", result.ErrorMessage);
        }

        [Fact]
        public void Login_RFCInexistente_RegresaError()
        {
            ML.Result result = BL.Auth.Login("XXXX999999ZZZ", "cualquierpassword");

            Assert.False(result.Correct);
            Assert.Contains("inválidas", result.ErrorMessage);
        }
    }
}
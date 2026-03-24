using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using ML;
using DL;

namespace PL_API.Controllers
{
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost("/login")]
        public IActionResult Login([FromBody] LoginRequestDTO dto)
        {
            ML.Result resultLogin = BL.Auth.Login(dto.RFC, dto.Password);

            if (!resultLogin.Correct)
                return Unauthorized(new { mensaje = resultLogin.ErrorMessage });

            ML.Usuario usuario = (ML.Usuario)resultLogin.Object!;

            ML.Result resultToken = BL.Auth.GenerarToken(usuario, _config);

            if (!resultToken.Correct)
                return StatusCode(500, new { mensaje = resultToken.ErrorMessage });

            return Ok(new
            {
                token = (string)resultToken.Object!,
                nombre = usuario.Nombre,
                rfc = usuario.RFC
            });
        }
    }
}

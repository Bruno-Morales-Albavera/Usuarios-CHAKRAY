using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Auth
    {
        public static ML.Result GenerarToken(ML.Usuario usuario, IConfiguration config)
        {
            ML.Result result = new ML.Result();

            try
            {
                SymmetricSecurityKey clave = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

                SigningCredentials credenciales = new SigningCredentials(
                    clave, SecurityAlgorithms.HmacSha256);

                Claim[] claims = new[]
                {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name,           usuario.Nombre),
                new Claim("rfc",                     usuario.RFC)
            };

                JwtSecurityToken token = new JwtSecurityToken(
                    issuer: config["Jwt:Issuer"],
                    audience: config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(2),
                    signingCredentials: credenciales
                );

                result.Object = new JwtSecurityTokenHandler().WriteToken(token);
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
                ML.Usuario? usuario = DL.UsuarioRepositorio.Usuarios
                                .FirstOrDefault(u => u.RFC == rfc);

                if (usuario == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Credenciales inválidas";
                    return result;
                }

                string passwordEncriptada = Usuario.Encriptar(password);

                if (passwordEncriptada != usuario.Password)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Credenciales inválidas";
                    return result;
                }

                result.Object = Usuario.QuitarPassword(usuario);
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

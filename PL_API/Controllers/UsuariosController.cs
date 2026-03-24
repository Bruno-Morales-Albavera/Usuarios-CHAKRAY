using DL;
using Microsoft.AspNetCore.Mvc;
using ML;

namespace PL_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuariosController : ControllerBase
    {
        [HttpGet]
        public IActionResult ObtenerTodos(
            [FromQuery] string? ordenarPor,
            [FromQuery] string? filtro)
        {
            ML.Result result = BL.Usuario.GetAll(ordenarPor, filtro);

            if (!result.Correct)
                return BadRequest(new { mensaje = result.ErrorMessage });

            return Ok(result.Objects);
        }

        [HttpPost]
        public IActionResult Agregar([FromBody] UsuarioRequestDTO dto)
        {
            ML.Result result = BL.Usuario.Add(dto);

            if (!result.Correct)
                return Conflict(new { mensaje = result.ErrorMessage });

            return CreatedAtAction(nameof(ObtenerTodos), new { }, result.Object);
        }

        [HttpPatch("{id:guid}")]
        public IActionResult Actualizar(Guid id, [FromBody] UsuarioPatchRequestDTO dto)
        {
            ML.Result result = BL.Usuario.Update(id, dto);

            if (!result.Correct && result.Object == null)
                return NotFound(new { mensaje = result.ErrorMessage });

            if (!result.Correct)
                return Conflict(new { mensaje = result.ErrorMessage });

            return Ok(result.Object);
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Eliminar(Guid id)
        {
            ML.Result result = BL.Usuario.Delete(id);

            if (!result.Correct)
                return NotFound(new { mensaje = result.ErrorMessage });

            return NoContent();
        }
    }
}
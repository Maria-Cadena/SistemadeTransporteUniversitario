using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Data;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RespuestaEncuestaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RespuestaEncuestaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<RespuestaEncuesta>>> GetRespuestasPorUsuario(Guid idUsuario)
        {
            var respuestas = await context.RespuestaEncuesta
                .Where(re => re.IdUsuario == idUsuario)
                .ToListAsync();

            if (!respuestas.Any())
            {
                return NotFound($"No se encontraron respuestas para el usuario con ID '{idUsuario}'.");
            }

            return Ok(respuestas);
        }

        [HttpGet("pregunta/{idPregunta}")]
        public async Task<ActionResult<IEnumerable<RespuestaEncuesta>>> GetRespuestasPorPregunta(long idPregunta)
        {
            var respuestas = await context.RespuestaEncuesta
                .Where(re => re.IdPregunta == idPregunta)
                .ToListAsync();

            if (!respuestas.Any())
            {
                return NotFound($"No se encontraron respuestas para la pregunta con ID '{idPregunta}'.");
            }

            return Ok(respuestas);
        }

        [HttpPost]
        public async Task<ActionResult<RespuestaEncuesta>> PostRespuestaEncuesta([FromBody] RespuestaEncuesta respuestaEncuesta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var preguntaExiste = await context.PreguntaEncuesta.AnyAsync(p => p.Id == respuestaEncuesta.IdPregunta && p.EsActiva);
            if (!preguntaExiste)
            {
                return BadRequest($"La pregunta con ID '{respuestaEncuesta.IdPregunta}' no existe o no esta activa.");
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == respuestaEncuesta.IdUsuario && u.EsActivo);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{respuestaEncuesta.IdUsuario}' no existe o no esta activo.");
            }

            context.RespuestaEncuesta.Add(respuestaEncuesta);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRespuestaPorUsuario", new { idUsuario = respuestaEncuesta.IdUsuario }, respuestaEncuesta);
        }
    }
}

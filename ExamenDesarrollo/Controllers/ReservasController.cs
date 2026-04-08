using ExamenDesarrollo.Models.DTOs;
using ExamenDesarrollo.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamenDesarrollo.Controllers
{
    [ApiController]
    [Route("api/reservas")]
    public class ReservasController : ControllerBase
    {
        private readonly ReservaService _service;

        public ReservasController(ReservaService service)
        {
            _service = service;
        }

       
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var lista = await _service.Listar();
            return Ok(lista);
        }

       
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearReservaDto dto)
        {
            try
            {
                await _service.Crear(dto);
                return Ok(new { mensaje = "Reserva creada correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

       
        [HttpPut("cancelar/{id}")]
        public async Task<IActionResult> Cancelar(int id)
        {
            try
            {
                await _service.Cancelar(id);
                return Ok(new { mensaje = "Reserva cancelada correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
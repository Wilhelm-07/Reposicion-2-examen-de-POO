// @author Wilhelm Alcerro

using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        private readonly EmpleadoService _service;

        public EmpleadosController(EmpleadoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Empleado empleado)
        {
            _service.Create(empleado);
            return Ok(empleado);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Empleado empleado)
        {
            if (id != empleado.Id) return BadRequest();
            _service.Update(empleado);
            return Ok(empleado);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }
    }
}
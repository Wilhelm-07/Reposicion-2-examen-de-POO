// @author Wilhelm Alcerro

using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TiposEmpleadosController : ControllerBase
    {
        private readonly TipoEmpleadoService _service;

        public TiposEmpleadosController(TipoEmpleadoService service)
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
        public IActionResult Create([FromBody] TipoEmpleado tipoEmpleado)
        {
            _service.Create(tipoEmpleado);
            return Ok(tipoEmpleado);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] TipoEmpleado tipoEmpleado)
        {
            if (id != tipoEmpleado.Id) return BadRequest();
            _service.Update(tipoEmpleado);
            return Ok(tipoEmpleado);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }
    }
}
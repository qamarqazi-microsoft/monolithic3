
using GeneratedMonolith.Models;
using GeneratedMonolith.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace GeneratedMonolith.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Entity2Controller : ControllerBase
    {
        private readonly IEntity2Service _service;

        public Entity2Controller(IEntity2Service service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public ActionResult<Entity2> Get(int id)
        {
            var e = _service.GetById(id);
            if (e == null) return NotFound();
            return Ok(e);
        }

        [HttpGet]
        public ActionResult<IEnumerable<Entity2>> GetAll() => Ok(_service.GetAll());

        [HttpPost]
        public IActionResult Create(Entity2 entity)
        {
            _service.Create(entity);
            return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }

        [HttpPut]
        public IActionResult Update(Entity2 entity)
        {
            _service.Update(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
    }
}

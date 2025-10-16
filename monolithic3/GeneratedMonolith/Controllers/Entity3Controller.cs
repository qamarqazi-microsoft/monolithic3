
using GeneratedMonolith.Models;
using GeneratedMonolith.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace GeneratedMonolith.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Entity3Controller : ControllerBase
    {
        private readonly IEntity3Service _service;

        public Entity3Controller(IEntity3Service service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public ActionResult<Entity3> Get(int id)
        {
            var e = _service.GetById(id);
            if (e == null) return NotFound();
            return Ok(e);
        }

        [HttpGet]
        public ActionResult<IEnumerable<Entity3>> GetAll() => Ok(_service.GetAll());

        [HttpPost]
        public IActionResult Create(Entity3 entity)
        {
            _service.Create(entity);
            return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }

        [HttpPut]
        public IActionResult Update(Entity3 entity)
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

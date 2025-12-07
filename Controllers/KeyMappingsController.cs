using Fyp_core_backend.Data;
using Fyp_core_backend.Models;
using Fyp_core_backend.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Fyp_core_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KeyMappingsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public KeyMappingsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // GET all
        [HttpGet]
        public IActionResult GetAllKeyMappings()
        {
            return Ok(dbContext.KeyMappings.ToList());
        }

        // GET by ID
        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetKeyMappingById(Guid id)
        {
            var item = dbContext.KeyMappings.Find(id);
            if (item is null)
                return NotFound(404);

            return Ok(item);
        }

        // POST single
        [HttpPost]
        public IActionResult AddKeyMapping(AddKeyMappingDto dto)
        {
            var entity = new KeyMapping()
            {
                WorkflowProcessItemId = dto.WorkflowProcessItemId,
                SystemKey = dto.SystemKey,
                VirtualKey = dto.VirtualKey,
                SystemShift = dto.SystemShift,
                VirtualShift = dto.VirtualShift,
                OrderId = dto.OrderId
            };

            dbContext.KeyMappings.Add(entity);
            dbContext.SaveChanges();

            return Ok(entity);
        }

        // POST bulk
        [HttpPost("bulk")]
        public IActionResult AddKeyMappingsBulk(List<AddKeyMappingDto> dtos)
        {
            if (dtos == null || !dtos.Any())
                return BadRequest("KeyMappings list cannot be empty.");

            var entities = dtos.Select(dto => new KeyMapping
            {
                WorkflowProcessItemId = dto.WorkflowProcessItemId,
                SystemKey = dto.SystemKey,
                VirtualKey = dto.VirtualKey,
                SystemShift = dto.SystemShift,
                VirtualShift = dto.VirtualShift,
                OrderId = dto.OrderId
            }).ToList();

            dbContext.KeyMappings.AddRange(entities);
            dbContext.SaveChanges();

            return Ok(entities);
        }

        // PUT
        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateKeyMapping(Guid id, UpdateKeyMappingDto dto)
        {
            var item = dbContext.KeyMappings.Find(id);
            if (item is null)
                return NotFound(404);

            item.WorkflowProcessItemId = dto.WorkflowProcessItemId;
            item.SystemKey = dto.SystemKey;
            item.VirtualKey = dto.VirtualKey;
            item.SystemShift = dto.SystemShift;
            item.VirtualShift = dto.VirtualShift;
            item.OrderId = dto.OrderId;

            dbContext.SaveChanges();

            return Ok(item);
        }

        // DELETE
        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteKeyMapping(Guid id)
        {
            var item = dbContext.KeyMappings.Find(id);
            if (item is null)
                return NotFound();

            dbContext.KeyMappings.Remove(item);
            dbContext.SaveChanges();

            return Ok();
        }
    }
}

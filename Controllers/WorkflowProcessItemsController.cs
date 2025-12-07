using Fyp_core_backend.Data;
using Fyp_core_backend.Models;
using Fyp_core_backend.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Fyp_core_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkflowProcessItemsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public WorkflowProcessItemsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // GET all
        [HttpGet]
        public IActionResult GetAllWorkflowProcessItems()
        {
            return Ok(dbContext.WorkflowProcessItems.ToList());
        }

        // GET by ID
        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetWorkflowProcessItemById(Guid id)
        {
            var item = dbContext.WorkflowProcessItems.Find(id);

            if (item is null)
            {
                return NotFound(404);
            }

            return Ok(item);
        }

        // POST
        [HttpPost]
        public IActionResult AddWorkflowProcessItem(AddWorkflowProcessItemDto dto)
        {
            var entity = new WorkflowProcessItem()
            {
                Name = dto.Name,
                WorkflowProcessId = dto.WorkflowProcessId,
                CreateDate = dto.CreateDate,
                SubComponentCode = dto.SubComponentCode
            };

            dbContext.WorkflowProcessItems.Add(entity);
            dbContext.SaveChanges();

            return Ok(entity);
        }

        // PUT
        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateWorkflowProcessItem(Guid id, UpdateWorkflowProcessItemDto dto)
        {
            var item = dbContext.WorkflowProcessItems.Find(id);

            if (item is null)
            {
                return NotFound(404);
            }

            item.Name = dto.Name;
            item.WorkflowProcessId = dto.WorkflowProcessId;
            item.CreateDate = dto.CreateDate;
            item.SubComponentCode = dto.SubComponentCode;

            dbContext.SaveChanges();

            return Ok(item);
        }

        // DELETE
        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteWorkflowProcessItem(Guid id)
        {
            var item = dbContext.WorkflowProcessItems.Find(id);

            if (item is null)
            {
                return NotFound();
            }

            dbContext.WorkflowProcessItems.Remove(item);
            dbContext.SaveChanges();

            return Ok();
        }
    }
}

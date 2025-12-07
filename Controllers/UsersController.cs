using Fyp_core_backend.Data;
using Fyp_core_backend.Models;
using Fyp_core_backend.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Fyp_core_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public UsersController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // GET all
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(dbContext.Users.ToList());
        }

        // GET by id
        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var user = dbContext.Users.Find(id);

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        // POST
        [HttpPost]
        public IActionResult Add(AddUserDto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password
            };

            dbContext.Users.Add(user);
            dbContext.SaveChanges();

            return Ok(user);
        }

        // PUT
        [HttpPut("{id:guid}")]
        public IActionResult Update(Guid id, UpdateUserDto dto)
        {
            var user = dbContext.Users.Find(id);

            if (user == null)
                return NotFound();

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.Password = dto.Password;

            dbContext.SaveChanges();
            return Ok(user);
        }

        // DELETE
        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            var user = dbContext.Users.Find(id);

            if (user == null)
                return NotFound();

            dbContext.Users.Remove(user);
            dbContext.SaveChanges();

            return Ok();
        }
    }
}

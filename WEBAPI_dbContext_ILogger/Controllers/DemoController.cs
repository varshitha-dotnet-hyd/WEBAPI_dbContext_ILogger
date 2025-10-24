using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEBAPI_dbContext_ILogger.Data;
using WEBAPI_dbContext_ILogger.Models;

namespace WEBAPI_dbContext_ILogger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DemoController> _logger;

        public DemoController(AppDbContext context, ILogger<DemoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Created user {Name} with ID {Id}", user.Name, user.Id);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        // READ ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await Task.FromResult(_context.Users.ToList());
            _logger.LogInformation("Retrieved {Count} users", users.Count);
            return Ok(users);
        }

        // READ ONE
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {Id} not found", id);
                return NotFound();
            }
            _logger.LogInformation("Retrieved user {Name} with ID {Id}", user.Name, user.Id);
            return Ok(user);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User updatedUser)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {Id} not found for update", id);
                return NotFound();
            }

            user.Name = updatedUser.Name;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Updated user {Id} to name {Name}", user.Id, user.Name);
            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {Id} not found for deletion", id);
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Deleted user {Id}", id);
            return NoContent();
        }
    }
}

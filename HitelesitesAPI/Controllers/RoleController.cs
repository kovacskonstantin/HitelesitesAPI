using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        public HitelesitContext _context;
        public RoleController(HitelesitContext context)
        {
            _context = context;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var roles = _context.Roles.ToList();
                return Ok(roles);

            }
            catch (Exception ex)
            {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }

        }

        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);
                if (role == null)
                {
                    return NotFound($"A role, ezzel az azonosítóval: {id} nem található.");
                }
                return Ok(role);
            }
            catch (Exception ex)
            {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }
        }

        [HttpPost("NewRole")]
        public async Task<IActionResult> NewRole([FromBody] Role role)
        {
            try
            {
                _context.Roles.Add(role);
                await _context.SaveChangesAsync();
                return Ok(role);
            }
            catch (Exception ex)
            {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }
        }

        [HttpPut("ModRole")]
        public async Task<IActionResult> ModRole([FromBody] Role role)
        {
            try
            {
                _context.Roles.Update(role);
                await _context.SaveChangesAsync();
                return Ok(role);
            }
            catch (Exception ex)
            {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }
        }

        [HttpDelete("DelRole/{id}")]
        public async Task<IActionResult> DelRole(int id)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);
                if (role == null)
                {
                    return NotFound($"A role, ezzel az azonosítóval: {id} nem található.");
                }
                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
                return Ok($"A role, ezzel az azonosítóval: {id} sikeresen törölve lett.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }
        }
    }
}

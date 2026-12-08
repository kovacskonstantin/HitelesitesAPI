using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpPost("NewUser")]
        public async Task<IActionResult> NewUser([FromBody] User user)
        {
            try
            {
                using (var context = new HitelesitContext())
                {
                    context.Users.Add(user);
                    await context.SaveChangesAsync();
                    return Ok(user);
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }
        }
        
        [HttpPut("ModUser")]
        public async Task<IActionResult> ModUser([FromBody] User user)
        {
            try
            {
                using (var context = new HitelesitContext())
                {
                    context.Users.Update(user);
                    await context.SaveChangesAsync();
                    return Ok(user);
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }
        }

        [HttpDelete("DelUser/{id}")]
        public async Task<IActionResult> DelUser(int id)
        {
            try
            {
                using (var context = new HitelesitContext())
                {
                    var user = await context.Users.FindAsync(id);
                    if (user == null)
                    {
                        return NotFound($"A felhasználó azonosítóval {id} nem található.");
                    }
                    context.Users.Remove(user);
                    await context.SaveChangesAsync();
                    return Ok($"A felhasználó azonosítóval {id} sikeresen törölve lett.");
                }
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
                using (var context = new HitelesitContext())
                {
                    var user = await context.Users.FindAsync(id);
                    if (user == null)
                    {
                        return NotFound($"A felhasználó azonosítóval {id} nem található.");
                    }
                    return Ok(user);
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }
        }
    }
}

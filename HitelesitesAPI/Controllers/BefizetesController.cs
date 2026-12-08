using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Authorization;

namespace HitelesitesIdentity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    
    public class BefizetesController : ControllerBase
    {
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                using (var context = new HitelesitContext())
                {
                    var befizetesek = context.Befizetes.ToList();
                    return Ok(befizetesek);
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }
        }
    }
}

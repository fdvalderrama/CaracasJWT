using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CaracasJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValidateTokenController : ControllerBase
    {

        private readonly Context _context;

        public ValidateTokenController(Context context)
        {
            _context = context;
        }

        // GET: api/<ValidateTokenController>
        [HttpGet]
        [Authorize]
        public IActionResult Get()
        {

            return Ok();
        }
    }
}

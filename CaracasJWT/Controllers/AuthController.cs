using CaracasJWT.Models;
using CaracasJWT.Models.DTO_s;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CaracasJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly Context _context;
        private readonly JwtService _jwtService;
        
        public AuthController(Context context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }


        // POST api/<AuthController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LoginRequest loginRequest)
        {
            if(string.IsNullOrEmpty(loginRequest.Email) || string.IsNullOrEmpty(loginRequest.Password)){
                return BadRequest("Completa todos los campos");
            }

            var query = await _context.User
                .Where(u => u.Email == loginRequest.Email && u.Password == loginRequest.Password)
                .Select(u => new {u.Id, u.Name, u.Email, u.Password, u.Role})
                .FirstOrDefaultAsync();

            if (query == null)
            {
                return Unauthorized("Credenciales incorrectas");
            }

            var userDto = new UserDTO { Id = query.Id, Name = query.Name, Email = query.Email, Role = query.Role };
            var token = _jwtService.GenerateToken(userDto);

            return Ok(token);
        }

    }
}

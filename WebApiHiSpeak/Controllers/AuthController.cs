using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiHiSpeak.Context;

namespace WebApiHiSpeak.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly MyDbContext  _context;
        
        public AuthController(MyDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public IActionResult Register()
        {
            return Ok();   
        }
        
        [HttpPost("login")]
        public IActionResult Login()
        {
            return Ok();
        }
        
        
        
        
    }
}

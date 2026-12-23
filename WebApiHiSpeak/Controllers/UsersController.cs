using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiHiSpeak.Context;

namespace WebApiHiSpeak.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly MyDbContext  _context;
        
        public UsersController(MyDbContext context)
        {
            _context = context;
        }

        [HttpGet("friends")]
        public IActionResult Friends()
        {
            return Ok();   
        }
        
        [HttpGet("online")]
        public IActionResult Online()
        {
            return Ok();
        }
        
        [HttpPost("heartbeat")]
        public IActionResult StatusOnline()
        {
            return Ok();
        }
        
    }
}

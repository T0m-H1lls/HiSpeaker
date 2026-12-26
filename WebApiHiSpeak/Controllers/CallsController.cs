using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiHiSpeak.Context;

namespace WebApiHiSpeak.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CallsController : ControllerBase
    {
     
        MyDbContext _context;

        public CallsController(MyDbContext context)
        {
            _context = context;
        }


        [HttpPost("request")]
        public IActionResult Request()
        {
            
            return Ok();   
        }
        [HttpPost("pending")]
        public IActionResult Pending()
        {
            return Ok();   
        }
        [HttpPost("accept")]
        public IActionResult AcceptCall()
        {
            return Ok();   
        }
        
        [HttpGet("end")]
        public IActionResult EndCall()
        {
            return Ok();
        }
        
        
        
    }
}

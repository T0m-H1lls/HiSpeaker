using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiHiSpeak.Context;
using WebApiHiSpeak.DTO;
using WebApiHiSpeak.Entities;

namespace WebApiHiSpeak.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly MyDbContext  _context;

        public async Task<string> PublicIp()
        {
            using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

            string rawIp = (await httpClient.GetStringAsync("https://api.ipify.org")).Trim();
            if (IPAddress.TryParse(rawIp, out var publicIp))
            {
                return publicIp.ToString();
            }
            return string.Empty;
        }
        
        public UsersController(MyDbContext context)
        {
            _context = context;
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
        
        [HttpGet("friends/{userId}")]
        public IActionResult Friends(int userId)
        {
            var friends = _context.Friends.Include(x => x.UserTwo)
                .Where(x => x.UserOneId == userId).Select(s => new FriendInfoDto {Username = s.UserTwo.Username});
            return Ok(friends);
        }
        
    }
}

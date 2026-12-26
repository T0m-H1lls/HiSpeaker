using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiHiSpeak.Context;
using WebApiHiSpeak.DTO;
using WebApiHiSpeak.Entities;
using WebApiHiSpeak.Service;

namespace WebApiHiSpeak.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly MyDbContext  _context;
        private readonly OnlineUserService _onlineService; 

        
        public UsersController(MyDbContext context, OnlineUserService onlineService)
        {
            _context = context;
            _onlineService = onlineService;
        }
        
        [HttpPost("heartbeat")]
        public IActionResult StatusOnline([FromBody] HeartbeatDto dto)
        {
            _onlineService.UpdateHandler(dto.UserId, dto.PublicIp, dto.UdpPort);
            
            return Ok();
        }
        
        [HttpGet("friends/{userId}")]
        public IActionResult Friends(int userId)
        {
            var friends = _context.Friends.Include(x => x.UserTwo)
                .Where(x => x.UserOneId == userId).ToList();

            if (friends == null || !friends.Any())
            {
                return NotFound("У ВАС нет друзей лох");
            }

            var result = friends.Select(f => new FriendInfoDto
            {
                FriendId = f.UserTwo.Id,
                Username = f.UserTwo.Username,
                
                IsOnline = _onlineService.IsOnline(f.UserTwo.Id),
                PublicIp = _onlineService.IsOnline(f.UserTwo.Id) ? _onlineService.GetUserInfo(f.UserTwo.Id).PublicIp : null,
                UdpPort = _onlineService.IsOnline(f.UserTwo.Id) ? _onlineService.GetUserInfo(f.UserTwo.Id).UdpPort : 0
            }).ToList();
            
            return Ok(result);
        }
        
    }
}

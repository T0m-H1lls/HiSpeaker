using BCryptNet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiHiSpeak.Context;
using WebApiHiSpeak.DTO;
using WebApiHiSpeak.Entities;

namespace WebApiHiSpeak.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly MyDbContext  _context;

        public string PasswordHash(string password)
        {
            
            return BCrypt.HashPassword(password);
            
        }
        
        public AuthController(MyDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public IActionResult Register(UserDto userDto)
        {

            var registrationUser = new User()
            {
                Username = userDto.Username,
                PasswordHash = PasswordHash(userDto.PasswordHash),
                PhoneNumber = userDto.PhoneNumber,
                DateRegistration = DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss")
            };

            if (string.IsNullOrWhiteSpace(registrationUser.PasswordHash) ||
                string.IsNullOrWhiteSpace(registrationUser.Username))
            {
                return BadRequest("одно из полей пустое");
            }
            
            _context.Users.Add(registrationUser);
            
            _context.SaveChanges();
            
            return Ok("Регистрация успешно");   
        }
        
        [HttpPost("login")]
        public IActionResult Login(string username, string password)
        {
            var users =  _context.Users.ToList();

            foreach (var user in users)
            {
                if (user.PasswordHash == PasswordHash(password) && username == user.Username)
                {
                    return Ok(user);
                }
            }
            return Unauthorized();
            
        }
        
        
        
        
    }
}

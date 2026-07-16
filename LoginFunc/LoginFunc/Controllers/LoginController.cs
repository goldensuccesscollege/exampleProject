using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoginFunc.Data;
using LoginFunc.Model;
using System.Threading.Tasks;

namespace LoginFunc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.PassWord))
            {
                return BadRequest(new { message = "error" });
            }

            var user = await _context.Logins.FirstOrDefaultAsync(u => u.UserName == request.UserName);

            if (user == null || user.PassWord != request.PassWord)
            {
                return BadRequest(new { message = "error" });
            }

            return Ok(new { message = "success" });
        }
    }

    public class LoginRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string PassWord { get; set; } = string.Empty;
    }
}

using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskManager.Application.DTOs;

namespace TaskManager.WebUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login(LoginDto loginDto)
        {
            return Ok(); // Placeholder
        }
    }
}

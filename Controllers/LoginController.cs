using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using MYWebApplication.Service.Interface;

namespace MYWebApplication.Controllers
{   
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

      
        [HttpPost("login")]
        public IActionResult Login(LoginRequest loginRequest)
        {
            
            return Ok();
        }

       
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok();
        }

     
        [HttpPost("register")]
        public IActionResult RegisterAccount()
        {
            return Ok();
        }

      
        [HttpPost("request-reset")]
        public IActionResult ForgotPassword()
        {
            return Ok();
        }

    
        [HttpPut("reset")]
        public IActionResult ResetPassword()
        {
            return Ok();
        }

        
        [HttpPut("password")]
        public IActionResult UpdatePassword()
        {
            return Ok();
        }
    }
}

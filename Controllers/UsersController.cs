using Microsoft.AspNetCore.Mvc;
using MYWebApplication.Model;
using MYWebApplication.Service.Interface;

namespace MYWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Route("GetAllUsers")]
        public IActionResult GetAllUsers()
        {
            var list =_userService.GetAllUsers();
            return Ok(list);
        }

        [HttpGet("GetUserById")]
        public IActionResult GetUserById(int userid)
        {
            var result = _userService.GetUserProfile(userid);
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateUser")]
        public IActionResult CreateUser([FromBody] Users user)
        {
            if (user == null) {
                return BadRequest(); 
            }
            else
            {
                _userService.CreateUser(user);
                return Ok();
            }
        }

        [HttpPut]
        [Route("UpdateUser")]
        public IActionResult UpdateUser([FromBody] Users user)
        {
            if (user == null)
            {
                return BadRequest();
            }
            else
            {
                _userService.UpdateUserProfile(user);
                return Ok();
            }
               
        }

        [HttpDelete("Delete")]
        public IActionResult DeleteUser(int userId)
        {
            _userService.DeleteUserAccount(userId);
            return Ok();
        }

        [HttpGet("ByEmail/{email}")]
        public IActionResult GetUserByEmail([FromRoute] string email)
        {
            
            var result = _userService.GetUserByEmail(email);

            return result != null ? Ok(result) : NotFound();
        }
    }
}

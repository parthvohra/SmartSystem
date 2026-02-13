using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using UserAPI.Application.DTOs;
using UserAPI.Application.Interfaces;

namespace UserAPI.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserRequestDto requestDto)
        {
            var result = await _userService.RegisterUserAsync(requestDto);
            if (result)
            {
                return Ok(new { StatusCode = HttpStatusCode.OK, Message = "User Created Successfully" });
            }
            return BadRequest();
        }
    }
}

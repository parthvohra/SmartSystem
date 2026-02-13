using Identity.API.Application.DTOs;
using Identity.API.Application.Interfaces;
using Identity.API.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Identity.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ILoginService _userService;
        public AuthController(ILoginService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var response = await _userService.LoginAsync(login);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (!response.IsSuccess)
            {
                if (response.Message == LoginError.UserNotActive)
                {
                    return StatusCode((int)HttpStatusCode.Forbidden, new { StatusCode = HttpStatusCode.Forbidden, Response = response });
                }
                return Unauthorized(new { Response = response });

            }
            return Ok(response);
        }
    }
}

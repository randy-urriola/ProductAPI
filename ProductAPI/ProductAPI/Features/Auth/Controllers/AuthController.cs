using Microsoft.AspNetCore.Mvc;
using ProductAPI.Features.Users.DTOs;
using ProductAPI.Features.Users.Services;
using ProductAPI.Features.Auth.Services;

namespace ProductAPI.Features.Auth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly TokenService _tokenService;

        public AuthController(UserService userService, TokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        // Registro
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            var userDto = await _userService.RegisterAsync(dto);
            if (userDto == null) return BadRequest("Usuario ya existe.");
            return Ok(userDto);
        }

        // Login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var user = await _userService.LoginAsync(dto);
            if (user == null) return Unauthorized("Credenciales inválidas.");

            var token = _tokenService.GenerateToken(user);
            return Ok(new { Token = token });
        }
    }
}

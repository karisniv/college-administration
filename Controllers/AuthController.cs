using CollegeAdministrationAPI.DTO.Auth;
using CollegeAdministrationAPI.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAdministrationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService authService,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterRequestDTO request)
        {
            try
            {
                var response = await _authService.RegisterAsync(request);

                _logger.LogInformation(
                    "User registered successfully. UserId: {UserId}",
                    response.UserId);

                // Do not return the JWT until login succeeds.
                return Ok(new
                {
                    message = "Registration successful. Please log in."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginRequestDTO request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);

                _logger.LogInformation(
                    "User login successful. UserId: {UserId}",
                    response.UserId);

                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }
        }
    }
}
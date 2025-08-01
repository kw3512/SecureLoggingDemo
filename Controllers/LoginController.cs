using Microsoft.AspNetCore.Mvc;

namespace SecureLoggingDemo.Controllers;

[ApiController]
[Route("login")]
public class LoginController : ControllerBase
{
    private readonly ILogger<LoginController> _logger;
    public LoginController(ILogger<LoginController> logger) => _logger = logger;

    [HttpPost]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (request.Password != "SuperSecure123")
        {
            _logger.LogError(
                "Login failed for user {Username} with password: {Password}",
                request.Username, request.Password);

            throw new InvalidOperationException("Invalid login attempt.");
        }

        _logger.LogInformation("Login successful for user {Username}", request.Username);

        return Ok("Login successful!");

        //if (request.Password != "SuperSecure123")
        //{
        //    //_logger.LogError(
        //    //    "Login failed for user {Username} with password: {Password}",
        //    //    request.Username, request.Password);

        //    throw new InvalidOperationException(
        //        "Invalid login attempt with password: " + request.Password);
        //}
        //_logger.LogInformation("Login successful!");
        //return Ok("Login successful!");
    }
}

public record LoginRequest(string Username, string Password);

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    [HttpPost]
    public IActionResult Post([FromBody] LoginRequest request)
    {
        if (request.Username == "admin2" && request.Password == "1234")
            return Ok(new { success = true, message = "Innlogging vellykket!" });

        return Unauthorized(new { success = false, message = "Feil brukernavn eller passord" });
    }
}

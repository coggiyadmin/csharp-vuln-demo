using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
public class SafeUntrustedDecision : Controller {
  [HttpGet("/admin")]
  public IActionResult Admin() {
    var role = User.FindFirstValue(ClaimTypes.Role);
    if (role == "admin") return Ok("privileged");
    return Unauthorized();
  }
}

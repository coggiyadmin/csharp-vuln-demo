using Microsoft.AspNetCore.Mvc;
// CWE-807 — security decision from attacker-controlled input
public class UntrustedDecision : Controller {
  [HttpGet("/admin")]
  public IActionResult Admin([FromQuery] string role) {
    if (role == "admin") return Ok("privileged"); // trusts the query string → CWE-807
    return Unauthorized();
  }
}

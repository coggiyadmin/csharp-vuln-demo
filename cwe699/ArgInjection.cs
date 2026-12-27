using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
// CWE-88 — argument injection into a fixed executable
public class ArgInjection : Controller {
  [HttpGet("/find")]
  public IActionResult Find([FromQuery] string name) {
    Process.Start("find", "/var/app " + name); // argument injection → CWE-88
    return Ok("ok");
  }
}

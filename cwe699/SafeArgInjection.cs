using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
public class SafeArgInjection : Controller {
  [HttpGet("/find")]
  public IActionResult Find([FromQuery] string name) {
    if (name.Contains('-') || name.Contains(' ')) return BadRequest();
    var psi = new ProcessStartInfo("C:\\Windows\\System32\\where.exe") { ArgumentList = { name } };
    Process.Start(psi);
    return Ok("ok");
  }
}

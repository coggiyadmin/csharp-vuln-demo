using System.IO;
using Microsoft.AspNetCore.Mvc;
// CWE-367 — check then use
public class Toctou : Controller {
  [HttpPost("/write")]
  public IActionResult Write([FromQuery] string name, [FromForm] string data) {
    var path = "/var/app/data/" + name;
    if (File.Exists(path)) { // CHECK
      File.WriteAllText(path, data); // USE — race → CWE-367
    }
    return Ok("ok");
  }
}

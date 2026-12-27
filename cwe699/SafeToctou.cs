using System.IO;
using Microsoft.AspNetCore.Mvc;
public class SafeToctou : Controller {
  [HttpPost("/write")]
  public IActionResult Write([FromQuery] string name, [FromForm] string data) {
    var path = Path.GetFullPath(Path.Combine("/var/app/data", Path.GetFileName(name)));
    if (!path.StartsWith("/var/app/data/")) return BadRequest();
    using var fs = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
    using var w = new StreamWriter(fs);
    w.Write(data);
    return Ok("ok");
  }
}

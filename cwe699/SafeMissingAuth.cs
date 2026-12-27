using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
[Authorize(Roles = "admin")]
public class SafeMissingAuth : Controller {
  [HttpPost("/admin/purge")]
  public IActionResult Purge() {
    System.IO.File.WriteAllText("/var/app/users.db", "");
    return Ok("purged");
  }
}

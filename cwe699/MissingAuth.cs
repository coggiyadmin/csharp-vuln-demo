using Microsoft.AspNetCore.Mvc;
// CWE-306 — destructive action with no authentication
public class MissingAuth : Controller {
  [HttpPost("/admin/purge")]
  public IActionResult Purge() {
    System.IO.File.WriteAllText("/var/app/users.db", ""); // no auth → CWE-306
    return Ok("purged");
  }
}

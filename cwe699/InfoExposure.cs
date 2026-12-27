using Microsoft.AspNetCore.Mvc;
// CWE-538 — file that exposes secrets into the response
public class InfoExposure : Controller {
  [HttpGet("/debug")]
  public IActionResult Debug() {
    var token = System.Environment.GetEnvironmentVariable("API_TOKEN");
    return Ok(new { token, stack = System.Environment.StackTrace }); // CWE-538
  }
}

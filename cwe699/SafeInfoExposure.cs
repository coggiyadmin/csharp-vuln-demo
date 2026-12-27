using Microsoft.AspNetCore.Mvc;
public class SafeInfoExposure : Controller {
  [HttpGet("/health")]
  public IActionResult Health() => Ok(new { status = "up" });
}

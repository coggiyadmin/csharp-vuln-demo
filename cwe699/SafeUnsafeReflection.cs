using Microsoft.AspNetCore.Mvc;
public class SafeUnsafeReflection : Controller {
  static readonly System.Collections.Generic.Dictionary<string, Type> Allowed = new() {
    ["ping"] = typeof(string)
  };
  [HttpGet("/make")]
  public IActionResult Make([FromQuery] string name) {
    if (!Allowed.TryGetValue(name, out var t)) return BadRequest();
    return Ok(Activator.CreateInstance(t));
  }
}

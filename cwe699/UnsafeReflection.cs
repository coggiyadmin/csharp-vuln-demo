using System;
using Microsoft.AspNetCore.Mvc;
// CWE-470 — user-controlled type name
public class UnsafeReflection : Controller {
  [HttpGet("/make")]
  public IActionResult Make([FromQuery] string typeName) {
    var t = Type.GetType(typeName); // SOURCE → reflection
    return Ok(Activator.CreateInstance(t!));
  }
}

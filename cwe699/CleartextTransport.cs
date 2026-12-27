using System.Net.Http;
using Microsoft.AspNetCore.Mvc;
// CWE-523 — credential over cleartext HTTP
public class CleartextTransport : Controller {
  [HttpPost("/login")]
  public async System.Threading.Tasks.Task<IActionResult> Login([FromForm] string password) {
    await new HttpClient().PostAsync(
      "http://auth.internal/login",
      new StringContent("password=" + password)); // cleartext → CWE-523
    return Ok("ok");
  }
}

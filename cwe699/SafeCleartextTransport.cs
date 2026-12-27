using System.Net.Http;
using Microsoft.AspNetCore.Mvc;
public class SafeCleartextTransport : Controller {
  [HttpPost("/login")]
  public async System.Threading.Tasks.Task<IActionResult> Login([FromForm] string password) {
    await new HttpClient().PostAsync(
      "https://auth.internal/login",
      new StringContent("password=" + password));
    return Ok("ok");
  }
}

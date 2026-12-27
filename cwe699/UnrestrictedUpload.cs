using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
// CWE-770 — upload with no size or type limit
public class UnrestrictedUpload : Controller {
  [HttpPost("/upload")]
  public async System.Threading.Tasks.Task<IActionResult> Upload(IFormFile file) {
    var dest = "/var/app/uploads/" + file.FileName;
    await using var s = System.IO.File.Create(dest);
    await file.CopyToAsync(s); // no limit → CWE-770
    return Ok("ok");
  }
}

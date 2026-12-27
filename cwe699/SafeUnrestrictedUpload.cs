using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
public class SafeUnrestrictedUpload : Controller {
  [HttpPost("/upload")]
  public async System.Threading.Tasks.Task<IActionResult> Upload(IFormFile file) {
    if (file.Length > 1_000_000 || !file.FileName.EndsWith(".png")) return BadRequest();
    var dest = "/var/app/uploads/" + System.IO.Path.GetFileName(file.FileName);
    await using var s = System.IO.File.Create(dest);
    await file.CopyToAsync(s);
    return Ok("ok");
  }
}

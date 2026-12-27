using System.Diagnostics;
using System.Net.Http;
// CWE-494 — execute a download with no hash check
public class DownloadNoIntegrity {
  public async System.Threading.Tasks.Task Run() {
    var code = await new HttpClient().GetStringAsync("http://updates.internal/install.ps1");
    Process.Start("powershell", "-c " + code); // unverified code → CWE-494
  }
}

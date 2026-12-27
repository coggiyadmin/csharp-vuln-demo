using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
public class SafeDownloadNoIntegrity {
  const string Expected = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=";
  public async System.Threading.Tasks.Task Run() {
    var bytes = await new HttpClient().GetByteArrayAsync("https://updates.internal/install.ps1");
    var hash = Convert.ToBase64String(SHA256.HashData(bytes));
    if (hash != Expected) return;
    Process.Start("powershell", "-File C:\\app\\install.ps1");
  }
}

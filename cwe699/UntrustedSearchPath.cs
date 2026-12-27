using System.Diagnostics;
// CWE-426 — relative executable name, search path
public class UntrustedSearchPath {
  public void Run() {
    Process.Start("tool"); // unqualified name → CWE-426
  }
}

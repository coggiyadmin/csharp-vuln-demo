// CWE-260 — password stored in configuration
public class PasswordInConfig {
  public string Connection() =>
    "Server=db;User=app;Password=Summer2024!"; // CWE-260
}

public class SafePasswordInConfig {
  public string Connection() =>
    "Server=db;User=app;Password=" + System.Environment.GetEnvironmentVariable("DB_PASSWORD");
}

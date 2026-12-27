using System.Security.Cryptography;
public class SafePredictableSeed {
  public string SessionId() => Convert.ToHexString(RandomNumberGenerator.GetBytes(8));
}

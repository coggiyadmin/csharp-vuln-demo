using System;
// CWE-335 — PRNG seeded from the clock
public class PredictableSeed {
  public string SessionId() {
    var rng = new Random(Environment.TickCount); // predictable seed
    return rng.NextInt64().ToString();
  }
}

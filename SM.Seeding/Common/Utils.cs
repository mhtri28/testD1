namespace SM.Seeding.Seeders;

public static class Utils {
  public static Guid IntStringToGuid(string numberStr) {
    if (numberStr.Length > 32) {
      numberStr = numberStr[^32..];
    }

    numberStr = numberStr.PadLeft(32, 'a');

    var guidStr = string.Format(
      "{0}-{1}-{2}-{3}-{4}",
      numberStr.Substring(0, 8),
      numberStr.Substring(8, 4),
      numberStr.Substring(12, 4),
      numberStr.Substring(16, 4),
      numberStr.Substring(20, 12)
    );

    return Guid.Parse(guidStr);
  }
}
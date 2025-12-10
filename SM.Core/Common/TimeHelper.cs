using System.Runtime.InteropServices;

namespace SM.Core.Common;

public static class TimeHelper {
  private static readonly string TimeZoneId =
    RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
      ? "SE Asia Standard Time"
      : "Asia/Ho_Chi_Minh";

  private static readonly TimeZoneInfo VnTimeZone =
    TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);

  public static DateTime Now =>
    TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, VnTimeZone);
}
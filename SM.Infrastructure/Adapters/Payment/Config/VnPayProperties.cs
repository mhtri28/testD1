namespace SM.Infrastructure.Adapters.Payment.Config;

public class VnPayProperties {
  public string Version { get; init; } = null!;
  public string Command { get; init; } = null!;
  public string TmnCode { get; init; } = null!;
  public string HashSecret { get; init; } = null!;
  public string PayUrl { get; init; } = null!;
  public string ReturnUrl { get; init; } = null!;
  public string IpnUrl { get; init; } = null!;
  public string IpAddr { get; init; } = null!;
  public int ExpireMinutes { get; init; }
  public string? Locale { get; init; }
}
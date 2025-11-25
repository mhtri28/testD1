using System.Net;
using System.Security.Cryptography;
using System.Text;
using SM.Application.Service.Payment;
using SM.Core.Enums;
using SM.Infrastructure.Adapters.Payment.Config;

namespace SM.Infrastructure.Adapters.Payment.Gateways;

public class VnPayGateway(VnPayProperties props) : IGateway {
  public string GetPaymentUrl(decimal amount, Guid paymentId, Guid orderId) {
    var amountVal = (long)(amount * 100);

    var vnpParams = new Dictionary<string, string> {
      { "vnp_Version", props.Version },
      { "vnp_Command", props.Command },
      { "vnp_TmnCode", props.TmnCode },
      { "vnp_Amount", amountVal.ToString() },
      { "vnp_CurrCode", "VND" },
      { "vnp_TxnRef", $"{paymentId + "|" + orderId}" },
      { "vnp_OrderInfo", $"THANH TOAN DON HANG:{orderId.ToString().ToUpper()}" },
      { "vnp_OrderType", "other" },
      { "vnp_ReturnUrl", props.ReturnUrl },
      { "vnp_IpAddr", props.IpAddr },
      { "vnp_Locale", string.IsNullOrEmpty(props.Locale) ? "vn" : props.Locale }
    };

    var now = DateTime.UtcNow.AddHours(7);
    vnpParams["vnp_CreateDate"] = now.ToString("yyyyMMddHHmmss");
    vnpParams["vnp_ExpireDate"] = now.AddMinutes(15).ToString("yyyyMMddHHmmss");

    var sorted = vnpParams.OrderBy(x => x.Key).ToList();

    var hashData = new StringBuilder();
    var query = new StringBuilder();

    foreach (var (key, value) in sorted) {
      if (string.IsNullOrEmpty(value)) {
        continue;
      }

      hashData.Append($"{key}={WebUtility.UrlEncode(value)}&");
      query.Append($"{WebUtility.UrlEncode(key)}={WebUtility.UrlEncode(value)}&");
    }

    if (hashData.Length > 0) {
      hashData.Length -= 1;
    }

    if (query.Length > 0) {
      query.Length -= 1;
    }

    var vnpSecureHash = HmacSha512(props.HashSecret, hashData.ToString());
    query.Append($"&vnp_SecureHash={vnpSecureHash}");

    return $"{props.PayUrl}?{query}";
  }

  public bool VerifyPaymentCallback(Dictionary<string, string> callbackParams) {
    if (!callbackParams.TryGetValue("vnp_SecureHash", out var secureHash)) {
      return false;
    }

    var sorted = callbackParams
      .Where(kv =>
        !string.IsNullOrEmpty(kv.Value) &&
        kv.Key != "vnp_SecureHash" &&
        kv.Key != "vnp_SecureHashType")
      .OrderBy(kv => kv.Key)
      .ToList();

    var hashData = new StringBuilder();
    foreach (var (key, value) in sorted) {
      hashData.Append($"{key}={WebUtility.UrlEncode(value)}&");
    }

    if (hashData.Length > 0) {
      hashData.Length -= 1;
    }

    var myHash = HmacSha512(props.HashSecret, hashData.ToString());
    return string.Equals(myHash, secureHash, StringComparison.OrdinalIgnoreCase);
  }

  public (Guid paymentId, Guid orderId, PaymentStatus paymentStatus) GetPaymentCallback(
    Dictionary<string, string> callbackParams) {
    if (!VerifyPaymentCallback(callbackParams)) {
      throw new InvalidOperationException("Payment callback verification failed");
    }

    if (!callbackParams.TryGetValue("vnp_TxnRef", out var idStr) ||
        !callbackParams.TryGetValue("vnp_ResponseCode", out var responseCode)) {
      throw new ArgumentException("Missing required callback parameters (vnp_TxnRef or vnp_ResponseCode)");
    }

    var paymentIdStr = idStr.Split("|")[0];
    var orderIdStr = idStr.Split("|")[1];

    if (!Guid.TryParse(paymentIdStr, out var paymentId)) {
      throw new ArgumentException("Invalid Payment ID format in callback");
    }

    if (!Guid.TryParse(orderIdStr, out var orderId)) {
      throw new ArgumentException("Invalid Order ID format in callback");
    }

    var status = responseCode switch {
      "00" => PaymentStatus.Success,
      "24" => PaymentStatus.Failed,
      "11" => PaymentStatus.Pending,
      _ => PaymentStatus.Failed
    };

    return (paymentId, orderId, status);
  }

  private static string HmacSha512(string key, string data) {
    using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key));
    var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
    return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
  }
}
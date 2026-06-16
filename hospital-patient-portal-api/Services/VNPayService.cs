using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using HospitalPatientPortal.Api.Interfaces;

namespace HospitalPatientPortal.Api.Services;

public class VNPayService : IVNPayService
{
    private readonly IConfiguration _configuration;

    public VNPayService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string CreatePaymentUrl(string transactionRef, decimal amount, string orderInfo, string clientIp)
    {
        var settings = _configuration.GetSection("VNPay");
        var tmnCode = settings["TmnCode"] ?? "DEMO";
        var hashSecret = settings["HashSecret"] ?? "DEMOSECRET";
        var paymentUrl = settings["PaymentUrl"] ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
        var returnUrl = settings["ReturnUrl"] ?? "http://localhost:4200/payment/return";
        var expireMinutes = int.Parse(settings["ExpireMinutes"] ?? "15");

        var amountInVnd = (long)(amount * 100);
        var createDate = DateTime.Now.ToString("yyyyMMddHHmmss");
        var expireDate = DateTime.Now.AddMinutes(expireMinutes).ToString("yyyyMMddHHmmss");

        var parameters = new SortedDictionary<string, string>
        {
            ["vnp_Version"] = "2.1.0",
            ["vnp_Command"] = "pay",
            ["vnp_TmnCode"] = tmnCode,
            ["vnp_Amount"] = amountInVnd.ToString(CultureInfo.InvariantCulture),
            ["vnp_CurrCode"] = "VND",
            ["vnp_TxnRef"] = transactionRef,
            ["vnp_OrderInfo"] = orderInfo,
            ["vnp_OrderType"] = "other",
            ["vnp_Locale"] = "vn",
            ["vnp_ReturnUrl"] = returnUrl,
            ["vnp_IpAddr"] = clientIp,
            ["vnp_CreateDate"] = createDate,
            ["vnp_ExpireDate"] = expireDate
        };

        var signData = string.Join('&', parameters.Select(p => $"{p.Key}={WebUtility.UrlEncode(p.Value)}"));
        var secureHash = HmacSha512(hashSecret, signData);
        var query = signData + "&vnp_SecureHash=" + secureHash;

        return $"{paymentUrl}?{query}";
    }

    public bool ValidateReturn(Dictionary<string, string> queryParams, out string transactionRef, out string responseCode)
    {
        transactionRef = string.Empty;
        responseCode = string.Empty;

        if (!queryParams.TryGetValue("vnp_SecureHash", out var secureHash) || string.IsNullOrWhiteSpace(secureHash))
            return false;

        var hashSecret = _configuration["VNPay:HashSecret"] ?? "DEMOSECRET";
        var filtered = queryParams
            .Where(p => p.Key.StartsWith("vnp_") && p.Key != "vnp_SecureHash" && p.Key != "vnp_SecureHashType")
            .ToDictionary(p => p.Key, p => p.Value);

        var signData = string.Join('&', filtered.OrderBy(p => p.Key).Select(p => $"{p.Key}={WebUtility.UrlEncode(p.Value)}"));
        var calculatedHash = HmacSha512(hashSecret, signData);

        if (!string.Equals(calculatedHash, secureHash, StringComparison.OrdinalIgnoreCase))
            return false;

        transactionRef = filtered.GetValueOrDefault("vnp_TxnRef") ?? string.Empty;
        responseCode = filtered.GetValueOrDefault("vnp_ResponseCode") ?? string.Empty;
        return true;
    }

    private static string HmacSha512(string key, string data)
    {
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key));
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(data))).ToLowerInvariant();
    }
}

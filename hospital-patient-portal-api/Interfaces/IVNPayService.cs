namespace HospitalPatientPortal.Api.Interfaces;

public interface IVNPayService
{
    string CreatePaymentUrl(string transactionRef, decimal amount, string orderInfo, string clientIp);
    bool ValidateReturn(Dictionary<string, string> queryParams, out string transactionRef, out string responseCode);
}

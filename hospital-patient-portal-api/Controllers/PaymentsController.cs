using System.Security.Claims;
using HospitalPatientPortal.Api.DTOs.Common;
using HospitalPatientPortal.Api.DTOs.Payments;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPatientPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("vnpay/create")]
    [Authorize(Roles = Roles.Patient)]
    public async Task<ActionResult<ApiResponseDto<PaymentResponseDto>>> CreateVNPayPayment(
        [FromBody] CreatePaymentDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        var clientIp = HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "127.0.0.1";

        var result = await _paymentService.CreateVNPayPaymentAsync(dto.AppointmentId, userId, role, clientIp);
        return Ok(ApiResponseDto<PaymentResponseDto>.Ok(result, "VNPay payment URL created."));
    }

    [HttpGet("vnpay/return")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponseDto<PaymentResponseDto>>> VNPayReturn()
    {
        var queryParams = Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString());
        var result = await _paymentService.ProcessVNPayReturnAsync(queryParams);

        if (result is null)
            return NotFound(ApiResponseDto<PaymentResponseDto>.Fail("Payment not found."));

        return Ok(ApiResponseDto<PaymentResponseDto>.Ok(result, "Payment processed."));
    }

    [HttpGet("appointment/{appointmentId:int}")]
    [Authorize]
    public async Task<ActionResult<ApiResponseDto<PaymentResponseDto>>> GetByAppointment(int appointmentId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        var result = await _paymentService.GetByAppointmentIdAsync(appointmentId, userId, role);

        if (result is null)
            return NotFound(ApiResponseDto<PaymentResponseDto>.Fail("Payment not found."));

        return Ok(ApiResponseDto<PaymentResponseDto>.Ok(result));
    }
}

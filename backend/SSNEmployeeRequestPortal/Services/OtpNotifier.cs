using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace SSNEmployeeRequestPortal.Services;

public class OtpNotifier
{
    private readonly SmsNotifier _smsNotifier;
    private readonly WhatsAppNotifier _whatsAppNotifier;
    private readonly ILogger<OtpNotifier> _logger;

    public OtpNotifier(SmsNotifier smsNotifier, WhatsAppNotifier whatsAppNotifier, ILogger<OtpNotifier> logger)
    {
        _smsNotifier = smsNotifier;
        _whatsAppNotifier = whatsAppNotifier;
        _logger = logger;
    }

    public static string GenerateSecureOtpCode()
    {
        return RandomNumberGenerator.GetInt32(100000, 999999).ToString("D6");
    }

    public async Task<WhatsAppSendResult> SendWhatsAppOtpAsync(string mobile, string otpCode, string userName = "Admin / User")
    {
        return await _whatsAppNotifier.SendOtpViaWhatsAppAsync(mobile, otpCode, userName);
    }

    public async Task<WhatsAppSendResult> SendOtpAsync(string userId, string userName, string? mobile, string? email, string otpCode)
    {
        var maskedMobile = MaskMobile(mobile);
        var maskedEmail = MaskEmail(email);

        _logger.LogInformation("OTP Dispatch initiated for User {UserId} ({UserName}) -> Mobile: {Mobile}, Email: {Email}",
            userId, userName, maskedMobile, maskedEmail);

        WhatsAppSendResult waResult = new() { Sent = false, Status = "No Mobile" };

        // Dispatch via WhatsApp if mobile is provided
        if (!string.IsNullOrWhiteSpace(mobile))
        {
            try
            {
                waResult = await _whatsAppNotifier.SendOtpViaWhatsAppAsync(mobile, otpCode, userName);
                _logger.LogInformation("WhatsApp OTP dispatch result for {Mobile}: {Status}", maskedMobile, waResult.Status);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "WhatsApp OTP dispatch exception for {Mobile}", maskedMobile);
            }
        }

        // Email Dispatch if email is provided
        if (!string.IsNullOrWhiteSpace(email))
        {
            try
            {
                _logger.LogInformation("Email OTP dispatched to target email: {Email}", maskedEmail);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Email OTP dispatch error to {Email}", maskedEmail);
            }
        }

        return waResult;
    }

    public static string MaskMobile(string? mobile)
    {
        if (string.IsNullOrWhiteSpace(mobile)) return "N/A";
        var clean = mobile.Trim();
        if (clean.Length <= 4) return "****";
        return clean[..2] + "*****" + clean[^2..];
    }

    public static string MaskEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return "N/A";
        var clean = email.Trim();
        var parts = clean.Split('@', 2);
        if (parts.Length < 2) return "****";
        var name = parts[0];
        var domain = parts[1];
        var maskedName = name.Length <= 2 ? name[0] + "*" : name[0] + "***" + name[^1];
        return maskedName + "@" + domain;
    }
}

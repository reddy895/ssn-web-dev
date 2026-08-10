namespace SSNEmployeeRequestPortal.Services;

public class WhatsAppOptions
{
    public bool Enabled { get; set; } = true;
    public string ProviderName { get; set; } = "WhatsApp Business Gateway";
    public string HttpMethod { get; set; } = "POST";
    public string EndpointUrl { get; set; } = "";
    public string ApiKey { get; set; } = "";
    public string PhoneNumberId { get; set; } = "";
    public string TemplateName { get; set; } = "otp_verification";
    public string CountryCode { get; set; } = "91";
    public int TimeoutSeconds { get; set; } = 15;
    public bool AutoGenerateWhatsAppLink { get; set; } = true;
}

public class WhatsAppSendResult
{
    public bool Sent { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string WhatsAppLink { get; set; } = string.Empty;
}

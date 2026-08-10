namespace SSNEmployeeRequestPortal.Services;

public class SmsOptions
{
    public bool Enabled { get; set; } = false;
    public string ProviderName { get; set; } = "CustomHttp";
    public string HttpMethod { get; set; } = "POST";
    public string EndpointUrl { get; set; } = string.Empty;
    public string AuthorizationHeaderName { get; set; } = string.Empty;
    public string AuthorizationHeaderValue { get; set; } = string.Empty;
    public string ContentType { get; set; } = "FormUrlEncoded"; // FormUrlEncoded or Json
    public string BodyTemplate { get; set; } = string.Empty;
    public string CountryCode { get; set; } = "91";
    public int TimeoutSeconds { get; set; } = 15;
}

public class SmsSendResult
{
    public bool Sent { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}

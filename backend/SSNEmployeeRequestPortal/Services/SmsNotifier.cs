using Microsoft.Extensions.Options;
using SSNEmployeeRequestPortal.Models;
using System.Net;
using System.Text;

namespace SSNEmployeeRequestPortal.Services;

public class SmsNotifier
{
    private readonly HttpClient _httpClient;
    private readonly SmsOptions _options;
    private readonly ILogger<SmsNotifier> _logger;

    public SmsNotifier(HttpClient httpClient, IOptions<SmsOptions> options, ILogger<SmsNotifier> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<SmsSendResult> SendRequestStatusAsync(EmployeeRequest item, string typeName, string requestDetails)
    {
        var mobile = NormalizeMobile(item.EmployeeMobile, _options.CountryCode);
        if (string.IsNullOrWhiteSpace(mobile))
        {
            return new SmsSendResult { Sent = false, Status = "No mobile", Details = "Employee mobile number is missing or invalid." };
        }

        var message = BuildMessage(item, typeName, requestDetails);

        if (!_options.Enabled)
        {
            return new SmsSendResult { Sent = false, Status = "SMS disabled", Details = "SMS gateway is not enabled in appsettings.json." };
        }

        if (string.IsNullOrWhiteSpace(_options.EndpointUrl))
        {
            return new SmsSendResult { Sent = false, Status = "SMS not configured", Details = "SMS EndpointUrl is empty in appsettings.json." };
        }

        try
        {
            _httpClient.Timeout = TimeSpan.FromSeconds(Math.Clamp(_options.TimeoutSeconds, 5, 60));

            var endpoint = ReplaceTokens(_options.EndpointUrl, mobile, message, item, typeName, requestDetails);
            var method = _options.HttpMethod.Equals("GET", StringComparison.OrdinalIgnoreCase) ? HttpMethod.Get : HttpMethod.Post;
            using var request = new HttpRequestMessage(method, endpoint);

            if (!string.IsNullOrWhiteSpace(_options.AuthorizationHeaderName) && !string.IsNullOrWhiteSpace(_options.AuthorizationHeaderValue))
            {
                request.Headers.TryAddWithoutValidation(
                    _options.AuthorizationHeaderName,
                    ReplaceTokens(_options.AuthorizationHeaderValue, mobile, message, item, typeName, requestDetails));
            }

            if (method == HttpMethod.Post)
            {
                var body = ReplaceTokens(_options.BodyTemplate, mobile, message, item, typeName, requestDetails);
                if (_options.ContentType.Equals("Json", StringComparison.OrdinalIgnoreCase))
                {
                    request.Content = new StringContent(body, Encoding.UTF8, "application/json");
                }
                else
                {
                    request.Content = new FormUrlEncodedContent(ParseFormBody(body));
                }
            }

            using var response = await _httpClient.SendAsync(request);
            var responseText = await response.Content.ReadAsStringAsync();
            var shortResponse = responseText.Length > 500 ? responseText[..500] : responseText;

            if (response.IsSuccessStatusCode)
            {
                return new SmsSendResult
                {
                    Sent = true,
                    Status = "SMS sent",
                    Details = $"{_options.ProviderName}: {(int)response.StatusCode} {response.ReasonPhrase}. {shortResponse}".Trim()
                };
            }

            return new SmsSendResult
            {
                Sent = false,
                Status = "SMS failed",
                Details = $"{_options.ProviderName}: {(int)response.StatusCode} {response.ReasonPhrase}. {shortResponse}".Trim()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMS send failed for request {RequestId}", item.Id);
            return new SmsSendResult { Sent = false, Status = "SMS error", Details = ex.Message };
        }
    }

    public static string BuildMessage(EmployeeRequest item, string typeName, string requestDetails)
    {
        var remark = string.IsNullOrWhiteSpace(item.AdminRemark) ? string.Empty : $" Remark: {item.AdminRemark}";
        return $"SSN Infotech: Your {typeName} request #{item.Id} is {item.Status}. Details: {requestDetails}.{remark}";
    }

    public static string NormalizeMobile(string? mobile, string countryCode = "91")
    {
        if (string.IsNullOrWhiteSpace(mobile)) return string.Empty;
        var digits = new string(mobile.Where(char.IsDigit).ToArray());
        if (digits.Length == 10) return countryCode.Trim('+') + digits;
        if (digits.StartsWith("0") && digits.Length == 11) return countryCode.Trim('+') + digits[1..];
        return digits;
    }

    private static string ReplaceTokens(string template, string mobile, string message, EmployeeRequest item, string typeName, string details)
    {
        return template
            .Replace("{mobile}", mobile)
            .Replace("{message}", message)
            .Replace("{messageUrl}", WebUtility.UrlEncode(message))
            .Replace("{id}", item.Id.ToString())
            .Replace("{employeeId}", item.EmployeeId)
            .Replace("{employeeName}", item.EmployeeName)
            .Replace("{status}", item.Status)
            .Replace("{type}", typeName)
            .Replace("{details}", details)
            .Replace("{remark}", item.AdminRemark ?? string.Empty);
    }

    private static IEnumerable<KeyValuePair<string, string>> ParseFormBody(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) yield break;

        foreach (var part in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = part.Split('=', 2);
            var key = WebUtility.UrlDecode(pair[0]);
            var value = pair.Length > 1 ? WebUtility.UrlDecode(pair[1]) : string.Empty;
            if (!string.IsNullOrWhiteSpace(key)) yield return new KeyValuePair<string, string>(key, value);
        }
    }
}

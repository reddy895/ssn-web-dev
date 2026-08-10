namespace SSNEmployeeRequestPortal.Services;

public class TeamOfficeOptions
{
    public bool Enabled { get; set; } = false;
    public string BaseUrl { get; set; } = "https://www.etimeoffice.com";
    public string AttendanceEndpoint { get; set; } = string.Empty;
    public string ApiToken { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordEnvironmentVariable { get; set; } = "TEAMOFFICE_PASSWORD";
}

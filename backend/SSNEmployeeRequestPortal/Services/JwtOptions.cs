namespace SSNEmployeeRequestPortal.Services;

public class JwtOptions
{
    public string SecretKey { get; set; } = "SSN_Enterprise_Secret_JWT_Signing_Key_2026_Must_Be_At_Least_32_Bytes_Long!";
    public string Issuer { get; set; } = "SSNEnterprise";
    public string Audience { get; set; } = "SSNEnterpriseUsers";
    public int ExpirationMinutes { get; set; } = 1440;
}

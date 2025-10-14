namespace SRPFIQ_ApplicationCore.DTO.Auth
{
    public sealed record TokenResult(string Token, int ExpiresInSeconds);
}

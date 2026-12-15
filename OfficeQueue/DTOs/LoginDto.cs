namespace OfficeQueue.DTOs
{
    public record LoginDto(string UserName, string Password);

    public enum LoginResult { Success, InvalidCredentials, LockedOut }
}

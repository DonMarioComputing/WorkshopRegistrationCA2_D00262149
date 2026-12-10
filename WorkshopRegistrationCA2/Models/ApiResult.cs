namespace WorkshopRegistrationCA2.Models;

//each API returns its own success flag and message
public record ApiResult(bool Success, string Message);

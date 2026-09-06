namespace Didyar.Domain.DTOs.Identity.Users;

public record InfoUserDto(string FullName, string Role, bool IsPowerUser, Guid CompanyId);

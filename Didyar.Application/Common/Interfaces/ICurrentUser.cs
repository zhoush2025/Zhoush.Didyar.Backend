namespace Didyar.Application.Common.Interfaces;

public interface ICurrentUser
{
	Guid UserId { get; }
	Guid CompanyId { get; }
	IReadOnlyList<Guid>? GroupIds { get; }
}



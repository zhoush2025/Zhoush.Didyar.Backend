namespace Didyar.Domain.DTOs.Core.Gates;

public class UpdateGateDto : InsertGateDto
{
	public Guid GateId { get; set; }
}

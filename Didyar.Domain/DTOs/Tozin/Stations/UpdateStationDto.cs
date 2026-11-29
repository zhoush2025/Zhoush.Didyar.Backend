namespace Didyar.Domain.DTOs.Tozin.Stations;

public class UpdateStationDto : InsertStationDto
{
	public Guid StationId { get; set; }
}
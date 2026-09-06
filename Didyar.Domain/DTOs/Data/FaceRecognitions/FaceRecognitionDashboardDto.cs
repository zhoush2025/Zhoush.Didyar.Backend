
namespace Didyar.Domain.DTOs.Data.FaceRecognitions;

public class FaceRecognitionDashboardDto
{
	public int TotalPersonnel { get; set; }
	public int PresentCount { get; set; }
	public int TotalTraffic { get; set; }
	public int TotalEntryCount { get; set; }
	public int TotalExitCount { get; set; }
	public int PersonnelEntryCount { get; set; }
	public int PersonnelExitCount { get; set; }
	public int UnknownEntryCount { get; set; }
	public int UnknownExitCount { get; set; }
	public string Gates { get; set; }
	public List<GateData> GateList => Newtonsoft.Json.JsonConvert.DeserializeObject<List<GateData>>(Gates ?? "[]");
}

public class GateData
{
	public Guid GateId { get; set; }
	public string GateName { get; set; }
	public int EnterCount { get; set; }
	public int ExitCount { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Entities.Core;

public class Camera : BaseEntity
{
	[Key]
	public Guid CameraId { get; set; }

	public Guid CompanyId { get; set; }

	public string Name { get; set; }

	public string RTSP { get; set; }

	public string HTTP { get; set; }

	public int? Width { get; set; }

	public int? Height { get; set; }

	public string IP { get; set; }

	public int FPS { get; set; }

	public bool IsActive { get; set; }


	public ICollection<CameraRegion> Regions { get; set; }
	public ICollection<Gate> InputGates { get; set; }
	public ICollection<Gate> OutputGates { get; set; }
}

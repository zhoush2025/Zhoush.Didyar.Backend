using Didyar.Domain.Entities.Core;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.DTOs.Data.TrackPersons;

public class InsertTrackPersonDto
{
	public Guid CameraId { get; set; }

	public Guid? PersonId { get; set; }

	public int Confidence { get; set; } = 0;

	public bool IsFaceRecognized { get; set; } = false;

	public Guid DetectionAreaId { get; set; }

	public Guid? RecognitionAreaId { get; set; }

	public DateTime DateTime { get; set; }

	public string Image { get; set; }

	public bool Enter { get; set; }

	public bool Exit { get; set; }
}

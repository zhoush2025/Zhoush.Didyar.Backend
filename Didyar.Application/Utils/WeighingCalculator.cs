using Didyar.Domain.DTOs.Tozin.Weighings;

namespace Didyar.Application.Utils;

public static class WeighingCalculator
{
	/// <summary>
	/// وزن‌گیری‌ها باید بر اساس Sequence مرتب باشند
	/// </summary>
	public static List<WeighingSegmentDto> BuildSegments(IReadOnlyList<WeighingSyncPass> orderedPasses)
	{
		var result = new List<WeighingSegmentDto>();

		for (int i = 0; i < orderedPasses.Count - 1; i++)
		{
			var first = orderedPasses[i];
			var second = orderedPasses[i + 1];

			bool secondHasCargo = second.CargoTypeId.HasValue || !string.IsNullOrWhiteSpace(second.CargoTypeText);
			var cargoSource = secondHasCargo ? second : first;

			result.Add(new WeighingSegmentDto()
			{
				FromSequence = first.Sequence,
				ToSequence = second.Sequence,
				NetKg = Math.Abs(second.WeightKg - first.WeightKg),
				IsLoading = second.WeightKg > first.WeightKg,
				CargoTypeId = cargoSource.CargoTypeId,
				CargoText = cargoSource.CargoTypeText
			});
		}

		return result;
	}
}
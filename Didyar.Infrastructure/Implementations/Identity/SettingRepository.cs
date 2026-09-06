using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Setting;
using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Identity;

public class SettingRepository : BaseRepository<Setting>, ISettingRepository
{
	private readonly DatabaseContext _context;
	public SettingRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async Task<SettingDto> GetSettingByKey(string key)
	{
		var res = await _context.Settings.Where(x => x.Key == key).Select(x => new SettingDto()
		{
			Key = key,
			SettingId = x.SettingId,
			Value = x.Value
		}).FirstOrDefaultAsync(x => x.Key == key);

		return res;
	}
}

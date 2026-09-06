using Didyar.Domain.DTOs.Identity.Setting;
using Didyar.Domain.Entities.Identity;

namespace Didyar.Application.Repositories.Identitty;

public interface ISettingRepository : IBaseRepository<Setting>
{
	Task<SettingDto> GetSettingByKey(string key);
}

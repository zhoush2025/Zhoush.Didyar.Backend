using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;
using System.ComponentModel.Design;

namespace Didyar.Application.Repositories.Identitty;

public interface IPersonRepository : IBaseRepository<Person>
{
	ValueTask<PaginationResponseDto<PersonListDto>> GetList(PersonListRequestDto model, Guid companyId, Guid userId);
	ValueTask<PersonDto> GetById(Guid personId);
	ValueTask<List<PersonDto>> GetPersons(Guid companyId, DateTime? lastUpdateDateTime, int pageIndex, int pageSize);
	ValueTask<PersonDto> GetPersonById(Guid personId);
	ValueTask<List<ItemListDto>> GetItemList(Guid companyId, Guid userId);
	ValueTask<bool> IsPhoneNumberExists(string phoneNumber);	
	ValueTask<bool> RegisterBaleChatId(string phoneNumber, string chatId);	
}

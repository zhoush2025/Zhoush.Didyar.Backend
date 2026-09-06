using Didyar.Application.Repositories.Data;
using Didyar.Domain.DTOs.Data.Dashboard;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.ExtensionMethods;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Data;

public class DashboardRepository : IDashboardRepository
{
	private readonly DatabaseContext _context;

	public DashboardRepository(DatabaseContext context)
	{
		_context = context;
	}

	public async ValueTask<DashboardDataDto> GetDashboardData(Guid companyId)
	{
		throw new NotImplementedException();
		//var result = new DashboardDataDto();

		//DateTime today = DateTime.Today;

		//DateTime fromDate = today;
		//DateTime toDate = today.AddDays(1).AddTicks(-1);

		//var trackPersonsLinq = await _context.TrackPersons
		//	.Where(x => x.CompanyId == companyId && x.DateTime >= fromDate && x.DateTime <= toDate)
		//	.ToListAsync();

		//var personsLinq = await _context.Persons
		//	.Where(x => x.CompanyId == companyId)
		//	.ToListAsync();

		//var persons = personsLinq.Select(x => new DashboardDataPersonDto()
		//{
		//	FullName = $"{x.FirstName} {x.LastName}",
		//	IsPresent = trackPersonsLinq.Any(y => y.PersonId == x.PersonId),
		//	PersonId = x.PersonId
		//}).ToList();

		//var areasLinq = await _context.Areas
		//	.Where(x => x.CompanyId == companyId)
		//	.ToListAsync();

		//var areas = areasLinq.Select(x => new DashboardDataAreaDto()
		//{
		//	AreaId = x.AreaId,
		//	Name = x.Name,
		//}).ToList();

		//var trackPersons = trackPersonsLinq.Select(x => new DashboardDataTrackPersonDto()
		//{
		//	TrackPersonId = x.TrackPersonId,
		//	PersonId = x.PersonId,
		//	DateTime = x.DateTime.ToPersian(),
		//	Enter = x.Enter,
		//	Exit = x.Exit
		//}).ToList();

		//result.Persons = persons;
		//result.Areas = areas;
		//result.TrackPersons = trackPersons;

		//return result;
	}
}

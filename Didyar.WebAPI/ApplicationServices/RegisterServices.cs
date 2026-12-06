using Didyar.Application.Common.Interfaces;
using Didyar.Application.Repositories.Core;
using Didyar.Application.Repositories.Data;
using Didyar.Application.Repositories.Events;
using Didyar.Application.Repositories.Identitty;
using Didyar.Application.Repositories.Reports;
using Didyar.Application.Repositories.System;
using Didyar.Application.Repositories.Tozin;
using Didyar.Application.Services.Implementations;
using Didyar.Application.Services.Interfaces;
using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Implementations.Core;
using Didyar.Infrastructure.Implementations.Data;
using Didyar.Infrastructure.Implementations.Events;
using Didyar.Infrastructure.Implementations.Identity;
using Didyar.Infrastructure.Implementations.Reports;
using Didyar.Infrastructure.Implementations.System;
using Didyar.Infrastructure.Implementations.Tozin;
using Didyar.WebAPI.ActionFilters;
using Didyar.WebAPI.BackgroundServices;
using Didyar.WebAPI.Hubs;
using Didyar.WebAPI.Services;

namespace Didyar.WebAPI.ApplicationServices;

public static class RegisterService
{
	public static void RegisterServices(this IServiceCollection services)
	{
		services.AddHttpContextAccessor();

		services.AddScoped<IPersonRepository, PersonRepository>();
		services.AddScoped<ICameraRepository, CameraRepository>();
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<ICompanyRepository, CompanyRepository>();
		services.AddScoped<IPersonPhotoRepository, PersonPhotoRepository>();
		services.AddScoped<IDashboardRepository, DashboardRepository>();
		services.AddScoped<ICameraRegionRepository, CameraRegionRepository>();
		services.AddScoped<IGateRepository, GateRepository>();
		services.AddScoped<IVehicleRepository, VehicleRepository>();
		services.AddScoped<IPlaqueDetectionRepository, PlaqueDetectionRepository>();
		services.AddScoped<IFaceRecognitionRepository, FaceRecognitionRepository>();
		services.AddScoped<IMenuRepository, MenuRepository>();
		services.AddScoped<IMenuActionRepository, MenuActionRepository>();
		services.AddScoped<IRoleRepository, RoleRepository>();
		services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
		services.AddScoped<ISettingRepository, SettingRepository>();
		services.AddScoped<IProvinceRepository, ProvinceRepository>();
		services.AddScoped<IPlaqueTypeRepository, PlaqueTypeRepository>();
		services.AddScoped<IBasicDataRepository, BasicDataRepository>();
		services.AddScoped<IGroupRepository, GroupRepository>();
		services.AddScoped<IGroupItemRepository, GroupItemRepository>();
		services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
		services.AddScoped<IAlertRepository, AlertRepository>();
		services.AddScoped<IAlertPersonRepository, AlertPersonRepository>();
		services.AddScoped<IAlertNotificationTypeRepository, AlertNotificationTypeRepository>();
		services.AddScoped<IAlertDetailRepository, AlertDetailRepository>();
		services.AddScoped<IAlertScheduleRepository, AlertScheduleRepository>();
		services.AddScoped<IAlertDetailGateRepository, AlertDetailGateRepository>();
		services.AddScoped<IDetectionEventRepository, DetectionEventRepository>();
		services.AddScoped<IDepartmentRepository, DepartmentRepository>();
		services.AddScoped<IDepartmentGateRepository, DepartmentGateRepository>();
		services.AddScoped<IDepartmentPersonRepository, DepartmentPersonRepository>();
		services.AddScoped<IDepartmentVehicleRepository, DepartmentVehicleRepository>();
		services.AddScoped<IShiftRepository, ShiftRepository>();
		services.AddScoped<IShiftScheduleRepository, ShiftScheduleRepository>();
		services.AddScoped<IReportRepository, ReportRepository>();
		services.AddScoped<ICameraLogRepository, CameraLogRepository>();
		services.AddScoped<ISoftwareRepository, SoftwareRepository>();
		services.AddScoped<ISmsTemplateRepository, SmsTemplateRepository>();
		services.AddScoped<IStationRepository, StationRepository>();
		services.AddScoped<IVehicleTypeRepository, VehicleTypeRepository>();
		services.AddScoped<IWeighingRepository, WeighingRepository>();
		services.AddScoped<IWeighingPassRepository, WeighingPassRepository>();

		services.AddSingleton<IAlertQueue, AlertQueue>();
		services.AddSingleton<ISmsService, SmsService>();
		services.AddSingleton<IReportService, ReportService>();

		services.AddScoped<ICurrentUser, CurrentUser>();

		services.AddScoped<ITelegramService, TelegramService>();
		services.AddScoped<ISignalRService, SignalRService>();
		//services.AddScoped<IBaleService, BaleService>();

		services.AddHttpClient<IBaleService, BaleService>();


		services.AddHostedService<AlertBackgroundService>();
		services.AddHostedService<SoftwareMonitorService>();

		services.AddSingleton<DidyarHub>();
		services.AddSingleton<EventService>();
	}
}

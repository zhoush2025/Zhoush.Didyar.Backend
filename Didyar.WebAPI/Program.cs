using Didyar.Domain.DTOs.SmsIR;
using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.SeedData;
using Didyar.WebAPI.ActionFilters;
using Didyar.WebAPI.ApplicationServices;
using Didyar.WebAPI.Handlers;
using Didyar.WebAPI.Hubs;
using Didyar.WebAPI.Middlewares;
using Didyar.WebAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddControllers(options =>
{
	options.Filters.Add<ValidationModelStateFilter>();
});

builder.Services.Configure<FormOptions>(options =>
{
	options.MultipartBodyLengthLimit = 104857600; // 100 MB limit
});

#region Register Services
builder.Services.RegisterServices();
#endregion

#region Swagger

builder.Services.AddSwaggerGen(options =>
{
	options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo() { Title = "Didyar Web API", Version = "v1" });
	options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());

	var securitySchema = new OpenApiSecurityScheme
	{
		Name = "Authorization",
		In = ParameterLocation.Header,
		Type = SecuritySchemeType.Http,
		Scheme = "bearer",
		Reference = new OpenApiReference
		{
			Type = ReferenceType.SecurityScheme,
			Id = "Bearer"
		},
	};

	options.AddSecurityDefinition("Bearer", securitySchema);

	var securityRequirement = new OpenApiSecurityRequirement
				{
					{ securitySchema, new[] { "Bearer" } }
				};

	options.AddSecurityRequirement(securityRequirement);

	options.EnableAnnotations();
});

#endregion

#region Identity

builder.Services.AddIdentity<User, Role>().AddEntityFrameworkStores<DatabaseContext>().AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
	options.Password.RequireDigit = false;
	options.Password.RequiredLength = 1;
	options.Password.RequireLowercase = false;
	options.Password.RequireNonAlphanumeric = false;
	options.Password.RequireUppercase = false;
});

#endregion

#region Database Context

builder.Services.AddDbContext<DatabaseContext>(options =>
{
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
		b => b.MigrationsAssembly("Didyar.Infrastructure").MigrationsHistoryTable("MigrationsHistory", "EF"));
});


#endregion

#region Authentication

builder.Services.AddAuthentication(options =>
{
	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
	options.SaveToken = true;
	options.RequireHttpsMetadata = false;
	options.TokenValidationParameters = new TokenValidationParameters()
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		ClockSkew = TimeSpan.Zero,

		ValidAudience = builder.Configuration["JWT:ValidAudience"],
		ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
		IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"]))
	};
});

#endregion

#region CORS
builder.Services.AddCors(options => options.AddPolicy("CorsPolicy",
		builder =>
		{
			builder.AllowAnyMethod()
				   .AllowAnyHeader()
				   .SetIsOriginAllowed((host) => true)
				   .AllowCredentials();
		}));
#endregion

#region SMSIR
builder.Services.Configure<SmsIrOptions>(builder.Configuration.GetSection("SMS"));
#endregion

//if (builder.Environment.IsProduction())
//{
	var contentRoot = builder.Environment.ContentRootPath;
	var licenseFile = Path.Combine(contentRoot, "wwwroot/Reports", "license.key");
	Stimulsoft.Base.StiLicense.LoadFromFile(licenseFile);
//}




builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.

#region Static Files
app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions
{
	FileProvider = new PhysicalFileProvider(
		Path.Combine(app.Environment.WebRootPath, "plaque-detection-images")),
	RequestPath = "/plaque-detection-images"
});
#endregion

#region Response Wrapper
app.UseMiddleware<ResponseWrapperMiddleware>(Array.Empty<object>());
#endregion

#region Exception Handler
app.UseMiddleware<ExceptionMiddleware>();
#endregion

#region JWT
app.UseMiddleware<JwtMiddleware>();
#endregion

#region CORS
app.UseCors("CorsPolicy");
#endregion

#region Swagger
app.UseSwagger();
app.UseSwaggerUI(options =>
{
	options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
	options.DocumentTitle = "Didyar Web API";
});
#endregion

#region Data Seeder
app.MapGet("/seed-data", async (IServiceProvider serviceProvider) =>
{
	await DataSeeder.SeedData(serviceProvider);

	return "Data seeded!";
}).ExcludeFromDescription();

#endregion

#region Authentication
app.UseAuthentication();

app.UseAuthorization();
#endregion

#region DB Migration
using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

	var pending = db.Database.GetPendingMigrations().ToList();

	foreach (var migration in pending)
	{
		try
		{
			db.Database.Migrate(migration);
			Console.WriteLine($"{migration} applied.");
		}
		catch (Exception ex)
		{
			Console.WriteLine($"{migration} failed: {ex.Message}");
		}
	}
}
#endregion

//app.UseHttpsRedirection();

app.UseWebSockets();

app.UseAuthorization();

app.MapControllers();

app.MapHub<DidyarHub>("/hub");

app.Map("/ws", async context =>
{
	if (context.WebSockets.IsWebSocketRequest)
	{
		var webSocket = await context.WebSockets.AcceptWebSocketAsync();
		await WebSocketHandler.HandleSocket(webSocket);
	}
	else
	{
		context.Response.StatusCode = 400;
	}
});

app.MapGet("/events", async (
	HttpContext context,
	EventService eventService) =>
{
	context.Response.Headers.ContentType = "text/event-stream";
	context.Response.Headers.CacheControl = "no-cache";
	context.Response.Headers.Append("X-Accel-Buffering", "no");

	await context.Response.WriteAsync(": connected\n\n");

	await foreach (var message in eventService.Subscribe(
		context.RequestAborted))
	{
		await context.Response.WriteAsync(
			$"event: notification\ndata: {message}\n\n");

		await context.Response.Body.FlushAsync();
	}
});

app.Run();

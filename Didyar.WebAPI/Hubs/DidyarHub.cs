using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Data.PlaqueDetections;
using Didyar.Domain.Entities.Data;
using Didyar.Domain.Entities.Identity;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;

namespace Didyar.WebAPI.Hubs;

[JwtAuthorize]
public class DidyarHub : Hub
{
	private static readonly List<HubUserDto> ConnectedUsers = new List<HubUserDto>();
	private IConfiguration _config;

	public DidyarHub(IConfiguration config)
	{
		_config = config;
	}

	public override Task OnConnectedAsync()
	{
		var userManager = Context.GetHttpContext().RequestServices.GetService<UserManager<User>>();

		var token = Context.GetHttpContext().Request.Query["access_token"].FirstOrDefault();
		string connectionId = Context.ConnectionId;
		if (token != null && !ConnectedUsers.Any(x => x.ConnectionId == connectionId))
		{
			bool tokenIsValid = TokenManager.CheckTokenIsValid(token, _config);
			if (tokenIsValid)
			{
				var principals = TokenManager.GetPrincipalFromExpiredToken(token, _config);
				if (principals != null)
				{
					var userId = Guid.Parse(principals.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value);

					var user = userManager.FindByIdAsync(userId.ToString()).Result;

					var hubUser = new HubUserDto()
					{
						ConnectionId = connectionId,
						CompanyId = user?.CompanyId,
						UserId = userId,
						PersonId = user?.PersonId
					};

					ConnectedUsers.Add(hubUser);
				}
			}
		}

		if (!ConnectedUsers.Any(x => x.ConnectionId == connectionId))
		{
			var hubUser = new HubUserDto()
			{
				ConnectionId = connectionId,
				CompanyId = null,
				UserId = null,
				RequestedCameraIds = new List<Guid>()
			};

			ConnectedUsers.Add(hubUser);
		}

		return base.OnConnectedAsync();
	}


	public string RequestCameras(List<Guid> cameraIds)
	{
		try
		{
			string connectionId = Context.ConnectionId;

			if (ConnectedUsers.Any(x => x.ConnectionId == connectionId))
			{
				HubUserDto model = ConnectedUsers.FirstOrDefault(x => x.ConnectionId == connectionId)!;
				model!.RequestedCameraIds = cameraIds;
			}

			return string.Empty;
		}
		catch (Exception ex)
		{
			return ex.ToString();
		}
	}

	public async Task<string> OnNewPersonMovementReceived(FaceRecognitionSignalrDto input)
	{
		try
		{
			var connectionIds = ConnectedUsers.Where(x => x.RequestedCameraIds.Contains(input.CameraId)).Select(x => x.ConnectionId).ToList();

			foreach (var connectionId in connectionIds)
			{
				await Clients.Client(connectionId).SendAsync("NewPersonMovementReceived", input);
			}

			return string.Empty;
		}
		catch(Exception ex) 
		{
			return ex.ToString();
		}
	}

	public async Task<string> OnNewVehicleMovementReceived(PlaqueDetectionSignalrDto input)
	{
		try
		{
			var connectionIds = ConnectedUsers.Where(x => x.RequestedCameraIds != null && x.RequestedCameraIds.Contains(input.CameraId)).Select(x => x.ConnectionId).ToList();

			foreach (var connectionId in connectionIds)
			{
				await Clients.Client(connectionId).SendAsync("NewVehicleMovementReceived", input);
			}

			return string.Empty;
		}
		catch (Exception ex)
		{
			return ex.ToString();
		}
	}

	public async Task<string> OnNewEvents(List<Guid> personIds, DetectionEvent detectionEvent)
	{
		try
		{
			var connectionIds = ConnectedUsers.Where(x => personIds.Contains(x.PersonId ?? Guid.Empty)).Select(x => x.ConnectionId).ToList();

			foreach (var connectionId in connectionIds)
			{
				await Clients.Client(connectionId).SendAsync("NewEventReceived", detectionEvent);
			}

			return string.Empty;
		}
		catch (Exception ex)
		{
			return ex.ToString();
		}
	}
}

public class HubUserDto
{
	public string ConnectionId { get; set; } = "";

	public Guid? CompanyId { get; set; }

	public Guid? UserId { get; set; }

	public Guid? PersonId { get; set; }

	public List<Guid> RequestedCameraIds { get; set; }
}

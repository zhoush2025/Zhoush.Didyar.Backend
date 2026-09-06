using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;

namespace Didyar.WebAPI.Handlers;

public static class WebSocketHandler
{
	static Dictionary<string, WebSocket> clients = new();
	static ConcurrentDictionary<string, List<WebSocket>> cameraSubscribers = new();

	public static async Task HandleSocket(WebSocket socket)
	{
		var buffer = new byte[1024 * 64];
		var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

		// فرض: اولین پیام متصل کننده نوع کلاینت را مشخص می‌کند ("web" یا "python")
		string obj = Encoding.UTF8.GetString(buffer, 0, result.Count);

		var data = JsonConvert.DeserializeObject<dynamic>(obj);

		string role = data.role;

		string cameraId = data.role == "python" ? data.cameraId : string.Empty;

		if (role == "python_master")
		{
			clients.Add("python_master", socket);
		}

		while (socket.State == WebSocketState.Open)
		{
			result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

			if (result.MessageType == WebSocketMessageType.Text && role == "web")
			{
				try
				{
					string strMessage = Encoding.UTF8.GetString(buffer, 0, result.Count);
					var message = JsonConvert.DeserializeObject<dynamic>(strMessage);

					string camId = message.CameraId.ToString().ToUpper();

					foreach (var kvp in cameraSubscribers)
					{
						kvp.Value.RemoveAll(s => s == socket);
					}


					cameraSubscribers.AddOrUpdate(camId,
						new List<WebSocket> { socket },
						(key, existingList) =>
						{
							existingList.Add(socket);
							return existingList;
						});

					if (clients.TryGetValue("python_master", out var pythonMasterSocket))
					{
						if (pythonMasterSocket.State == WebSocketState.Open)
						{
							var messageObj = new { cameraId = camId };
							string sss = JsonConvert.SerializeObject(messageObj);
							var bytes = Encoding.UTF8.GetBytes(sss);

							await pythonMasterSocket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);
						}
					}
				}
				catch { }
			}

			if (role == "python")
			{
				if (cameraSubscribers.TryGetValue(cameraId.ToUpper(), out var subscribers))
				{
					foreach (var subscriber in subscribers)
					{
						if (subscriber.State == WebSocketState.Open)
						{
							await subscriber.SendAsync(new ArraySegment<byte>(buffer, 0, result.Count), WebSocketMessageType.Binary, true, CancellationToken.None);
						}
					}
				}
			}
		}

		clients.Remove(role);
		await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
	}
}



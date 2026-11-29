using System.Net.Http.Headers;
using System.Net.Http;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class AuthTokenHandler : DelegatingHandler
{
	private readonly AuthSession _session;

	public AuthTokenHandler(AuthSession session)
	{
		_session = session;
	}

	protected override Task<HttpResponseMessage> SendAsync(
		HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (_session.IsAuthenticated)
		{
			request.Headers.Authorization =
				new AuthenticationHeaderValue("Bearer", _session.Token);

			request.Headers.Add("Companyid", "61f6d9d9-7590-49db-989f-2548582b091b");
		}

		return base.SendAsync(request, cancellationToken);
	}
}
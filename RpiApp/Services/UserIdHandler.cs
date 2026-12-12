namespace RpiApp.Services;

/// <summary>Adds the signed-in user's id to every API call (stand-in for a bearer token).</summary>
public sealed class UserIdHandler(ISessionService session) : DelegatingHandler
{
	private const string HeaderName = "X-User-Id";

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (session.CurrentUser is { } user)
			request.Headers.TryAddWithoutValidation(HeaderName, user.UserId.ToString());

		return base.SendAsync(request, cancellationToken);
	}
}

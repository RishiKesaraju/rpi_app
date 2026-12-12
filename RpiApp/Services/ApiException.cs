namespace RpiApp.Services;

/// <summary>The API answered with an error; <see cref="Exception.Message"/> is safe to show to the user.</summary>
public sealed class ApiException(string message, System.Net.HttpStatusCode statusCode) : Exception(message)
{
	public System.Net.HttpStatusCode StatusCode { get; } = statusCode;
}

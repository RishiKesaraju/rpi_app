using System.Net.Http.Json;
using System.Text.Json;
using RpiApp.Models;

namespace RpiApp.Services;

public sealed class RpiApiClient(HttpClient httpClient) : IRpiApiClient
{
	public async Task<IReadOnlyList<LoginUser>> GetLoginUsersAsync(CancellationToken cancellationToken = default) =>
		await GetListAsync<LoginUser>("api/dev/users", cancellationToken);

	public async Task<IReadOnlyList<GoalItem>> GetMyGoalsAsync(CancellationToken cancellationToken = default) =>
		await GetListAsync<GoalItem>("api/goals", cancellationToken);

	public async Task<IReadOnlyList<FiscalYearItem>> GetFiscalYearsAsync(CancellationToken cancellationToken = default) =>
		await GetListAsync<FiscalYearItem>("api/fiscal-years", cancellationToken);

	public async Task<GoalItem> CreateGoalAsync(CreateGoalInput input, CancellationToken cancellationToken = default)
	{
		using var response = await httpClient.PostAsJsonAsync("api/goals", input, cancellationToken);
		return await ReadAsync<GoalItem>(response, cancellationToken);
	}

	public async Task<GoalItem> UpdateGoalAsync(long goalId, UpdateGoalInput input, CancellationToken cancellationToken = default)
	{
		using var response = await httpClient.PutAsJsonAsync($"api/goals/{goalId}", input, cancellationToken);
		return await ReadAsync<GoalItem>(response, cancellationToken);
	}

	public async Task DeleteGoalAsync(long goalId, CancellationToken cancellationToken = default)
	{
		using var response = await httpClient.DeleteAsync($"api/goals/{goalId}", cancellationToken);
		await EnsureSuccessAsync(response, cancellationToken);
	}

	private async Task<IReadOnlyList<T>> GetListAsync<T>(string url, CancellationToken cancellationToken)
	{
		using var response = await httpClient.GetAsync(url, cancellationToken);
		return await ReadAsync<List<T>>(response, cancellationToken);
	}

	private static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		await EnsureSuccessAsync(response, cancellationToken);
		return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
			?? throw new ApiException("The server returned an empty response.", response.StatusCode);
	}

	private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		if (response.IsSuccessStatusCode)
			return;

		throw new ApiException(await ReadProblemAsync(response, cancellationToken), response.StatusCode);
	}

	/// <summary>Extracts a readable message from an RFC 7807 problem response.</summary>
	private static async Task<string> ReadProblemAsync(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		var fallback = $"The request failed ({(int)response.StatusCode}).";

		try
		{
			using var document = await JsonDocument.ParseAsync(
				await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
			var root = document.RootElement;

			if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
			{
				var messages = errors.EnumerateObject()
					.SelectMany(e => e.Value.EnumerateArray())
					.Select(m => m.GetString())
					.Where(m => !string.IsNullOrWhiteSpace(m));
				var joined = string.Join("\n", messages);
				if (joined.Length > 0)
					return joined;
			}

			if (root.TryGetProperty("detail", out var detail) && detail.GetString() is { Length: > 0 } text)
				return text;
		}
		catch (Exception ex) when (ex is JsonException or InvalidOperationException)
		{
			// Not a problem document; use the fallback.
		}

		return fallback;
	}
}

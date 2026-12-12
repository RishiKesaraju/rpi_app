namespace RpiApp.Models;

public sealed record LoginUser(int UserId, string FullName, string? JobTitle, bool IsManager)
{
	public string Initials =>
		string.Concat(FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(p => char.ToUpperInvariant(p[0])));

	public string RoleLabel => IsManager ? "Manager" : "Employee";
}

namespace Rpi.Services.Contracts;

public sealed record LoginUserResponse(
    int UserId,
    string FullName,
    string? JobTitle,
    bool IsManager);

using System.ComponentModel.DataAnnotations;

namespace Rpi.Services.Contracts;

public sealed record SetPasswordRequest
{
    [Range(1, int.MaxValue)]
    public int UserId { get; init; }

    [Required, MinLength(8)]
    public string Password { get; init; } = string.Empty;
}

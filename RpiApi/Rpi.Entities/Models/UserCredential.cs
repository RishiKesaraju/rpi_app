using System;

namespace Rpi.Entities.Models;

public partial class UserCredential
{
    public int UserCredentialId { get; set; }

    public int UserId { get; set; }

    public byte[] PasswordHash { get; set; } = null!;

    public byte[] PasswordSalt { get; set; } = null!;

    public DateTime PasswordChangedAt { get; set; }

    public int FailedLoginAttempt { get; set; }

    public virtual User User { get; set; } = null!;
}

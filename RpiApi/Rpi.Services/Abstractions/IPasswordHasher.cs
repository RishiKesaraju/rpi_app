namespace Rpi.Services.Abstractions;

public interface IPasswordHasher
{
    /// <summary>Hashes a password with a new random salt.</summary>
    (byte[] Hash, byte[] Salt) Hash(string password);

    bool Verify(string password, byte[] hash, byte[] salt);
}

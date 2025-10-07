using System.Security.Cryptography;
using System.Text;
using SM.Application.Service.Security;

namespace SM.Infrastructure.Adapters.Security;

public class PasswordHasher : IPasswordHasher {
  private const int SaltSize = 16;
  private const int KeySize = 32;
  private const int Iterations = 100_000;

  public string HashPassword(string password) {
    var salt = RandomNumberGenerator.GetBytes(SaltSize);
    var key = Rfc2898DeriveBytes.Pbkdf2(
      Encoding.UTF8.GetBytes(password),
      salt,
      Iterations,
      HashAlgorithmName.SHA256,
      KeySize
    );

    return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
  }

  public bool VerifyPassword(string password, string hashedPassword) {
    var parts = hashedPassword.Split('.', 3);
    if (parts.Length != 3) {
      return false;
    }

    if (!int.TryParse(parts[0], out var iterations)) {
      return false;
    }

    var salt = Convert.FromBase64String(parts[1]);
    var key = Convert.FromBase64String(parts[2]);

    var keyToCheck = Rfc2898DeriveBytes.Pbkdf2(
      Encoding.UTF8.GetBytes(password),
      salt,
      iterations,
      HashAlgorithmName.SHA256,
      key.Length
    );

    return CryptographicOperations.FixedTimeEquals(key, keyToCheck);
  }
}
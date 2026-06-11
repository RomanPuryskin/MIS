namespace MedInfoSystem.Core.Security;

public static class PasswordHashingPolicy
{
    public const int MinimumPasswordLength = 15;
    public const int MustAcceptPasswordLengthAtLeast = 64;
    public const int SaltBytes = 16;

    public const string PreferredAlgorithm = "Argon2id";
    public const int Argon2idMemoryKiB = 19 * 1024;
    public const int Argon2idIterations = 2;
    public const int Argon2idParallelism = 1;

    public const string FipsFallbackAlgorithm = "PBKDF2-HMAC-SHA256";
    public const int Pbkdf2Sha256Iterations = 600_000;
}

using System.Security.Cryptography;

namespace TodoListApp;

public sealed class Profile
{
    private const int PasswordIterations = 600_000;
    private const int SaltLength = 16;
    private const int HashLength = 32;

    public static Profile Create(string login, string password, string firstName, string lastName, int birthYear)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltLength);
        byte[] hash = Hash(password, salt);
        string stored = $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        return new Profile(Guid.NewGuid(), login, stored, firstName, lastName, birthYear);
    }

    internal Profile(Guid id, string login, string password, string firstName, string lastName, int birthYear)
    {
        Id = id;
        Login = login;
        Password = password;
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    public Guid Id { get; }
    public string Login { get; }
    internal string Password { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public int BirthYear { get; }

    public bool CheckPassword(string password)
    {
        string[] fields = Password.Split(':');
        Span<byte> salt = stackalloc byte[SaltLength];
        Span<byte> hash = stackalloc byte[HashLength];
        if (fields.Length != 2 || !Convert.TryFromBase64String(fields[0], salt, out int saltSize) ||
            saltSize != salt.Length || !Convert.TryFromBase64String(fields[1], hash, out int hashSize) ||
            hashSize != hash.Length)
            return false;

        return CryptographicOperations.FixedTimeEquals(hash, Hash(password, salt));
    }

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";

    private static byte[] Hash(string password, ReadOnlySpan<byte> salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, PasswordIterations, HashAlgorithmName.SHA256, HashLength);
}

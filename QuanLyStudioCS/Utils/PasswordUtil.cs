using System.Security.Cryptography;
using System.Text;

namespace QuanLyStudioCS.Utils;

/// <summary>
/// Tiện ích băm mật khẩu chuẩn PBKDF2-HMAC-SHA256 kèm salt ngẫu nhiên 16 byte.
/// Tương thích chính xác từng bit với định dạng pbkdf2$65536$saltBase64$hashBase64 trong QuanLyStudio.sql.
/// </summary>
public static class PasswordUtil
{
    private const string Prefix = "pbkdf2";
    private const int Iterations = 65_536;
    private const int SaltBytes = 16;
    private const int KeyBytes = 32; // 256-bit

    public static string HashPassword(string? plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            throw new ArgumentException("Mật khẩu không được để trống.");

        byte[] salt = RandomNumberGenerator.GetBytes(SaltBytes);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(plainText),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeyBytes);

        return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Matches(string? plainText, string? storedHash)
    {
        if (string.IsNullOrEmpty(plainText) || string.IsNullOrEmpty(storedHash)
            || !storedHash.StartsWith($"{Prefix}$", StringComparison.Ordinal))
        {
            return false;
        }

        string[] parts = storedHash.Split('$');
        if (parts.Length != 4 || !int.TryParse(parts[1], out int iterations) || iterations <= 0)
            return false;

        try
        {
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expectedHash = Convert.FromBase64String(parts[3]);
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(plainText),
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static bool IsStrongPassword(string? password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            return false;

        bool hasUpper = false, hasLower = false, hasDigit = false;
        foreach (char c in password)
        {
            if (char.IsUpper(c)) hasUpper = true;
            else if (char.IsLower(c)) hasLower = true;
            else if (char.IsDigit(c)) hasDigit = true;
        }
        return hasUpper && hasLower && hasDigit;
    }

    public static string StrengthRuleMessage =>
        "Mật khẩu phải có tối thiểu 8 ký tự, bao gồm ít nhất 1 chữ hoa, 1 chữ thường và 1 chữ số.";
}

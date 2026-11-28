using System.Security.Cryptography;
using System.Text;

namespace IdentityTenant.Application.Common;

public static class TemporaryPasswordGenerator
{
    private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%&*";

    public static string Generate(int length = 16)
    {
        var bytes = new byte[length];
        RandomNumberGenerator.Fill(bytes);
        var result = new StringBuilder(length);
        foreach (var b in bytes)
        {
            result.Append(Chars[b % Chars.Length]);
        }
        return result.ToString();
    }
}

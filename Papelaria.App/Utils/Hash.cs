using System.Security.Cryptography;
using System.Text;

namespace Papelaria.App.Utils;

public static class Hash
{
    /// <summary>SHA-256 em hexadecimal minúsculo (mesmo formato do SHA2() do MySQL).</summary>
    public static string Sha256(string texto)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

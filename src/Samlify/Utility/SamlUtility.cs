using System.IO.Compression;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;

namespace Samlify.Utility;

/// <summary>
/// Utility functions for SAML operations including encoding, compression, and certificate handling
/// </summary>
public static class SamlUtility
{
    /// <summary>
    /// Encode string to Base64
    /// </summary>
    public static string Base64Encode(string message)
    {
        var bytes = Encoding.UTF8.GetBytes(message);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Encode bytes to Base64
    /// </summary>
    public static string Base64Encode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Decode Base64 string
    /// </summary>
    public static string Base64Decode(string base64Message)
    {
        var bytes = Convert.FromBase64String(base64Message);
        return Encoding.UTF8.GetString(bytes);
    }

    /// <summary>
    /// Decode Base64 string to bytes
    /// </summary>
    public static byte[] Base64DecodeToBytes(string base64Message)
    {
        return Convert.FromBase64String(base64Message);
    }

    /// <summary>
    /// Compress string using DEFLATE algorithm (raw, no headers)
    /// </summary>
    public static byte[] DeflateString(string message)
    {
        var bytes = Encoding.UTF8.GetBytes(message);
        using var output = new MemoryStream();
        using (var deflateStream = new DeflateStream(output, CompressionLevel.Optimal))
        {
            deflateStream.Write(bytes, 0, bytes.Length);
        }
        return output.ToArray();
    }

    /// <summary>
    /// Decompress DEFLATE compressed string
    /// </summary>
    public static string InflateString(string compressedBase64String)
    {
        var compressedBytes = Convert.FromBase64String(compressedBase64String);
        using var input = new MemoryStream(compressedBytes);
        using var deflateStream = new DeflateStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        deflateStream.CopyTo(output);
        return Encoding.UTF8.GetString(output.ToArray());
    }

    /// <summary>
    /// Normalize certificate string by removing headers, footers, whitespace, and line breaks
    /// </summary>
    public static string NormalizeCertString(string certString)
    {
        return certString
            .Replace("\n", "")
            .Replace("\r", "")
            .Replace("-----BEGIN CERTIFICATE-----", "")
            .Replace("-----END CERTIFICATE-----", "")
            .Replace(" ", "")
            .Replace("\t", "");
    }

    /// <summary>
    /// Normalize PEM private key string
    /// </summary>
    public static string NormalizePemString(string pemString)
    {
        return pemString
            .Replace("\n", "")
            .Replace("\r", "")
            .Replace("-----BEGIN RSA PRIVATE KEY-----", "")
            .Replace("-----END RSA PRIVATE KEY-----", "")
            .Replace("-----BEGIN PRIVATE KEY-----", "")
            .Replace("-----END PRIVATE KEY-----", "")
            .Replace(" ", "")
            .Replace("\t", "");
    }

    /// <summary>
    /// Extract public key from X509 certificate
    /// </summary>
    public static string GetPublicKeyPemFromCertificate(string x509Certificate)
    {
        var certString = NormalizeCertString(x509Certificate);
        var certBytes = Convert.FromBase64String(certString);

        using var cert = new X509Certificate2(certBytes);
        var publicKey = cert.GetRSAPublicKey();

        if (publicKey == null)
            throw new InvalidOperationException("Certificate does not contain an RSA public key");

        var publicKeyBytes = publicKey.ExportSubjectPublicKeyInfo();
        var base64 = Convert.ToBase64String(publicKeyBytes);

        return FormatPemKey(base64, "PUBLIC KEY");
    }

    /// <summary>
    /// Read and decrypt private key from PEM format
    /// </summary>
    public static string ReadPrivateKey(string keyString, string? passphrase = null)
    {
        if (string.IsNullOrEmpty(passphrase))
        {
            return keyString;
        }

        // If passphrase is provided, we need to decrypt the key
        // For encrypted PEM keys, .NET can handle this during import
        try
        {
            var normalizedKey = keyString.Trim();

            // Try to load as encrypted key
            using var rsa = RSA.Create();
            if (normalizedKey.Contains("ENCRYPTED"))
            {
                rsa.ImportEncryptedPkcs8PrivateKey(
                    Encoding.UTF8.GetBytes(passphrase),
                    Convert.FromBase64String(NormalizePemString(normalizedKey)),
                    out _
                );
            }
            else
            {
                rsa.ImportFromPem(normalizedKey);
            }

            return rsa.ExportRSAPrivateKeyPem();
        }
        catch
        {
            // If decryption fails, return as-is
            return keyString;
        }
    }

    /// <summary>
    /// Format a base64 key string into PEM format
    /// </summary>
    public static string FormatPemKey(string base64Key, string keyType)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"-----BEGIN {keyType}-----");

        // Split into 64-character lines
        for (int i = 0; i < base64Key.Length; i += 64)
        {
            var length = Math.Min(64, base64Key.Length - i);
            sb.AppendLine(base64Key.Substring(i, length));
        }

        sb.AppendLine($"-----END {keyType}-----");
        return sb.ToString();
    }

    /// <summary>
    /// URL encode for use in query strings (RFC 3986)
    /// </summary>
    public static string UrlEncode(string value)
    {
        return Uri.EscapeDataString(value);
    }

    /// <summary>
    /// URL decode
    /// </summary>
    public static string UrlDecode(string value)
    {
        return Uri.UnescapeDataString(value);
    }

    /// <summary>
    /// Generate a unique ID for SAML messages
    /// </summary>
    public static string GenerateId()
    {
        return $"_{Guid.NewGuid():N}";
    }

    /// <summary>
    /// Get current UTC timestamp in SAML format (ISO 8601)
    /// </summary>
    public static string GetSamlTimestamp()
    {
        return DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
    }

    /// <summary>
    /// Parse SAML timestamp to DateTime
    /// </summary>
    public static DateTime ParseSamlTimestamp(string timestamp)
    {
        return DateTime.Parse(timestamp, null, System.Globalization.DateTimeStyles.RoundtripKind);
    }

    /// <summary>
    /// Check if an array is non-empty
    /// </summary>
    public static bool IsNonEmptyArray<T>(IEnumerable<T>? array)
    {
        return array?.Any() ?? false;
    }

    /// <summary>
    /// Cast value to array (if not already an array)
    /// </summary>
    public static List<T> CastToList<T>(T? value) where T : class
    {
        if (value == null)
            return new List<T>();

        if (value is IEnumerable<T> enumerable)
            return enumerable.ToList();

        return new List<T> { value };
    }

    /// <summary>
    /// Cast value or array to list
    /// </summary>
    public static List<T> CastToList<T>(object? value)
    {
        if (value == null)
            return new List<T>();

        if (value is IEnumerable<T> enumerable)
            return enumerable.ToList();

        if (value is T item)
            return new List<T> { item };

        return new List<T>();
    }
}

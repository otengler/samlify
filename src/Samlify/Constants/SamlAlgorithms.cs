namespace Samlify.Constants;

/// <summary>
/// SAML cryptographic algorithm URNs
/// </summary>
public static class SamlAlgorithms
{
    public static class Signature
    {
        public const string RsaSha1 = "http://www.w3.org/2000/09/xmldsig#rsa-sha1";
        public const string RsaSha256 = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256";
        public const string RsaSha512 = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha512";
    }

    public static class EncryptionData
    {
        public const string Aes128 = "http://www.w3.org/2001/04/xmlenc#aes128-cbc";
        public const string Aes256 = "http://www.w3.org/2001/04/xmlenc#aes256-cbc";
        public const string TripleDes = "http://www.w3.org/2001/04/xmlenc#tripledes-cbc";
        public const string Aes128Gcm = "http://www.w3.org/2009/xmlenc11#aes128-gcm";
    }

    public static class EncryptionKey
    {
        public const string RsaOaepMgf1P = "http://www.w3.org/2001/04/xmlenc#rsa-oaep-mgf1p";
        public const string Rsa15 = "http://www.w3.org/2001/04/xmlenc#rsa-1_5";
    }

    public static class Digest
    {
        public const string Sha1 = "http://www.w3.org/2000/09/xmldsig#sha1";
        public const string Sha256 = "http://www.w3.org/2001/04/xmlenc#sha256";
        public const string Sha512 = "http://www.w3.org/2001/04/xmlenc#sha512";
    }

    /// <summary>
    /// Get the digest algorithm for a given signature algorithm
    /// </summary>
    public static string GetDigestAlgorithm(string signatureAlgorithm)
    {
        return signatureAlgorithm switch
        {
            Signature.RsaSha1 => Digest.Sha1,
            Signature.RsaSha256 => Digest.Sha256,
            Signature.RsaSha512 => Digest.Sha512,
            _ => Digest.Sha256 // Default to SHA256
        };
    }
}

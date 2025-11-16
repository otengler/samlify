using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using Samlify.Constants;
using Samlify.Utility;

namespace Samlify.Core;

/// <summary>
/// Helper class for XML digital signatures
/// </summary>
public class XmlSignatureHelper
{
    /// <summary>
    /// Sign an XML document
    /// </summary>
    public static string SignXml(
        string xml,
        string privateKeyPem,
        string? privateKeyPassword,
        string certificatePem,
        string signatureAlgorithm = SamlAlgorithms.Signature.RsaSha256,
        string? referenceUri = null,
        string[]? transformAlgorithms = null)
    {
        var xmlDoc = new XmlDocument { PreserveWhitespace = true };
        xmlDoc.LoadXml(xml);

        var signedXml = new SignedXml(xmlDoc)
        {
            SigningKey = LoadPrivateKey(privateKeyPem, privateKeyPassword)
        };

        // Set signature method
        signedXml.SignedInfo.SignatureMethod = signatureAlgorithm;
        signedXml.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigExcC14NTransformUrl;

        // Add reference
        var reference = new Reference(referenceUri ?? "");
        reference.DigestMethod = SamlAlgorithms.GetDigestAlgorithm(signatureAlgorithm);

        // Add transforms
        var transforms = transformAlgorithms ?? new[]
        {
            SignedXml.XmlDsigEnvelopedSignatureTransformUrl,
            SignedXml.XmlDsigExcC14NTransformUrl
        };

        foreach (var transform in transforms)
        {
            if (transform == SignedXml.XmlDsigEnvelopedSignatureTransformUrl)
                reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
            else if (transform == SignedXml.XmlDsigExcC14NTransformUrl)
                reference.AddTransform(new XmlDsigExcC14NTransform());
            else if (transform == SignedXml.XmlDsigC14NTransformUrl)
                reference.AddTransform(new XmlDsigC14NTransform());
        }

        signedXml.AddReference(reference);

        // Add key info
        var keyInfo = new KeyInfo();
        var keyData = new KeyInfoX509Data();

        var certString = SamlUtility.NormalizeCertString(certificatePem);
        var certBytes = Convert.FromBase64String(certString);
        var cert = new X509Certificate2(certBytes);
        keyData.AddCertificate(cert);

        keyInfo.AddClause(keyData);
        signedXml.KeyInfo = keyInfo;

        // Compute signature
        signedXml.ComputeSignature();

        // Get the signature XML
        var signatureXml = signedXml.GetXml();

        // Insert signature into the document
        xmlDoc.DocumentElement?.AppendChild(xmlDoc.ImportNode(signatureXml, true));

        return xmlDoc.OuterXml;
    }

    /// <summary>
    /// Verify XML signature
    /// </summary>
    public static bool VerifyXmlSignature(string xml, string? certificatePem = null)
    {
        try
        {
            var xmlDoc = new XmlDocument { PreserveWhitespace = true };
            xmlDoc.LoadXml(xml);

            // Find signature element
            var signatureNode = xmlDoc.GetElementsByTagName("Signature", SignedXml.XmlDsigNamespaceUrl);
            if (signatureNode.Count == 0)
                return false;

            var signedXml = new SignedXml(xmlDoc);
            signedXml.LoadXml((XmlElement)signatureNode[0]!);

            // If certificate is provided, use it; otherwise use the cert from KeyInfo
            if (!string.IsNullOrEmpty(certificatePem))
            {
                var certString = SamlUtility.NormalizeCertString(certificatePem);
                var certBytes = Convert.FromBase64String(certString);
                var cert = new X509Certificate2(certBytes);
                var publicKey = cert.GetRSAPublicKey();

                return publicKey != null && signedXml.CheckSignature(publicKey);
            }

            // Use embedded certificate
            return signedXml.CheckSignature();
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Create a message signature for redirect binding
    /// </summary>
    public static string CreateMessageSignature(
        string queryString,
        string privateKeyPem,
        string? privateKeyPassword,
        string signatureAlgorithm = SamlAlgorithms.Signature.RsaSha256)
    {
        using var rsa = LoadPrivateKey(privateKeyPem, privateKeyPassword);
        var dataBytes = Encoding.UTF8.GetBytes(queryString);

        var hashAlgorithm = GetHashAlgorithmName(signatureAlgorithm);
        var signature = rsa.SignData(dataBytes, hashAlgorithm, RSASignaturePadding.Pkcs1);

        return Convert.ToBase64String(signature);
    }

    /// <summary>
    /// Verify a message signature for redirect binding
    /// </summary>
    public static bool VerifyMessageSignature(
        string queryString,
        string signatureBase64,
        string certificatePem,
        string signatureAlgorithm = SamlAlgorithms.Signature.RsaSha256)
    {
        try
        {
            var certString = SamlUtility.NormalizeCertString(certificatePem);
            var certBytes = Convert.FromBase64String(certString);
            var cert = new X509Certificate2(certBytes);
            var publicKey = cert.GetRSAPublicKey();

            if (publicKey == null)
                return false;

            var dataBytes = Encoding.UTF8.GetBytes(queryString);
            var signatureBytes = Convert.FromBase64String(signatureBase64);

            var hashAlgorithm = GetHashAlgorithmName(signatureAlgorithm);

            return publicKey.VerifyData(dataBytes, signatureBytes, hashAlgorithm, RSASignaturePadding.Pkcs1);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Load RSA private key from PEM format
    /// </summary>
    private static RSA LoadPrivateKey(string privateKeyPem, string? password)
    {
        var rsa = RSA.Create();

        try
        {
            if (!string.IsNullOrEmpty(password))
            {
                // Encrypted key
                var normalizedKey = SamlUtility.NormalizePemString(privateKeyPem);
                var keyBytes = Convert.FromBase64String(normalizedKey);
                rsa.ImportEncryptedPkcs8PrivateKey(
                    Encoding.UTF8.GetBytes(password),
                    keyBytes,
                    out _
                );
            }
            else
            {
                // Unencrypted key
                rsa.ImportFromPem(privateKeyPem);
            }
        }
        catch
        {
            // Try alternative import methods
            try
            {
                rsa.ImportFromPem(privateKeyPem);
            }
            catch
            {
                // Last resort: try as RSA private key
                var normalizedKey = SamlUtility.NormalizePemString(privateKeyPem);
                var keyBytes = Convert.FromBase64String(normalizedKey);
                rsa.ImportRSAPrivateKey(keyBytes, out _);
            }
        }

        return rsa;
    }

    /// <summary>
    /// Get hash algorithm name from signature algorithm
    /// </summary>
    private static HashAlgorithmName GetHashAlgorithmName(string signatureAlgorithm)
    {
        return signatureAlgorithm switch
        {
            SamlAlgorithms.Signature.RsaSha1 => HashAlgorithmName.SHA1,
            SamlAlgorithms.Signature.RsaSha256 => HashAlgorithmName.SHA256,
            SamlAlgorithms.Signature.RsaSha512 => HashAlgorithmName.SHA512,
            _ => HashAlgorithmName.SHA256
        };
    }
}

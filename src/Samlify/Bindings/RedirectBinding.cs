using System.Text;
using Samlify.Constants;
using Samlify.Core;
using Samlify.Utility;

namespace Samlify.Bindings;

/// <summary>
/// HTTP-Redirect binding implementation
/// </summary>
public static class RedirectBinding
{
    /// <summary>
    /// Encode SAML message for Redirect binding
    /// </summary>
    public static string Encode(string samlMessage)
    {
        // For Redirect binding: deflate, then base64 encode
        var deflated = SamlUtility.DeflateString(samlMessage);
        return SamlUtility.Base64Encode(deflated);
    }

    /// <summary>
    /// Decode SAML message from Redirect binding
    /// </summary>
    public static string Decode(string encodedMessage)
    {
        return SamlUtility.InflateString(encodedMessage);
    }

    /// <summary>
    /// Create redirect URL with SAML message
    /// </summary>
    public static string CreateRedirectUrl(
        string destinationUrl,
        string encodedMessage,
        string messageType,
        string? relayState = null,
        string? signature = null,
        string? sigAlg = null)
    {
        var queryParams = new List<string>();

        // Add SAML message
        queryParams.Add($"{messageType}={SamlUtility.UrlEncode(encodedMessage)}");

        // Add relay state if present
        if (!string.IsNullOrEmpty(relayState))
        {
            queryParams.Add($"{SamlWording.UrlParams.RelayState}={SamlUtility.UrlEncode(relayState)}");
        }

        // Add signature algorithm if present
        if (!string.IsNullOrEmpty(sigAlg))
        {
            queryParams.Add($"{SamlWording.UrlParams.SigAlg}={SamlUtility.UrlEncode(sigAlg)}");
        }

        // Add signature if present
        if (!string.IsNullOrEmpty(signature))
        {
            queryParams.Add($"{SamlWording.UrlParams.Signature}={SamlUtility.UrlEncode(signature)}");
        }

        var queryString = string.Join("&", queryParams);
        var separator = destinationUrl.Contains('?') ? "&" : "?";

        return $"{destinationUrl}{separator}{queryString}";
    }

    /// <summary>
    /// Sign query string for Redirect binding
    /// </summary>
    public static string SignQueryString(
        string encodedMessage,
        string messageType,
        string privateKeyPem,
        string? privateKeyPassword = null,
        string? relayState = null,
        string signatureAlgorithm = SamlAlgorithms.Signature.RsaSha256)
    {
        // Build query string to sign
        var queryParts = new List<string>
        {
            $"{messageType}={SamlUtility.UrlEncode(encodedMessage)}"
        };

        if (!string.IsNullOrEmpty(relayState))
        {
            queryParts.Add($"{SamlWording.UrlParams.RelayState}={SamlUtility.UrlEncode(relayState)}");
        }

        queryParts.Add($"{SamlWording.UrlParams.SigAlg}={SamlUtility.UrlEncode(signatureAlgorithm)}");

        var queryString = string.Join("&", queryParts);

        // Sign the query string
        return XmlSignatureHelper.CreateMessageSignature(
            queryString,
            privateKeyPem,
            privateKeyPassword,
            signatureAlgorithm
        );
    }

    /// <summary>
    /// Verify query string signature
    /// </summary>
    public static bool VerifyQueryStringSignature(
        string queryString,
        string signature,
        string certificatePem,
        string signatureAlgorithm = SamlAlgorithms.Signature.RsaSha256)
    {
        return XmlSignatureHelper.VerifyMessageSignature(
            queryString,
            signature,
            certificatePem,
            signatureAlgorithm
        );
    }

    /// <summary>
    /// Parse query string to extract SAML message and signature
    /// </summary>
    public static Dictionary<string, string> ParseQueryString(string url)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var queryStart = url.IndexOf('?');
        if (queryStart == -1)
            return result;

        var queryString = url.Substring(queryStart + 1);
        var pairs = queryString.Split('&');

        foreach (var pair in pairs)
        {
            var parts = pair.Split('=', 2);
            if (parts.Length == 2)
            {
                var key = SamlUtility.UrlDecode(parts[0]);
                var value = SamlUtility.UrlDecode(parts[1]);
                result[key] = value;
            }
        }

        return result;
    }
}

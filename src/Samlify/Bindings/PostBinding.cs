using Samlify.Constants;
using Samlify.Utility;

namespace Samlify.Bindings;

/// <summary>
/// HTTP-POST binding implementation
/// </summary>
public static class PostBinding
{
    /// <summary>
    /// Encode SAML message for POST binding
    /// </summary>
    public static string Encode(string samlMessage)
    {
        // For POST binding, we simply Base64 encode the message
        return SamlUtility.Base64Encode(samlMessage);
    }

    /// <summary>
    /// Decode SAML message from POST binding
    /// </summary>
    public static string Decode(string encodedMessage)
    {
        return SamlUtility.Base64Decode(encodedMessage);
    }

    /// <summary>
    /// Create form data for POST binding
    /// </summary>
    public static Dictionary<string, string> CreateFormData(
        string encodedMessage,
        string messageType,
        string? relayState = null)
    {
        var formData = new Dictionary<string, string>
        {
            [messageType] = encodedMessage
        };

        if (!string.IsNullOrEmpty(relayState))
        {
            formData[SamlWording.UrlParams.RelayState] = relayState;
        }

        return formData;
    }

    /// <summary>
    /// Generate HTML form for auto-post
    /// </summary>
    public static string GeneratePostForm(
        string actionUrl,
        string encodedMessage,
        string messageType,
        string? relayState = null)
    {
        var relayStateField = !string.IsNullOrEmpty(relayState)
            ? $"<input type=\"hidden\" name=\"RelayState\" value=\"{System.Security.SecurityElement.Escape(relayState)}\" />"
            : string.Empty;

        return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>SAML POST Binding</title>
</head>
<body onload=""document.forms[0].submit()"">
    <noscript>
        <p><strong>Note:</strong> Your browser does not support JavaScript, click the button below to continue.</p>
    </noscript>
    <form method=""post"" action=""{System.Security.SecurityElement.Escape(actionUrl)}"">
        <input type=""hidden"" name=""{messageType}"" value=""{System.Security.SecurityElement.Escape(encodedMessage)}"" />
        {relayStateField}
        <noscript>
            <button type=""submit"">Continue</button>
        </noscript>
    </form>
</body>
</html>";
    }
}

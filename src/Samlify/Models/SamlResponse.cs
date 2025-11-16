namespace Samlify.Models;

/// <summary>
/// Result of creating a SAML login request
/// </summary>
public class LoginRequestResult
{
    /// <summary>
    /// Unique ID of the request
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Base64-encoded SAML request
    /// </summary>
    public string Context { get; set; } = string.Empty;

    /// <summary>
    /// Relay state value
    /// </summary>
    public string? RelayState { get; set; }

    /// <summary>
    /// The entity endpoint URL to send the request to
    /// </summary>
    public string EntityEndpoint { get; set; } = string.Empty;

    /// <summary>
    /// Type of request (e.g., "SAMLRequest")
    /// </summary>
    public string Type { get; set; } = string.Empty;
}

/// <summary>
/// Result of parsing a SAML login response
/// </summary>
public class LoginResponseResult
{
    /// <summary>
    /// The decoded SAML content
    /// </summary>
    public string SamlContent { get; set; } = string.Empty;

    /// <summary>
    /// Extracted user attributes
    /// </summary>
    public Dictionary<string, object> Extract { get; set; } = new();

    /// <summary>
    /// Signature algorithm used
    /// </summary>
    public string? SigAlg { get; set; }
}

/// <summary>
/// Result of creating a logout request/response
/// </summary>
public class LogoutResult
{
    /// <summary>
    /// Unique ID of the request/response
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Base64-encoded SAML request/response
    /// </summary>
    public string Context { get; set; } = string.Empty;

    /// <summary>
    /// Relay state value
    /// </summary>
    public string? RelayState { get; set; }

    /// <summary>
    /// The entity endpoint URL
    /// </summary>
    public string EntityEndpoint { get; set; } = string.Empty;

    /// <summary>
    /// Type of request (e.g., "LogoutRequest", "LogoutResponse")
    /// </summary>
    public string Type { get; set; } = string.Empty;
}

namespace Samlify.Models;

/// <summary>
/// Represents a SAML SSO service endpoint
/// </summary>
public class SsoService
{
    /// <summary>
    /// Indicates if this is the default service
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// The binding type (e.g., HTTP-POST, HTTP-Redirect)
    /// </summary>
    public string Binding { get; set; } = string.Empty;

    /// <summary>
    /// The URL location of the service
    /// </summary>
    public string Location { get; set; } = string.Empty;
}

namespace Samlify.Models;

/// <summary>
/// Configuration settings for a SAML Identity Provider
/// </summary>
public class IdentityProviderSettings
{
    /// <summary>
    /// Identity Provider metadata (XML string or file path)
    /// </summary>
    public string? Metadata { get; set; }

    /// <summary>
    /// Signature algorithm to use
    /// </summary>
    public string? RequestSignatureAlgorithm { get; set; }

    /// <summary>
    /// Template for login responses
    /// </summary>
    public LoginResponseTemplate? LoginResponseTemplate { get; set; }

    /// <summary>
    /// Template for logout requests
    /// </summary>
    public SamlDocumentTemplate? LogoutRequestTemplate { get; set; }

    /// <summary>
    /// Function to generate unique IDs
    /// </summary>
    public Func<string>? GenerateID { get; set; }

    /// <summary>
    /// Entity ID of the Identity Provider
    /// </summary>
    public string? EntityID { get; set; }

    /// <summary>
    /// Private key for signing (PEM format)
    /// </summary>
    public string? PrivateKey { get; set; }

    /// <summary>
    /// Password for the private key
    /// </summary>
    public string? PrivateKeyPass { get; set; }

    /// <summary>
    /// Signing certificate(s) (PEM format)
    /// </summary>
    public List<string>? SigningCert { get; set; }

    /// <summary>
    /// Encryption certificate(s) (PEM format)
    /// </summary>
    public List<string>? EncryptCert { get; set; }

    /// <summary>
    /// Supported NameID formats
    /// </summary>
    public List<string>? NameIDFormat { get; set; }

    /// <summary>
    /// Single Sign-On Service endpoints
    /// </summary>
    public List<SsoService>? SingleSignOnService { get; set; }

    /// <summary>
    /// Single Logout Service endpoints
    /// </summary>
    public List<SsoService>? SingleLogoutService { get; set; }

    /// <summary>
    /// Whether assertions are encrypted
    /// </summary>
    public bool? IsAssertionEncrypted { get; set; }

    /// <summary>
    /// Private key for encryption
    /// </summary>
    public string? EncPrivateKey { get; set; }

    /// <summary>
    /// Password for the encryption private key
    /// </summary>
    public string? EncPrivateKeyPass { get; set; }

    /// <summary>
    /// Order of message signing and encryption
    /// </summary>
    public string? MessageSigningOrder { get; set; }

    /// <summary>
    /// Whether logout requests should be signed
    /// </summary>
    public bool? WantLogoutRequestSigned { get; set; }

    /// <summary>
    /// Whether logout responses should be signed
    /// </summary>
    public bool? WantLogoutResponseSigned { get; set; }

    /// <summary>
    /// Whether authentication requests should be signed
    /// </summary>
    public bool? WantAuthnRequestsSigned { get; set; }

    /// <summary>
    /// Tag prefixes for XML namespace handling
    /// </summary>
    public Dictionary<string, string>? TagPrefix { get; set; }
}

/// <summary>
/// Template for IdP login response
/// </summary>
public class LoginResponseTemplate
{
    /// <summary>
    /// The template context (XML template string)
    /// </summary>
    public string? Context { get; set; }

    /// <summary>
    /// Additional template attributes
    /// </summary>
    public Dictionary<string, object>? Attributes { get; set; }
}

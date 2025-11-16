namespace Samlify.Models;

/// <summary>
/// Configuration settings for a SAML Service Provider
/// </summary>
public class ServiceProviderSettings
{
    /// <summary>
    /// Service Provider metadata (XML string or file path)
    /// </summary>
    public string? Metadata { get; set; }

    /// <summary>
    /// Entity ID of the Service Provider
    /// </summary>
    public string? EntityID { get; set; }

    /// <summary>
    /// Whether authentication requests should be signed
    /// </summary>
    public bool? AuthnRequestsSigned { get; set; }

    /// <summary>
    /// Whether the SP wants assertions to be signed
    /// </summary>
    public bool? WantAssertionsSigned { get; set; }

    /// <summary>
    /// Whether the SP wants messages to be signed
    /// </summary>
    public bool? WantMessageSigned { get; set; }

    /// <summary>
    /// Whether the SP wants logout responses to be signed
    /// </summary>
    public bool? WantLogoutResponseSigned { get; set; }

    /// <summary>
    /// Whether the SP wants logout requests to be signed
    /// </summary>
    public bool? WantLogoutRequestSigned { get; set; }

    /// <summary>
    /// Private key for signing (PEM format)
    /// </summary>
    public string? PrivateKey { get; set; }

    /// <summary>
    /// Password for the private key
    /// </summary>
    public string? PrivateKeyPass { get; set; }

    /// <summary>
    /// Whether assertions are encrypted
    /// </summary>
    public bool? IsAssertionEncrypted { get; set; }

    /// <summary>
    /// Signature algorithm to use
    /// </summary>
    public string? RequestSignatureAlgorithm { get; set; }

    /// <summary>
    /// Private key for encryption/decryption
    /// </summary>
    public string? EncPrivateKey { get; set; }

    /// <summary>
    /// Password for the encryption private key
    /// </summary>
    public string? EncPrivateKeyPass { get; set; }

    /// <summary>
    /// Assertion Consumer Service endpoints
    /// </summary>
    public List<SsoService>? AssertionConsumerService { get; set; }

    /// <summary>
    /// Single Logout Service endpoints
    /// </summary>
    public List<SsoService>? SingleLogoutService { get; set; }

    /// <summary>
    /// Configuration for signature placement
    /// </summary>
    public SignatureConfig? SignatureConfig { get; set; }

    /// <summary>
    /// Template for login requests
    /// </summary>
    public SamlDocumentTemplate? LoginRequestTemplate { get; set; }

    /// <summary>
    /// Template for logout requests
    /// </summary>
    public SamlDocumentTemplate? LogoutRequestTemplate { get; set; }

    /// <summary>
    /// Signing certificate(s) (PEM format)
    /// </summary>
    public List<string>? SigningCert { get; set; }

    /// <summary>
    /// Encryption certificate(s) (PEM format)
    /// </summary>
    public List<string>? EncryptCert { get; set; }

    /// <summary>
    /// Transformation algorithms for XML canonicalization
    /// </summary>
    public List<string>? TransformationAlgorithms { get; set; }

    /// <summary>
    /// Supported NameID formats
    /// </summary>
    public List<string>? NameIDFormat { get; set; }

    /// <summary>
    /// Whether to allow creation of new identities
    /// </summary>
    public bool? AllowCreate { get; set; }

    /// <summary>
    /// Relay state value
    /// </summary>
    public string? RelayState { get; set; }

    /// <summary>
    /// Clock drift tolerance in seconds [negative, positive]
    /// </summary>
    public (int Negative, int Positive)? ClockDrifts { get; set; }
}

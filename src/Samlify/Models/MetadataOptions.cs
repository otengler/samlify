namespace Samlify.Models;

/// <summary>
/// Options for IdP metadata
/// </summary>
public class MetadataIdpOptions
{
    public string? EntityID { get; set; }
    public List<string>? SigningCert { get; set; }
    public List<string>? EncryptCert { get; set; }
    public bool? WantAuthnRequestsSigned { get; set; }
    public List<string>? NameIDFormat { get; set; }
    public List<SsoService>? SingleSignOnService { get; set; }
    public List<SsoService>? SingleLogoutService { get; set; }
    public string? RequestSignatureAlgorithm { get; set; }
}

/// <summary>
/// Options for SP metadata
/// </summary>
public class MetadataSpOptions
{
    public string? EntityID { get; set; }
    public List<string>? SigningCert { get; set; }
    public List<string>? EncryptCert { get; set; }
    public bool? AuthnRequestsSigned { get; set; }
    public bool? WantAssertionsSigned { get; set; }
    public bool? WantMessageSigned { get; set; }
    public SignatureConfig? SignatureConfig { get; set; }
    public List<string>? NameIDFormat { get; set; }
    public List<SsoService>? SingleSignOnService { get; set; }
    public List<SsoService>? SingleLogoutService { get; set; }
    public List<SsoService>? AssertionConsumerService { get; set; }
    public List<string>? ElementsOrder { get; set; }
}

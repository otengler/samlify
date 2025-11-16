using System.Xml.XPath;
using Samlify.Constants;
using Samlify.Models;

namespace Samlify.Metadata;

/// <summary>
/// Identity Provider metadata
/// </summary>
public class IdpMetadata : SamlMetadata
{
    public List<SsoService> SingleSignOnServices { get; private set; } = new();
    public List<SsoService> SingleLogoutServices { get; private set; } = new();
    public bool WantAuthnRequestsSigned { get; private set; }

    public IdpMetadata(string metadataXml)
    {
        LoadFromXml(metadataXml);
    }

    public IdpMetadata(MetadataIdpOptions options)
    {
        LoadFromOptions(options);
    }

    /// <summary>
    /// Load from options object
    /// </summary>
    private void LoadFromOptions(MetadataIdpOptions options)
    {
        EntityID = options.EntityID;
        WantAuthnRequestsSigned = options.WantAuthnRequestsSigned ?? false;

        if (options.SigningCert != null)
            SigningCertificates = options.SigningCert;

        if (options.EncryptCert != null)
            EncryptionCertificates = options.EncryptCert;

        if (options.SingleSignOnService != null)
            SingleSignOnServices = options.SingleSignOnService;

        if (options.SingleLogoutService != null)
            SingleLogoutServices = options.SingleLogoutService;
    }

    protected override void ParseMetadata()
    {
        base.ParseMetadata();

        if (MetadataDocument == null)
            return;

        var navigator = MetadataDocument.CreateNavigator();
        if (navigator == null)
            return;

        // Parse SSO services
        var ssoServices = navigator.Select(
            "//md:IDPSSODescriptor/md:SingleSignOnService",
            NamespaceManager
        );

        foreach (XPathNavigator sso in ssoServices)
        {
            SingleSignOnServices.Add(new SsoService
            {
                Binding = sso.GetAttribute("Binding", ""),
                Location = sso.GetAttribute("Location", "")
            });
        }

        // Parse SLO services
        var sloServices = navigator.Select(
            "//md:IDPSSODescriptor/md:SingleLogoutService",
            NamespaceManager
        );

        foreach (XPathNavigator slo in sloServices)
        {
            SingleLogoutServices.Add(new SsoService
            {
                Binding = slo.GetAttribute("Binding", ""),
                Location = slo.GetAttribute("Location", "")
            });
        }

        // Parse WantAuthnRequestsSigned
        var idpDescriptor = navigator.SelectSingleNode("//md:IDPSSODescriptor", NamespaceManager);
        if (idpDescriptor != null)
        {
            var wantSigned = idpDescriptor.GetAttribute("WantAuthnRequestsSigned", "");
            WantAuthnRequestsSigned = wantSigned?.ToLower() == "true";
        }
    }

    /// <summary>
    /// Get Single Sign-On service by binding
    /// </summary>
    public SsoService? GetSingleSignOnService(string binding)
    {
        return SingleSignOnServices.FirstOrDefault(s => s.Binding == binding);
    }

    /// <summary>
    /// Get Single Logout service by binding
    /// </summary>
    public SsoService? GetSingleLogoutService(string binding)
    {
        return SingleLogoutServices.FirstOrDefault(s => s.Binding == binding);
    }
}

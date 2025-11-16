using System.Xml.XPath;
using Samlify.Models;

namespace Samlify.Metadata;

/// <summary>
/// Service Provider metadata
/// </summary>
public class SpMetadata : SamlMetadata
{
    public List<SsoService> AssertionConsumerServices { get; private set; } = new();
    public List<SsoService> SingleLogoutServices { get; private set; } = new();
    public bool AuthnRequestsSigned { get; private set; }
    public bool WantAssertionsSigned { get; private set; }

    public SpMetadata(string metadataXml)
    {
        LoadFromXml(metadataXml);
    }

    public SpMetadata(MetadataSpOptions options)
    {
        LoadFromOptions(options);
    }

    /// <summary>
    /// Load from options object
    /// </summary>
    private void LoadFromOptions(MetadataSpOptions options)
    {
        EntityID = options.EntityID;
        AuthnRequestsSigned = options.AuthnRequestsSigned ?? false;
        WantAssertionsSigned = options.WantAssertionsSigned ?? false;

        if (options.SigningCert != null)
            SigningCertificates = options.SigningCert;

        if (options.EncryptCert != null)
            EncryptionCertificates = options.EncryptCert;

        if (options.AssertionConsumerService != null)
            AssertionConsumerServices = options.AssertionConsumerService;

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

        // Parse ACS services
        var acsServices = navigator.Select(
            "//md:SPSSODescriptor/md:AssertionConsumerService",
            NamespaceManager
        );

        foreach (XPathNavigator acs in acsServices)
        {
            AssertionConsumerServices.Add(new SsoService
            {
                Binding = acs.GetAttribute("Binding", ""),
                Location = acs.GetAttribute("Location", ""),
                IsDefault = acs.GetAttribute("isDefault", "")?.ToLower() == "true"
            });
        }

        // Parse SLO services
        var sloServices = navigator.Select(
            "//md:SPSSODescriptor/md:SingleLogoutService",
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

        // Parse SP settings
        var spDescriptor = navigator.SelectSingleNode("//md:SPSSODescriptor", NamespaceManager);
        if (spDescriptor != null)
        {
            var authnSigned = spDescriptor.GetAttribute("AuthnRequestsSigned", "");
            AuthnRequestsSigned = authnSigned?.ToLower() == "true";

            var wantAssertionsSigned = spDescriptor.GetAttribute("WantAssertionsSigned", "");
            WantAssertionsSigned = wantAssertionsSigned?.ToLower() == "true";
        }
    }

    /// <summary>
    /// Get Assertion Consumer Service by binding
    /// </summary>
    public SsoService? GetAssertionConsumerService(string? binding = null)
    {
        if (string.IsNullOrEmpty(binding))
            return AssertionConsumerServices.FirstOrDefault(s => s.IsDefault) ??
                   AssertionConsumerServices.FirstOrDefault();

        return AssertionConsumerServices.FirstOrDefault(s => s.Binding == binding);
    }

    /// <summary>
    /// Get Single Logout service by binding
    /// </summary>
    public SsoService? GetSingleLogoutService(string binding)
    {
        return SingleLogoutServices.FirstOrDefault(s => s.Binding == binding);
    }
}

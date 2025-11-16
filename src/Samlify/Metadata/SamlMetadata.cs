using System.Xml;
using System.Xml.Linq;
using Samlify.Constants;
using Samlify.Models;
using Samlify.Utility;

namespace Samlify.Metadata;

/// <summary>
/// Base class for SAML metadata handling
/// </summary>
public abstract class SamlMetadata
{
    protected XDocument? MetadataDocument;
    protected readonly XmlNamespaceManager NamespaceManager;

    public string? EntityID { get; protected set; }
    public List<string> SigningCertificates { get; protected set; } = new();
    public List<string> EncryptionCertificates { get; protected set; } = new();

    protected SamlMetadata()
    {
        var nameTable = new NameTable();
        NamespaceManager = new XmlNamespaceManager(nameTable);
        NamespaceManager.AddNamespace("md", SamlNamespaces.Names.Metadata);
        NamespaceManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
        NamespaceManager.AddNamespace("saml", SamlNamespaces.Names.Assertion);
    }

    /// <summary>
    /// Load metadata from XML string
    /// </summary>
    protected void LoadFromXml(string xml)
    {
        MetadataDocument = XDocument.Parse(xml);
        ParseMetadata();
    }

    /// <summary>
    /// Load metadata from file
    /// </summary>
    protected void LoadFromFile(string path)
    {
        var xml = File.ReadAllText(path);
        LoadFromXml(xml);
    }

    /// <summary>
    /// Parse common metadata elements
    /// </summary>
    protected virtual void ParseMetadata()
    {
        if (MetadataDocument == null)
            return;

        // Get EntityID
        EntityID = MetadataDocument.Root?.Attribute("entityID")?.Value;

        // Parse certificates
        ParseCertificates();
    }

    /// <summary>
    /// Parse X509 certificates from metadata
    /// </summary>
    protected void ParseCertificates()
    {
        if (MetadataDocument == null)
            return;

        var navigator = MetadataDocument.CreateNavigator();
        if (navigator == null)
            return;

        // Find signing certificates
        var signingCerts = navigator.Select(
            "//md:KeyDescriptor[@use='signing']/ds:KeyInfo/ds:X509Data/ds:X509Certificate",
            NamespaceManager
        );

        foreach (XPathNavigator cert in signingCerts)
        {
            SigningCertificates.Add(cert.Value.Trim());
        }

        // Find encryption certificates
        var encryptionCerts = navigator.Select(
            "//md:KeyDescriptor[@use='encryption']/ds:KeyInfo/ds:X509Data/ds:X509Certificate",
            NamespaceManager
        );

        foreach (XPathNavigator cert in encryptionCerts)
        {
            EncryptionCertificates.Add(cert.Value.Trim());
        }

        // If no use attribute, treat as both signing and encryption
        var genericCerts = navigator.Select(
            "//md:KeyDescriptor[not(@use)]/ds:KeyInfo/ds:X509Data/ds:X509Certificate",
            NamespaceManager
        );

        foreach (XPathNavigator cert in genericCerts)
        {
            var certValue = cert.Value.Trim();
            if (!SigningCertificates.Contains(certValue))
                SigningCertificates.Add(certValue);
            if (!EncryptionCertificates.Contains(certValue))
                EncryptionCertificates.Add(certValue);
        }
    }

    /// <summary>
    /// Get X509 certificate by use
    /// </summary>
    public virtual string? GetX509Certificate(string use = SamlWording.CertUse.Signing)
    {
        var certs = use == SamlWording.CertUse.Signing ? SigningCertificates : EncryptionCertificates;
        return certs.FirstOrDefault();
    }

    /// <summary>
    /// Get all X509 certificates by use
    /// </summary>
    public virtual List<string> GetAllX509Certificates(string use = SamlWording.CertUse.Signing)
    {
        return use == SamlWording.CertUse.Signing ? SigningCertificates : EncryptionCertificates;
    }

    /// <summary>
    /// Get metadata XML
    /// </summary>
    public virtual string GetMetadataXml()
    {
        return MetadataDocument?.ToString() ?? string.Empty;
    }
}

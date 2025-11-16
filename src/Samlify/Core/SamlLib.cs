using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Samlify.Constants;
using Samlify.Models;
using Samlify.Utility;

namespace Samlify.Core;

/// <summary>
/// Core SAML library providing template processing, signature operations, and XML manipulation
/// </summary>
public class SamlLib
{
    /// <summary>
    /// Replace template tags with actual values
    /// </summary>
    public static string ReplaceTagsByValue(string template, Dictionary<string, object?> tagValues)
    {
        var result = template;

        foreach (var kvp in tagValues)
        {
            var value = kvp.Value?.ToString() ?? string.Empty;

            // Escape XML special characters
            var escapedValue = System.Security.SecurityElement.Escape(value);

            // Replace {TagName} with value
            var pattern = $@"(""?)\{{{kvp.Key}\}}";
            result = Regex.Replace(result, pattern, match =>
            {
                var quote = match.Groups[1].Value;
                // If inside quotes (attribute value), use escaped value
                return !string.IsNullOrEmpty(quote) ? $"{quote}{escapedValue}" : value;
            });
        }

        return result;
    }

    /// <summary>
    /// Build an attribute statement from attributes
    /// </summary>
    public static string BuildAttributeStatement(
        List<SamlAttribute> attributes,
        string? attributeTemplate = null,
        string? attributeStatementTemplate = null)
    {
        if (attributes == null || attributes.Count == 0)
            return string.Empty;

        var attrTemplate = attributeTemplate ?? SamlTemplates.DefaultAttribute;
        var stmtTemplate = attributeStatementTemplate ?? SamlTemplates.DefaultAttributeStatement;

        var attributesXml = new StringBuilder();

        foreach (var attr in attributes)
        {
            var attrValues = new Dictionary<string, object?>
            {
                ["Name"] = attr.Name,
                ["NameFormat"] = attr.NameFormat ?? "urn:oasis:names:tc:SAML:2.0:attrname-format:basic",
                ["ValueXmlnsXs"] = attr.ValueXmlnsXs ?? "http://www.w3.org/2001/XMLSchema",
                ["ValueXmlnsXsi"] = attr.ValueXmlnsXsi ?? "http://www.w3.org/2001/XMLSchema-instance",
                ["ValueXsiType"] = attr.ValueXsiType ?? "xs:string",
                ["Value"] = attr.Value
            };

            attributesXml.Append(ReplaceTagsByValue(attrTemplate, attrValues));
        }

        return ReplaceTagsByValue(stmtTemplate, new Dictionary<string, object?>
        {
            ["Attributes"] = attributesXml.ToString()
        });
    }

    /// <summary>
    /// Create XPath expression for element selection
    /// </summary>
    public static string CreateXPath(string localName, bool extractAll = false)
    {
        if (extractAll)
            return $"//*[local-name(.)='{localName}']/text()";

        return $"//*[local-name(.)='{localName}']";
    }

    /// <summary>
    /// Extract values from XML using XPath
    /// </summary>
    public static Dictionary<string, object> ExtractValues(string xml, Dictionary<string, string> xpathMap)
    {
        var result = new Dictionary<string, object>();

        try
        {
            var doc = XDocument.Parse(xml);
            var navigator = doc.CreateNavigator();

            if (navigator == null)
                return result;

            // Set up namespace manager
            var namespaceManager = new XmlNamespaceManager(navigator.NameTable);
            namespaceManager.AddNamespace("saml", SamlNamespaces.Names.Assertion);
            namespaceManager.AddNamespace("samlp", SamlNamespaces.Names.Protocol);

            foreach (var kvp in xpathMap)
            {
                try
                {
                    var nodes = navigator.Select(kvp.Value, namespaceManager);
                    var values = new List<string>();

                    foreach (XPathNavigator node in nodes)
                    {
                        values.Add(node.Value);
                    }

                    if (values.Count == 1)
                        result[kvp.Key] = values[0];
                    else if (values.Count > 1)
                        result[kvp.Key] = values;
                }
                catch
                {
                    // Skip if XPath fails
                }
            }
        }
        catch
        {
            // Return empty result on parse error
        }

        return result;
    }

    /// <summary>
    /// Get query parameter name by message type
    /// </summary>
    public static string GetQueryParamByType(string type)
    {
        return type switch
        {
            SamlWording.UrlParams.SamlRequest => "SAMLRequest",
            SamlWording.UrlParams.LogoutRequest => "SAMLRequest",
            SamlWording.UrlParams.SamlResponse => "SAMLResponse",
            SamlWording.UrlParams.LogoutResponse => "SAMLResponse",
            _ => throw new ArgumentException($"Unknown query param type: {type}")
        };
    }

    /// <summary>
    /// Validate SAML timestamp is within acceptable range
    /// </summary>
    public static bool ValidateTimestamp(
        string timestamp,
        (int Negative, int Positive)? clockDrifts = null)
    {
        try
        {
            var time = SamlUtility.ParseSamlTimestamp(timestamp);
            var now = DateTime.UtcNow;

            var (negative, positive) = clockDrifts ?? (-5, 5); // Default 5 seconds drift

            var earliestValid = now.AddSeconds(negative);
            var latestValid = now.AddSeconds(positive);

            return time >= earliestValid && time <= latestValid;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validate NotBefore and NotOnOrAfter conditions
    /// </summary>
    public static bool ValidateConditions(
        string? notBefore,
        string? notOnOrAfter,
        (int Negative, int Positive)? clockDrifts = null)
    {
        var now = DateTime.UtcNow;
        var (negative, positive) = clockDrifts ?? (-300, 300); // Default 5 minutes drift

        if (!string.IsNullOrEmpty(notBefore))
        {
            var notBeforeTime = SamlUtility.ParseSamlTimestamp(notBefore);
            if (now.AddSeconds(negative) < notBeforeTime)
                return false;
        }

        if (!string.IsNullOrEmpty(notOnOrAfter))
        {
            var notOnOrAfterTime = SamlUtility.ParseSamlTimestamp(notOnOrAfter);
            if (now.AddSeconds(positive) >= notOnOrAfterTime)
                return false;
        }

        return true;
    }

    /// <summary>
    /// Create key descriptor XML for metadata
    /// </summary>
    public static XElement CreateKeyDescriptor(string use, string certificatePem)
    {
        var certString = SamlUtility.NormalizeCertString(certificatePem);

        var keyDescriptor = new XElement(
            XName.Get("KeyDescriptor", SamlNamespaces.Names.Metadata),
            new XAttribute("use", use)
        );

        var keyInfo = new XElement(
            XName.Get("KeyInfo", "http://www.w3.org/2000/09/xmldsig#")
        );

        var x509Data = new XElement(
            XName.Get("X509Data", "http://www.w3.org/2000/09/xmldsig#")
        );

        var x509Certificate = new XElement(
            XName.Get("X509Certificate", "http://www.w3.org/2000/09/xmldsig#"),
            certString
        );

        x509Data.Add(x509Certificate);
        keyInfo.Add(x509Data);
        keyDescriptor.Add(keyInfo);

        return keyDescriptor;
    }

    /// <summary>
    /// Format XML with indentation
    /// </summary>
    public static string FormatXml(string xml)
    {
        try
        {
            var doc = XDocument.Parse(xml);
            return doc.ToString();
        }
        catch
        {
            return xml;
        }
    }
}

/// <summary>
/// SAML attribute model
/// </summary>
public class SamlAttribute
{
    public string Name { get; set; } = string.Empty;
    public string? NameFormat { get; set; }
    public object? Value { get; set; }
    public string? ValueXsiType { get; set; }
    public string? ValueXmlnsXs { get; set; }
    public string? ValueXmlnsXsi { get; set; }
}

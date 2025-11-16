using Samlify.Bindings;
using Samlify.Constants;
using Samlify.Core;
using Samlify.Metadata;
using Samlify.Models;
using Samlify.Utility;

namespace Samlify.Entities;

/// <summary>
/// SAML Identity Provider entity
/// </summary>
public class IdentityProvider
{
    private readonly IdentityProviderSettings _settings;
    private readonly IdpMetadata? _metadata;

    public string EntityID { get; }
    public IdpMetadata? Metadata => _metadata;

    public IdentityProvider(IdentityProviderSettings settings)
    {
        _settings = settings;

        // Load metadata if provided
        if (!string.IsNullOrEmpty(settings.Metadata))
        {
            _metadata = new IdpMetadata(settings.Metadata);
        }

        EntityID = settings.EntityID ?? _metadata?.EntityID ?? "unknown";
    }

    /// <summary>
    /// Parse a login request from SP
    /// </summary>
    public Dictionary<string, object> ParseLoginRequest(
        ServiceProvider sp,
        string binding,
        string encodedRequest)
    {
        // Decode based on binding
        var authnRequest = binding == SamlWording.Binding.Redirect
            ? RedirectBinding.Decode(encodedRequest)
            : PostBinding.Decode(encodedRequest);

        // Verify signature if required
        if (_metadata?.WantAuthnRequestsSigned == true || _settings.WantAuthnRequestsSigned == true)
        {
            var cert = sp.GetSigningCertificate()
                ?? throw new InvalidOperationException("SP signing certificate not found");

            var isValid = XmlSignatureHelper.VerifyXmlSignature(authnRequest, cert);
            if (!isValid)
                throw new InvalidOperationException("Invalid signature on AuthnRequest");
        }

        // Extract request attributes
        var xpathMap = new Dictionary<string, string>
        {
            ["id"] = "//samlp:AuthnRequest/@ID",
            ["issuer"] = "//saml:Issuer",
            ["destination"] = "//samlp:AuthnRequest/@Destination",
            ["acsUrl"] = "//samlp:AuthnRequest/@AssertionConsumerServiceURL",
            ["nameIDFormat"] = "//samlp:NameIDPolicy/@Format"
        };

        return SamlLib.ExtractValues(authnRequest, xpathMap);
    }

    /// <summary>
    /// Create a login response
    /// </summary>
    public LoginRequestResult CreateLoginResponse(
        ServiceProvider sp,
        Dictionary<string, object> requestInfo,
        Dictionary<string, object?> user,
        string binding = SamlWording.Binding.Post,
        string? relayState = null)
    {
        var responseId = (_settings.GenerateID ?? SamlUtility.GenerateId)();
        var assertionId = (_settings.GenerateID ?? SamlUtility.GenerateId)();
        var issueInstant = SamlUtility.GetSamlTimestamp();

        // Get ACS URL from request or SP metadata
        var acsUrl = requestInfo.TryGetValue("acsUrl", out var acs) ? acs?.ToString() : null;
        acsUrl ??= sp.Metadata?.GetAssertionConsumerService()?.Location
            ?? throw new InvalidOperationException("No ACS URL found");

        var inResponseTo = requestInfo.TryGetValue("id", out var id) ? id?.ToString() : null;

        // Calculate conditions timestamps (5 minutes validity)
        var notBefore = DateTime.UtcNow.AddMinutes(-5).ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        var notOnOrAfter = DateTime.UtcNow.AddMinutes(5).ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

        // Build response
        var template = _settings.LoginResponseTemplate?.Context ?? SamlTemplates.DefaultLoginResponse;

        // Build attribute statement if attributes are provided
        var attributeStatement = string.Empty;
        if (user.TryGetValue("attributes", out var attrs) && attrs is List<SamlAttribute> attributes)
        {
            attributeStatement = SamlLib.BuildAttributeStatement(attributes);
        }

        // Build AuthnStatement
        var authnStatement = user.TryGetValue("sessionIndex", out var si)
            ? SamlLib.ReplaceTagsByValue(SamlTemplates.DefaultAuthnStatement, new Dictionary<string, object?>
            {
                ["IssueInstant"] = issueInstant,
                ["SessionIndex"] = si?.ToString() ?? SamlUtility.GenerateId(),
                ["AuthnContextClassRef"] = SamlNamespaces.AuthnContextClassRef.PasswordProtectedTransport
            })
            : string.Empty;

        var tagValues = new Dictionary<string, object?>
        {
            ["ID"] = responseId,
            ["IssueInstant"] = issueInstant,
            ["Destination"] = acsUrl,
            ["InResponseTo"] = inResponseTo ?? "_defaultRequestId",
            ["Issuer"] = EntityID,
            ["StatusCode"] = StatusCode.Success,
            ["AssertionID"] = assertionId,
            ["NameID"] = user.TryGetValue("nameID", out var nid) ? nid?.ToString() : "user@example.com",
            ["NameIDFormat"] = _settings.NameIDFormat?.FirstOrDefault() ?? SamlNamespaces.Format.EmailAddress,
            ["SubjectRecipient"] = acsUrl,
            ["SubjectConfirmationDataNotOnOrAfter"] = notOnOrAfter,
            ["ConditionsNotBefore"] = notBefore,
            ["ConditionsNotOnOrAfter"] = notOnOrAfter,
            ["Audience"] = sp.EntityID,
            ["AuthnStatement"] = authnStatement,
            ["AttributeStatement"] = attributeStatement
        };

        var samlResponse = SamlLib.ReplaceTagsByValue(template, tagValues);

        // Sign the response
        if (!string.IsNullOrEmpty(_settings.PrivateKey))
        {
            samlResponse = XmlSignatureHelper.SignXml(
                samlResponse,
                _settings.PrivateKey,
                _settings.PrivateKeyPass,
                _settings.SigningCert?.FirstOrDefault() ?? throw new InvalidOperationException("Signing certificate required"),
                _settings.RequestSignatureAlgorithm ?? SamlAlgorithms.Signature.RsaSha256
            );
        }

        // Encode based on binding
        var context = binding == SamlWording.Binding.Redirect
            ? RedirectBinding.Encode(samlResponse)
            : PostBinding.Encode(samlResponse);

        return new LoginRequestResult
        {
            Id = responseId,
            Context = context,
            RelayState = relayState,
            EntityEndpoint = acsUrl,
            Type = SamlWording.UrlParams.SamlResponse
        };
    }

    /// <summary>
    /// Create a logout response
    /// </summary>
    public LogoutResult CreateLogoutResponse(
        ServiceProvider sp,
        string? inResponseTo = null,
        string binding = SamlWording.Binding.Post,
        string? relayState = null)
    {
        var responseId = SamlUtility.GenerateId();
        var issueInstant = SamlUtility.GetSamlTimestamp();

        var bindingNamespace = binding == SamlWording.Binding.Redirect
            ? BindingNamespace.Redirect
            : BindingNamespace.Post;

        var destination = sp.Metadata?.GetSingleLogoutService(bindingNamespace)?.Location
            ?? throw new InvalidOperationException("SP does not have a SingleLogoutService endpoint");

        var template = SamlTemplates.DefaultLogoutResponse;

        var tagValues = new Dictionary<string, object?>
        {
            ["ID"] = responseId,
            ["IssueInstant"] = issueInstant,
            ["Destination"] = destination,
            ["InResponseTo"] = inResponseTo ?? "_defaultRequestId",
            ["Issuer"] = EntityID,
            ["StatusCode"] = StatusCode.Success
        };

        var logoutResponse = SamlLib.ReplaceTagsByValue(template, tagValues);

        // Sign if required
        if (_settings.WantLogoutResponseSigned == true && !string.IsNullOrEmpty(_settings.PrivateKey))
        {
            logoutResponse = XmlSignatureHelper.SignXml(
                logoutResponse,
                _settings.PrivateKey,
                _settings.PrivateKeyPass,
                _settings.SigningCert?.FirstOrDefault() ?? throw new InvalidOperationException("Signing certificate required"),
                _settings.RequestSignatureAlgorithm ?? SamlAlgorithms.Signature.RsaSha256
            );
        }

        var context = binding == SamlWording.Binding.Redirect
            ? RedirectBinding.Encode(logoutResponse)
            : PostBinding.Encode(logoutResponse);

        return new LogoutResult
        {
            Id = responseId,
            Context = context,
            RelayState = relayState,
            EntityEndpoint = destination,
            Type = SamlWording.UrlParams.LogoutResponse
        };
    }

    public string? GetSingleSignOnServiceUrl(string binding)
    {
        return _metadata?.GetSingleSignOnService(binding)?.Location
            ?? _settings.SingleSignOnService?.FirstOrDefault(s => s.Binding == binding)?.Location;
    }

    public string? GetSingleLogoutServiceUrl(string binding)
    {
        return _metadata?.GetSingleLogoutService(binding)?.Location
            ?? _settings.SingleLogoutService?.FirstOrDefault(s => s.Binding == binding)?.Location;
    }

    public string? GetSigningCertificate()
    {
        return _settings.SigningCert?.FirstOrDefault() ?? _metadata?.GetX509Certificate(SamlWording.CertUse.Signing);
    }

    public string? GetEncryptionCertificate()
    {
        return _settings.EncryptCert?.FirstOrDefault() ?? _metadata?.GetX509Certificate(SamlWording.CertUse.Encryption);
    }
}

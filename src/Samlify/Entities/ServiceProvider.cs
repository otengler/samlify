using Samlify.Bindings;
using Samlify.Constants;
using Samlify.Core;
using Samlify.Metadata;
using Samlify.Models;
using Samlify.Utility;

namespace Samlify.Entities;

/// <summary>
/// SAML Service Provider entity
/// </summary>
public class ServiceProvider
{
    private readonly ServiceProviderSettings _settings;
    private readonly SpMetadata? _metadata;

    public string EntityID { get; }
    public SpMetadata? Metadata => _metadata;

    public ServiceProvider(ServiceProviderSettings settings)
    {
        _settings = settings;

        // Load metadata if provided
        if (!string.IsNullOrEmpty(settings.Metadata))
        {
            _metadata = new SpMetadata(settings.Metadata);
        }

        EntityID = settings.EntityID ?? _metadata?.EntityID ?? "unknown";
    }

    /// <summary>
    /// Create a login request (AuthnRequest)
    /// </summary>
    public LoginRequestResult CreateLoginRequest(
        IdentityProvider idp,
        string binding = SamlWording.Binding.Post,
        string? relayState = null)
    {
        var requestId = SamlUtility.GenerateId();
        var issueInstant = SamlUtility.GetSamlTimestamp();

        // Get IdP SSO endpoint
        var bindingNamespace = GetBindingNamespace(binding);
        var destination = idp.GetSingleSignOnServiceUrl(bindingNamespace)
            ?? throw new InvalidOperationException("IdP does not have a SingleSignOnService endpoint");

        // Get ACS URL
        var acsService = _metadata?.GetAssertionConsumerService(BindingNamespace.Post)
            ?? _settings.AssertionConsumerService?.FirstOrDefault()
            ?? throw new InvalidOperationException("No AssertionConsumerService configured");

        // Build request
        var template = _settings.LoginRequestTemplate?.Context ?? SamlTemplates.DefaultLoginRequest;

        var tagValues = new Dictionary<string, object?>
        {
            ["ID"] = requestId,
            ["IssueInstant"] = issueInstant,
            ["Destination"] = destination,
            ["AssertionConsumerServiceURL"] = acsService.Location,
            ["Issuer"] = EntityID,
            ["NameIDFormat"] = _settings.NameIDFormat?.FirstOrDefault() ?? SamlNamespaces.Format.EmailAddress,
            ["AllowCreate"] = _settings.AllowCreate?.ToString().ToLower() ?? "true"
        };

        var samlRequest = SamlLib.ReplaceTagsByValue(template, tagValues);

        // Sign if required
        if (_settings.AuthnRequestsSigned == true && !string.IsNullOrEmpty(_settings.PrivateKey))
        {
            samlRequest = XmlSignatureHelper.SignXml(
                samlRequest,
                _settings.PrivateKey,
                _settings.PrivateKeyPass,
                _settings.SigningCert?.FirstOrDefault() ?? throw new InvalidOperationException("Signing certificate required"),
                _settings.RequestSignatureAlgorithm ?? SamlAlgorithms.Signature.RsaSha256
            );
        }

        // Encode based on binding
        var context = binding == SamlWording.Binding.Redirect
            ? RedirectBinding.Encode(samlRequest)
            : PostBinding.Encode(samlRequest);

        return new LoginRequestResult
        {
            Id = requestId,
            Context = context,
            RelayState = relayState ?? _settings.RelayState,
            EntityEndpoint = destination,
            Type = SamlWording.UrlParams.SamlRequest
        };
    }

    /// <summary>
    /// Parse and validate a login response from IdP
    /// </summary>
    public LoginResponseResult ParseLoginResponse(
        IdentityProvider idp,
        string binding,
        string encodedResponse)
    {
        // Decode based on binding
        var samlResponse = binding == SamlWording.Binding.Redirect
            ? RedirectBinding.Decode(encodedResponse)
            : PostBinding.Decode(encodedResponse);

        // Verify signature if required
        if (_settings.WantAssertionsSigned == true || _settings.WantMessageSigned == true)
        {
            var cert = idp.GetSigningCertificate()
                ?? throw new InvalidOperationException("IdP signing certificate not found");

            var isValid = XmlSignatureHelper.VerifyXmlSignature(samlResponse, cert);
            if (!isValid)
                throw new InvalidOperationException("Invalid signature on SAML response");
        }

        // Extract user attributes
        var xpathMap = new Dictionary<string, string>
        {
            ["issuer"] = "//saml:Issuer",
            ["nameID"] = "//saml:NameID",
            ["sessionIndex"] = "//saml:AuthnStatement/@SessionIndex",
            ["statusCode"] = "//samlp:StatusCode/@Value"
        };

        var extracted = SamlLib.ExtractValues(samlResponse, xpathMap);

        // Validate status code
        if (extracted.TryGetValue("statusCode", out var statusCode) &&
            statusCode?.ToString() != StatusCode.Success)
        {
            throw new InvalidOperationException($"SAML Response status is not Success: {statusCode}");
        }

        return new LoginResponseResult
        {
            SamlContent = samlResponse,
            Extract = extracted
        };
    }

    /// <summary>
    /// Create a logout request
    /// </summary>
    public LogoutResult CreateLogoutRequest(
        IdentityProvider idp,
        string nameID,
        string? sessionIndex = null,
        string binding = SamlWording.Binding.Post,
        string? relayState = null)
    {
        var requestId = SamlUtility.GenerateId();
        var issueInstant = SamlUtility.GetSamlTimestamp();

        var bindingNamespace = GetBindingNamespace(binding);
        var destination = idp.GetSingleLogoutServiceUrl(bindingNamespace)
            ?? throw new InvalidOperationException("IdP does not have a SingleLogoutService endpoint");

        var template = _settings.LogoutRequestTemplate?.Context ?? SamlTemplates.DefaultLogoutRequest;

        var tagValues = new Dictionary<string, object?>
        {
            ["ID"] = requestId,
            ["IssueInstant"] = issueInstant,
            ["Destination"] = destination,
            ["Issuer"] = EntityID,
            ["NameID"] = nameID,
            ["NameIDFormat"] = _settings.NameIDFormat?.FirstOrDefault() ?? SamlNamespaces.Format.EmailAddress
        };

        var logoutRequest = SamlLib.ReplaceTagsByValue(template, tagValues);

        // Sign if required
        if (_settings.WantLogoutRequestSigned == true && !string.IsNullOrEmpty(_settings.PrivateKey))
        {
            logoutRequest = XmlSignatureHelper.SignXml(
                logoutRequest,
                _settings.PrivateKey,
                _settings.PrivateKeyPass,
                _settings.SigningCert?.FirstOrDefault() ?? throw new InvalidOperationException("Signing certificate required"),
                _settings.RequestSignatureAlgorithm ?? SamlAlgorithms.Signature.RsaSha256
            );
        }

        var context = binding == SamlWording.Binding.Redirect
            ? RedirectBinding.Encode(logoutRequest)
            : PostBinding.Encode(logoutRequest);

        return new LogoutResult
        {
            Id = requestId,
            Context = context,
            RelayState = relayState,
            EntityEndpoint = destination,
            Type = SamlWording.UrlParams.LogoutRequest
        };
    }

    private string GetBindingNamespace(string binding)
    {
        return binding switch
        {
            SamlWording.Binding.Post => BindingNamespace.Post,
            SamlWording.Binding.Redirect => BindingNamespace.Redirect,
            SamlWording.Binding.SimpleSign => BindingNamespace.SimpleSign,
            _ => BindingNamespace.Post
        };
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

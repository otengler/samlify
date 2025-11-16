# Samlify .NET Core

A .NET Core port of the popular [samlify](https://github.com/tngan/samlify) library - a highly configurable SAML 2.0 library for implementing Single Sign-On (SSO) and Single Logout (SLO) in .NET applications.

## Features

- ✅ **Cross-platform**: Runs on Windows, Linux, and macOS using standard .NET Core components
- ✅ **Service Provider (SP)** and **Identity Provider (IdP)** implementations
- ✅ **Multiple binding protocols**: HTTP-POST, HTTP-Redirect
- ✅ **Digital signatures**: RSA-SHA1, RSA-SHA256, RSA-SHA512
- ✅ **Metadata parsing**: Load and parse SAML metadata XML
- ✅ **No external dependencies**: Uses only standard .NET Core libraries
- ✅ **Type-safe**: Fully typed API with nullable reference types

## Dependencies

This library uses **only standard .NET Core components**:
- `System.Security.Cryptography` - For RSA signing and encryption
- `System.Security.Cryptography.Xml` - For XML digital signatures
- `System.Xml` and `System.Xml.Linq` - For XML parsing and manipulation
- `System.IO.Compression` - For DEFLATE compression (HTTP-Redirect binding)

**Target Framework:** .NET 6.0 or higher

## Installation

### Building from Source

```bash
# Clone the repository
git clone https://github.com/otengler/samlify.git
cd samlify

# Build the project
dotnet build src/Samlify/Samlify.csproj

# Run tests (if available)
dotnet test tests/Samlify.Tests/Samlify.Tests.csproj
```

### Using in Your Project

Add a project reference:

```bash
dotnet add reference /path/to/samlify/src/Samlify/Samlify.csproj
```

Or add to your `.csproj` file:

```xml
<ItemGroup>
  <ProjectReference Include="path/to/samlify/src/Samlify/Samlify.csproj" />
</ItemGroup>
```

## Quick Start

### Service Provider (SP) Example

```csharp
using Samlify.Entities;
using Samlify.Models;
using Samlify.Constants;

// Configure Service Provider
var spSettings = new ServiceProviderSettings
{
    EntityID = "https://sp.example.com",
    PrivateKey = File.ReadAllText("sp-private-key.pem"),
    SigningCert = new List<string> { File.ReadAllText("sp-cert.pem") },
    AuthnRequestsSigned = true,
    WantAssertionsSigned = true,
    AssertionConsumerService = new List<SsoService>
    {
        new SsoService
        {
            Binding = BindingNamespace.Post,
            Location = "https://sp.example.com/acs"
        }
    }
};

var sp = new ServiceProvider(spSettings);

// Configure Identity Provider (load from metadata)
var idpMetadata = File.ReadAllText("idp-metadata.xml");
var idpSettings = new IdentityProviderSettings
{
    Metadata = idpMetadata
};

var idp = new IdentityProvider(idpSettings);

// Create login request
var loginRequest = sp.CreateLoginRequest(idp, "post", "optional-relay-state");

// Send to IdP
// - loginRequest.EntityEndpoint is the IdP SSO URL
// - loginRequest.Context is the base64-encoded SAML request
// - Use POST binding to send to IdP

// Later, parse the response
var encodedResponse = "..."; // From HTTP POST SAMLResponse parameter
var loginResponse = sp.ParseLoginResponse(idp, "post", encodedResponse);

// Access user attributes
var nameID = loginResponse.Extract["nameID"];
var sessionIndex = loginResponse.Extract["sessionIndex"];
```

### Identity Provider (IdP) Example

```csharp
using Samlify.Entities;
using Samlify.Models;
using Samlify.Core;

// Configure Identity Provider
var idpSettings = new IdentityProviderSettings
{
    EntityID = "https://idp.example.com",
    PrivateKey = File.ReadAllText("idp-private-key.pem"),
    SigningCert = new List<string> { File.ReadAllText("idp-cert.pem") },
    SingleSignOnService = new List<SsoService>
    {
        new SsoService
        {
            Binding = BindingNamespace.Post,
            Location = "https://idp.example.com/sso"
        }
    }
};

var idp = new IdentityProvider(idpSettings);

// Configure Service Provider (load from metadata)
var spMetadata = File.ReadAllText("sp-metadata.xml");
var spSettings = new ServiceProviderSettings
{
    Metadata = spMetadata
};

var sp = new ServiceProvider(spSettings);

// Parse incoming authentication request
var encodedRequest = "..."; // From HTTP POST SAMLRequest parameter
var requestInfo = idp.ParseLoginRequest(sp, "post", encodedRequest);

// Authenticate user (your logic here)
var user = new Dictionary<string, object?>
{
    ["nameID"] = "user@example.com",
    ["sessionIndex"] = Guid.NewGuid().ToString(),
    ["attributes"] = new List<SamlAttribute>
    {
        new SamlAttribute
        {
            Name = "email",
            Value = "user@example.com",
            NameFormat = "urn:oasis:names:tc:SAML:2.0:attrname-format:basic"
        },
        new SamlAttribute
        {
            Name = "displayName",
            Value = "John Doe",
            NameFormat = "urn:oasis:names:tc:SAML:2.0:attrname-format:basic"
        }
    }
};

// Create response
var loginResponse = idp.CreateLoginResponse(sp, requestInfo, user, "post");

// Send to SP
// - loginResponse.EntityEndpoint is the SP ACS URL
// - loginResponse.Context is the base64-encoded SAML response
```

## Key Classes

### Core Entities

- **`ServiceProvider`** - Represents a SAML Service Provider
  - `CreateLoginRequest()` - Generate AuthnRequest
  - `ParseLoginResponse()` - Parse and validate Response from IdP
  - `CreateLogoutRequest()` - Generate LogoutRequest

- **`IdentityProvider`** - Represents a SAML Identity Provider
  - `ParseLoginRequest()` - Parse and validate AuthnRequest from SP
  - `CreateLoginResponse()` - Generate Response with assertions
  - `CreateLogoutResponse()` - Generate LogoutResponse

### Metadata

- **`SpMetadata`** - Parse Service Provider metadata
- **`IdpMetadata`** - Parse Identity Provider metadata

### Bindings

- **`PostBinding`** - HTTP-POST binding (Base64 encoding)
- **`RedirectBinding`** - HTTP-Redirect binding (DEFLATE + Base64 + URL encoding)

### Core Utilities

- **`SamlLib`** - Template processing, XPath extraction
- **`XmlSignatureHelper`** - XML signing and verification
- **`SamlUtility`** - Encoding, compression, certificate handling

## Configuration

### ServiceProviderSettings

```csharp
var settings = new ServiceProviderSettings
{
    Metadata = "...",                     // Optional: metadata XML string
    EntityID = "https://sp.example.com",  // Required: unique identifier
    PrivateKey = "...",                   // PEM-format private key
    PrivateKeyPass = "password",          // Optional: key password
    SigningCert = new List<string> { ... }, // PEM-format certificate(s)
    AuthnRequestsSigned = true,           // Sign authentication requests
    WantAssertionsSigned = true,          // Require signed assertions
    AssertionConsumerService = new List<SsoService>
    {
        new SsoService
        {
            Binding = BindingNamespace.Post,
            Location = "https://sp.example.com/acs"
        }
    },
    RequestSignatureAlgorithm = SamlAlgorithms.Signature.RsaSha256,
    ClockDrifts = (-300, 300) // Allow 5 minutes clock drift
};
```

### IdentityProviderSettings

```csharp
var settings = new IdentityProviderSettings
{
    Metadata = "...",                     // Optional: metadata XML string
    EntityID = "https://idp.example.com", // Required: unique identifier
    PrivateKey = "...",                   // PEM-format private key
    SigningCert = new List<string> { ... }, // PEM-format certificate(s)
    WantAuthnRequestsSigned = true,       // Require signed requests
    SingleSignOnService = new List<SsoService>
    {
        new SsoService
        {
            Binding = BindingNamespace.Post,
            Location = "https://idp.example.com/sso"
        }
    },
    RequestSignatureAlgorithm = SamlAlgorithms.Signature.RsaSha256
};
```

## Signature Algorithms

Supported signature algorithms:

- `SamlAlgorithms.Signature.RsaSha1` - RSA with SHA-1 (legacy)
- `SamlAlgorithms.Signature.RsaSha256` - RSA with SHA-256 (recommended)
- `SamlAlgorithms.Signature.RsaSha512` - RSA with SHA-512

## Security Best Practices

1. **Always validate signatures** - Set `WantAssertionsSigned = true` for SPs
2. **Use strong algorithms** - Prefer RSA-SHA256 or RSA-SHA512
3. **Protect private keys** - Use encrypted PEM files with passwords
4. **Validate timestamps** - Configure appropriate `ClockDrifts`
5. **Use HTTPS** - All SAML endpoints should use HTTPS
6. **Validate metadata** - Verify EntityID and certificates match expectations

## Migrating from Node.js samlify

The .NET port maintains API compatibility where possible:

| Node.js samlify | .NET Samlify |
|----------------|--------------|
| `ServiceProvider(settings)` | `new ServiceProvider(settings)` |
| `IdentityProvider(settings)` | `new IdentityProvider(settings)` |
| `sp.createLoginRequest(idp, 'post')` | `sp.CreateLoginRequest(idp, "post")` |
| `sp.parseLoginResponse(idp, 'post', request)` | `sp.ParseLoginResponse(idp, "post", encodedResponse)` |
| `idp.createLoginResponse(sp, requestInfo, 'post', user)` | `idp.CreateLoginResponse(sp, requestInfo, user, "post")` |

Key differences:
- .NET uses `PascalCase` for methods and properties
- Settings use strongly-typed classes instead of JavaScript objects
- Bindings use constants from `BindingNamespace` class
- Certificate handling uses .NET's `X509Certificate2`

## Project Structure

```
src/Samlify/
├── Constants/          # URN constants, namespaces, algorithms
├── Models/             # Settings and data transfer objects
├── Enums/              # Enumerations
├── Core/               # Core SAML logic, signatures, templates
├── Utility/            # Encoding, compression, certificates
├── Metadata/           # Metadata parsing (SP, IdP)
├── Bindings/           # Protocol bindings (POST, Redirect)
└── Entities/           # Main SP and IdP classes
```

## Limitations

This .NET Core port currently does not include:

- ✗ **Encryption** - Assertion encryption/decryption (planned)
- ✗ **Artifact binding** - HTTP-Artifact binding
- ✗ **SOAP binding** - SOAP-based bindings
- ✗ **XSD validation** - Schema validation against SAML XSD
- ✗ **Custom templates** - Full template customization (partial support)

These features may be added in future versions.

## Testing

Run the test suite:

```bash
dotnet test tests/Samlify.Tests/Samlify.Tests.csproj
```

## Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests
5. Submit a pull request

## License

MIT License - See [LICENSE](LICENSE) file for details

## Credits

- Original Node.js library: [samlify](https://github.com/tngan/samlify) by Tony Ngan
- .NET Core port: Samlify Contributors

## Resources

- [SAML 2.0 Specification](http://docs.oasis-open.org/security/saml/v2.0/)
- [SAML 2.0 Technical Overview](http://docs.oasis-open.org/security/saml/Post2.0/sstc-saml-tech-overview-2.0.html)
- [Original samlify documentation](https://github.com/tngan/samlify)

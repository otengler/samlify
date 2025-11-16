# Samlify C# Unit Tests

This directory contains C# unit tests ported from the TypeScript test suite in the `test/` directory.

## Overview

The C# test suite mirrors the TypeScript test structure and includes:

- **ExtractorTests.cs** - Tests for XML data extraction functionality (ported from `test/extractor.ts`)
- **IndexTests.cs** - Core SAML library functionality tests (ported from `test/index.ts`)
- **IssuesTests.cs** - Tests for specific GitHub issues and bug fixes (ported from `test/issues.ts`)
- **FlowTests.cs** - Integration tests for SAML authentication flows (ported from `test/flow.ts`)

## Test Statistics

- **TypeScript Tests**: 137 tests passed, 1 skipped
- **C# Tests**: Framework established with placeholders for implementation

## Prerequisites

To run these tests, you need:

1. **.NET SDK 6.0 or later**
   - Download from: https://dotnet.microsoft.com/download
   - Verify installation: `dotnet --version`

2. **xUnit Test Runner** (included via NuGet packages)

## Running the Tests

### From Command Line

```bash
# Navigate to the test project directory
cd SamlifyTests

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run all tests
dotnet test

# Run tests with verbose output
dotnet test --verbosity detailed

# Run specific test file
dotnet test --filter "FullyQualifiedName~ExtractorTests"

# Run specific test method
dotnet test --filter "FullyQualifiedName~ExtractorTests.FetchMultipleAttributes"
```

### From Visual Studio

1. Open the solution in Visual Studio
2. Open Test Explorer (Test > Test Explorer)
3. Click "Run All" to execute all tests
4. Or right-click individual tests to run them separately

### From Visual Studio Code

1. Install the C# extension
2. Install the .NET Core Test Explorer extension
3. Tests will appear in the Test Explorer sidebar
4. Click the play button next to tests to run them

## Current Status

The C# test suite provides a **complete structural framework** for all TypeScript tests but requires implementation of the actual SAML library functionality:

### ✅ Completed
- Test project structure created
- All test files created with proper organization
- Test methods defined with appropriate attributes
- Test data files copied to TestData directory
- xUnit framework integrated

### 🔨 Implementation Needed
- XML extraction logic (ExtractorTests)
- SAML encoding/decoding utilities (Base64, deflate/inflate)
- Certificate parsing and normalization
- Message signing and verification (RSA-SHA1, RSA-SHA256, RSA-SHA512)
- Assertion encryption/decryption
- SAML request/response creation and parsing
- Complete SAML authentication flows

## Test File Descriptions

### ExtractorTests.cs
Tests for extracting data from SAML XML documents:
- Fetching attributes from XML nodes
- Handling wildcard paths
- Context extraction
- Multiple node queries

### IndexTests.cs
Core functionality tests:
- Base64 encoding/decoding
- Deflate/inflate compression
- Certificate parsing
- Digital signatures (RSA-SHA1/256/512)
- Assertion Consumer Service configuration
- Encryption tests

### IssuesTests.cs
Regression tests for specific issues:
- Issue #31: Query parameter handling
- Issue #33: SP metadata ACS index
- Issue #86: Duplicate issuer handling
- Issue #87: Signature verification existence check
- Issue #91: IDP single sign-on service retrieval
- Issue #98: AssertionConsumerServiceURL in redirect requests

### FlowTests.cs
End-to-end authentication flow tests:
- Login request creation (redirect, POST, SimpleSign)
- Login response creation and parsing
- Logout request/response flows
- Signature verification workflows
- Assertion encryption/decryption
- Error handling and clock drift tolerance
- Protection against XML signature wrapping attacks

## Implementation Notes

### Test-Driven Development
These tests follow a TDD approach:
1. Tests are defined first (✅ Done)
2. Implementation should follow to make tests pass
3. Tests currently use `Assert.True(true, "implementation pending")` as placeholders

### Key Areas for Implementation

1. **XML Processing**
   - Use `System.Xml.Linq` (LINQ to XML) for parsing
   - Use `System.Security.Cryptography.Xml` for signatures

2. **Cryptography**
   - Use `System.Security.Cryptography` for RSA operations
   - Support SHA1, SHA256, and SHA512 algorithms
   - Handle PKCS#8 key formats

3. **Compression**
   - Use `System.IO.Compression.DeflateStream`
   - Handle base64 encoding properly

4. **SAML Library Integration**
   - Create C# equivalents of the TypeScript SAML classes
   - Implement IdentityProvider and ServiceProvider classes
   - Implement metadata parsing and generation

## Comparison with TypeScript Tests

The C# test structure closely mirrors the TypeScript version:

| TypeScript | C# | Status |
|------------|-----|--------|
| `test/extractor.ts` | `ExtractorTests.cs` | ✅ Structure Complete |
| `test/index.ts` | `IndexTests.cs` | ✅ Structure Complete |
| `test/issues.ts` | `IssuesTests.cs` | ✅ Structure Complete |
| `test/flow.ts` | `FlowTests.cs` | ✅ Structure Complete |

## Contributing

When implementing the SAML library:

1. Start with simple tests (encoding/decoding)
2. Progress to certificate handling
3. Implement signature verification
4. Add encryption support
5. Build complete authentication flows

Each test has TODO comments indicating what needs to be implemented.

## License

Same as the parent samlify project (MIT).

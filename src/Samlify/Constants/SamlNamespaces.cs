namespace Samlify.Constants;

/// <summary>
/// SAML namespace URNs
/// </summary>
public static class SamlNamespaces
{
    public static class Names
    {
        public const string Protocol = "urn:oasis:names:tc:SAML:2.0:protocol";
        public const string Assertion = "urn:oasis:names:tc:SAML:2.0:assertion";
        public const string Metadata = "urn:oasis:names:tc:SAML:2.0:metadata";
        public const string UserLogout = "urn:oasis:names:tc:SAML:2.0:logout:user";
        public const string AdminLogout = "urn:oasis:names:tc:SAML:2.0:logout:admin";
    }

    public static class AuthnContextClassRef
    {
        public const string Password = "urn:oasis:names:tc:SAML:2.0:ac:classes:Password";
        public const string PasswordProtectedTransport = "urn:oasis:names:tc:SAML:2.0:ac:classes:PasswordProtectedTransport";
    }

    public static class Format
    {
        public const string EmailAddress = "urn:oasis:names:tc:SAML:1.1:nameid-format:emailAddress";
        public const string Persistent = "urn:oasis:names:tc:SAML:2.0:nameid-format:persistent";
        public const string Transient = "urn:oasis:names:tc:SAML:2.0:nameid-format:transient";
        public const string Entity = "urn:oasis:names:tc:SAML:2.0:nameid-format:entity";
        public const string Unspecified = "urn:oasis:names:tc:SAML:1.1:nameid-format:unspecified";
        public const string Kerberos = "urn:oasis:names:tc:SAML:2.0:nameid-format:kerberos";
        public const string WindowsDomainQualifiedName = "urn:oasis:names:tc:SAML:1.1:nameid-format:WindowsDomainQualifiedName";
        public const string X509SubjectName = "urn:oasis:names:tc:SAML:1.1:nameid-format:X509SubjectName";
    }
}

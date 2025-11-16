namespace Samlify.Constants;

/// <summary>
/// SAML URL parameters and common string values
/// </summary>
public static class SamlWording
{
    public static class UrlParams
    {
        public const string SamlRequest = "SAMLRequest";
        public const string SamlResponse = "SAMLResponse";
        public const string LogoutRequest = "LogoutRequest";
        public const string LogoutResponse = "LogoutResponse";
        public const string SigAlg = "SigAlg";
        public const string Signature = "Signature";
        public const string RelayState = "RelayState";
    }

    public static class Binding
    {
        public const string Redirect = "redirect";
        public const string Post = "post";
        public const string SimpleSign = "simpleSign";
        public const string Artifact = "artifact";
    }

    public static class CertUse
    {
        public const string Signing = "signing";
        public const string Encryption = "encryption";
    }

    public static class Metadata
    {
        public const string Sp = "metadata-sp";
        public const string Idp = "metadata-idp";
    }
}

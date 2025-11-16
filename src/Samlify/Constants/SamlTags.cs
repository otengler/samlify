namespace Samlify.Constants;

/// <summary>
/// SAML XML tag names and template placeholders
/// </summary>
public static class SamlTags
{
    public static class Request
    {
        public const string AllowCreate = "{AllowCreate}";
        public const string AssertionConsumerServiceURL = "{AssertionConsumerServiceURL}";
        public const string AuthnContextClassRef = "{AuthnContextClassRef}";
        public const string AssertionID = "{AssertionID}";
        public const string Audience = "{Audience}";
        public const string AuthnStatement = "{AuthnStatement}";
        public const string AttributeStatement = "{AttributeStatement}";
        public const string ConditionsNotBefore = "{ConditionsNotBefore}";
        public const string ConditionsNotOnOrAfter = "{ConditionsNotOnOrAfter}";
        public const string Destination = "{Destination}";
        public const string EntityID = "{EntityID}";
        public const string ID = "{ID}";
        public const string Issuer = "{Issuer}";
        public const string IssueInstant = "{IssueInstant}";
        public const string InResponseTo = "{InResponseTo}";
        public const string NameID = "{NameID}";
        public const string NameIDFormat = "{NameIDFormat}";
        public const string ProtocolBinding = "{ProtocolBinding}";
        public const string SessionIndex = "{SessionIndex}";
        public const string SubjectRecipient = "{SubjectRecipient}";
        public const string SubjectConfirmationDataNotOnOrAfter = "{SubjectConfirmationDataNotOnOrAfter}";
        public const string StatusCode = "{StatusCode}";
    }

    public static class XmlTag
    {
        public const string LoginRequest = "AuthnRequest";
        public const string LogoutRequest = "LogoutRequest";
        public const string LoginResponse = "Response";
        public const string LogoutResponse = "LogoutResponse";
    }
}

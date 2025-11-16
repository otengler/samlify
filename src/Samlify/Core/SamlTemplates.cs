namespace Samlify.Core;

/// <summary>
/// Default SAML XML templates
/// </summary>
public static class SamlTemplates
{
    /// <summary>
    /// Default login request (AuthnRequest) template
    /// </summary>
    public const string DefaultLoginRequest =
        @"<samlp:AuthnRequest xmlns:samlp=""urn:oasis:names:tc:SAML:2.0:protocol"" xmlns:saml=""urn:oasis:names:tc:SAML:2.0:assertion"" ID=""{ID}"" Version=""2.0"" IssueInstant=""{IssueInstant}"" Destination=""{Destination}"" ProtocolBinding=""urn:oasis:names:tc:SAML:2.0:bindings:HTTP-POST"" AssertionConsumerServiceURL=""{AssertionConsumerServiceURL}""><saml:Issuer>{Issuer}</saml:Issuer><samlp:NameIDPolicy Format=""{NameIDFormat}"" AllowCreate=""{AllowCreate}""/></samlp:AuthnRequest>";

    /// <summary>
    /// Default logout request template
    /// </summary>
    public const string DefaultLogoutRequest =
        @"<samlp:LogoutRequest xmlns:samlp=""urn:oasis:names:tc:SAML:2.0:protocol"" xmlns:saml=""urn:oasis:names:tc:SAML:2.0:assertion"" ID=""{ID}"" Version=""2.0"" IssueInstant=""{IssueInstant}"" Destination=""{Destination}""><saml:Issuer>{Issuer}</saml:Issuer><saml:NameID Format=""{NameIDFormat}"">{NameID}</saml:NameID></samlp:LogoutRequest>";

    /// <summary>
    /// Default login response template
    /// </summary>
    public const string DefaultLoginResponse =
        @"<samlp:Response xmlns:samlp=""urn:oasis:names:tc:SAML:2.0:protocol"" xmlns:saml=""urn:oasis:names:tc:SAML:2.0:assertion"" ID=""{ID}"" Version=""2.0"" IssueInstant=""{IssueInstant}"" Destination=""{Destination}"" InResponseTo=""{InResponseTo}""><saml:Issuer>{Issuer}</saml:Issuer><samlp:Status><samlp:StatusCode Value=""{StatusCode}""/></samlp:Status><saml:Assertion xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xs=""http://www.w3.org/2001/XMLSchema"" xmlns:saml=""urn:oasis:names:tc:SAML:2.0:assertion"" ID=""{AssertionID}"" Version=""2.0"" IssueInstant=""{IssueInstant}""><saml:Issuer>{Issuer}</saml:Issuer><saml:Subject><saml:NameID Format=""{NameIDFormat}"">{NameID}</saml:NameID><saml:SubjectConfirmation Method=""urn:oasis:names:tc:SAML:2.0:cm:bearer""><saml:SubjectConfirmationData NotOnOrAfter=""{SubjectConfirmationDataNotOnOrAfter}"" Recipient=""{SubjectRecipient}"" InResponseTo=""{InResponseTo}""/></saml:SubjectConfirmation></saml:Subject><saml:Conditions NotBefore=""{ConditionsNotBefore}"" NotOnOrAfter=""{ConditionsNotOnOrAfter}""><saml:AudienceRestriction><saml:Audience>{Audience}</saml:Audience></saml:AudienceRestriction></saml:Conditions>{AuthnStatement}{AttributeStatement}</saml:Assertion></samlp:Response>";

    /// <summary>
    /// Default logout response template
    /// </summary>
    public const string DefaultLogoutResponse =
        @"<samlp:LogoutResponse xmlns:samlp=""urn:oasis:names:tc:SAML:2.0:protocol"" xmlns:saml=""urn:oasis:names:tc:SAML:2.0:assertion"" ID=""{ID}"" Version=""2.0"" IssueInstant=""{IssueInstant}"" Destination=""{Destination}"" InResponseTo=""{InResponseTo}""><saml:Issuer>{Issuer}</saml:Issuer><samlp:Status><samlp:StatusCode Value=""{StatusCode}""/></samlp:Status></samlp:LogoutResponse>";

    /// <summary>
    /// Default attribute statement template
    /// </summary>
    public const string DefaultAttributeStatement =
        @"<saml:AttributeStatement>{Attributes}</saml:AttributeStatement>";

    /// <summary>
    /// Default attribute template
    /// </summary>
    public const string DefaultAttribute =
        @"<saml:Attribute Name=""{Name}"" NameFormat=""{NameFormat}""><saml:AttributeValue xmlns:xs=""{ValueXmlnsXs}"" xmlns:xsi=""{ValueXmlnsXsi}"" xsi:type=""{ValueXsiType}"">{Value}</saml:AttributeValue></saml:Attribute>";

    /// <summary>
    /// Default AuthnStatement template
    /// </summary>
    public const string DefaultAuthnStatement =
        @"<saml:AuthnStatement AuthnInstant=""{IssueInstant}"" SessionIndex=""{SessionIndex}""><saml:AuthnContext><saml:AuthnContextClassRef>{AuthnContextClassRef}</saml:AuthnContextClassRef></saml:AuthnContext></saml:AuthnStatement>";
}

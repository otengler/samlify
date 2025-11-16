using Samlify.Entities;
using Samlify.Models;
using Samlify.Constants;
using Samlify.Bindings;

namespace SimpleServiceProvider;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Samlify .NET Core - Simple Service Provider Example");
        Console.WriteLine("====================================================\n");

        // Example: Create a Service Provider and generate a login request

        // 1. Configure Service Provider
        var spSettings = new ServiceProviderSettings
        {
            EntityID = "https://sp.example.com",
            // In a real app, load these from secure storage
            // PrivateKey = File.ReadAllText("sp-private-key.pem"),
            // SigningCert = new List<string> { File.ReadAllText("sp-cert.pem") },
            AuthnRequestsSigned = false, // Set to true when you have certificates
            WantAssertionsSigned = true,
            AssertionConsumerService = new List<SsoService>
            {
                new SsoService
                {
                    Binding = BindingNamespace.Post,
                    Location = "https://sp.example.com/acs"
                }
            },
            NameIDFormat = new List<string> { SamlNamespaces.Format.EmailAddress },
            AllowCreate = true
        };

        var sp = new ServiceProvider(spSettings);

        // 2. Configure Identity Provider (using settings instead of metadata for demo)
        var idpSettings = new IdentityProviderSettings
        {
            EntityID = "https://idp.example.com",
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

        // 3. Create a login request
        try
        {
            var loginRequest = sp.CreateLoginRequest(idp, "post", "my-relay-state");

            Console.WriteLine("Login Request Created Successfully!");
            Console.WriteLine($"Request ID: {loginRequest.Id}");
            Console.WriteLine($"Destination URL: {loginRequest.EntityEndpoint}");
            Console.WriteLine($"Relay State: {loginRequest.RelayState}");
            Console.WriteLine($"\nEncoded SAML Request (Base64):");
            Console.WriteLine($"{loginRequest.Context.Substring(0, Math.Min(100, loginRequest.Context.Length))}...");

            // Decode to see the actual XML
            var decodedXml = PostBinding.Decode(loginRequest.Context);
            Console.WriteLine($"\nDecoded SAML Request XML:");
            Console.WriteLine(decodedXml);

            // In a real application, you would:
            // 1. Generate an HTML form with this data
            // 2. Auto-submit it to the IdP
            // 3. Handle the response at your ACS endpoint

            Console.WriteLine("\n\nTo use this in a web application:");
            Console.WriteLine("1. Generate HTML form using PostBinding.GeneratePostForm()");
            Console.WriteLine("2. Send it to the user's browser");
            Console.WriteLine("3. The form will auto-submit to the IdP");
            Console.WriteLine("4. IdP will authenticate and POST response to your ACS endpoint");
            Console.WriteLine("5. Parse response using sp.ParseLoginResponse()");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

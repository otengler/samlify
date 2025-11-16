using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;

namespace SamlifyTests
{
    /// <summary>
    /// Tests for the SAML extractor functionality
    /// Ported from test/extractor.ts
    /// </summary>
    public class ExtractorTests
    {
        private readonly string _decodedResponse;
        private readonly string _spmeta;

        public ExtractorTests()
        {
            _decodedResponse = File.ReadAllText("TestData/misc/response_signed.xml");
            _spmeta = File.ReadAllText("TestData/misc/spmeta.xml");
        }

        [Fact]
        public void FetchMultipleAttributes()
        {
            var result = Extract(_decodedResponse, new[]
            {
                new ExtractConfig
                {
                    Key = "response",
                    LocalPath = new[] { "Response" },
                    Attributes = new[] { "ID", "Destination" }
                }
            });

            Assert.Equal("_8e8dc5f69a98cc4c1ff3427e5ce34606fd672f91e6", result["response"]["id"]);
            Assert.Equal("http://sp.example.com/demo1/index.php?acs", result["response"]["destination"]);
        }

        [Fact]
        public void FetchSingleAttributes()
        {
            var result = Extract(_decodedResponse, new[]
            {
                new ExtractConfig
                {
                    Key = "statusCode",
                    LocalPath = new[] { "Response", "Status", "StatusCode" },
                    Attributes = new[] { "Value" }
                }
            });

            Assert.Equal("urn:oasis:names:tc:SAML:2.0:status:Success", result["statusCode"]);
        }

        [Fact]
        public void FetchTheInnerContextOfLeafNode()
        {
            var result = Extract(_decodedResponse, new[]
            {
                new ExtractConfig
                {
                    Key = "audience",
                    LocalPath = new[] { "Response", "Assertion", "Conditions", "AudienceRestriction", "Audience" },
                    Attributes = new string[0]
                }
            });

            Assert.Equal("https://sp.example.com/metadata", result["audience"]);
        }

        [Fact]
        public void FetchTheEntireContextOfNonExistingNode()
        {
            var result = Extract(_decodedResponse, new[]
            {
                new ExtractConfig
                {
                    Key = "assertionSignature",
                    LocalPath = new[] { "Response", "Assertion", "Signature" },
                    Attributes = new string[0],
                    Context = true
                }
            });

            Assert.Null(result["assertionSignature"]);
        }

        [Fact]
        public void FetchTheEntireContextOfExistedNode()
        {
            var result = Extract(_decodedResponse, new[]
            {
                new ExtractConfig
                {
                    Key = "messageSignature",
                    LocalPath = new[] { "Response", "Signature" },
                    Attributes = new string[0],
                    Context = true
                }
            });

            Assert.NotNull(result["messageSignature"]);
        }

        [Fact]
        public void FetchTheUniqueInnerContextOfMultipleNodes()
        {
            var result = Extract(_decodedResponse, new[]
            {
                new ExtractConfig
                {
                    Key = "issuer",
                    LocalPath = new object[]
                    {
                        new[] { "Response", "Issuer" },
                        new[] { "Response", "Assertion", "Issuer" }
                    },
                    Attributes = new string[0]
                }
            });

            var issuerList = result["issuer"] as List<string>;
            Assert.NotNull(issuerList);
            Assert.Single(issuerList);
            Assert.True(issuerList.All(i => i == "https://idp.example.com/metadata"));
        }

        [Fact]
        public void FetchTheAttributeWithWildcardLocalPath()
        {
            var result = Extract(_spmeta, new[]
            {
                new ExtractConfig
                {
                    Key = "certificate",
                    LocalPath = new[] { "EntityDescriptor", "~SSODescriptor", "KeyDescriptor" },
                    Index = new[] { "use" },
                    AttributePath = new[] { "KeyInfo", "X509Data", "X509Certificate" },
                    Attributes = new string[0]
                }
            });

            var certificate = result["certificate"] as Dictionary<string, object>;
            Assert.NotNull(certificate);
            Assert.NotNull(certificate["signing"]);
            Assert.NotNull(certificate["encryption"]);
        }

        [Fact]
        public void FetchTheAttributeWithNonWildcardLocalPath()
        {
            var result = Extract(_decodedResponse, new[]
            {
                new ExtractConfig
                {
                    Key = "attributes",
                    LocalPath = new[] { "Response", "Assertion", "AttributeStatement", "Attribute" },
                    Index = new[] { "Name" },
                    AttributePath = new[] { "AttributeValue" },
                    Attributes = new string[0]
                }
            });

            var attributes = result["attributes"] as Dictionary<string, object>;
            Assert.NotNull(attributes);
            Assert.Equal("test", attributes["uid"]);
            Assert.Equal("test@example.com", attributes["mail"]);

            var eduPersonAffiliation = attributes["eduPersonAffiliation"] as List<string>;
            Assert.NotNull(eduPersonAffiliation);
            Assert.Equal(2, eduPersonAffiliation.Count);
        }

        [Fact]
        public void FetchWithOneAttributeAsKeyAnotherAsValue()
        {
            var result = Extract(_spmeta, new[]
            {
                new ExtractConfig
                {
                    Key = "singleSignOnService",
                    LocalPath = new[] { "EntityDescriptor", "~SSODescriptor", "AssertionConsumerService" },
                    Index = new[] { "Binding" },
                    AttributePath = new string[0],
                    Attributes = new[] { "Location" }
                }
            });

            var singleSignOnService = result["singleSignOnService"] as Dictionary<string, string>;
            Assert.NotNull(singleSignOnService);

            var postEndpoint = singleSignOnService["urn:oasis:names:tc:SAML:2.0:bindings:HTTP-POST"];
            var artifactEndpoint = singleSignOnService["urn:oasis:names:tc:SAML:2.0:bindings:HTTP-Artifact"];

            Assert.Equal("https://sp.example.org/sp/sso", postEndpoint);
            Assert.Equal("https://sp.example.org/sp/sso", artifactEndpoint);
        }

        #region Helper Classes and Methods

        /// <summary>
        /// Configuration for extracting data from XML
        /// </summary>
        private class ExtractConfig
        {
            public string Key { get; set; } = "";
            public object LocalPath { get; set; } = new string[0];
            public string[] Attributes { get; set; } = new string[0];
            public bool Context { get; set; } = false;
            public string[] Index { get; set; } = new string[0];
            public string[] AttributePath { get; set; } = new string[0];
        }

        /// <summary>
        /// Mock implementation of the Extract function
        /// In a real implementation, this would parse XML and extract data based on the configuration
        /// TODO: Replace with actual SAML extraction logic
        /// </summary>
        private Dictionary<string, dynamic> Extract(string xml, ExtractConfig[] configs)
        {
            // This is a placeholder implementation
            // In a real scenario, this would use XPath or LINQ to XML to extract data
            throw new NotImplementedException(
                "Extract function needs to be implemented with actual XML parsing logic. " +
                "This should parse the XML and extract values based on LocalPath, Attributes, etc.");
        }

        #endregion
    }
}

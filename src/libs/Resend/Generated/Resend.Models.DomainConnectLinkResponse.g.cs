
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DomainConnectLinkResponse
    {
        /// <summary>
        /// The type of object.<br/>
        /// Example: connect_link
        /// </summary>
        /// <example>connect_link</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Object { get; set; }

        /// <summary>
        /// Whether Domain Connect can set up the domain at its DNS provider.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Supported { get; set; }

        /// <summary>
        /// The name of the domain's DNS provider. Only present when `supported` is `true`.<br/>
        /// Example: Cloudflare
        /// </summary>
        /// <example>Cloudflare</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dns_provider")]
        public string? DnsProvider { get; set; }

        /// <summary>
        /// The Domain Connect links. Only present when `supported` is `true`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("links")]
        public global::System.Collections.Generic.IList<global::Resend.DomainConnectLink>? Links { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainConnectLinkResponse" /> class.
        /// </summary>
        /// <param name="object">
        /// The type of object.<br/>
        /// Example: connect_link
        /// </param>
        /// <param name="supported">
        /// Whether Domain Connect can set up the domain at its DNS provider.<br/>
        /// Example: true
        /// </param>
        /// <param name="dnsProvider">
        /// The name of the domain's DNS provider. Only present when `supported` is `true`.<br/>
        /// Example: Cloudflare
        /// </param>
        /// <param name="links">
        /// The Domain Connect links. Only present when `supported` is `true`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DomainConnectLinkResponse(
            string @object,
            bool supported,
            string? dnsProvider,
            global::System.Collections.Generic.IList<global::Resend.DomainConnectLink>? links)
        {
            this.Object = @object ?? throw new global::System.ArgumentNullException(nameof(@object));
            this.Supported = supported;
            this.DnsProvider = dnsProvider;
            this.Links = links;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainConnectLinkResponse" /> class.
        /// </summary>
        public DomainConnectLinkResponse()
        {
        }

    }
}
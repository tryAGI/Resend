
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DomainConnectLink
    {
        /// <summary>
        /// What the link sets up. `mail` adds the domain's DNS records. `tracking` allows the SSL certificate for the domain's tracking subdomain.<br/>
        /// Example: mail
        /// </summary>
        /// <example>mail</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("purpose")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.DomainConnectLinkPurposeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Resend.DomainConnectLinkPurpose Purpose { get; set; }

        /// <summary>
        /// The URL that opens the DNS provider to approve the records.<br/>
        /// Example: https://dash.cloudflare.com/domainconnect/v2/domainTemplates/providers/resend.com/services/mail-send-and-receive-hybrid/apply?domain=example.com
        /// </summary>
        /// <example>https://dash.cloudflare.com/domainconnect/v2/domainTemplates/providers/resend.com/services/mail-send-and-receive-hybrid/apply?domain=example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainConnectLink" /> class.
        /// </summary>
        /// <param name="purpose">
        /// What the link sets up. `mail` adds the domain's DNS records. `tracking` allows the SSL certificate for the domain's tracking subdomain.<br/>
        /// Example: mail
        /// </param>
        /// <param name="url">
        /// The URL that opens the DNS provider to approve the records.<br/>
        /// Example: https://dash.cloudflare.com/domainconnect/v2/domainTemplates/providers/resend.com/services/mail-send-and-receive-hybrid/apply?domain=example.com
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DomainConnectLink(
            global::Resend.DomainConnectLinkPurpose purpose,
            string url)
        {
            this.Purpose = purpose;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainConnectLink" /> class.
        /// </summary>
        public DomainConnectLink()
        {
        }

    }
}
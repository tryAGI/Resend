
#nullable enable

namespace Resend
{
    /// <summary>
    /// The SPF, DKIM and DMARC verdicts for the email, or null for emails received before verdicts were recorded.
    /// </summary>
    public sealed partial class GetReceivedEmailResponseAuthentication
    {
        /// <summary>
        /// The SPF verdict.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spf")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.GetReceivedEmailResponseAuthenticationSpfJsonConverter))]
        public global::Resend.GetReceivedEmailResponseAuthenticationSpf? Spf { get; set; }

        /// <summary>
        /// The DKIM verdict.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dkim")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.GetReceivedEmailResponseAuthenticationDkimJsonConverter))]
        public global::Resend.GetReceivedEmailResponseAuthenticationDkim? Dkim { get; set; }

        /// <summary>
        /// The DMARC verdict.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dmarc")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.GetReceivedEmailResponseAuthenticationDmarcJsonConverter))]
        public global::Resend.GetReceivedEmailResponseAuthenticationDmarc? Dmarc { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetReceivedEmailResponseAuthentication" /> class.
        /// </summary>
        /// <param name="spf">
        /// The SPF verdict.
        /// </param>
        /// <param name="dkim">
        /// The DKIM verdict.
        /// </param>
        /// <param name="dmarc">
        /// The DMARC verdict.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetReceivedEmailResponseAuthentication(
            global::Resend.GetReceivedEmailResponseAuthenticationSpf? spf,
            global::Resend.GetReceivedEmailResponseAuthenticationDkim? dkim,
            global::Resend.GetReceivedEmailResponseAuthenticationDmarc? dmarc)
        {
            this.Spf = spf;
            this.Dkim = dkim;
            this.Dmarc = dmarc;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetReceivedEmailResponseAuthentication" /> class.
        /// </summary>
        public GetReceivedEmailResponseAuthentication()
        {
        }

    }
}
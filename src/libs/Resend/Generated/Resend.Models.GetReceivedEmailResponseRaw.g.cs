
#nullable enable

namespace Resend
{
    /// <summary>
    /// A signed link to download the raw message, or null when the raw message is not available.
    /// </summary>
    public sealed partial class GetReceivedEmailResponseRaw
    {
        /// <summary>
        /// A signed URL to the raw message (.eml).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("download_url")]
        public string? DownloadUrl { get; set; }

        /// <summary>
        /// When the download URL expires.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetReceivedEmailResponseRaw" /> class.
        /// </summary>
        /// <param name="downloadUrl">
        /// A signed URL to the raw message (.eml).
        /// </param>
        /// <param name="expiresAt">
        /// When the download URL expires.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetReceivedEmailResponseRaw(
            string? downloadUrl,
            global::System.DateTime? expiresAt)
        {
            this.DownloadUrl = downloadUrl;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetReceivedEmailResponseRaw" /> class.
        /// </summary>
        public GetReceivedEmailResponseRaw()
        {
        }

    }
}
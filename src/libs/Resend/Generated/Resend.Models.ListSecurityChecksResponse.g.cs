
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListSecurityChecksResponse
    {
        /// <summary>
        /// Type of the response object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.ListSecurityChecksResponseObjectJsonConverter))]
        public global::Resend.ListSecurityChecksResponseObject Object { get; set; }

        /// <summary>
        /// Always false. Every check is in `data`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Resend.SecurityCheck> Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSecurityChecksResponse" /> class.
        /// </summary>
        /// <param name="hasMore">
        /// Always false. Every check is in `data`.
        /// </param>
        /// <param name="data"></param>
        /// <param name="object">
        /// Type of the response object.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSecurityChecksResponse(
            bool hasMore,
            global::System.Collections.Generic.IList<global::Resend.SecurityCheck> data,
            global::Resend.ListSecurityChecksResponseObject @object)
        {
            this.Object = @object;
            this.HasMore = hasMore;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSecurityChecksResponse" /> class.
        /// </summary>
        public ListSecurityChecksResponse()
        {
        }

    }
}

#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListSecurityCheckFindingsResponse
    {
        /// <summary>
        /// Type of the response object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.ListSecurityCheckFindingsResponseObjectJsonConverter))]
        public global::Resend.ListSecurityCheckFindingsResponseObject Object { get; set; }

        /// <summary>
        /// Always false, even when the check has more than 250 findings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// The findings. Always empty for `team.mfa_required` and `team.owner_ratio`. For `api_keys.recently_used` and `oauth_grants.recently_used`, a key or app used since the check last ran is left out.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Resend.DataItem> Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSecurityCheckFindingsResponse" /> class.
        /// </summary>
        /// <param name="hasMore">
        /// Always false, even when the check has more than 250 findings.
        /// </param>
        /// <param name="data">
        /// The findings. Always empty for `team.mfa_required` and `team.owner_ratio`. For `api_keys.recently_used` and `oauth_grants.recently_used`, a key or app used since the check last ran is left out.
        /// </param>
        /// <param name="object">
        /// Type of the response object.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSecurityCheckFindingsResponse(
            bool hasMore,
            global::System.Collections.Generic.IList<global::Resend.DataItem> data,
            global::Resend.ListSecurityCheckFindingsResponseObject @object)
        {
            this.Object = @object;
            this.HasMore = hasMore;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSecurityCheckFindingsResponse" /> class.
        /// </summary>
        public ListSecurityCheckFindingsResponse()
        {
        }

    }
}
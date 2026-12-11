
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddContactToSegmentResponseSuccess
    {
        /// <summary>
        /// The ID of the contact.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The ID of the segment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audienceId")]
        public string? AudienceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddContactToSegmentResponseSuccess" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the contact.
        /// </param>
        /// <param name="audienceId">
        /// The ID of the segment.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddContactToSegmentResponseSuccess(
            string? id,
            string? audienceId)
        {
            this.Id = id;
            this.AudienceId = audienceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddContactToSegmentResponseSuccess" /> class.
        /// </summary>
        public AddContactToSegmentResponseSuccess()
        {
        }

    }
}
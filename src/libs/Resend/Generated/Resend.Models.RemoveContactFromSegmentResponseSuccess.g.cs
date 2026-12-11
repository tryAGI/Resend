
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RemoveContactFromSegmentResponseSuccess
    {
        /// <summary>
        /// The object type.<br/>
        /// Example: contact_segment
        /// </summary>
        /// <example>contact_segment</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string? Object { get; set; }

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
        /// Indicates whether the contact was successfully removed from the segment.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted")]
        public bool? Deleted { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveContactFromSegmentResponseSuccess" /> class.
        /// </summary>
        /// <param name="object">
        /// The object type.<br/>
        /// Example: contact_segment
        /// </param>
        /// <param name="id">
        /// The ID of the contact.
        /// </param>
        /// <param name="audienceId">
        /// The ID of the segment.
        /// </param>
        /// <param name="deleted">
        /// Indicates whether the contact was successfully removed from the segment.<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RemoveContactFromSegmentResponseSuccess(
            string? @object,
            string? id,
            string? audienceId,
            bool? deleted)
        {
            this.Object = @object;
            this.Id = id;
            this.AudienceId = audienceId;
            this.Deleted = deleted;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveContactFromSegmentResponseSuccess" /> class.
        /// </summary>
        public RemoveContactFromSegmentResponseSuccess()
        {
        }

    }
}
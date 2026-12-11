
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetContactTopicsResponseSuccessDataItem
    {
        /// <summary>
        /// Unique identifier for the topic.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Name of the topic.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Description of the topic.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The subscription status for this topic.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subscription")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.GetContactTopicsResponseSuccessDataItemSubscriptionJsonConverter))]
        public global::Resend.GetContactTopicsResponseSuccessDataItemSubscription? Subscription { get; set; }

        /// <summary>
        /// Timestamp indicating when the topic was created.<br/>
        /// Example: 2023-10-06 23:47:56.678+00
        /// </summary>
        /// <example>2023-10-06 23:47:56.678+00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetContactTopicsResponseSuccessDataItem" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for the topic.
        /// </param>
        /// <param name="name">
        /// Name of the topic.
        /// </param>
        /// <param name="description">
        /// Description of the topic.
        /// </param>
        /// <param name="subscription">
        /// The subscription status for this topic.
        /// </param>
        /// <param name="createdAt">
        /// Timestamp indicating when the topic was created.<br/>
        /// Example: 2023-10-06 23:47:56.678+00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetContactTopicsResponseSuccessDataItem(
            string? id,
            string? name,
            string? description,
            global::Resend.GetContactTopicsResponseSuccessDataItemSubscription? subscription,
            string? createdAt)
        {
            this.Id = id;
            this.Name = name;
            this.Description = description;
            this.Subscription = subscription;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetContactTopicsResponseSuccessDataItem" /> class.
        /// </summary>
        public GetContactTopicsResponseSuccessDataItem()
        {
        }

    }
}
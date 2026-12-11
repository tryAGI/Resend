
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateContactTopicsOption
    {
        /// <summary>
        /// The ID of the topic.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The subscription status (opt_in or opt_out).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subscription")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.UpdateContactTopicsOptionSubscriptionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Resend.UpdateContactTopicsOptionSubscription Subscription { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateContactTopicsOption" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the topic.
        /// </param>
        /// <param name="subscription">
        /// The subscription status (opt_in or opt_out).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateContactTopicsOption(
            string id,
            global::Resend.UpdateContactTopicsOptionSubscription subscription)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Subscription = subscription;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateContactTopicsOption" /> class.
        /// </summary>
        public UpdateContactTopicsOption()
        {
        }

    }
}

#nullable enable

namespace Resend
{
    /// <summary>
    /// Configuration for a `send_email` step.
    /// </summary>
    public sealed partial class AutomationSendEmailStepConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Resend.AutomationSendEmailStepConfigTemplate Template { get; set; }

        /// <summary>
        /// The email subject.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        public string? Subject { get; set; }

        /// <summary>
        /// The sender email address.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        public string? From { get; set; }

        /// <summary>
        /// The reply-to email address.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reply_to")]
        public string? ReplyTo { get; set; }

        /// <summary>
        /// The ID of the topic the email belongs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("topic_id")]
        public string? TopicId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationSendEmailStepConfig" /> class.
        /// </summary>
        /// <param name="template"></param>
        /// <param name="subject">
        /// The email subject.
        /// </param>
        /// <param name="from">
        /// The sender email address.
        /// </param>
        /// <param name="replyTo">
        /// The reply-to email address.
        /// </param>
        /// <param name="topicId">
        /// The ID of the topic the email belongs to.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutomationSendEmailStepConfig(
            global::Resend.AutomationSendEmailStepConfigTemplate template,
            string? subject,
            string? from,
            string? replyTo,
            string? topicId)
        {
            this.Template = template ?? throw new global::System.ArgumentNullException(nameof(template));
            this.Subject = subject;
            this.From = from;
            this.ReplyTo = replyTo;
            this.TopicId = topicId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationSendEmailStepConfig" /> class.
        /// </summary>
        public AutomationSendEmailStepConfig()
        {
        }

    }
}
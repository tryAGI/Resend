
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListEmailsItem
    {
        /// <summary>
        /// The ID of the email.<br/>
        /// Example: 4ef9a417-02e9-4d39-ad75-9611e0fcc33c
        /// </summary>
        /// <example>4ef9a417-02e9-4d39-ad75-9611e0fcc33c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The Message-ID header value of the email.<br/>
        /// Example: &lt;202301010000.4ef9a417@email.example.com&gt;
        /// </summary>
        /// <example>&lt;202301010000.4ef9a417@email.example.com&gt;</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message_id")]
        public string? MessageId { get; set; }

        /// <summary>
        /// Example: [delivered@resend.dev]
        /// </summary>
        /// <example>[delivered@resend.dev]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("to")]
        public global::System.Collections.Generic.IList<string>? To { get; set; }

        /// <summary>
        /// The email address of the sender.<br/>
        /// Example: Acme &lt;onboarding@resend.dev&gt;
        /// </summary>
        /// <example>Acme &lt;onboarding@resend.dev&gt;</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        public string? From { get; set; }

        /// <summary>
        /// The date and time the email was created.<br/>
        /// Example: 2023-04-03 22:13:42.674981+00
        /// </summary>
        /// <example>2023-04-03 22:13:42.674981+00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// The subject line of the email.<br/>
        /// Example: Hello World
        /// </summary>
        /// <example>Hello World</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        public string? Subject { get; set; }

        /// <summary>
        /// The email addresses of the blind carbon copy recipients.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bcc")]
        public global::System.Collections.Generic.IList<string>? Bcc { get; set; }

        /// <summary>
        /// The email addresses of the carbon copy recipients.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cc")]
        public global::System.Collections.Generic.IList<string>? Cc { get; set; }

        /// <summary>
        /// The email addresses to which replies should be sent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reply_to")]
        public global::System.Collections.Generic.IList<string>? ReplyTo { get; set; }

        /// <summary>
        /// The status of the email.<br/>
        /// Example: delivered
        /// </summary>
        /// <example>delivered</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_event")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.ListEmailsItemLastEventJsonConverter))]
        public global::Resend.ListEmailsItemLastEvent? LastEvent { get; set; }

        /// <summary>
        /// The date and time the email is scheduled to be sent, or null when it was not scheduled.<br/>
        /// Example: 2023-04-03 22:13:42.674981+00
        /// </summary>
        /// <example>2023-04-03 22:13:42.674981+00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scheduled_at")]
        public string? ScheduledAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEmailsItem" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the email.<br/>
        /// Example: 4ef9a417-02e9-4d39-ad75-9611e0fcc33c
        /// </param>
        /// <param name="messageId">
        /// The Message-ID header value of the email.<br/>
        /// Example: &lt;202301010000.4ef9a417@email.example.com&gt;
        /// </param>
        /// <param name="to">
        /// Example: [delivered@resend.dev]
        /// </param>
        /// <param name="from">
        /// The email address of the sender.<br/>
        /// Example: Acme &lt;onboarding@resend.dev&gt;
        /// </param>
        /// <param name="createdAt">
        /// The date and time the email was created.<br/>
        /// Example: 2023-04-03 22:13:42.674981+00
        /// </param>
        /// <param name="subject">
        /// The subject line of the email.<br/>
        /// Example: Hello World
        /// </param>
        /// <param name="bcc">
        /// The email addresses of the blind carbon copy recipients.
        /// </param>
        /// <param name="cc">
        /// The email addresses of the carbon copy recipients.
        /// </param>
        /// <param name="replyTo">
        /// The email addresses to which replies should be sent.
        /// </param>
        /// <param name="lastEvent">
        /// The status of the email.<br/>
        /// Example: delivered
        /// </param>
        /// <param name="scheduledAt">
        /// The date and time the email is scheduled to be sent, or null when it was not scheduled.<br/>
        /// Example: 2023-04-03 22:13:42.674981+00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListEmailsItem(
            string? id,
            string? messageId,
            global::System.Collections.Generic.IList<string>? to,
            string? from,
            string? createdAt,
            string? subject,
            global::System.Collections.Generic.IList<string>? bcc,
            global::System.Collections.Generic.IList<string>? cc,
            global::System.Collections.Generic.IList<string>? replyTo,
            global::Resend.ListEmailsItemLastEvent? lastEvent,
            string? scheduledAt)
        {
            this.Id = id;
            this.MessageId = messageId;
            this.To = to;
            this.From = from;
            this.CreatedAt = createdAt;
            this.Subject = subject;
            this.Bcc = bcc;
            this.Cc = cc;
            this.ReplyTo = replyTo;
            this.LastEvent = lastEvent;
            this.ScheduledAt = scheduledAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEmailsItem" /> class.
        /// </summary>
        public ListEmailsItem()
        {
        }

    }
}
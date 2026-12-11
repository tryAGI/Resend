
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetReceivedEmailResponse
    {
        /// <summary>
        /// The type of object.<br/>
        /// Example: email
        /// </summary>
        /// <example>email</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string? Object { get; set; }

        /// <summary>
        /// The ID of the received email.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </summary>
        /// <example>550e8400-e29b-41d4-a716-446655440000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        /// The recipient email addresses.<br/>
        /// Example: [delivered@resend.dev]
        /// </summary>
        /// <example>[delivered@resend.dev]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("to")]
        public global::System.Collections.Generic.IList<string>? To { get; set; }

        /// <summary>
        /// The sender email address.<br/>
        /// Example: sender@example.com
        /// </summary>
        /// <example>sender@example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        public string? From { get; set; }

        /// <summary>
        /// The email subject.<br/>
        /// Example: Hello World
        /// </summary>
        /// <example>Hello World</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        public string? Subject { get; set; }

        /// <summary>
        /// The unique message ID from the email headers.<br/>
        /// Example: &lt;message-id@email.example.com&gt;
        /// </summary>
        /// <example>&lt;message-id@email.example.com&gt;</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message_id")]
        public string? MessageId { get; set; }

        /// <summary>
        /// The BCC recipients.<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("bcc")]
        public global::System.Collections.Generic.IList<string>? Bcc { get; set; }

        /// <summary>
        /// The CC recipients.<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cc")]
        public global::System.Collections.Generic.IList<string>? Cc { get; set; }

        /// <summary>
        /// The reply-to addresses.<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reply_to")]
        public global::System.Collections.Generic.IList<string>? ReplyTo { get; set; }

        /// <summary>
        /// The recipient addresses the email was forwarded for, taken from the `for` clause of the message's `Received` headers.<br/>
        /// Example: [forwarded@example.com]
        /// </summary>
        /// <example>[forwarded@example.com]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("received_for")]
        public global::System.Collections.Generic.IList<string>? ReceivedFor { get; set; }

        /// <summary>
        /// The SPF, DKIM and DMARC verdicts for the email, or null for emails received before verdicts were recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authentication")]
        public global::Resend.GetReceivedEmailResponseAuthentication? Authentication { get; set; }

        /// <summary>
        /// A signed link to download the raw message, or null when the raw message is not available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raw")]
        public global::Resend.GetReceivedEmailResponseRaw? Raw { get; set; }

        /// <summary>
        /// The HTML content of the email.<br/>
        /// Example: &lt;p&gt;Email content&lt;/p&gt;
        /// </summary>
        /// <example>&lt;p&gt;Email content&lt;/p&gt;</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("html")]
        public string? Html { get; set; }

        /// <summary>
        /// How inline images appear in `html`, as base64 `data:` URIs or as `cid:` references.<br/>
        /// Example: data_uri
        /// </summary>
        /// <example>data_uri</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("html_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.GetReceivedEmailResponseHtmlFormatJsonConverter))]
        public global::Resend.GetReceivedEmailResponseHtmlFormat? HtmlFormat { get; set; }

        /// <summary>
        /// The plain text content of the email.<br/>
        /// Example: Email content
        /// </summary>
        /// <example>Email content</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// The email headers, keyed by lowercase header name.<br/>
        /// Example: {"x-custom-header":"value"}
        /// </summary>
        /// <example>{"x-custom-header":"value"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        /// Timestamp when the email was received.<br/>
        /// Example: 2023-10-06T23:47:56.678Z
        /// </summary>
        /// <example>2023-10-06T23:47:56.678Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Array of attachments.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attachments")]
        public global::System.Collections.Generic.IList<global::Resend.GetReceivedEmailResponseAttachment>? Attachments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetReceivedEmailResponse" /> class.
        /// </summary>
        /// <param name="object">
        /// The type of object.<br/>
        /// Example: email
        /// </param>
        /// <param name="id">
        /// The ID of the received email.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="to">
        /// The recipient email addresses.<br/>
        /// Example: [delivered@resend.dev]
        /// </param>
        /// <param name="from">
        /// The sender email address.<br/>
        /// Example: sender@example.com
        /// </param>
        /// <param name="subject">
        /// The email subject.<br/>
        /// Example: Hello World
        /// </param>
        /// <param name="messageId">
        /// The unique message ID from the email headers.<br/>
        /// Example: &lt;message-id@email.example.com&gt;
        /// </param>
        /// <param name="bcc">
        /// The BCC recipients.<br/>
        /// Example: []
        /// </param>
        /// <param name="cc">
        /// The CC recipients.<br/>
        /// Example: []
        /// </param>
        /// <param name="replyTo">
        /// The reply-to addresses.<br/>
        /// Example: []
        /// </param>
        /// <param name="receivedFor">
        /// The recipient addresses the email was forwarded for, taken from the `for` clause of the message's `Received` headers.<br/>
        /// Example: [forwarded@example.com]
        /// </param>
        /// <param name="authentication">
        /// The SPF, DKIM and DMARC verdicts for the email, or null for emails received before verdicts were recorded.
        /// </param>
        /// <param name="raw">
        /// A signed link to download the raw message, or null when the raw message is not available.
        /// </param>
        /// <param name="html">
        /// The HTML content of the email.<br/>
        /// Example: &lt;p&gt;Email content&lt;/p&gt;
        /// </param>
        /// <param name="htmlFormat">
        /// How inline images appear in `html`, as base64 `data:` URIs or as `cid:` references.<br/>
        /// Example: data_uri
        /// </param>
        /// <param name="text">
        /// The plain text content of the email.<br/>
        /// Example: Email content
        /// </param>
        /// <param name="headers">
        /// The email headers, keyed by lowercase header name.<br/>
        /// Example: {"x-custom-header":"value"}
        /// </param>
        /// <param name="createdAt">
        /// Timestamp when the email was received.<br/>
        /// Example: 2023-10-06T23:47:56.678Z
        /// </param>
        /// <param name="attachments">
        /// Array of attachments.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetReceivedEmailResponse(
            string? @object,
            global::System.Guid? id,
            global::System.Collections.Generic.IList<string>? to,
            string? from,
            string? subject,
            string? messageId,
            global::System.Collections.Generic.IList<string>? bcc,
            global::System.Collections.Generic.IList<string>? cc,
            global::System.Collections.Generic.IList<string>? replyTo,
            global::System.Collections.Generic.IList<string>? receivedFor,
            global::Resend.GetReceivedEmailResponseAuthentication? authentication,
            global::Resend.GetReceivedEmailResponseRaw? raw,
            string? html,
            global::Resend.GetReceivedEmailResponseHtmlFormat? htmlFormat,
            string? text,
            global::System.Collections.Generic.Dictionary<string, string>? headers,
            global::System.DateTime? createdAt,
            global::System.Collections.Generic.IList<global::Resend.GetReceivedEmailResponseAttachment>? attachments)
        {
            this.Object = @object;
            this.Id = id;
            this.To = to;
            this.From = from;
            this.Subject = subject;
            this.MessageId = messageId;
            this.Bcc = bcc;
            this.Cc = cc;
            this.ReplyTo = replyTo;
            this.ReceivedFor = receivedFor;
            this.Authentication = authentication;
            this.Raw = raw;
            this.Html = html;
            this.HtmlFormat = htmlFormat;
            this.Text = text;
            this.Headers = headers;
            this.CreatedAt = createdAt;
            this.Attachments = attachments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetReceivedEmailResponse" /> class.
        /// </summary>
        public GetReceivedEmailResponse()
        {
        }

    }
}
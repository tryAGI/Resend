
#nullable enable

namespace Resend
{
    /// <summary>
    /// Returned when the team ran the security checks too often.
    /// </summary>
    public sealed partial class RecheckRateLimitError
    {
        /// <summary>
        /// The HTTP status code.<br/>
        /// Example: 429
        /// </summary>
        /// <example>429</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("statusCode")]
        public int? StatusCode { get; set; }

        /// <summary>
        /// The error name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.RecheckRateLimitErrorNameJsonConverter))]
        public global::Resend.RecheckRateLimitErrorName? Name { get; set; }

        /// <summary>
        /// A human-readable explanation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RecheckRateLimitError" /> class.
        /// </summary>
        /// <param name="statusCode">
        /// The HTTP status code.<br/>
        /// Example: 429
        /// </param>
        /// <param name="name">
        /// The error name.
        /// </param>
        /// <param name="message">
        /// A human-readable explanation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RecheckRateLimitError(
            int? statusCode,
            global::Resend.RecheckRateLimitErrorName? name,
            string? message)
        {
            this.StatusCode = statusCode;
            this.Name = name;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecheckRateLimitError" /> class.
        /// </summary>
        public RecheckRateLimitError()
        {
        }

    }
}

#nullable enable

namespace Resend
{
    /// <summary>
    /// Returned when the plan is over its automation run limit.
    /// </summary>
    public sealed partial class RunQuotaExceededError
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.RunQuotaExceededErrorNameJsonConverter))]
        public global::Resend.RunQuotaExceededErrorName? Name { get; set; }

        /// <summary>
        /// Explains which limit was reached.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RunQuotaExceededError" /> class.
        /// </summary>
        /// <param name="statusCode">
        /// The HTTP status code.<br/>
        /// Example: 429
        /// </param>
        /// <param name="name">
        /// The error name.
        /// </param>
        /// <param name="message">
        /// Explains which limit was reached.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RunQuotaExceededError(
            int? statusCode,
            global::Resend.RunQuotaExceededErrorName? name,
            string? message)
        {
            this.StatusCode = statusCode;
            this.Name = name;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RunQuotaExceededError" /> class.
        /// </summary>
        public RunQuotaExceededError()
        {
        }

    }
}
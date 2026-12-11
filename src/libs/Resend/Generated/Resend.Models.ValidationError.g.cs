
#nullable enable

namespace Resend
{
    /// <summary>
    /// Returned when the request is well formed but can't be processed as sent.
    /// </summary>
    public sealed partial class ValidationError
    {
        /// <summary>
        /// The HTTP status code.<br/>
        /// Example: 422
        /// </summary>
        /// <example>422</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("statusCode")]
        public int? StatusCode { get; set; }

        /// <summary>
        /// The error name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.ValidationErrorNameJsonConverter))]
        public global::Resend.ValidationErrorName? Name { get; set; }

        /// <summary>
        /// Explains what is wrong with the request.<br/>
        /// Example: Step "send_welcome": The template variable "MANAGE_EMAIL_URL" has no fallback value and is not set in the step.
        /// </summary>
        /// <example>Step "send_welcome": The template variable "MANAGE_EMAIL_URL" has no fallback value and is not set in the step.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationError" /> class.
        /// </summary>
        /// <param name="statusCode">
        /// The HTTP status code.<br/>
        /// Example: 422
        /// </param>
        /// <param name="name">
        /// The error name.
        /// </param>
        /// <param name="message">
        /// Explains what is wrong with the request.<br/>
        /// Example: Step "send_welcome": The template variable "MANAGE_EMAIL_URL" has no fallback value and is not set in the step.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ValidationError(
            int? statusCode,
            global::Resend.ValidationErrorName? name,
            string? message)
        {
            this.StatusCode = statusCode;
            this.Name = name;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationError" /> class.
        /// </summary>
        public ValidationError()
        {
        }

    }
}

#nullable enable

namespace Resend
{
    /// <summary>
    /// Returned when a resource changed while the request was being processed.
    /// </summary>
    public sealed partial class ResourceLockedError
    {
        /// <summary>
        /// The HTTP status code.<br/>
        /// Example: 409
        /// </summary>
        /// <example>409</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("statusCode")]
        public int? StatusCode { get; set; }

        /// <summary>
        /// The error name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.ResourceLockedErrorNameJsonConverter))]
        public global::Resend.ResourceLockedErrorName? Name { get; set; }

        /// <summary>
        /// Explains what changed and what to do next.<br/>
        /// Example: The automation changed while it was being enabled. Try again.
        /// </summary>
        /// <example>The automation changed while it was being enabled. Try again.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceLockedError" /> class.
        /// </summary>
        /// <param name="statusCode">
        /// The HTTP status code.<br/>
        /// Example: 409
        /// </param>
        /// <param name="name">
        /// The error name.
        /// </param>
        /// <param name="message">
        /// Explains what changed and what to do next.<br/>
        /// Example: The automation changed while it was being enabled. Try again.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResourceLockedError(
            int? statusCode,
            global::Resend.ResourceLockedErrorName? name,
            string? message)
        {
            this.StatusCode = statusCode;
            this.Name = name;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceLockedError" /> class.
        /// </summary>
        public ResourceLockedError()
        {
        }

    }
}
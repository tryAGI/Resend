
#nullable enable

namespace Resend
{
    /// <summary>
    /// Returned when a resource can't be changed or deleted because other resources still use it.
    /// </summary>
    public sealed partial class ResourceInUseError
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.ResourceInUseErrorNameJsonConverter))]
        public global::Resend.ResourceInUseErrorName? Name { get; set; }

        /// <summary>
        /// Explains why the request was rejected and what to do about the resources that still use this one. The message may shorten long lists. The full list is in `used_by`.<br/>
        /// Example: This template can't be deleted because published automations still send it. Enabled: 5262504e-8ed7-4fac-bd16-0d4be94bc9f2. Remove the template from its send steps or stop it.
        /// </summary>
        /// <example>This template can't be deleted because published automations still send it. Enabled: 5262504e-8ed7-4fac-bd16-0d4be94bc9f2. Remove the template from its send steps or stop it.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Every resource that still uses this one and blocks the request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("used_by")]
        public global::System.Collections.Generic.IList<global::Resend.ResourceInUseErrorUsedByItem>? UsedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceInUseError" /> class.
        /// </summary>
        /// <param name="statusCode">
        /// The HTTP status code.<br/>
        /// Example: 409
        /// </param>
        /// <param name="name">
        /// The error name.
        /// </param>
        /// <param name="message">
        /// Explains why the request was rejected and what to do about the resources that still use this one. The message may shorten long lists. The full list is in `used_by`.<br/>
        /// Example: This template can't be deleted because published automations still send it. Enabled: 5262504e-8ed7-4fac-bd16-0d4be94bc9f2. Remove the template from its send steps or stop it.
        /// </param>
        /// <param name="usedBy">
        /// Every resource that still uses this one and blocks the request.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResourceInUseError(
            int? statusCode,
            global::Resend.ResourceInUseErrorName? name,
            string? message,
            global::System.Collections.Generic.IList<global::Resend.ResourceInUseErrorUsedByItem>? usedBy)
        {
            this.StatusCode = statusCode;
            this.Name = name;
            this.Message = message;
            this.UsedBy = usedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceInUseError" /> class.
        /// </summary>
        public ResourceInUseError()
        {
        }

    }
}
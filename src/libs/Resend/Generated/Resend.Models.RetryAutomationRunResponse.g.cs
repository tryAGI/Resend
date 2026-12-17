
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RetryAutomationRunResponse
    {
        /// <summary>
        /// Type of the response object.<br/>
        /// Example: automation_run
        /// </summary>
        /// <example>automation_run</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string? Object { get; set; }

        /// <summary>
        /// The ID of the retried run. A failed run is retried as a new run with a new ID. A run stopped by the automation run limit resumes and keeps its ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RetryAutomationRunResponse" /> class.
        /// </summary>
        /// <param name="object">
        /// Type of the response object.<br/>
        /// Example: automation_run
        /// </param>
        /// <param name="id">
        /// The ID of the retried run. A failed run is retried as a new run with a new ID. A run stopped by the automation run limit resumes and keeps its ID.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RetryAutomationRunResponse(
            string? @object,
            string? id)
        {
            this.Object = @object;
            this.Id = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetryAutomationRunResponse" /> class.
        /// </summary>
        public RetryAutomationRunResponse()
        {
        }

    }
}
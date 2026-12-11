
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutomationSendEmailStepConfigTemplate
    {
        /// <summary>
        /// The ID of the template to send.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Values for the template variables. Each key is the name of a template variable. Each value is either `{ "var": "&lt;path&gt;" }` to read data when the step runs, or a fixed value. A `var` path must start with `event.`, `contact.` or `wait_events.`; other paths are rejected with a 422.<br/>
        /// Example: {"firstName":{"var":"event.firstName"},"plan":"pro"}
        /// </summary>
        /// <example>{"firstName":{"var":"event.firstName"},"plan":"pro"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("variables")]
        public global::System.Collections.Generic.Dictionary<string, global::Resend.TemplateVariableValue>? Variables { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationSendEmailStepConfigTemplate" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the template to send.
        /// </param>
        /// <param name="variables">
        /// Values for the template variables. Each key is the name of a template variable. Each value is either `{ "var": "&lt;path&gt;" }` to read data when the step runs, or a fixed value. A `var` path must start with `event.`, `contact.` or `wait_events.`; other paths are rejected with a 422.<br/>
        /// Example: {"firstName":{"var":"event.firstName"},"plan":"pro"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutomationSendEmailStepConfigTemplate(
            string id,
            global::System.Collections.Generic.Dictionary<string, global::Resend.TemplateVariableValue>? variables)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Variables = variables;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationSendEmailStepConfigTemplate" /> class.
        /// </summary>
        public AutomationSendEmailStepConfigTemplate()
        {
        }

    }
}
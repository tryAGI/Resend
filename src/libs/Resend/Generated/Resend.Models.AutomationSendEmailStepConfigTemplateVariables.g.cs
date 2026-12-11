
#nullable enable

namespace Resend
{
    /// <summary>
    /// Values for the template variables. Each key is the name of a template variable. Each value is either `{ "var": "&lt;path&gt;" }` to read data when the step runs, or a fixed value. A `var` path must start with `event.`, `contact.` or `wait_events.`; other paths are rejected with a 422.<br/>
    /// Example: {"firstName":{"var":"event.firstName"},"plan":"pro"}
    /// </summary>
    public sealed partial class AutomationSendEmailStepConfigTemplateVariables
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}
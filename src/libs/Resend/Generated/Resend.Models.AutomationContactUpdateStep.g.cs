
#nullable enable

namespace Resend
{
    /// <summary>
    /// A step that updates the contact the automation is running for.
    /// </summary>
    public sealed partial class AutomationContactUpdateStep
    {
        /// <summary>
        /// A unique key for this step within the automation graph.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// The type of automation step.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.AutomationContactUpdateStepTypeJsonConverter))]
        public global::Resend.AutomationContactUpdateStepType Type { get; set; }

        /// <summary>
        /// Configuration for a `contact_update` step. Each field takes a fixed value or a `VariableRef` (`{ "var": "&lt;path&gt;" }` with a path that starts with `event.`, `contact.` or `wait_events.`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Resend.AutomationContactUpdateStepConfig Config { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationContactUpdateStep" /> class.
        /// </summary>
        /// <param name="key">
        /// A unique key for this step within the automation graph.
        /// </param>
        /// <param name="config">
        /// Configuration for a `contact_update` step. Each field takes a fixed value or a `VariableRef` (`{ "var": "&lt;path&gt;" }` with a path that starts with `event.`, `contact.` or `wait_events.`).
        /// </param>
        /// <param name="type">
        /// The type of automation step.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutomationContactUpdateStep(
            string key,
            global::Resend.AutomationContactUpdateStepConfig config,
            global::Resend.AutomationContactUpdateStepType type)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Type = type;
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationContactUpdateStep" /> class.
        /// </summary>
        public AutomationContactUpdateStep()
        {
        }

    }
}
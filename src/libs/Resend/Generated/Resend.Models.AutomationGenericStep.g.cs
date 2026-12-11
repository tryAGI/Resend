
#nullable enable

namespace Resend
{
    /// <summary>
    /// A `trigger`, `delay`, `wait_for_event`, `condition`, `contact_delete` or `add_to_segment` step.
    /// </summary>
    public sealed partial class AutomationGenericStep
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.AutomationGenericStepTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Resend.AutomationGenericStepType Type { get; set; }

        /// <summary>
        /// Configuration for the step. Shape depends on `type`: - **trigger**: `{ event_name: string }` - **delay**: `{ duration: string }` — a human-readable duration (e.g. `"30 minutes"`) - **wait_for_event**: `{ event_name: string, timeout?: string, filter_rule?: object }` — `timeout` is a human-readable duration (e.g. `"1 hour"`) - **condition**: A rule tree with `type` (`rule`, `and`, `or`), `field`, `operator`, and `value` - **contact_delete**: `{}` - **add_to_segment**: `{ segment_id: string }`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Config { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationGenericStep" /> class.
        /// </summary>
        /// <param name="key">
        /// A unique key for this step within the automation graph.
        /// </param>
        /// <param name="type">
        /// The type of automation step.
        /// </param>
        /// <param name="config">
        /// Configuration for the step. Shape depends on `type`: - **trigger**: `{ event_name: string }` - **delay**: `{ duration: string }` — a human-readable duration (e.g. `"30 minutes"`) - **wait_for_event**: `{ event_name: string, timeout?: string, filter_rule?: object }` — `timeout` is a human-readable duration (e.g. `"1 hour"`) - **condition**: A rule tree with `type` (`rule`, `and`, `or`), `field`, `operator`, and `value` - **contact_delete**: `{}` - **add_to_segment**: `{ segment_id: string }`
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutomationGenericStep(
            string key,
            global::Resend.AutomationGenericStepType type,
            object config)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Type = type;
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationGenericStep" /> class.
        /// </summary>
        public AutomationGenericStep()
        {
        }

    }
}
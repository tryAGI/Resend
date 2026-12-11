
#nullable enable

namespace Resend
{
    /// <summary>
    /// A step that sends an email from a template.
    /// </summary>
    public sealed partial class AutomationSendEmailStep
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.AutomationSendEmailStepTypeJsonConverter))]
        public global::Resend.AutomationSendEmailStepType Type { get; set; }

        /// <summary>
        /// Configuration for a `send_email` step.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Resend.AutomationSendEmailStepConfig Config { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationSendEmailStep" /> class.
        /// </summary>
        /// <param name="key">
        /// A unique key for this step within the automation graph.
        /// </param>
        /// <param name="config">
        /// Configuration for a `send_email` step.
        /// </param>
        /// <param name="type">
        /// The type of automation step.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutomationSendEmailStep(
            string key,
            global::Resend.AutomationSendEmailStepConfig config,
            global::Resend.AutomationSendEmailStepType type)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Type = type;
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationSendEmailStep" /> class.
        /// </summary>
        public AutomationSendEmailStep()
        {
        }

    }
}
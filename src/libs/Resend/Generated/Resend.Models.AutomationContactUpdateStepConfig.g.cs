
#nullable enable

namespace Resend
{
    /// <summary>
    /// Configuration for a `contact_update` step. Each field takes a fixed value or a `VariableRef` (`{ "var": "&lt;path&gt;" }` with a path that starts with `event.`, `contact.` or `wait_events.`).
    /// </summary>
    public sealed partial class AutomationContactUpdateStepConfig
    {
        /// <summary>
        /// The contact's first name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_name")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.OneOfJsonConverter<string, global::Resend.VariableRef>))]
        public global::Resend.OneOf<string, global::Resend.VariableRef>? FirstName { get; set; }

        /// <summary>
        /// The contact's last name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_name")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.OneOfJsonConverter<string, global::Resend.VariableRef>))]
        public global::Resend.OneOf<string, global::Resend.VariableRef>? LastName { get; set; }

        /// <summary>
        /// Whether the contact is unsubscribed from all broadcasts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unsubscribed")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.OneOfJsonConverter<bool?, global::Resend.VariableRef>))]
        public global::Resend.OneOf<bool?, global::Resend.VariableRef>? Unsubscribed { get; set; }

        /// <summary>
        /// Contact property values, keyed by property key.<br/>
        /// Example: {"plan":{"var":"event.plan"}}
        /// </summary>
        /// <example>{"plan":{"var":"event.plan"}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("properties")]
        public object? Properties { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationContactUpdateStepConfig" /> class.
        /// </summary>
        /// <param name="firstName">
        /// The contact's first name.
        /// </param>
        /// <param name="lastName">
        /// The contact's last name.
        /// </param>
        /// <param name="unsubscribed">
        /// Whether the contact is unsubscribed from all broadcasts.
        /// </param>
        /// <param name="properties">
        /// Contact property values, keyed by property key.<br/>
        /// Example: {"plan":{"var":"event.plan"}}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutomationContactUpdateStepConfig(
            global::Resend.OneOf<string, global::Resend.VariableRef>? firstName,
            global::Resend.OneOf<string, global::Resend.VariableRef>? lastName,
            global::Resend.OneOf<bool?, global::Resend.VariableRef>? unsubscribed,
            object? properties)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Unsubscribed = unsubscribed;
            this.Properties = properties;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationContactUpdateStepConfig" /> class.
        /// </summary>
        public AutomationContactUpdateStepConfig()
        {
        }

    }
}
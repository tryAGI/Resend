
#nullable enable

namespace Resend
{
    /// <summary>
    /// A path to data that the automation reads when the step runs. Use it in place of a fixed value. `event.&lt;field&gt;` reads a field of the event that triggered the automation: an event sent with `payload: { "firstName": "Ana" }` is read as `event.firstName`, not `event.payload.firstName` or `payload.firstName`. `contact.&lt;field&gt;` reads a field of the contact, for example `contact.first_name`. `wait_events.&lt;event name&gt;.&lt;field&gt;` reads a field of an event received by a `wait_for_event` step, for example `wait_events.order.paid.amount` for the event `order.paid`. A path that does not start with `event.`, `contact.` or `wait_events.` (for example `firstName` or `payload.firstName`) is rejected with a 422. No other keys are allowed next to `var`; `{ "var": "event.firstName", "fallback": "there" }` is also rejected with a 422.<br/>
    /// Example: {"var":"event.firstName"}
    /// </summary>
    public sealed partial class VariableRef
    {
        /// <summary>
        /// The path to the data, starting with `event.`, `contact.` or `wait_events.`.<br/>
        /// Example: event.firstName
        /// </summary>
        /// <example>event.firstName</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("var")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Var { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VariableRef" /> class.
        /// </summary>
        /// <param name="var">
        /// The path to the data, starting with `event.`, `contact.` or `wait_events.`.<br/>
        /// Example: event.firstName
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VariableRef(
            string var)
        {
            this.Var = var ?? throw new global::System.ArgumentNullException(nameof(var));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VariableRef" /> class.
        /// </summary>
        public VariableRef()
        {
        }

    }
}

#nullable enable

namespace Resend
{
    /// <summary>
    /// Configuration for the step. Shape depends on `type`. For `delay` steps, config contains `{ duration: string }` with a human-readable duration (e.g. `"30 minutes"`). For `wait_for_event` steps, config contains `{ event_name: string, timeout?: string, filter_rule?: object }` where `timeout` is a human-readable duration. For `skip_repeats` steps, config contains `{ skip: "always" }` or `{ skip: "for", duration: string }` where `duration` is a human-readable duration (e.g. `"7 days"`). For `topic_update` steps, config contains `{ topic_id: string, subscription: "opt_in" | "opt_out" }`, which opts the run's contact in or out of one topic. Opting in does not clear a global unsubscribe, and opting out of every topic does not set one. The subscription is saved before the next step, so a later `send_email` step on that topic uses it. A missing or deleted topic is rejected with a 422 when the automation is saved.
    /// </summary>
    public sealed partial class AutomationStepResponseConfig
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}
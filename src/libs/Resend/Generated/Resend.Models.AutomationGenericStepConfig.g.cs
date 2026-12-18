
#nullable enable

namespace Resend
{
    /// <summary>
    /// Configuration for the step. Shape depends on `type`: - **trigger**: `{ event_name: string }` - **delay**: `{ duration: string }` — a human-readable duration (e.g. `"30 minutes"`) - **wait_for_event**: `{ event_name: string, timeout?: string, filter_rule?: object }` — `timeout` is a human-readable duration (e.g. `"1 hour"`) - **condition**: A rule tree with `type` (`rule`, `and`, `or`), `field`, `operator`, and `value` - **contact_delete**: `{}` - **add_to_segment**: `{ segment_id: string }` - **skip_repeats**: `{ skip: "always" }` or `{ skip: "for", duration: string }` — lets each contact through the step only once. With `always`, the block lasts until the contact stops reaching the step for 180 days (each blocked arrival renews it). With `for`, the contact is let through once per `duration`, a human-readable duration (e.g. `"7 days"`) between 1 hour and 90 days. No other fields are accepted. Teams without access to this step type get a 422 `validation_error`. - **topic_update**: `{ topic_id: string, subscription: "opt_in" | "opt_out" }` opts the run's contact in or out of one topic. Opting in does not clear a global unsubscribe, and opting out of every topic does not set one. The subscription is saved before the next step, so a later `send_email` step on that topic uses it. A missing or deleted topic is rejected with a 422 when the automation is saved.
    /// </summary>
    public sealed partial class AutomationGenericStepConfig
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}
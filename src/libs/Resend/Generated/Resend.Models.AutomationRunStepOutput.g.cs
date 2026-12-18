
#nullable enable

namespace Resend
{
    /// <summary>
    /// The output produced by the step, if any. When a `skip_repeats` step stops a run, the step's status is `skipped` and its output is `{ skipped: true, reason: "skip_repeats", blocking_run_id: string, contact_id?: string }`, where `blocking_run_id` is the ID of the earlier run that let the contact through. A completed `topic_update` step has `{ contact_id: string, topic_id: string, subscription: "opt_in" | "opt_out", changed: boolean }`. `changed` is false when the contact's subscription already matched. A `topic_update` step does not skip the run, except for the existing `contact_deleted` reason.
    /// </summary>
    public sealed partial class AutomationRunStepOutput
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}
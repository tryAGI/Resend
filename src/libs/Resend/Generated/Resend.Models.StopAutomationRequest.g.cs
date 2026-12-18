
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class StopAutomationRequest
    {
        /// <summary>
        /// How to handle runs in progress.<br/>
        /// - `false`: the automation becomes `disabled`. Runs in progress and runs waiting on the plan's automation run limit are cancelled.<br/>
        /// - `true`: no new runs start and runs in progress finish. The automation becomes `draining`, then `disabled` when its last run ends. If no run is in progress, it becomes `disabled` right away.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("drain")]
        public bool? Drain { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StopAutomationRequest" /> class.
        /// </summary>
        /// <param name="drain">
        /// How to handle runs in progress.<br/>
        /// - `false`: the automation becomes `disabled`. Runs in progress and runs waiting on the plan's automation run limit are cancelled.<br/>
        /// - `true`: no new runs start and runs in progress finish. The automation becomes `draining`, then `disabled` when its last run ends. If no run is in progress, it becomes `disabled` right away.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StopAutomationRequest(
            bool? drain)
        {
            this.Drain = drain;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StopAutomationRequest" /> class.
        /// </summary>
        public StopAutomationRequest()
        {
        }

    }
}
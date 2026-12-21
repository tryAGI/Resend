#nullable enable

namespace Resend
{
    public partial interface IAutomationsClient
    {
        /// <summary>
        /// Update an automation
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.PatchAutomationResponse> AutomationsUpdateAsync(
            global::System.Guid automationId,

            global::Resend.PatchAutomationRequest request,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an automation
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.PatchAutomationResponse>> AutomationsUpdateAsResponseAsync(
            global::System.Guid automationId,

            global::Resend.PatchAutomationRequest request,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an automation
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="name">
        /// The name of the automation.
        /// </param>
        /// <param name="status">
        /// The status of the automation. Setting `enabled` on a `disabled` or `draining` automation checks and publishes its latest workflow, including any unpublished draft, then turns it on. Setting `enabled` on an automation that is already `enabled` with a published workflow changes nothing, and an unpublished draft stays unpublished.
        /// </param>
        /// <param name="steps">
        /// The steps that compose the automation workflow. Must be provided together with `connections`.
        /// </param>
        /// <param name="connections">
        /// The connections between steps in the automation graph. Must be provided together with `steps`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.PatchAutomationResponse> AutomationsUpdateAsync(
            global::System.Guid automationId,
            string? name = default,
            global::Resend.PatchAutomationRequestStatus? status = default,
            global::System.Collections.Generic.IList<global::Resend.AutomationStep>? steps = default,
            global::System.Collections.Generic.IList<global::Resend.AutomationConnection>? connections = default,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
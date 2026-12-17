#nullable enable

namespace Resend
{
    public partial interface IAutomationsClient
    {
        /// <summary>
        /// Retry an automation run<br/>
        /// Retries a run that stopped at the plan's automation run limit, or a run that failed with an internal error in the last 30 days. A run that failed because of its setup, such as an unverified domain or a missing template, would fail the same way again, so fix the automation instead. The automation must be enabled.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="runId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.RetryAutomationRunResponse> AutomationsRetryRunAsync(
            global::System.Guid automationId,
            global::System.Guid runId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retry an automation run<br/>
        /// Retries a run that stopped at the plan's automation run limit, or a run that failed with an internal error in the last 30 days. A run that failed because of its setup, such as an unverified domain or a missing template, would fail the same way again, so fix the automation instead. The automation must be enabled.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="runId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.RetryAutomationRunResponse>> AutomationsRetryRunAsResponseAsync(
            global::System.Guid automationId,
            global::System.Guid runId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
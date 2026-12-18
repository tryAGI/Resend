#nullable enable

namespace Resend
{
    public partial interface IAutomationsClient
    {
        /// <summary>
        /// Stop an automation<br/>
        /// Stops an automation so no new runs start. By default, runs in progress and runs waiting on the plan's automation run limit are cancelled. Set `drain` to `true` to let runs in progress finish instead.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.StopAutomationResponse> AutomationsStopAsync(
            global::System.Guid automationId,

            global::Resend.StopAutomationRequest request,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stop an automation<br/>
        /// Stops an automation so no new runs start. By default, runs in progress and runs waiting on the plan's automation run limit are cancelled. Set `drain` to `true` to let runs in progress finish instead.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.StopAutomationResponse>> AutomationsStopAsResponseAsync(
            global::System.Guid automationId,

            global::Resend.StopAutomationRequest request,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stop an automation<br/>
        /// Stops an automation so no new runs start. By default, runs in progress and runs waiting on the plan's automation run limit are cancelled. Set `drain` to `true` to let runs in progress finish instead.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="drain">
        /// How to handle runs in progress.<br/>
        /// - `false`: the automation becomes `disabled`. Runs in progress and runs waiting on the plan's automation run limit are cancelled.<br/>
        /// - `true`: no new runs start and runs in progress finish. The automation becomes `draining`, then `disabled` when its last run ends. If no run is in progress, it becomes `disabled` right away.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.StopAutomationResponse> AutomationsStopAsync(
            global::System.Guid automationId,
            bool? drain = default,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
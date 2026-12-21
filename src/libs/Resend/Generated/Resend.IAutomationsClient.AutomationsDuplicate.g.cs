#nullable enable

namespace Resend
{
    public partial interface IAutomationsClient
    {
        /// <summary>
        /// Duplicate an automation<br/>
        /// Creates a copy of an automation. The copy starts `disabled` and runs only after it is enabled.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.DuplicateAutomationResponse> AutomationsDuplicateAsync(
            global::System.Guid automationId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Duplicate an automation<br/>
        /// Creates a copy of an automation. The copy starts `disabled` and runs only after it is enabled.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.DuplicateAutomationResponse>> AutomationsDuplicateAsResponseAsync(
            global::System.Guid automationId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
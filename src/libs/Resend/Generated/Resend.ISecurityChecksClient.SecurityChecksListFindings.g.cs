#nullable enable

namespace Resend
{
    public partial interface ISecurityChecksClient
    {
        /// <summary>
        /// Retrieve a list of findings for a security check<br/>
        /// Returns the API keys, apps, or client versions that the check flags. The list stops at 250 findings and is never paginated. `finding_count` on the check is the full number. Needs a full access API key.
        /// </summary>
        /// <param name="securityCheckId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.ListSecurityCheckFindingsResponse> SecurityChecksListFindingsAsync(
            string securityCheckId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve a list of findings for a security check<br/>
        /// Returns the API keys, apps, or client versions that the check flags. The list stops at 250 findings and is never paginated. `finding_count` on the check is the full number. Needs a full access API key.
        /// </summary>
        /// <param name="securityCheckId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.ListSecurityCheckFindingsResponse>> SecurityChecksListFindingsAsResponseAsync(
            string securityCheckId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
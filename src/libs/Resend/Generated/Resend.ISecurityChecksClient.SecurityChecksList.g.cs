#nullable enable

namespace Resend
{
    public partial interface ISecurityChecksClient
    {
        /// <summary>
        /// Retrieve a list of security checks<br/>
        /// Returns all of your team's security checks, with each check's status and number of findings. The list is never paginated. Needs a full access API key.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.ListSecurityChecksResponse> SecurityChecksListAsync(
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve a list of security checks<br/>
        /// Returns all of your team's security checks, with each check's status and number of findings. The list is never paginated. Needs a full access API key.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.ListSecurityChecksResponse>> SecurityChecksListAsResponseAsync(
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
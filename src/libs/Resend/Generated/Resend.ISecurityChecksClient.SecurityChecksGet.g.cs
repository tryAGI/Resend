#nullable enable

namespace Resend
{
    public partial interface ISecurityChecksClient
    {
        /// <summary>
        /// Retrieve a single security check<br/>
        /// Needs a full access API key.
        /// </summary>
        /// <param name="securityCheckId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.SecurityCheck> SecurityChecksGetAsync(
            string securityCheckId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve a single security check<br/>
        /// Needs a full access API key.
        /// </summary>
        /// <param name="securityCheckId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.SecurityCheck>> SecurityChecksGetAsResponseAsync(
            string securityCheckId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
#nullable enable

namespace Resend
{
    public partial interface ISecurityChecksClient
    {
        /// <summary>
        /// Run security checks<br/>
        /// Runs every security check again, in the background. Results are usually ready within a minute: poll `GET /security-checks` until every check's `updated_at` changes. If a recheck was requested or finished in the last 15 seconds, no new run starts. If a run is already queued, the request joins it. Needs a full access API key.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.RecheckSecurityChecksResponse> SecurityChecksRecheckAsync(
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Run security checks<br/>
        /// Runs every security check again, in the background. Results are usually ready within a minute: poll `GET /security-checks` until every check's `updated_at` changes. If a recheck was requested or finished in the last 15 seconds, no new run starts. If a run is already queued, the request joins it. Needs a full access API key.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.RecheckSecurityChecksResponse>> SecurityChecksRecheckAsResponseAsync(
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
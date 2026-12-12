#nullable enable

namespace Resend
{
    public partial interface IDomainsClient
    {
        /// <summary>
        /// Retrieve a Domain Connect link<br/>
        /// Returns a Domain Connect link for a domain. The link opens the domain's DNS provider, where the domain owner signs in and approves the records Resend needs. When Domain Connect can't set up the domain at its DNS provider, the response has `supported: false` and no links.
        /// </summary>
        /// <param name="domainId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.DomainConnectLinkResponse> DomainsGetConnectLinkAsync(
            string domainId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve a Domain Connect link<br/>
        /// Returns a Domain Connect link for a domain. The link opens the domain's DNS provider, where the domain owner signs in and approves the records Resend needs. When Domain Connect can't set up the domain at its DNS provider, the response has `supported: false` and no links.
        /// </summary>
        /// <param name="domainId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.DomainConnectLinkResponse>> DomainsGetConnectLinkAsResponseAsync(
            string domainId,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
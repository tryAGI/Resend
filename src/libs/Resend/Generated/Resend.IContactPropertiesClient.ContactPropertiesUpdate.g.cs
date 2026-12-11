#nullable enable

namespace Resend
{
    public partial interface IContactPropertiesClient
    {
        /// <summary>
        /// Update an existing contact property
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.UpdateContactPropertyResponseSuccess> ContactPropertiesUpdateAsync(
            string id,

            global::Resend.UpdateContactPropertyOptions request,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an existing contact property
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Resend.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.AutoSDKHttpResponse<global::Resend.UpdateContactPropertyResponseSuccess>> ContactPropertiesUpdateAsResponseAsync(
            string id,

            global::Resend.UpdateContactPropertyOptions request,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an existing contact property
        /// </summary>
        /// <param name="id"></param>
        /// <param name="fallbackValue">
        /// The default value to use when the property is not set for a contact. Must match the type of the property. Set it to `null` to remove the fallback value.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Resend.UpdateContactPropertyResponseSuccess> ContactPropertiesUpdateAsync(
            string id,
            global::Resend.OneOf<string, double?, bool?>? fallbackValue = default,
            global::Resend.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
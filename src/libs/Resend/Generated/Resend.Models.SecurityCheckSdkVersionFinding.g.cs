
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SecurityCheckSdkVersionFinding
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.SecurityCheckSdkVersionFindingObjectJsonConverter))]
        public global::Resend.SecurityCheckSdkVersionFindingObject Object { get; set; }

        /// <summary>
        /// The SDK and version.<br/>
        /// Example: resend-node@5.1.0
        /// </summary>
        /// <example>resend-node@5.1.0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The SDK name and version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The latest release of that SDK. Null for a result saved before the check recorded it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latest_version")]
        public string? LatestVersion { get; set; }

        /// <summary>
        /// Up to 10 API keys that sent requests with that version. Null for a result saved before the check recorded it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_names")]
        public global::System.Collections.Generic.IList<string>? ApiKeyNames { get; set; }

        /// <summary>
        /// Every API key, app and Vercel OIDC identity that sent requests with that version. More than the number of names means `api_key_names` is partial. Null for a result saved before the check recorded it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("caller_count")]
        public int? CallerCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityCheckSdkVersionFinding" /> class.
        /// </summary>
        /// <param name="id">
        /// The SDK and version.<br/>
        /// Example: resend-node@5.1.0
        /// </param>
        /// <param name="name">
        /// The SDK name and version.
        /// </param>
        /// <param name="object"></param>
        /// <param name="latestVersion">
        /// The latest release of that SDK. Null for a result saved before the check recorded it.
        /// </param>
        /// <param name="apiKeyNames">
        /// Up to 10 API keys that sent requests with that version. Null for a result saved before the check recorded it.
        /// </param>
        /// <param name="callerCount">
        /// Every API key, app and Vercel OIDC identity that sent requests with that version. More than the number of names means `api_key_names` is partial. Null for a result saved before the check recorded it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SecurityCheckSdkVersionFinding(
            string id,
            string name,
            global::Resend.SecurityCheckSdkVersionFindingObject @object,
            string? latestVersion,
            global::System.Collections.Generic.IList<string>? apiKeyNames,
            int? callerCount)
        {
            this.Object = @object;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.LatestVersion = latestVersion;
            this.ApiKeyNames = apiKeyNames;
            this.CallerCount = callerCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityCheckSdkVersionFinding" /> class.
        /// </summary>
        public SecurityCheckSdkVersionFinding()
        {
        }

    }
}
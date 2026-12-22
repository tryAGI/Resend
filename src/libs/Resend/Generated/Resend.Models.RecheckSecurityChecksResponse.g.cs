
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RecheckSecurityChecksResponse
    {
        /// <summary>
        /// The type of object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.RecheckSecurityChecksResponseObjectJsonConverter))]
        public global::Resend.RecheckSecurityChecksResponseObject Object { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RecheckSecurityChecksResponse" /> class.
        /// </summary>
        /// <param name="object">
        /// The type of object.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RecheckSecurityChecksResponse(
            global::Resend.RecheckSecurityChecksResponseObject @object)
        {
            this.Object = @object;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecheckSecurityChecksResponse" /> class.
        /// </summary>
        public RecheckSecurityChecksResponse()
        {
        }

    }
}
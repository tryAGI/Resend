
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SecurityCheckOAuthGrantFinding
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.SecurityCheckOAuthGrantFindingObjectJsonConverter))]
        public global::Resend.SecurityCheckOAuthGrantFindingObject Object { get; set; }

        /// <summary>
        /// The OAuth grant ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The name of the app the grant was issued to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityCheckOAuthGrantFinding" /> class.
        /// </summary>
        /// <param name="id">
        /// The OAuth grant ID.
        /// </param>
        /// <param name="name">
        /// The name of the app the grant was issued to.
        /// </param>
        /// <param name="object"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SecurityCheckOAuthGrantFinding(
            string id,
            string name,
            global::Resend.SecurityCheckOAuthGrantFindingObject @object)
        {
            this.Object = @object;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityCheckOAuthGrantFinding" /> class.
        /// </summary>
        public SecurityCheckOAuthGrantFinding()
        {
        }

    }
}
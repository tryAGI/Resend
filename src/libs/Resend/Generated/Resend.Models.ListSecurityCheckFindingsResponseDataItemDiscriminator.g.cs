
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListSecurityCheckFindingsResponseDataItemDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.ListSecurityCheckFindingsResponseDataItemDiscriminatorObjectJsonConverter))]
        public global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject? Object { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSecurityCheckFindingsResponseDataItemDiscriminator" /> class.
        /// </summary>
        /// <param name="object"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSecurityCheckFindingsResponseDataItemDiscriminator(
            global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject? @object)
        {
            this.Object = @object;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSecurityCheckFindingsResponseDataItemDiscriminator" /> class.
        /// </summary>
        public ListSecurityCheckFindingsResponseDataItemDiscriminator()
        {
        }

    }
}
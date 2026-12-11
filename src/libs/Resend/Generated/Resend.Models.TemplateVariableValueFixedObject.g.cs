
#nullable enable

namespace Resend
{
    /// <summary>
    /// A fixed object of string, number or boolean values. It must not have a `var` key.
    /// </summary>
    public sealed partial class TemplateVariableValueFixedObject
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}
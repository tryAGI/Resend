
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResourceInUseErrorUsedByItem
    {
        /// <summary>
        /// The type of the resource that uses this one.<br/>
        /// Example: automation
        /// </summary>
        /// <example>automation</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string? Object { get; set; }

        /// <summary>
        /// The ID of the resource that uses this one.<br/>
        /// Example: 5262504e-8ed7-4fac-bd16-0d4be94bc9f2
        /// </summary>
        /// <example>5262504e-8ed7-4fac-bd16-0d4be94bc9f2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The name of the resource that uses this one.<br/>
        /// Example: Welcome series
        /// </summary>
        /// <example>Welcome series</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The current status of the resource that uses this one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.ResourceInUseErrorUsedByItemStatusJsonConverter))]
        public global::Resend.ResourceInUseErrorUsedByItemStatus? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceInUseErrorUsedByItem" /> class.
        /// </summary>
        /// <param name="object">
        /// The type of the resource that uses this one.<br/>
        /// Example: automation
        /// </param>
        /// <param name="id">
        /// The ID of the resource that uses this one.<br/>
        /// Example: 5262504e-8ed7-4fac-bd16-0d4be94bc9f2
        /// </param>
        /// <param name="name">
        /// The name of the resource that uses this one.<br/>
        /// Example: Welcome series
        /// </param>
        /// <param name="status">
        /// The current status of the resource that uses this one.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResourceInUseErrorUsedByItem(
            string? @object,
            string? id,
            string? name,
            global::Resend.ResourceInUseErrorUsedByItemStatus? status)
        {
            this.Object = @object;
            this.Id = id;
            this.Name = name;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceInUseErrorUsedByItem" /> class.
        /// </summary>
        public ResourceInUseErrorUsedByItem()
        {
        }

    }
}

#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDomainResponse
    {
        /// <summary>
        /// The object type.<br/>
        /// Example: domain
        /// </summary>
        /// <example>domain</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string? Object { get; set; }

        /// <summary>
        /// The ID of the domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The name of the domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The date and time the domain was created.<br/>
        /// Example: 2023-10-06 23:47:56.678+00
        /// </summary>
        /// <example>2023-10-06 23:47:56.678+00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// The status of the domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.CreateDomainResponseStatusJsonConverter))]
        public global::Resend.CreateDomainResponseStatus? Status { get; set; }

        /// <summary>
        /// Configure the domain capabilities for sending and receiving emails. At least one capability must be enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capabilities")]
        public global::Resend.DomainCapabilities? Capabilities { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("records")]
        public global::System.Collections.Generic.IList<global::Resend.DomainRecord>? Records { get; set; }

        /// <summary>
        /// The region where the domain is hosted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        /// Whether open tracking is enabled for this domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("open_tracking")]
        public bool? OpenTracking { get; set; }

        /// <summary>
        /// Whether click tracking is enabled for this domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("click_tracking")]
        public bool? ClickTracking { get; set; }

        /// <summary>
        /// The subdomain used for click and open tracking.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tracking_subdomain")]
        public string? TrackingSubdomain { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDomainResponse" /> class.
        /// </summary>
        /// <param name="object">
        /// The object type.<br/>
        /// Example: domain
        /// </param>
        /// <param name="id">
        /// The ID of the domain.
        /// </param>
        /// <param name="name">
        /// The name of the domain.
        /// </param>
        /// <param name="createdAt">
        /// The date and time the domain was created.<br/>
        /// Example: 2023-10-06 23:47:56.678+00
        /// </param>
        /// <param name="status">
        /// The status of the domain.
        /// </param>
        /// <param name="capabilities">
        /// Configure the domain capabilities for sending and receiving emails. At least one capability must be enabled.
        /// </param>
        /// <param name="records"></param>
        /// <param name="region">
        /// The region where the domain is hosted.
        /// </param>
        /// <param name="openTracking">
        /// Whether open tracking is enabled for this domain.
        /// </param>
        /// <param name="clickTracking">
        /// Whether click tracking is enabled for this domain.
        /// </param>
        /// <param name="trackingSubdomain">
        /// The subdomain used for click and open tracking.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDomainResponse(
            string? @object,
            string? id,
            string? name,
            string? createdAt,
            global::Resend.CreateDomainResponseStatus? status,
            global::Resend.DomainCapabilities? capabilities,
            global::System.Collections.Generic.IList<global::Resend.DomainRecord>? records,
            string? region,
            bool? openTracking,
            bool? clickTracking,
            string? trackingSubdomain)
        {
            this.Object = @object;
            this.Id = id;
            this.Name = name;
            this.CreatedAt = createdAt;
            this.Status = status;
            this.Capabilities = capabilities;
            this.Records = records;
            this.Region = region;
            this.OpenTracking = openTracking;
            this.ClickTracking = clickTracking;
            this.TrackingSubdomain = trackingSubdomain;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDomainResponse" /> class.
        /// </summary>
        public CreateDomainResponse()
        {
        }

    }
}
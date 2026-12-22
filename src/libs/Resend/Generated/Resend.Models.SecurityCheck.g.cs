
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SecurityCheck
    {
        /// <summary>
        /// The type of object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.SecurityCheckObjectJsonConverter))]
        public global::Resend.SecurityCheckObject Object { get; set; }

        /// <summary>
        /// The security check ID.<br/>
        /// Example: api_keys.recently_used
        /// </summary>
        /// <example>api_keys.recently_used</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// How much the check counts toward the security score.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("severity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.SecurityCheckSeverityJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Resend.SecurityCheckSeverity Severity { get; set; }

        /// <summary>
        /// `unknown` means the check hasn't run yet, or couldn't reach a result.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Resend.JsonConverters.SecurityCheckStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Resend.SecurityCheckStatus Status { get; set; }

        /// <summary>
        /// The check's name.<br/>
        /// Example: API key usage
        /// </summary>
        /// <example>API key usage</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// What the current status means.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// How the check decides: what counts and what doesn't. The same for every status.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Criteria { get; set; }

        /// <summary>
        /// The dashboard page where you can fix the check, or null.<br/>
        /// Example: https://resend.com/api-keys
        /// </summary>
        /// <example>https://resend.com/api-keys</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dashboard_url")]
        public string? DashboardUrl { get; set; }

        /// <summary>
        /// When the check last ran, or null if it hasn't run yet.<br/>
        /// Example: 2026-12-10 03:00:00+00
        /// </summary>
        /// <example>2026-12-10 03:00:00+00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        /// When the status last changed, or null if the check hasn't run yet.<br/>
        /// Example: 2026-12-03 03:00:00+00
        /// </summary>
        /// <example>2026-12-03 03:00:00+00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_changed_at")]
        public string? StatusChangedAt { get; set; }

        /// <summary>
        /// How many API keys, apps, client versions, or members the check flags. A check can fail with a count of 0.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finding_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int FindingCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityCheck" /> class.
        /// </summary>
        /// <param name="id">
        /// The security check ID.<br/>
        /// Example: api_keys.recently_used
        /// </param>
        /// <param name="severity">
        /// How much the check counts toward the security score.
        /// </param>
        /// <param name="status">
        /// `unknown` means the check hasn't run yet, or couldn't reach a result.
        /// </param>
        /// <param name="name">
        /// The check's name.<br/>
        /// Example: API key usage
        /// </param>
        /// <param name="description">
        /// What the current status means.
        /// </param>
        /// <param name="criteria">
        /// How the check decides: what counts and what doesn't. The same for every status.
        /// </param>
        /// <param name="findingCount">
        /// How many API keys, apps, client versions, or members the check flags. A check can fail with a count of 0.
        /// </param>
        /// <param name="object">
        /// The type of object.
        /// </param>
        /// <param name="dashboardUrl">
        /// The dashboard page where you can fix the check, or null.<br/>
        /// Example: https://resend.com/api-keys
        /// </param>
        /// <param name="updatedAt">
        /// When the check last ran, or null if it hasn't run yet.<br/>
        /// Example: 2026-12-10 03:00:00+00
        /// </param>
        /// <param name="statusChangedAt">
        /// When the status last changed, or null if the check hasn't run yet.<br/>
        /// Example: 2026-12-03 03:00:00+00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SecurityCheck(
            string id,
            global::Resend.SecurityCheckSeverity severity,
            global::Resend.SecurityCheckStatus status,
            string name,
            string description,
            string criteria,
            int findingCount,
            global::Resend.SecurityCheckObject @object,
            string? dashboardUrl,
            string? updatedAt,
            string? statusChangedAt)
        {
            this.Object = @object;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Severity = severity;
            this.Status = status;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
            this.DashboardUrl = dashboardUrl;
            this.UpdatedAt = updatedAt;
            this.StatusChangedAt = statusChangedAt;
            this.FindingCount = findingCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityCheck" /> class.
        /// </summary>
        public SecurityCheck()
        {
        }

    }
}
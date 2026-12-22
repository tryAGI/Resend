#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct DataItem : global::System.IEquatable<DataItem>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject? Object { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Resend.SecurityCheckApiKeyFinding? ApiKey { get; init; }
#else
        public global::Resend.SecurityCheckApiKeyFinding? ApiKey { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApiKey))]
#endif
        public bool IsApiKey => ApiKey != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApiKey(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Resend.SecurityCheckApiKeyFinding? value)
        {
            value = ApiKey;
            return IsApiKey;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Resend.SecurityCheckApiKeyFinding PickApiKey() => ApiKey is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiKey' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Resend.SecurityCheckOAuthGrantFinding? OauthGrant { get; init; }
#else
        public global::Resend.SecurityCheckOAuthGrantFinding? OauthGrant { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OauthGrant))]
#endif
        public bool IsOauthGrant => OauthGrant != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauthGrant(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Resend.SecurityCheckOAuthGrantFinding? value)
        {
            value = OauthGrant;
            return IsOauthGrant;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Resend.SecurityCheckOAuthGrantFinding PickOauthGrant() => OauthGrant is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OauthGrant' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Resend.SecurityCheckSdkVersionFinding? SdkVersion { get; init; }
#else
        public global::Resend.SecurityCheckSdkVersionFinding? SdkVersion { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SdkVersion))]
#endif
        public bool IsSdkVersion => SdkVersion != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSdkVersion(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Resend.SecurityCheckSdkVersionFinding? value)
        {
            value = SdkVersion;
            return IsSdkVersion;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Resend.SecurityCheckSdkVersionFinding PickSdkVersion() => SdkVersion is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SdkVersion' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator DataItem(global::Resend.SecurityCheckApiKeyFinding value) => new DataItem((global::Resend.SecurityCheckApiKeyFinding?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Resend.SecurityCheckApiKeyFinding?(DataItem @this) => @this.ApiKey;

        /// <summary>
        ///
        /// </summary>
        public DataItem(global::Resend.SecurityCheckApiKeyFinding? value)
        {
            ApiKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DataItem FromApiKey(global::Resend.SecurityCheckApiKeyFinding? value) => new DataItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DataItem(global::Resend.SecurityCheckOAuthGrantFinding value) => new DataItem((global::Resend.SecurityCheckOAuthGrantFinding?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Resend.SecurityCheckOAuthGrantFinding?(DataItem @this) => @this.OauthGrant;

        /// <summary>
        ///
        /// </summary>
        public DataItem(global::Resend.SecurityCheckOAuthGrantFinding? value)
        {
            OauthGrant = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DataItem FromOauthGrant(global::Resend.SecurityCheckOAuthGrantFinding? value) => new DataItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DataItem(global::Resend.SecurityCheckSdkVersionFinding value) => new DataItem((global::Resend.SecurityCheckSdkVersionFinding?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Resend.SecurityCheckSdkVersionFinding?(DataItem @this) => @this.SdkVersion;

        /// <summary>
        ///
        /// </summary>
        public DataItem(global::Resend.SecurityCheckSdkVersionFinding? value)
        {
            SdkVersion = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DataItem FromSdkVersion(global::Resend.SecurityCheckSdkVersionFinding? value) => new DataItem(value);

        /// <summary>
        ///
        /// </summary>
        public DataItem(
            global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject? @object,
            global::Resend.SecurityCheckApiKeyFinding? apiKey,
            global::Resend.SecurityCheckOAuthGrantFinding? oauthGrant,
            global::Resend.SecurityCheckSdkVersionFinding? sdkVersion
            )
        {
            Object = @object;

            ApiKey = apiKey;
            OauthGrant = oauthGrant;
            SdkVersion = sdkVersion;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object1 =>
            SdkVersion as object ??
            OauthGrant as object ??
            ApiKey as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ApiKey?.ToString() ??
            OauthGrant?.ToString() ??
            SdkVersion?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsApiKey && !IsOauthGrant && !IsSdkVersion || !IsApiKey && IsOauthGrant && !IsSdkVersion || !IsApiKey && !IsOauthGrant && IsSdkVersion;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Resend.SecurityCheckApiKeyFinding, TResult>? apiKey = null,
            global::System.Func<global::Resend.SecurityCheckOAuthGrantFinding, TResult>? oauthGrant = null,
            global::System.Func<global::Resend.SecurityCheckSdkVersionFinding, TResult>? sdkVersion = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ApiKey is { } __value0 && apiKey != null)
            {
                return apiKey(__value0);
            }
            else if (OauthGrant is { } __value1 && oauthGrant != null)
            {
                return oauthGrant(__value1);
            }
            else if (SdkVersion is { } __value2 && sdkVersion != null)
            {
                return sdkVersion(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Resend.SecurityCheckApiKeyFinding>? apiKey = null,

            global::System.Action<global::Resend.SecurityCheckOAuthGrantFinding>? oauthGrant = null,

            global::System.Action<global::Resend.SecurityCheckSdkVersionFinding>? sdkVersion = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ApiKey is { } __value0)
            {
                apiKey?.Invoke(__value0);
            }
            else if (OauthGrant is { } __value1)
            {
                oauthGrant?.Invoke(__value1);
            }
            else if (SdkVersion is { } __value2)
            {
                sdkVersion?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Resend.SecurityCheckApiKeyFinding>? apiKey = null,
            global::System.Action<global::Resend.SecurityCheckOAuthGrantFinding>? oauthGrant = null,
            global::System.Action<global::Resend.SecurityCheckSdkVersionFinding>? sdkVersion = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ApiKey is { } __value0)
            {
                apiKey?.Invoke(__value0);
            }
            else if (OauthGrant is { } __value1)
            {
                oauthGrant?.Invoke(__value1);
            }
            else if (SdkVersion is { } __value2)
            {
                sdkVersion?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ApiKey,
                typeof(global::Resend.SecurityCheckApiKeyFinding),
                OauthGrant,
                typeof(global::Resend.SecurityCheckOAuthGrantFinding),
                SdkVersion,
                typeof(global::Resend.SecurityCheckSdkVersionFinding),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(DataItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Resend.SecurityCheckApiKeyFinding?>.Default.Equals(ApiKey, other.ApiKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Resend.SecurityCheckOAuthGrantFinding?>.Default.Equals(OauthGrant, other.OauthGrant) &&
                global::System.Collections.Generic.EqualityComparer<global::Resend.SecurityCheckSdkVersionFinding?>.Default.Equals(SdkVersion, other.SdkVersion)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(DataItem obj1, DataItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<DataItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(DataItem obj1, DataItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is DataItem o && Equals(o);
        }
    }
}

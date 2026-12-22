
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public enum ListSecurityCheckFindingsResponseDataItemDiscriminatorObject
    {
        /// <summary>
        ///
        /// </summary>
        ApiKey,
        /// <summary>
        ///
        /// </summary>
        OauthGrant,
        /// <summary>
        ///
        /// </summary>
        SdkVersion,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListSecurityCheckFindingsResponseDataItemDiscriminatorObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSecurityCheckFindingsResponseDataItemDiscriminatorObject value)
        {
            return value switch
            {
                ListSecurityCheckFindingsResponseDataItemDiscriminatorObject.ApiKey => "api_key",
                ListSecurityCheckFindingsResponseDataItemDiscriminatorObject.OauthGrant => "oauth_grant",
                ListSecurityCheckFindingsResponseDataItemDiscriminatorObject.SdkVersion => "sdk_version",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSecurityCheckFindingsResponseDataItemDiscriminatorObject? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => ListSecurityCheckFindingsResponseDataItemDiscriminatorObject.ApiKey,
                "oauth_grant" => ListSecurityCheckFindingsResponseDataItemDiscriminatorObject.OauthGrant,
                "sdk_version" => ListSecurityCheckFindingsResponseDataItemDiscriminatorObject.SdkVersion,
                _ => null,
            };
        }
    }
}
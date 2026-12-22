
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public enum SecurityCheckOAuthGrantFindingObject
    {
        /// <summary>
        ///
        /// </summary>
        OauthGrant,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SecurityCheckOAuthGrantFindingObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SecurityCheckOAuthGrantFindingObject value)
        {
            return value switch
            {
                SecurityCheckOAuthGrantFindingObject.OauthGrant => "oauth_grant",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SecurityCheckOAuthGrantFindingObject? ToEnum(string value)
        {
            return value switch
            {
                "oauth_grant" => SecurityCheckOAuthGrantFindingObject.OauthGrant,
                _ => null,
            };
        }
    }
}
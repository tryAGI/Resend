
#nullable enable

namespace Resend
{
    /// <summary>
    /// What the link sets up. `mail` adds the domain's DNS records. `tracking` allows the SSL certificate for the domain's tracking subdomain.<br/>
    /// Example: mail
    /// </summary>
    public enum DomainConnectLinkPurpose
    {
        /// <summary>
        ///
        /// </summary>
        Mail,
        /// <summary>
        ///
        /// </summary>
        Tracking,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DomainConnectLinkPurposeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DomainConnectLinkPurpose value)
        {
            return value switch
            {
                DomainConnectLinkPurpose.Mail => "mail",
                DomainConnectLinkPurpose.Tracking => "tracking",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DomainConnectLinkPurpose? ToEnum(string value)
        {
            return value switch
            {
                "mail" => DomainConnectLinkPurpose.Mail,
                "tracking" => DomainConnectLinkPurpose.Tracking,
                _ => null,
            };
        }
    }
}
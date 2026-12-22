
#nullable enable

namespace Resend
{
    /// <summary>
    /// Type of the response object.
    /// </summary>
    public enum ListSecurityCheckFindingsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        List,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListSecurityCheckFindingsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSecurityCheckFindingsResponseObject value)
        {
            return value switch
            {
                ListSecurityCheckFindingsResponseObject.List => "list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSecurityCheckFindingsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "list" => ListSecurityCheckFindingsResponseObject.List,
                _ => null,
            };
        }
    }
}

#nullable enable

namespace Resend
{
    /// <summary>
    /// The subscription status (opt_in or opt_out).
    /// </summary>
    public enum UpdateContactTopicsOptionSubscription
    {
        /// <summary>
        ///
        /// </summary>
        OptIn,
        /// <summary>
        ///
        /// </summary>
        OptOut,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateContactTopicsOptionSubscriptionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateContactTopicsOptionSubscription value)
        {
            return value switch
            {
                UpdateContactTopicsOptionSubscription.OptIn => "opt_in",
                UpdateContactTopicsOptionSubscription.OptOut => "opt_out",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateContactTopicsOptionSubscription? ToEnum(string value)
        {
            return value switch
            {
                "opt_in" => UpdateContactTopicsOptionSubscription.OptIn,
                "opt_out" => UpdateContactTopicsOptionSubscription.OptOut,
                _ => null,
            };
        }
    }
}
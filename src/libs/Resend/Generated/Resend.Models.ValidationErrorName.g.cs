
#nullable enable

namespace Resend
{
    /// <summary>
    /// The error name.
    /// </summary>
    public enum ValidationErrorName
    {
        /// <summary>
        ///
        /// </summary>
        ValidationError,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ValidationErrorNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ValidationErrorName value)
        {
            return value switch
            {
                ValidationErrorName.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ValidationErrorName? ToEnum(string value)
        {
            return value switch
            {
                "validation_error" => ValidationErrorName.ValidationError,
                _ => null,
            };
        }
    }
}
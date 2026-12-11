#nullable enable

namespace Resend.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetReceivedEmailResponseAuthenticationDmarcNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Resend.GetReceivedEmailResponseAuthenticationDmarc?>
    {
        /// <inheritdoc />
        public override global::Resend.GetReceivedEmailResponseAuthenticationDmarc? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Resend.GetReceivedEmailResponseAuthenticationDmarcExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Resend.GetReceivedEmailResponseAuthenticationDmarc)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Resend.GetReceivedEmailResponseAuthenticationDmarc?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Resend.GetReceivedEmailResponseAuthenticationDmarc? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Resend.GetReceivedEmailResponseAuthenticationDmarcExtensions.ToValueString(value.Value));
            }
        }
    }
}

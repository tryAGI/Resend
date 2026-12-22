#nullable enable

namespace Resend.JsonConverters
{
    /// <inheritdoc />
    public sealed class ListSecurityCheckFindingsResponseDataItemDiscriminatorObjectNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject?>
    {
        /// <inheritdoc />
        public override global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject? Read(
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
                        return global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObjectExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObjectExtensions.ToValueString(value.Value));
            }
        }
    }
}

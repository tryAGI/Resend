#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Resend.JsonConverters
{
    /// <inheritdoc />
    public class DataItemJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Resend.DataItem>
    {
        /// <inheritdoc />
        public override global::Resend.DataItem Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Resend.SecurityCheckApiKeyFinding? apiKey = default;
            if (discriminator?.Object == global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject.ApiKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.SecurityCheckApiKeyFinding), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.SecurityCheckApiKeyFinding> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Resend.SecurityCheckApiKeyFinding)}");
                apiKey = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Resend.SecurityCheckOAuthGrantFinding? oauthGrant = default;
            if (discriminator?.Object == global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject.OauthGrant)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.SecurityCheckOAuthGrantFinding), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.SecurityCheckOAuthGrantFinding> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Resend.SecurityCheckOAuthGrantFinding)}");
                oauthGrant = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Resend.SecurityCheckSdkVersionFinding? sdkVersion = default;
            if (discriminator?.Object == global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject.SdkVersion)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.SecurityCheckSdkVersionFinding), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.SecurityCheckSdkVersionFinding> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Resend.SecurityCheckSdkVersionFinding)}");
                sdkVersion = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Resend.DataItem(
                discriminator?.Object,
                apiKey,

                oauthGrant,

                sdkVersion
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Resend.DataItem value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsApiKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.SecurityCheckApiKeyFinding), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.SecurityCheckApiKeyFinding?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.SecurityCheckApiKeyFinding).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickApiKey(), typeInfo);
            }
            else if (value.IsOauthGrant)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.SecurityCheckOAuthGrantFinding), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.SecurityCheckOAuthGrantFinding?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.SecurityCheckOAuthGrantFinding).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOauthGrant(), typeInfo);
            }
            else if (value.IsSdkVersion)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.SecurityCheckSdkVersionFinding), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.SecurityCheckSdkVersionFinding?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.SecurityCheckSdkVersionFinding).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSdkVersion(), typeInfo);
            }
        }
    }
}
#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Resend.JsonConverters
{
    /// <inheritdoc />
    public class AutomationStepJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Resend.AutomationStep>
    {
        /// <inheritdoc />
        public override global::Resend.AutomationStep Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();
            var __jsonProps = new global::System.Collections.Generic.HashSet<string>();
            if (__jsonDocument.RootElement.ValueKind == global::System.Text.Json.JsonValueKind.Object)
            {
                foreach (var __jsonProp in __jsonDocument.RootElement.EnumerateObject())
                {
                    __jsonProps.Add(__jsonProp.Name);
                    if (__jsonProp.Value.ValueKind == global::System.Text.Json.JsonValueKind.Object)
                    {
                        foreach (var __nestedJsonProp in __jsonProp.Value.EnumerateObject())
                        {
                            __jsonProps.Add(__jsonProp.Name + "." + __nestedJsonProp.Name);
                        }
                    }

                }
            }

            var __score0 = 0;
            if (__jsonProps.Contains("config")) __score0++;
            if (__jsonProps.Contains("config.from")) __score0++;
            if (__jsonProps.Contains("config.reply_to")) __score0++;
            if (__jsonProps.Contains("config.subject")) __score0++;
            if (__jsonProps.Contains("config.template")) __score0++;
            if (__jsonProps.Contains("config.topic_id")) __score0++;
            if (__jsonProps.Contains("key")) __score0++;
            if (__jsonProps.Contains("type")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("config")) __score1++;
            if (__jsonProps.Contains("config.first_name")) __score1++;
            if (__jsonProps.Contains("config.last_name")) __score1++;
            if (__jsonProps.Contains("config.properties")) __score1++;
            if (__jsonProps.Contains("config.unsubscribed")) __score1++;
            if (__jsonProps.Contains("key")) __score1++;
            if (__jsonProps.Contains("type")) __score1++;
            var __score2 = 0;
            if (__jsonProps.Contains("config")) __score2++;
            if (__jsonProps.Contains("key")) __score2++;
            if (__jsonProps.Contains("type")) __score2++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }
            if (__score2 > __bestScore) { __bestScore = __score2; __bestIndex = 2; }

            global::Resend.AutomationSendEmailStep? sendEmail = default;
            global::Resend.AutomationContactUpdateStep? contactUpdate = default;
            global::Resend.AutomationGenericStep? generic = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.AutomationSendEmailStep), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.AutomationSendEmailStep> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.AutomationSendEmailStep).Name}");
                        sendEmail = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 1)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.AutomationContactUpdateStep), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.AutomationContactUpdateStep> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.AutomationContactUpdateStep).Name}");
                        contactUpdate = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 2)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.AutomationGenericStep), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.AutomationGenericStep> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.AutomationGenericStep).Name}");
                        generic = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
            }

            if (sendEmail == null && contactUpdate == null && generic == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.AutomationSendEmailStep), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.AutomationSendEmailStep> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.AutomationSendEmailStep).Name}");
                    sendEmail = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (sendEmail == null && contactUpdate == null && generic == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.AutomationContactUpdateStep), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.AutomationContactUpdateStep> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.AutomationContactUpdateStep).Name}");
                    contactUpdate = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (sendEmail == null && contactUpdate == null && generic == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.AutomationGenericStep), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.AutomationGenericStep> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.AutomationGenericStep).Name}");
                    generic = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            var __value = new global::Resend.AutomationStep(
                sendEmail,

                contactUpdate,

                generic
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Resend.AutomationStep value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsSendEmail)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.AutomationSendEmailStep), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.AutomationSendEmailStep?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.AutomationSendEmailStep).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSendEmail(), typeInfo);
            }
            else if (value.IsContactUpdate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.AutomationContactUpdateStep), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.AutomationContactUpdateStep?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.AutomationContactUpdateStep).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickContactUpdate(), typeInfo);
            }
            else if (value.IsGeneric)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Resend.AutomationGenericStep), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Resend.AutomationGenericStep?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Resend.AutomationGenericStep).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGeneric(), typeInfo);
            }
        }
    }
}
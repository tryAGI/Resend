
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.ListSecurityChecksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.ListSecurityChecksResponseObject), TypeInfoPropertyName = "ListSecurityChecksResponseObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Resend.SecurityCheck>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheck))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckObject), TypeInfoPropertyName = "SecurityCheckObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckSeverity), TypeInfoPropertyName = "SecurityCheckSeverity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckStatus), TypeInfoPropertyName = "SecurityCheckStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.ListSecurityCheckFindingsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.ListSecurityCheckFindingsResponseObject), TypeInfoPropertyName = "ListSecurityCheckFindingsResponseObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Resend.DataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.DataItem), TypeInfoPropertyName = "DataItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckApiKeyFinding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckOAuthGrantFinding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckSdkVersionFinding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject), TypeInfoPropertyName = "ListSecurityCheckFindingsResponseDataItemDiscriminatorObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckApiKeyFindingObject), TypeInfoPropertyName = "SecurityCheckApiKeyFindingObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckOAuthGrantFindingObject), TypeInfoPropertyName = "SecurityCheckOAuthGrantFindingObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckSdkVersionFindingObject), TypeInfoPropertyName = "SecurityCheckSdkVersionFindingObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.RecheckSecurityChecksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.RecheckSecurityChecksResponseObject), TypeInfoPropertyName = "RecheckSecurityChecksResponseObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.RecheckRateLimitError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.RecheckRateLimitErrorName), TypeInfoPropertyName = "RecheckRateLimitErrorName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.ListSecurityChecksResponseObject?), TypeInfoPropertyName = "NullableListSecurityChecksResponseObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckObject?), TypeInfoPropertyName = "NullableSecurityCheckObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckSeverity?), TypeInfoPropertyName = "NullableSecurityCheckSeverity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckStatus?), TypeInfoPropertyName = "NullableSecurityCheckStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.ListSecurityCheckFindingsResponseObject?), TypeInfoPropertyName = "NullableListSecurityCheckFindingsResponseObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.DataItem?), TypeInfoPropertyName = "NullableDataItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject?), TypeInfoPropertyName = "NullableListSecurityCheckFindingsResponseDataItemDiscriminatorObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckApiKeyFindingObject?), TypeInfoPropertyName = "NullableSecurityCheckApiKeyFindingObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckOAuthGrantFindingObject?), TypeInfoPropertyName = "NullableSecurityCheckOAuthGrantFindingObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.SecurityCheckSdkVersionFindingObject?), TypeInfoPropertyName = "NullableSecurityCheckSdkVersionFindingObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.RecheckSecurityChecksResponseObject?), TypeInfoPropertyName = "NullableRecheckSecurityChecksResponseObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Resend.RecheckRateLimitErrorName?), TypeInfoPropertyName = "NullableRecheckRateLimitErrorName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Resend.SecurityCheck>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Resend.DataItem>))]
    internal sealed partial class SecurityChecksSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SecurityChecksSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static SecurityChecksSourceGenerationContext Default { get; } = new(DefaultOptions);

        private SecurityChecksSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Resend.JsonConverters.DataItemJsonConverter());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, double?>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, double?, bool?, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.Dictionary<string, string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Resend.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Resend.ListSecurityChecksResponseObject)

                    || typeToConvert == typeof(global::Resend.ListSecurityChecksResponseObject?)

                    || typeToConvert == typeof(global::Resend.SecurityCheckObject)

                    || typeToConvert == typeof(global::Resend.SecurityCheckObject?)

                    || typeToConvert == typeof(global::Resend.SecurityCheckSeverity)

                    || typeToConvert == typeof(global::Resend.SecurityCheckSeverity?)

                    || typeToConvert == typeof(global::Resend.SecurityCheckStatus)

                    || typeToConvert == typeof(global::Resend.SecurityCheckStatus?)

                    || typeToConvert == typeof(global::Resend.ListSecurityCheckFindingsResponseObject)

                    || typeToConvert == typeof(global::Resend.ListSecurityCheckFindingsResponseObject?)

                    || typeToConvert == typeof(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject)

                    || typeToConvert == typeof(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject?)

                    || typeToConvert == typeof(global::Resend.SecurityCheckApiKeyFindingObject)

                    || typeToConvert == typeof(global::Resend.SecurityCheckApiKeyFindingObject?)

                    || typeToConvert == typeof(global::Resend.SecurityCheckOAuthGrantFindingObject)

                    || typeToConvert == typeof(global::Resend.SecurityCheckOAuthGrantFindingObject?)

                    || typeToConvert == typeof(global::Resend.SecurityCheckSdkVersionFindingObject)

                    || typeToConvert == typeof(global::Resend.SecurityCheckSdkVersionFindingObject?)

                    || typeToConvert == typeof(global::Resend.RecheckSecurityChecksResponseObject)

                    || typeToConvert == typeof(global::Resend.RecheckSecurityChecksResponseObject?)

                    || typeToConvert == typeof(global::Resend.RecheckRateLimitErrorName)

                    || typeToConvert == typeof(global::Resend.RecheckRateLimitErrorName?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Resend.ListSecurityChecksResponseObject))
                {
                    return new global::Resend.JsonConverters.ListSecurityChecksResponseObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.ListSecurityChecksResponseObject?))
                {
                    return new global::Resend.JsonConverters.ListSecurityChecksResponseObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckObject))
                {
                    return new global::Resend.JsonConverters.SecurityCheckObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckObject?))
                {
                    return new global::Resend.JsonConverters.SecurityCheckObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckSeverity))
                {
                    return new global::Resend.JsonConverters.SecurityCheckSeverityJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckSeverity?))
                {
                    return new global::Resend.JsonConverters.SecurityCheckSeverityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckStatus))
                {
                    return new global::Resend.JsonConverters.SecurityCheckStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckStatus?))
                {
                    return new global::Resend.JsonConverters.SecurityCheckStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.ListSecurityCheckFindingsResponseObject))
                {
                    return new global::Resend.JsonConverters.ListSecurityCheckFindingsResponseObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.ListSecurityCheckFindingsResponseObject?))
                {
                    return new global::Resend.JsonConverters.ListSecurityCheckFindingsResponseObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject))
                {
                    return new global::Resend.JsonConverters.ListSecurityCheckFindingsResponseDataItemDiscriminatorObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.ListSecurityCheckFindingsResponseDataItemDiscriminatorObject?))
                {
                    return new global::Resend.JsonConverters.ListSecurityCheckFindingsResponseDataItemDiscriminatorObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckApiKeyFindingObject))
                {
                    return new global::Resend.JsonConverters.SecurityCheckApiKeyFindingObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckApiKeyFindingObject?))
                {
                    return new global::Resend.JsonConverters.SecurityCheckApiKeyFindingObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckOAuthGrantFindingObject))
                {
                    return new global::Resend.JsonConverters.SecurityCheckOAuthGrantFindingObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckOAuthGrantFindingObject?))
                {
                    return new global::Resend.JsonConverters.SecurityCheckOAuthGrantFindingObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckSdkVersionFindingObject))
                {
                    return new global::Resend.JsonConverters.SecurityCheckSdkVersionFindingObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.SecurityCheckSdkVersionFindingObject?))
                {
                    return new global::Resend.JsonConverters.SecurityCheckSdkVersionFindingObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.RecheckSecurityChecksResponseObject))
                {
                    return new global::Resend.JsonConverters.RecheckSecurityChecksResponseObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.RecheckSecurityChecksResponseObject?))
                {
                    return new global::Resend.JsonConverters.RecheckSecurityChecksResponseObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.RecheckRateLimitErrorName))
                {
                    return new global::Resend.JsonConverters.RecheckRateLimitErrorNameJsonConverter();
                }

                if (typeToConvert == typeof(global::Resend.RecheckRateLimitErrorName?))
                {
                    return new global::Resend.JsonConverters.RecheckRateLimitErrorNameNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new SecurityChecksSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}
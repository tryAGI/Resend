#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Resend
{
    /// <summary>
    /// The value of one template variable in a `send_email` step. The key in `variables` is the name of the template variable; the value says where its data comes from. To read the value from data when the step runs, pass `{ "var": "&lt;path&gt;" }`, where the path starts with `event.`, `contact.` or `wait_events.` (see `VariableRef`). `var` is a path to data, not the name of the template variable and not a fixed value. To send a fixed value, pass it directly, for example `"plan": "pro"`. Any other object with a `var` key is rejected with a 422. To use a fallback, set it on the template variable, not here. A `{ "var": ... }` nested inside a fixed object or array is not resolved; it is sent as is.<br/>
    /// Example: {"var":"event.firstName"}
    /// </summary>
    public readonly partial struct TemplateVariableValue : global::System.IEquatable<TemplateVariableValue>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? TemplateVariableValueVariant1 { get; init; }
#else
        public string? TemplateVariableValueVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TemplateVariableValueVariant1))]
#endif
        public bool IsTemplateVariableValueVariant1 => TemplateVariableValueVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTemplateVariableValueVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = TemplateVariableValueVariant1;
            return IsTemplateVariableValueVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickTemplateVariableValueVariant1() => TemplateVariableValueVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TemplateVariableValueVariant1' but the value was {ToString()}.");

        /// <summary>
        /// A path to data that the automation reads when the step runs. Use it in place of a fixed value. `event.&lt;field&gt;` reads a field of the event that triggered the automation: an event sent with `payload: { "firstName": "Ana" }` is read as `event.firstName`, not `event.payload.firstName` or `payload.firstName`. `contact.&lt;field&gt;` reads a field of the contact, for example `contact.first_name`. `wait_events.&lt;event name&gt;.&lt;field&gt;` reads a field of an event received by a `wait_for_event` step, for example `wait_events.order.paid.amount` for the event `order.paid`. A path that does not start with `event.`, `contact.` or `wait_events.` (for example `firstName` or `payload.firstName`) is rejected with a 422. No other keys are allowed next to `var`; `{ "var": "event.firstName", "fallback": "there" }` is also rejected with a 422.<br/>
        /// Example: {"var":"event.firstName"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Resend.VariableRef? Ref { get; init; }
#else
        public global::Resend.VariableRef? Ref { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Ref))]
#endif
        public bool IsRef => Ref != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRef(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Resend.VariableRef? value)
        {
            value = Ref;
            return IsRef;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Resend.VariableRef PickRef() => Ref is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Ref' but the value was {ToString()}.");

        /// <summary>
        /// A fixed object of string, number or boolean values. It must not have a `var` key.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.Dictionary<string, string>? FixedObject { get; init; }
#else
        public global::System.Collections.Generic.Dictionary<string, string>? FixedObject { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FixedObject))]
#endif
        public bool IsFixedObject => FixedObject != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFixedObject(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.Dictionary<string, string>? value)
        {
            value = FixedObject;
            return IsFixedObject;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string> PickFixedObject() => FixedObject is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FixedObject' but the value was {ToString()}.");

        /// <summary>
        /// A fixed list of strings, numbers, booleans, or objects of those values.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>>? FixedArray { get; init; }
#else
        public global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>>? FixedArray { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FixedArray))]
#endif
        public bool IsFixedArray => FixedArray != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFixedArray(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>>? value)
        {
            value = FixedArray;
            return IsFixedArray;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>> PickFixedArray() => FixedArray is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FixedArray' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TemplateVariableValue(string value) => new TemplateVariableValue((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(TemplateVariableValue @this) => @this.TemplateVariableValueVariant1;

        /// <summary>
        ///
        /// </summary>
        public TemplateVariableValue(string? value)
        {
            TemplateVariableValueVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TemplateVariableValue FromTemplateVariableValueVariant1(string? value) => new TemplateVariableValue(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TemplateVariableValue(global::Resend.VariableRef value) => new TemplateVariableValue((global::Resend.VariableRef?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Resend.VariableRef?(TemplateVariableValue @this) => @this.Ref;

        /// <summary>
        ///
        /// </summary>
        public TemplateVariableValue(global::Resend.VariableRef? value)
        {
            Ref = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TemplateVariableValue FromRef(global::Resend.VariableRef? value) => new TemplateVariableValue(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TemplateVariableValue(global::System.Collections.Generic.Dictionary<string, string> value) => new TemplateVariableValue((global::System.Collections.Generic.Dictionary<string, string>?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::System.Collections.Generic.Dictionary<string, string>?(TemplateVariableValue @this) => @this.FixedObject;

        /// <summary>
        ///
        /// </summary>
        public TemplateVariableValue(global::System.Collections.Generic.Dictionary<string, string>? value)
        {
            FixedObject = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TemplateVariableValue FromFixedObject(global::System.Collections.Generic.Dictionary<string, string>? value) => new TemplateVariableValue(value);

        /// <summary>
        ///
        /// </summary>
        public TemplateVariableValue(
            string? templateVariableValueVariant1,
            global::Resend.VariableRef? @ref,
            global::System.Collections.Generic.Dictionary<string, string>? fixedObject,
            global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>>? fixedArray
            )
        {
            TemplateVariableValueVariant1 = templateVariableValueVariant1;
            Ref = @ref;
            FixedObject = fixedObject;
            FixedArray = fixedArray;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            FixedArray as object ??
            FixedObject as object ??
            Ref as object ??
            TemplateVariableValueVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TemplateVariableValueVariant1?.ToString() ??
            Ref?.ToString() ??
            FixedObject?.ToString() ??
            FixedArray?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTemplateVariableValueVariant1 && !IsRef && !IsFixedObject && !IsFixedArray || !IsTemplateVariableValueVariant1 && IsRef && !IsFixedObject && !IsFixedArray || !IsTemplateVariableValueVariant1 && !IsRef && IsFixedObject && !IsFixedArray || !IsTemplateVariableValueVariant1 && !IsRef && !IsFixedObject && IsFixedArray;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<string, TResult>? templateVariableValueVariant1 = null,
            global::System.Func<global::Resend.VariableRef, TResult>? @ref = null,
            global::System.Func<global::System.Collections.Generic.Dictionary<string, string>, TResult>? fixedObject = null,
            global::System.Func<global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>>, TResult>? fixedArray = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TemplateVariableValueVariant1 is { } __value0 && templateVariableValueVariant1 != null)
            {
                return templateVariableValueVariant1(__value0);
            }
            else if (Ref is { } __value1 && @ref != null)
            {
                return @ref(__value1);
            }
            else if (FixedObject is { } __value2 && fixedObject != null)
            {
                return fixedObject(__value2);
            }
            else if (FixedArray is { } __value3 && fixedArray != null)
            {
                return fixedArray(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<string>? templateVariableValueVariant1 = null,

            global::System.Action<global::Resend.VariableRef>? @ref = null,

            global::System.Action<global::System.Collections.Generic.Dictionary<string, string>>? fixedObject = null,

            global::System.Action<global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>>>? fixedArray = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TemplateVariableValueVariant1 is { } __value0)
            {
                templateVariableValueVariant1?.Invoke(__value0);
            }
            else if (Ref is { } __value1)
            {
                @ref?.Invoke(__value1);
            }
            else if (FixedObject is { } __value2)
            {
                fixedObject?.Invoke(__value2);
            }
            else if (FixedArray is { } __value3)
            {
                fixedArray?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<string>? templateVariableValueVariant1 = null,
            global::System.Action<global::Resend.VariableRef>? @ref = null,
            global::System.Action<global::System.Collections.Generic.Dictionary<string, string>>? fixedObject = null,
            global::System.Action<global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>>>? fixedArray = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TemplateVariableValueVariant1 is { } __value0)
            {
                templateVariableValueVariant1?.Invoke(__value0);
            }
            else if (Ref is { } __value1)
            {
                @ref?.Invoke(__value1);
            }
            else if (FixedObject is { } __value2)
            {
                fixedObject?.Invoke(__value2);
            }
            else if (FixedArray is { } __value3)
            {
                fixedArray?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TemplateVariableValueVariant1,
                typeof(string),
                Ref,
                typeof(global::Resend.VariableRef),
                FixedObject,
                typeof(global::System.Collections.Generic.Dictionary<string, string>),
                FixedArray,
                typeof(global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>>),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(TemplateVariableValue other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(TemplateVariableValueVariant1, other.TemplateVariableValueVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Resend.VariableRef?>.Default.Equals(Ref, other.Ref) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.Dictionary<string, string>?>.Default.Equals(FixedObject, other.FixedObject) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::Resend.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>>?>.Default.Equals(FixedArray, other.FixedArray)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TemplateVariableValue obj1, TemplateVariableValue obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TemplateVariableValue>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TemplateVariableValue obj1, TemplateVariableValue obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TemplateVariableValue o && Equals(o);
        }
    }
}

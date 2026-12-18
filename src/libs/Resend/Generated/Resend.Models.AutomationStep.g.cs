#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Resend
{
    /// <summary>
    /// A step in an automation workflow. The `config` object varies based on the step `type`. `send_email` and `contact_update` steps have their own schemas; the other step types share `AutomationGenericStep`.
    /// </summary>
    public readonly partial struct AutomationStep : global::System.IEquatable<AutomationStep>
    {
        /// <summary>
        /// A step that sends an email from a template.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Resend.AutomationSendEmailStep? SendEmail { get; init; }
#else
        public global::Resend.AutomationSendEmailStep? SendEmail { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SendEmail))]
#endif
        public bool IsSendEmail => SendEmail != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSendEmail(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Resend.AutomationSendEmailStep? value)
        {
            value = SendEmail;
            return IsSendEmail;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Resend.AutomationSendEmailStep PickSendEmail() => SendEmail is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SendEmail' but the value was {ToString()}.");

        /// <summary>
        /// A step that updates the contact the automation is running for.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Resend.AutomationContactUpdateStep? ContactUpdate { get; init; }
#else
        public global::Resend.AutomationContactUpdateStep? ContactUpdate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ContactUpdate))]
#endif
        public bool IsContactUpdate => ContactUpdate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickContactUpdate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Resend.AutomationContactUpdateStep? value)
        {
            value = ContactUpdate;
            return IsContactUpdate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Resend.AutomationContactUpdateStep PickContactUpdate() => ContactUpdate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContactUpdate' but the value was {ToString()}.");

        /// <summary>
        /// A `trigger`, `delay`, `wait_for_event`, `condition`, `contact_delete`, `add_to_segment`, `skip_repeats` or `topic_update` step.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Resend.AutomationGenericStep? Generic { get; init; }
#else
        public global::Resend.AutomationGenericStep? Generic { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Generic))]
#endif
        public bool IsGeneric => Generic != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGeneric(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Resend.AutomationGenericStep? value)
        {
            value = Generic;
            return IsGeneric;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Resend.AutomationGenericStep PickGeneric() => Generic is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Generic' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutomationStep(global::Resend.AutomationSendEmailStep value) => new AutomationStep((global::Resend.AutomationSendEmailStep?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Resend.AutomationSendEmailStep?(AutomationStep @this) => @this.SendEmail;

        /// <summary>
        ///
        /// </summary>
        public AutomationStep(global::Resend.AutomationSendEmailStep? value)
        {
            SendEmail = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutomationStep FromSendEmail(global::Resend.AutomationSendEmailStep? value) => new AutomationStep(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutomationStep(global::Resend.AutomationContactUpdateStep value) => new AutomationStep((global::Resend.AutomationContactUpdateStep?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Resend.AutomationContactUpdateStep?(AutomationStep @this) => @this.ContactUpdate;

        /// <summary>
        ///
        /// </summary>
        public AutomationStep(global::Resend.AutomationContactUpdateStep? value)
        {
            ContactUpdate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutomationStep FromContactUpdate(global::Resend.AutomationContactUpdateStep? value) => new AutomationStep(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutomationStep(global::Resend.AutomationGenericStep value) => new AutomationStep((global::Resend.AutomationGenericStep?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Resend.AutomationGenericStep?(AutomationStep @this) => @this.Generic;

        /// <summary>
        ///
        /// </summary>
        public AutomationStep(global::Resend.AutomationGenericStep? value)
        {
            Generic = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutomationStep FromGeneric(global::Resend.AutomationGenericStep? value) => new AutomationStep(value);

        /// <summary>
        ///
        /// </summary>
        public AutomationStep(
            global::Resend.AutomationSendEmailStep? sendEmail,
            global::Resend.AutomationContactUpdateStep? contactUpdate,
            global::Resend.AutomationGenericStep? generic
            )
        {
            SendEmail = sendEmail;
            ContactUpdate = contactUpdate;
            Generic = generic;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Generic as object ??
            ContactUpdate as object ??
            SendEmail as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            SendEmail?.ToString() ??
            ContactUpdate?.ToString() ??
            Generic?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSendEmail && !IsContactUpdate && !IsGeneric || !IsSendEmail && IsContactUpdate && !IsGeneric || !IsSendEmail && !IsContactUpdate && IsGeneric;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Resend.AutomationSendEmailStep, TResult>? sendEmail = null,
            global::System.Func<global::Resend.AutomationContactUpdateStep, TResult>? contactUpdate = null,
            global::System.Func<global::Resend.AutomationGenericStep, TResult>? generic = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SendEmail is { } __value0 && sendEmail != null)
            {
                return sendEmail(__value0);
            }
            else if (ContactUpdate is { } __value1 && contactUpdate != null)
            {
                return contactUpdate(__value1);
            }
            else if (Generic is { } __value2 && generic != null)
            {
                return generic(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Resend.AutomationSendEmailStep>? sendEmail = null,

            global::System.Action<global::Resend.AutomationContactUpdateStep>? contactUpdate = null,

            global::System.Action<global::Resend.AutomationGenericStep>? generic = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SendEmail is { } __value0)
            {
                sendEmail?.Invoke(__value0);
            }
            else if (ContactUpdate is { } __value1)
            {
                contactUpdate?.Invoke(__value1);
            }
            else if (Generic is { } __value2)
            {
                generic?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Resend.AutomationSendEmailStep>? sendEmail = null,
            global::System.Action<global::Resend.AutomationContactUpdateStep>? contactUpdate = null,
            global::System.Action<global::Resend.AutomationGenericStep>? generic = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SendEmail is { } __value0)
            {
                sendEmail?.Invoke(__value0);
            }
            else if (ContactUpdate is { } __value1)
            {
                contactUpdate?.Invoke(__value1);
            }
            else if (Generic is { } __value2)
            {
                generic?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                SendEmail,
                typeof(global::Resend.AutomationSendEmailStep),
                ContactUpdate,
                typeof(global::Resend.AutomationContactUpdateStep),
                Generic,
                typeof(global::Resend.AutomationGenericStep),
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
        public bool Equals(AutomationStep other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Resend.AutomationSendEmailStep?>.Default.Equals(SendEmail, other.SendEmail) &&
                global::System.Collections.Generic.EqualityComparer<global::Resend.AutomationContactUpdateStep?>.Default.Equals(ContactUpdate, other.ContactUpdate) &&
                global::System.Collections.Generic.EqualityComparer<global::Resend.AutomationGenericStep?>.Default.Equals(Generic, other.Generic)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutomationStep obj1, AutomationStep obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutomationStep>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutomationStep obj1, AutomationStep obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutomationStep o && Equals(o);
        }
    }
}
